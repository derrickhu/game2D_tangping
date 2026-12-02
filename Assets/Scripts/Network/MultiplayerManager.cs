using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
#if !(UNITY_WEBGL || WEIXINMINIGAME || PLATFORM_WEIXINMINIGAME || UNITY_WEIXINMINIGAME) || UNITY_EDITOR
using System.Net.WebSockets;
#endif

namespace QuarantineTp.Network
{
    public class MultiplayerManager : MonoBehaviour
    {
        private static MultiplayerManager _instance;
        public static MultiplayerManager Instance => _instance != null ? _instance : (_instance = FindObjectOfType<MultiplayerManager>());

        public const string DefaultLanHost = "192.168.3.103";
        public const int DefaultPort = 2567;

        [SerializeField] public string serverUrl = "ws://192.168.3.103:2567";

        public bool IsConnected { get; private set; }
        public string SelfPlayerId { get; private set; } = "";
        public MapInitMsg MapData { get; private set; }
        public StateSyncMsg LatestState { get; private set; }

        public event Action<MapInitMsg> OnMapInitialized;
        public event Action<StateSyncMsg> OnStateSynced;
        public event Action<FxMsg> OnFxReceived;
        public event Action<string> OnBannerReceived;
        public event Action<string> OnToastReceived;
        public event Action<string> OnJoinError;

        private readonly ConcurrentQueue<string> _incomingQueue = new ConcurrentQueue<string>();
        private readonly ConcurrentQueue<string> _outgoingQueue = new ConcurrentQueue<string>();
        private Action _pendingOnOpenAction;

#if (UNITY_WEBGL || WEIXINMINIGAME || PLATFORM_WEIXINMINIGAME || UNITY_WEIXINMINIGAME) && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern void WS_Connect(string url, string goName);
        [DllImport("__Internal")] private static extern void WS_Send(string json);
        [DllImport("__Internal")] private static extern void WS_Close();
#else
        private ClientWebSocket _ws;
        private CancellationTokenSource _cts;
        private SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);
#endif

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);

            string savedHost = PlayerPrefs.GetString("qtp_ws_host", DefaultLanHost);
            if (savedHost == "192.168.100.100" || savedHost == "192.168.3.132") savedHost = DefaultLanHost;
            SetServerHost(savedHost);
        }

        public string GetServerHost()
        {
            return PlayerPrefs.GetString("qtp_ws_host", DefaultLanHost);
        }

        public void SetServerHost(string hostOrIp)
        {
            if (string.IsNullOrEmpty(hostOrIp)) hostOrIp = DefaultLanHost;
            hostOrIp = hostOrIp.Trim();
            string newUrl = hostOrIp.StartsWith("ws://") || hostOrIp.StartsWith("wss://")
                ? hostOrIp
                : $"ws://{hostOrIp}:{DefaultPort}";

            bool changed = serverUrl != newUrl;
            serverUrl = newUrl;
            PlayerPrefs.SetString("qtp_ws_host", hostOrIp);
            PlayerPrefs.Save();

            if (changed && IsConnected)
            {
                Disconnect();
            }
        }

        void OnDestroy()
        {
            Disconnect();
        }

        void Update()
        {
            while (_incomingQueue.TryDequeue(out string raw))
            {
                ProcessPacket(raw);
            }
        }

        public void EnsureConnectedAndSend(Action onConnectedSend)
        {
#if !(UNITY_WEBGL || WEIXINMINIGAME || PLATFORM_WEIXINMINIGAME || UNITY_WEIXINMINIGAME) || UNITY_EDITOR
            if (IsConnected && (_ws == null || _ws.State != WebSocketState.Open))
            {
                IsConnected = false;
            }
#endif
            if (IsConnected)
            {
                onConnectedSend?.Invoke();
                return;
            }

            _pendingOnOpenAction = onConnectedSend;
            ConnectInternal();
        }

        private void ConnectInternal()
        {
#if (UNITY_WEBGL || WEIXINMINIGAME || PLATFORM_WEIXINMINIGAME || UNITY_WEIXINMINIGAME) && !UNITY_EDITOR
            WS_Connect(serverUrl, gameObject.name);
#else
            Disconnect();
            _cts = new CancellationTokenSource();
            _ws = new ClientWebSocket();
            var wsLocal = _ws;
            var ct = _cts.Token;
            string targetUrl = serverUrl;
            Task.Run(async () =>
            {
                try
                {
                    await wsLocal.ConnectAsync(new Uri(targetUrl), ct).ConfigureAwait(false);
                    _incomingQueue.Enqueue("{\"type\":\"__open__\"}");
                    byte[] buf = new byte[65536];
                    StringBuilder sb = new StringBuilder();
                    while (wsLocal != null && wsLocal.State == WebSocketState.Open && !ct.IsCancellationRequested)
                    {
                        var seg = new ArraySegment<byte>(buf);
                        var res = await wsLocal.ReceiveAsync(seg, ct).ConfigureAwait(false);
                        if (res.MessageType == WebSocketMessageType.Close)
                        {
                            _incomingQueue.Enqueue("{\"type\":\"__close__\"}");
                            break;
                        }
                        sb.Append(Encoding.UTF8.GetString(buf, 0, res.Count));
                        if (res.EndOfMessage)
                        {
                            _incomingQueue.Enqueue(sb.ToString());
                            sb.Clear();
                        }
                    }
                }
                catch (Exception ex)
                {
                    _incomingQueue.Enqueue("{\"type\":\"__close__\"}");
                    _incomingQueue.Enqueue("{\"type\":\"join_error\",\"text\":\"无法连接联机服(" + EscapeJson(targetUrl) + "): " + EscapeJson(ex.Message) + "\"}");
                }
            });
#endif
        }

        public void Disconnect()
        {
            IsConnected = false;
            while (_outgoingQueue.TryDequeue(out _)) { }
            while (_incomingQueue.TryDequeue(out _)) { }
#if (UNITY_WEBGL || WEIXINMINIGAME || PLATFORM_WEIXINMINIGAME || UNITY_WEIXINMINIGAME) && !UNITY_EDITOR
            WS_Close();
#else
            try
            {
                _cts?.Cancel();
                _ws?.Dispose();
            }
            catch { }
            _ws = null;
            _cts = null;
            _sendLock = new SemaphoreSlim(1, 1);
#endif
        }

        // WebGL / WeixinMiniGame JS bridge callbacks
        public void OnWebGLOpen(string _) { _incomingQueue.Enqueue("{\"type\":\"__open__\"}"); }
        public void OnWebGLMessage(string data) { _incomingQueue.Enqueue(data); }
        public void OnWebGLError(string err)
        {
            _incomingQueue.Enqueue("{\"type\":\"__close__\"}");
            _incomingQueue.Enqueue("{\"type\":\"join_error\",\"text\":\"联机连接失败(" + EscapeJson(serverUrl) + "): " + EscapeJson(err) + "\"}");
        }
        public void OnWebGLClose(string _) { _incomingQueue.Enqueue("{\"type\":\"__close__\"}"); }

        public void SendRawJson(string json)
        {
            if (!IsConnected) return;
#if (UNITY_WEBGL || WEIXINMINIGAME || PLATFORM_WEIXINMINIGAME || UNITY_WEIXINMINIGAME) && !UNITY_EDITOR
            WS_Send(json);
#else
            var wsLocal = _ws;
            var ctsLocal = _cts;
            var lockLocal = _sendLock;
            if (wsLocal != null && wsLocal.State == WebSocketState.Open && ctsLocal != null && !ctsLocal.IsCancellationRequested)
            {
                _outgoingQueue.Enqueue(json);
                Task.Run(() => PumpOutgoingAsync(wsLocal, ctsLocal.Token, lockLocal));
            }
#endif
        }

