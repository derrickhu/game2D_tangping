using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using QuarantineTp.Core;
using QuarantineTp.Gameplay;
using QuarantineTp.Network;
using QuarantineTp.UI;

namespace QuarantineTp
{
    public class GameBootstrap : MonoBehaviour
    {
        private CanvasScaler _canvasScaler;
        private int _lastScreenW;
        private int _lastScreenH;

        void Start()
        {
            Application.targetFrameRate = 60;
            Application.runInBackground = true;
            ResourceBank.GetFont();

#if (UNITY_WEBGL || WEIXINMINIGAME || PLATFORM_WEIXINMINIGAME || UNITY_WEIXINMINIGAME) && !UNITY_EDITOR
            try
            {
                WeChatWASM.WX.InitSDK((code) =>
                {
                    WeChatWASM.WX.ReportGameStart();
                    ResourceBank.InitWeChatSystemFont();
                });
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[GameBootstrap] WX.InitSDK warning: " + ex.Message);
            }
#endif

            if (Camera.main != null)
            {
                Camera.main.orthographic = true;
                Camera.main.orthographicSize = 6.2f;
                Camera.main.backgroundColor = new Color(0.04f, 0.05f, 0.07f, 1f);
                Camera.main.clearFlags = CameraClearFlags.SolidColor;
            }

            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                DontDestroyOnLoad(esGo);
            }

            GameObject audioGo = new GameObject("AudioController");
            audioGo.AddComponent<AudioController>();

            GameObject netGo = new GameObject("MultiplayerManager");
            var mp = netGo.AddComponent<MultiplayerManager>();

            GameObject worldGo = new GameObject("QuarantineWorld");
            var world = worldGo.AddComponent<QuarantineWorldController>();

            GameObject canvasGo = new GameObject("MainUICanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            _canvasScaler = scaler;
            ApplyResponsiveCanvasMatch();

            var ui = canvasGo.AddComponent<HauntedUiController>();
            ui.InitializeUI(canvas);

            // Wire network & world events
            mp.OnMapInitialized += (mapMsg) => world.BuildWorldFromMapInit(mapMsg);
            mp.OnStateSynced += (stateMsg) => world.SyncState(stateMsg);
            mp.OnFxReceived += (fxMsg) => world.PlayWorldFx(fxMsg);
            mp.OnBannerReceived += (txt) => ui.ShowToastBanner(txt);
            mp.OnToastReceived += (txt) => ui.ShowToastBanner(txt);
            mp.OnJoinError += (err) => ui.ShowToastBanner(err);
            world.OnRoomTileClicked += (c, r) => ui.HandleRoomTileTapped(c, r);
        }

        void Update()
        {
            if (_canvasScaler != null && (Screen.width != _lastScreenW || Screen.height != _lastScreenH))
            {
                ApplyResponsiveCanvasMatch();
            }
        }

        private void ApplyResponsiveCanvasMatch()
        {
            _lastScreenW = Screen.width;
            _lastScreenH = Screen.height;
            if (_canvasScaler == null || Screen.width <= 0 || Screen.height <= 0) return;
            // Portrait phones (9:16, 19.5:9, 20:9, 21:9): Width-First (0f) guarantees exact 1080 logical width so left/right HUD NEVER clips!
            // Widescreen desktop / iPad: Height-First (1f) guarantees exact 1920 logical height so top/bottom never overflows.
            bool isPortraitOrTall = Screen.height >= Screen.width * 1.35f;
            _canvasScaler.matchWidthOrHeight = isPortraitOrTall ? 0f : 1f;
        }
    }
}