#if !(UNITY_WEBGL || WEIXINMINIGAME || PLATFORM_WEIXINMINIGAME || UNITY_WEIXINMINIGAME) || UNITY_EDITOR
        private async Task PumpOutgoingAsync(ClientWebSocket wsLocal, CancellationToken ct, SemaphoreSlim lockLocal)
        {
            await lockLocal.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                while (wsLocal != null && wsLocal.State == WebSocketState.Open && !ct.IsCancellationRequested && _outgoingQueue.TryDequeue(out string msg))
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(msg);
                    await wsLocal.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, ct).ConfigureAwait(false);
                }
            }
            catch { }
            finally
            {
                try { lockLocal.Release(); } catch { }
            }
        }
#endif

        private void ProcessPacket(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return;
            MsgEnvelope env = JsonUtility.FromJson<MsgEnvelope>(raw);
            if (env == null || string.IsNullOrEmpty(env.type)) return;

            switch (env.type)
            {
                case "__open__":
                    IsConnected = true;
                    var act = _pendingOnOpenAction;
                    _pendingOnOpenAction = null;
                    act?.Invoke();
                    break;
                case "__close__":
                    IsConnected = false;
                    break;
                case "map_init":
                    MapData = JsonUtility.FromJson<MapInitMsg>(raw);
                    SelfPlayerId = MapData.selfId;
                    OnMapInitialized?.Invoke(MapData);
                    break;
                case "state_sync":
                    LatestState = JsonUtility.FromJson<StateSyncMsg>(raw);
                    OnStateSynced?.Invoke(LatestState);
                    break;
                case "fx":
                    FxMsg fx = JsonUtility.FromJson<FxMsg>(raw);
                    if (OnFxReceived != null) OnFxReceived.Invoke(fx);
                    else QuarantineTp.Gameplay.QuarantineWorldController.Instance?.PlayWorldFx(fx);
                    break;
                case "banner":
                    if (OnBannerReceived != null) OnBannerReceived.Invoke(env.text);
                    else QuarantineTp.UI.HauntedUiController.Instance?.ShowToastBanner(env.text);
                    break;
                case "toast":
                    if (OnToastReceived != null) OnToastReceived.Invoke(env.text);
                    else QuarantineTp.UI.HauntedUiController.Instance?.ShowToastBanner(env.text);
                    break;
                case "join_error":
                    if (OnJoinError != null) OnJoinError.Invoke(env.text);
                    else QuarantineTp.UI.HauntedUiController.Instance?.ShowToastBanner(env.text);
                    break;
            }
        }

        // High-level game commands
        public void StartQuickMatch(string nickname)
        {
            string loadoutJson = QuarantineTp.Core.MetaSave.BuildLoadoutJsonField();
            EnsureConnectedAndSend(() =>
            {
                SendRawJson("{\"type\":\"quick_match\",\"nickname\":\"" + EscapeJson(nickname) + "\"," + loadoutJson + "}");
            });
        }

        public void CreateFriendRoom(string nickname)
        {
            string loadoutJson = QuarantineTp.Core.MetaSave.BuildLoadoutJsonField();
            EnsureConnectedAndSend(() =>
            {
                SendRawJson("{\"type\":\"create_friend_room\",\"nickname\":\"" + EscapeJson(nickname) + "\"," + loadoutJson + "}");
            });
        }

        public void JoinFriendRoom(string inviteCode, string nickname)
        {
            string loadoutJson = QuarantineTp.Core.MetaSave.BuildLoadoutJsonField();
            EnsureConnectedAndSend(() =>
            {
                SendRawJson("{\"type\":\"join_friend_room\",\"inviteCode\":\"" + EscapeJson(inviteCode) + "\",\"nickname\":\"" + EscapeJson(nickname) + "\"," + loadoutJson + "}");
            });
        }

        public void LeaveRoom()
        {
            if (IsConnected) SendRawJson("{\"type\":\"leave_room\"}");
            LatestState = null;
            MapData = null;
        }

        public void SetReady() => SendRawJson("{\"type\":\"set_ready\"}");
        public void ForceStartFriendRoom() => SendRawJson("{\"type\":\"force_start_friend_room\"}");
        public void SendSelectRole(string roleId) =>
            SendRawJson("{\"type\":\"select_role\",\"roleId\":\"" + EscapeJson(roleId) + "\"}");
        public void SendMoveInput(float dx, float dy) =>
            SendRawJson("{\"type\":\"move_input\",\"dx\":" +
                dx.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) +
                ",\"dy\":" +
                dy.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) + "}");
        public void SendToggleDoor() => SendRawJson("{\"type\":\"toggle_door\"}");
        public void SendEnterBed() => SendRawJson("{\"type\":\"enter_bed\"}");
        public void SendLeaveBed() => SendRawJson("{\"type\":\"leave_bed\"}");
        public void SendInteractWorld() => SendRawJson("{\"type\":\"interact_world\"}");
        public void SendRuleAction() => SendRawJson("{\"type\":\"rule_action\"}");
        public void SendUseShopItem(string itemId) =>
            SendRawJson("{\"type\":\"use_shop_item\",\"itemId\":\"" + EscapeJson(itemId) + "\"}");
        public void SendSelectChip(string chipId) =>
            SendRawJson("{\"type\":\"select_chip\",\"chipId\":\"" + EscapeJson(chipId) + "\"}");
        public void SendRerollChips() =>
            SendRawJson("{\"type\":\"reroll_chips\"}");
        public void SendBossSkill(int skillIdx) =>
            SendRawJson($"{{\"type\":\"boss_skill\",\"skillIdx\":{skillIdx}}}");
        public void SendUpgradeBed() => SendRawJson("{\"type\":\"upgrade_bed\"}");
        public void SendUpgradeDoor() => SendRawJson("{\"type\":\"upgrade_door\"}");
        public void SendBuild(int col, int row, string typeId) =>
            SendRawJson($"{{\"type\":\"build_structure\",\"col\":{col},\"row\":{row},\"typeId\":\"{EscapeJson(typeId)}\"}}");
        public void SendUpgradeStructure(int col, int row) =>
            SendRawJson($"{{\"type\":\"upgrade_structure\",\"col\":{col},\"row\":{row}}}");
        public void SendSellStructure(int col, int row) =>
            SendRawJson($"{{\"type\":\"sell_structure\",\"col\":{col},\"row\":{row}}}");
        public void SendRepairSkill() => SendRawJson("{\"type\":\"use_repair_skill\"}");
        public void SendClaimQuest() => SendRawJson("{\"type\":\"claim_quest\"}");
        public void SendQuickSignal(string text) =>
            SendRawJson("{\"type\":\"quick_signal\",\"text\":\"" + EscapeJson(text) + "\"}");

        public PlayerStateDto GetSelfPlayer()
        {
            if (LatestState?.players == null) return null;
            for (int i = 0; i < LatestState.players.Length; i++)
            {
                if (LatestState.players[i].id == SelfPlayerId) return LatestState.players[i];
            }
            return null;
        }

        private static string EscapeJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", " ");
        }
    }
}
