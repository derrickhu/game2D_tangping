using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QuarantineTp.Core;
using QuarantineTp.Gameplay;
using QuarantineTp.Network;

namespace QuarantineTp.UI
{
    public partial class HauntedUiController : MonoBehaviour
    {
        private static HauntedUiController _instance;
        public static HauntedUiController Instance => _instance != null ? _instance : (_instance = FindObjectOfType<HauntedUiController>());

        private Canvas _canvas;

        // 4 Top-Level Screens
        private GameObject _lobbyScreen;
        private GameObject _ready1v6Screen;
        private GameObject _inGameHudScreen;
        private GameObject _resultScreen;

        // Lobby widgets
        private string _nickname;
        private Text _lobbyNameTxt;
        private Text _lobbyServerTxt;
        private Text _lobbyStatusTxt;
        private GameObject _keypadPopup;
        private Text _keypadDigitsTxt;
        private string _enteredCode = "";
        private GameObject _ipKeypadPopup;
        private Text _ipDigitsTxt;
        private string _enteredIp = "";

        // 1v6 Ready Screen widgets
        private Text _readyModeTitleTxt;
        private Text _readySubStatusTxt;
        private Text _readyRoomCodeBadgeTxt;
        private Text _readyBossStatusTxt;
        private Button _claimBossBtn;
        private Text _claimBossBtnTxt;
        private GameObject _readyForceStartBtnGo;
        private Image[] _slotPortraits = new Image[6];
        private Text[] _slotNames = new Text[6];
        private Outline[] _slotOutlines = new Outline[6];
        private Image[] _roleBtnBgs = new Image[4];
        private Text _roleDescTxt;
        private Text _readyMainBtnTxt;
        private Button _readyMainBtn;

        // In-Game HUD
        private Text _goldTxt;
        private Text _powerTxt;
        private Text _passBadgeTxt;
        private Image[] _hudAvatarImgs = new Image[6];
        private GameObject[] _hudDeadClaws = new GameObject[6];
        private Text _hudTyrantLvlTxt;
        private Text _questBarTxt;
        private Button _questClaimBtn;
        private Text _questStatusTxt;
        private Image _trainCycleBarBg;
        private Text _trainCycleBarTxt;
        private Text _roamCountdownBigTxt;
        private GameObject _centerBannerGo;
        private Text _centerBannerTxt;
        private float _bannerTimer;

        // Contextual Roaming & In-Bed Action Controls
        private VirtualJoystick _joystick;
        private Button _ctxDoorBtn;
        private Text _ctxDoorBtnTxt;
        private Button _ctxBedBtn;
        private Button _ctxInteractBtn;
        private Text _ctxInteractBtnTxt;

        private Button _repairSkillBtn;
        private Text _repairSkillTxt;
        private Button _leaveBedBtn;
        private Text _leaveBedTxt;
        private Button _ruleActionBtn;
        private Text _ruleActionTxt;
        private Button _pingBtn;

        // 1v6 Human Conductor Skill Buttons
        private GameObject _conductorSkillTray;
        private Button _bossSkill1Btn;
        private Text _bossSkill1Txt;
        private Button _bossSkill2Btn;
        private Text _bossSkill2Txt;
        private Button _bossSkill3Btn;
        private Text _bossSkill3Txt;

        // Modals: Build, Upgrade, and Roguelike Ticket Chip 3-Choice!
        private GameObject _buildModal;
        private string _activeBuildTab = "basic";
        private readonly Dictionary<string, Image> _tabBgMap = new Dictionary<string, Image>();
        private Transform _buildListRoot;
        private int _selectedCol = -1;
        private int _selectedRow = -1;

        private GameObject _upgradeModal;
        private Image _upgIconImg;
        private Text _upgNameTxt;
        private Text _upgTitleHeader;
        private Text _upgDescTxt;
        private Text _upgReqTxt;
        private Button _upgConfirmBtn;
        private Text _upgConfirmBtnTxt;
        private GameObject _upgDemolishRow;
        private Button _upgDemolishBtn;
        private Text _upgDemolishTxt;
        private string _upgTargetKind = "";

        private GameObject _chipModal;
        private Transform _chipCardsRoot;
        private Text _chipRerollCountTxt;
        private Button _chipRerollBtn;
        private Image _chipRerollBtnBg;
        private string _lastRenderedChipKey = "";

        // Result Screen
        private Text _resultTitleTxt;
        private Text _resultSubTxt;
        private Text _resultRewardTxt;
        private bool _settledThisMatch;

        // Lobby Meta-Progression & Shop Dock Widgets
        private Text _lobbyRankTxt;
        private Text _lobbyTicketTxt;
        private Button _lobbyStipendBtn;
        private Text _lobbyStipendTxt;
        private Text _lobbyShopSubTxt;
        private Text _lobbyVaultSubTxt;
        private GameObject _lobbyLottoDot;
        private Text _readyLoadoutTxt;

        // In-Game Black Market Active Item Quick-Buttons (max 2)
        private Button[] _shopActBtns = new Button[2];
        private Image[] _shopActIcons = new Image[2];
        private Text[] _shopActTxts = new Text[2];
        private string[] _shopActItemIds = new string[2];

        // Scheme A: Train Topology Minimap + Sonar + Screen-Edge Threat/Home Radar
        private GameObject _minimapBody;
        private Text _minimapToggleTxt;
        private bool _minimapCollapsed;
        private RectTransform _minimapViewport;
        private RawImage _minimapBaseImg;
        private Texture2D _minimapTex;
        private string _bakedMapKey = "";
        private RectTransform _mmHomeRing;
        private Image[] _mmDoorDots = new Image[12];
        private Image[] _mmBulkheadBars = new Image[2];
        private Image[] _mmBulkheadSwitchDots = new Image[2];
        private Image[] _mmLootDots = new Image[16];
        private Image _mmHeadBrakeDot;
        private Image[] _mmPlayerDots = new Image[6];
        private RectTransform _mmSelfHalo;
        private Image _mmBossDot;
        private Image _mmBossSonarRing;
        private Vector2 _sonarLastWorldPos;
        private float _sonarCycleTimer = 99f;
        private int _myHomeRoomId = -1;

        private RectTransform _bossEdgeRoot;
        private Image _bossEdgeBg;
        private RectTransform _bossEdgeArrow;
        private Text _bossEdgeTxt;
        private RectTransform _homeEdgeRoot;
        private RectTransform _homeEdgeArrow;
        private Text _homeEdgeTxt;
        private Image[] _dangerScreenBorders = new Image[4];

        private static readonly string[] RandomSurvivorNames =
        {
            "陆沉", "苏晚", "林野", "唐果", "顾北", "夏星", "秦风", "白露"
        };

        void Awake()
        {
            _instance = this;
            MetaSave.Load();
            _nickname = PlayerPrefs.GetString("qtp_nick", RandomSurvivorNames[Random.Range(0, RandomSurvivorNames.Length)]);
            PlayerPrefs.SetString("qtp_nick", _nickname);
        }

        public void InitializeUI(Canvas canvas)
        {
            _canvas = canvas;
            BuildLobbyScreen();
            BuildReady1v6Screen();
            BuildInGameHudScreen();
            BuildBuildModal();
            BuildUpgradeModal();
            BuildChipModal();
            BuildResultScreen();

            ShowScreen("LOBBY");
        }

        public void ShowScreen(string mode)
        {
            _lobbyScreen.SetActive(mode == "LOBBY");
            _ready1v6Screen.SetActive(mode == "READY");
            _inGameHudScreen.SetActive(mode == "GAME");
            _resultScreen.SetActive(mode == "RESULT");
            if (mode != "GAME")
            {
                CloseModals();
                if (_chipModal != null) _chipModal.SetActive(false);
                _lastRenderedChipKey = "";
                _myHomeRoomId = -1;
                _sonarCycleTimer = 99f;
            }
            if (mode == "GAME")
            {
                _settledThisMatch = false;
                if (_shopModal != null && _shopModal.activeSelf) _shopModal.SetActive(false);
            }
            if (mode == "LOBBY")
            {
                RefreshLobbyMetaHud();
            }
        }

        public void ShowToastBanner(string msg)
        {
            if (string.IsNullOrEmpty(msg) || _centerBannerGo == null) return;
            _centerBannerTxt.text = msg;
            _centerBannerGo.SetActive(true);
            _bannerTimer = 3.0f;
            if (_lobbyScreen.activeSelf && _lobbyStatusTxt != null)
            {
                _lobbyStatusTxt.text = msg;
                _lobbyStatusTxt.color = new Color(1f, 0.42f, 0.42f);
            }
        }

        public void CloseModals()
        {
            if (_buildModal != null) _buildModal.SetActive(false);
            if (_upgradeModal != null) _upgradeModal.SetActive(false);
            QuarantineWorldController.Instance?.SetSelectedTileHighlight(0, 0, false);
        }

        public void HandleRoomTileTapped(int col, int row)
        {
            var mp = MultiplayerManager.Instance;
            var state = mp?.LatestState;
            var me = mp?.GetSelfPlayer();
            if (state == null || me == null || !me.alive || !me.inBed || me.roomId < 0 || me.isConductorPlayer) return;

            var roomBp = mp.MapData.rooms[me.roomId];
            var roomSt = state.rooms[me.roomId];

            if (col == roomBp.doorCol && row == roomBp.doorRow)
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.35f);
                OpenUpgradeModalForDoor(roomSt, me);
                return;
            }

            foreach (var b in roomSt.beds)
            {
                if (b.col == col && b.row == row && b.occupantId == me.id)
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.35f);
                    OpenUpgradeModalForBed(b, roomSt, me);
                    return;
                }
            }

            if (roomSt.structures != null)
            {
                foreach (var st in roomSt.structures)
                {
                    if (st.col == col && st.row == row)
                    {
                        AudioController.Instance?.PlaySfx("sfx_upgrade", 0.35f);
                        OpenUpgradeModalForStructure(st, me);
                        return;
                    }
                }
            }

            bool isBuildable = false;
            if (roomBp.interiorTiles != null)
            {
                foreach (var it in roomBp.interiorTiles)
                {
                    if (it.col == col && it.row == row && it.buildable)
                    {
                        isBuildable = true;
                        break;
                    }
                }
            }

            if (isBuildable)
            {
                _selectedCol = col;
                _selectedRow = row;
                QuarantineWorldController.Instance?.SetSelectedTileHighlight(col, row, true);
                _upgradeModal.SetActive(false);
                _buildModal.SetActive(true);
                RefreshBuildModalItems();
            }
            else
            {
                CloseModals();
            }
        }

        void Update()
        {
            TickShopToast();
            if (_bannerTimer > 0f)
            {
                _bannerTimer -= Time.deltaTime;
                if (_bannerTimer <= 0f && _centerBannerGo != null)
                {
                    _centerBannerGo.SetActive(false);
                }
            }

            if (_joystick != null && QuarantineWorldController.Instance != null)
            {
                QuarantineWorldController.Instance.JoystickDir = _joystick.gameObject.activeSelf
                    ? _joystick.InputVector
                    : Vector2.zero;
            }

            var mp = MultiplayerManager.Instance;
            var state = mp?.LatestState;
            if (state == null) return;

            if (state.phase == "MATCHING")
            {
                if (!_ready1v6Screen.activeSelf) ShowScreen("READY");
                SyncReady1v6UI(state);
            }
            else if (state.phase == "ROAMING" || state.phase == "HUNTING")
            {
                if (!_inGameHudScreen.activeSelf && !_resultScreen.activeSelf) ShowScreen("GAME");
                SyncInGameHud(state);
            }
            else if (state.phase == "ENDED")
            {
                if (!_resultScreen.activeSelf)
                {
                    ShowScreen("RESULT");
                    var me = mp.GetSelfPlayer();
                    bool iAmBoss = me != null && me.isConductorPlayer;
                    bool survivorsWon = state.winner == "SURVIVORS";
                    bool iWon = iAmBoss ? !survivorsWon : survivorsWon;

                    _resultTitleTxt.text = survivorsWon ? "专列破局到站 · 乘客生还！" : "全车沦陷 · 检票抹杀";
                    _resultTitleTxt.color = iWon ? new Color(1f, 0.85f, 0.25f) : new Color(0.95f, 0.18f, 0.2f);
                    _resultSubTxt.text = survivorsWon
                        ? "你们识破乘车守则并成功抵达了黎明终点站！"
                        : "包厢防线被无面乘务长撕碎，无人下车...";

                    if (!_settledThisMatch)
                    {
                        _settledThisMatch = true;
                        bool brakeWin = survivorsWon && state.brakePct >= 100;
                        MetaSave.RecordMatchSettlement(iWon, state.elapsedSec, brakeWin, out int earned, out bool firstWin, out bool promoted);
                        if (_resultRewardTxt != null)
                        {
                            string extra = (firstWin ? " [每日首胜+40]" : "") + (promoted ? $" [段位晋升:{MetaSave.RankName}!]" : "");
                            _resultRewardTxt.text = $"本局结算：+{earned} 幽票{extra}\n当前段位：{MetaSave.RankName} {FormatRankStars(MetaSave.D.rankStars)}   |   余额：{MetaSave.D.tickets} 幽票";
                        }
                    }
                }
            }
        }

        // ====================================================================
        // SCREEN 1: INFINITE TRAIN HORROR LOBBY
        // ====================================================================
        private void BuildLobbyScreen()
        {
            _lobbyScreen = CreateFullPanel("LobbyScreen", new Color(0.05f, 0.04f, 0.07f, 1f));

            // Eerie lit sleeper train carriage windows backdrop
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 4; c++)
                {
                    Color winCol = (r == 1 && (c == 1 || c == 2))
                        ? new Color(0.24f, 0.12f, 0.14f, 0.92f)
                        : new Color(0.14f, 0.12f, 0.17f, 0.9f);
                    var win = CreatePanel(_lobbyScreen.transform, $"TrainWin_{r}_{c}", new Vector2(-300f + c * 200f, 540f - r * 170f), new Vector2(154f, 122f), winCol);
                    AddOutline(win, new Color(0.35f, 0.26f, 0.2f), 3f);
                }
            }

            // Glowing crimson-gold train boarding vestibule doorway
            var doorBeam = CreatePanel(_lobbyScreen.transform, "DoorBeam", new Vector2(0f, 185f), new Vector2(220f, 320f), new Color(0.85f, 0.22f, 0.25f, 0.25f));
            AddOutline(doorBeam, new Color(0.95f, 0.72f, 0.32f, 0.65f), 3f);

            var signPlaque = CreatePanel(_lobbyScreen.transform, "Plaque", new Vector2(0f, 375f), new Vector2(290f, 54f), new Color(0.15f, 0.09f, 0.11f, 0.96f));
            AddOutline(signPlaque, new Color(0.85f, 0.65f, 0.28f), 2f);
            CreateText(signPlaque.transform, "404次 · 午夜红雾专列", Vector2.zero, new Vector2(280f, 48f), 25, new Color(1f, 0.85f, 0.38f), TextAnchor.MiddleCenter, true);

            GameObject heroGo = new GameObject("LobbySurvivor", typeof(RectTransform), typeof(Image));
            heroGo.transform.SetParent(_lobbyScreen.transform, false);
            var hrt = heroGo.GetComponent<RectTransform>();
            hrt.anchoredPosition = new Vector2(-58f, 95f);
            hrt.sizeDelta = new Vector2(178f, 178f);
            heroGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("female_idle");

            GameObject bossShadowGo = new GameObject("LobbyConductor", typeof(RectTransform), typeof(Image));
            bossShadowGo.transform.SetParent(_lobbyScreen.transform, false);
            var brt = bossShadowGo.GetComponent<RectTransform>();
            brt.anchoredPosition = new Vector2(62f, 108f);
            brt.sizeDelta = new Vector2(192f, 192f);
            bossShadowGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("conductor_boss");

            // Top Meta-Progression Strip (Rank + Tickets + Daily Stipend)
            var metaBar = CreatePanel(_lobbyScreen.transform, "LobbyMetaBar", new Vector2(0f, 875f), new Vector2(960f, 64f), new Color(0.08f, 0.10f, 0.13f, 0.94f));
            AddOutline(metaBar, new Color(0.56f, 0.44f, 0.24f, 0.85f), 2f);
            _lobbyRankTxt = CreateText(metaBar.transform, "段位: 逃票新人 ★☆☆", new Vector2(-285f, 0f), new Vector2(340f, 52f), 23, new Color(0.76f, 0.92f, 0.96f), TextAnchor.MiddleLeft, true);
            _lobbyTicketTxt = CreateText(metaBar.transform, "幽票: 80", new Vector2(45f, 0f), new Vector2(240f, 52f), 25, new Color(1f, 0.88f, 0.42f), TextAnchor.MiddleCenter, true);
            _lobbyStipendBtn = CreateStyledButton(metaBar.transform, "领每日赏金", new Vector2(342f, 0f), new Vector2(226f, 46f), new Color(0.16f, 0.48f, 0.28f), new Color(1f, 0.96f, 0.78f), 21, () =>
            {
                int amt = MetaSave.ClaimDailyStipend();
                if (amt > 0)
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.65f);
                    if (_lobbyStatusTxt != null)
                    {
                        _lobbyStatusTxt.text = $"已领取今日段位赏金 +{amt} 幽票！快去下方【午夜黑市】淘神装！";
                        _lobbyStatusTxt.color = new Color(0.52f, 1f, 0.72f);
                    }
                    RefreshLobbyMetaHud();
                }
            });
            _lobbyStipendTxt = _lobbyStipendBtn.GetComponentInChildren<Text>();

            // Title & Tagline
            CreateText(_lobbyScreen.transform, GameCatalogClient.GameTitle, new Vector2(0f, 770f), new Vector2(960f, 105f), 72, new Color(0.98f, 0.24f, 0.24f), TextAnchor.MiddleCenter, true);
            CreateText(_lobbyScreen.transform, "1v6 怪谈列车联机塔防 · 黑市淘装 · 图纸养成 · 攻占车头下车", new Vector2(0f, 694f), new Vector2(960f, 48f), 24, new Color(0.92f, 0.84f, 0.72f), TextAnchor.MiddleCenter);

            // Nickname bar
            var nickBar = CreatePanel(_lobbyScreen.transform, "NickBar", new Vector2(0f, -38f), new Vector2(780f, 70f), new Color(0.12f, 0.11f, 0.15f, 0.95f));
            AddOutline(nickBar, new Color(0.35f, 0.28f, 0.32f), 2f);
            _lobbyNameTxt = CreateText(nickBar.transform, $"乘车人姓名：{_nickname}", new Vector2(-95f, 0f), new Vector2(520f, 60f), 26, Color.white, TextAnchor.MiddleLeft);
            CreateStyledButton(nickBar.transform, "随机换名", new Vector2(275f, 0f), new Vector2(180f, 50f), new Color(0.25f, 0.22f, 0.3f), Color.white, 23, () =>
            {
                _nickname = RandomSurvivorNames[Random.Range(0, RandomSurvivorNames.Length)];
                PlayerPrefs.SetString("qtp_nick", _nickname);
                _lobbyNameTxt.text = $"乘车人姓名：{_nickname}";
            });

            // LAN / Simulator Server Switch Bar
            string curHost = MultiplayerManager.Instance != null ? MultiplayerManager.Instance.GetServerHost() : MultiplayerManager.DefaultLanHost;
            var srvBar = CreatePanel(_lobbyScreen.transform, "ServerBar", new Vector2(0f, -120f), new Vector2(780f, 68f), new Color(0.09f, 0.11f, 0.15f, 0.96f));
            AddOutline(srvBar, new Color(0.28f, 0.45f, 0.55f), 2f);
            _lobbyServerTxt = CreateText(srvBar.transform, $"联机服: {curHost}:2567", new Vector2(-190f, 0f), new Vector2(360f, 58f), 22, new Color(0.55f, 0.92f, 1f), TextAnchor.MiddleLeft);

            CreateStyledButton(srvBar.transform, "同WiFi真机", new Vector2(58f, 0f), new Vector2(142f, 48f), new Color(0.12f, 0.36f, 0.26f), new Color(0.55f, 1f, 0.78f), 21, () =>
            {
                ApplyServerHostFromUi(MultiplayerManager.DefaultLanHost);
            });
            CreateStyledButton(srvBar.transform, "本机模拟", new Vector2(204f, 0f), new Vector2(124f, 48f), new Color(0.18f, 0.25f, 0.34f), Color.white, 21, () =>
            {
                ApplyServerHostFromUi("127.0.0.1");
            });
            CreateStyledButton(srvBar.transform, "改IP", new Vector2(326f, 0f), new Vector2(96f, 48f), new Color(0.28f, 0.24f, 0.14f), new Color(1f, 0.88f, 0.4f), 21, () =>
            {
                _enteredIp = MultiplayerManager.Instance != null ? MultiplayerManager.Instance.GetServerHost() : MultiplayerManager.DefaultLanHost;
                _ipDigitsTxt.text = _enteredIp;
                _ipKeypadPopup.SetActive(true);
            });

            // Main Boarding Button
            var startBtn = CreateStyledButton(
                _lobbyScreen.transform,
                "▶  检票登车（快速匹配）",
                new Vector2(0f, -238f),
                new Vector2(780f, 114f),
                new Color(0.18f, 0.06f, 0.07f, 0.96f),
                new Color(1f, 0.3f, 0.28f),
                42,
                () =>
                {
                    _lobbyStatusTxt.text = "正在检票登上 404 次专列...";
                    MultiplayerManager.Instance.StartQuickMatch(_nickname);
                }
            );
            AddOutline(startBtn.gameObject, new Color(0.92f, 0.2f, 0.2f), 4f);

            // Friend Co-op Row
            var createFriendBtn = CreateStyledButton(
                _lobbyScreen.transform,
                "创建好友包厢房",
                new Vector2(-200f, -380f),
                new Vector2(380f, 96f),
                new Color(0.08f, 0.24f, 0.18f, 0.96f),
                new Color(0.45f, 0.98f, 0.72f),
                30,
                () =>
                {
                    _lobbyStatusTxt.text = "正在创建私密专列包厢...";
                    MultiplayerManager.Instance.CreateFriendRoom(_nickname);
                }
            );
            AddOutline(createFriendBtn.gameObject, new Color(0.22f, 0.78f, 0.52f), 3f);

            var joinFriendBtn = CreateStyledButton(
                _lobbyScreen.transform,
                "输入车次号同乘",
                new Vector2(200f, -380f),
                new Vector2(380f, 96f),
                new Color(0.14f, 0.18f, 0.32f, 0.96f),
                new Color(0.55f, 0.85f, 1f),
                30,
                () =>
                {
                    _enteredCode = "";
                    _keypadDigitsTxt.text = "_ _ _ _ _ _";
                    _keypadPopup.SetActive(true);
                }
            );
            AddOutline(joinFriendBtn.gameObject, new Color(0.35f, 0.65f, 0.95f), 3f);

            _lobbyStatusTxt = CreateText(_lobbyScreen.transform, "提示：每打完一局【3号车黑市】刷新日抛神装，攒幽票去【图纸库】解锁永久黑科技！", new Vector2(0f, -496f), new Vector2(920f, 76f), 22, new Color(0.75f, 0.82f, 0.88f), TextAnchor.MiddleCenter);

            // Bottom Interactive Meta-Shop & Blueprint Vault Dock!
            var bottomTray = CreatePanel(_lobbyScreen.transform, "BottomMetaDock", new Vector2(0f, -728f), new Vector2(960f, 286f), new Color(0.08f, 0.09f, 0.12f, 0.94f));
            AddOutline(bottomTray, new Color(0.42f, 0.36f, 0.28f), 2.5f);

            // Left Card: 3号车 · 午夜黑市 (Daily Shop + 9-Grid Lotto)
            var shopCard = CreatePanel(bottomTray.transform, "BlackMarketEntry", new Vector2(-236f, 0f), new Vector2(452f, 248f), new Color(0.14f, 0.11f, 0.10f, 0.98f));
            AddOutline(shopCard, new Color(0.88f, 0.66f, 0.28f), 2.6f);
            var shopBtn = shopCard.AddComponent<Button>();
            shopBtn.onClick.AddListener(() => OpenBlackMarketModal(0));

            var mBust = new GameObject("Bust", typeof(RectTransform), typeof(Image));
            mBust.transform.SetParent(shopCard.transform, false);
            mBust.GetComponent<RectTransform>().anchoredPosition = new Vector2(-140f, 4f);
            mBust.GetComponent<RectTransform>().sizeDelta = new Vector2(158f, 158f);
            var mImg = mBust.GetComponent<Image>();
            mImg.sprite = ResourceBank.GetSprite("npc_merchant_bust");
            mImg.preserveAspect = true;

            CreateText(shopCard.transform, "3号车 · 午夜黑市", new Vector2(78f, 70f), new Vector2(268f, 42f), 28, new Color(1f, 0.86f, 0.42f), TextAnchor.MiddleLeft, true);
            CreateText(shopCard.transform, "日抛神装 · 免费领 · 9宫格", new Vector2(78f, 24f), new Vector2(268f, 34f), 20, new Color(0.92f, 0.78f, 0.56f), TextAnchor.MiddleLeft);
            _lobbyShopSubTxt = CreateText(shopCard.transform, "今日携行: 主动 0/2 · 被动 0/4", new Vector2(78f, -26f), new Vector2(268f, 40f), 19, new Color(0.55f, 0.98f, 0.72f), TextAnchor.MiddleLeft, true);
            var shopGoTag = CreatePanel(shopCard.transform, "GoTag", new Vector2(76f, -80f), new Vector2(236f, 44f), new Color(0.62f, 0.36f, 0.12f));
            CreateText(shopGoTag.transform, "进入黑市淘货 ▶", Vector2.zero, new Vector2(228f, 38f), 21, Color.white, TextAnchor.MiddleCenter, true);
            _lobbyLottoDot = CreatePanel(shopCard.transform, "LottoDot", new Vector2(204f, 102f), new Vector2(26f, 26f), new Color(0.96f, 0.18f, 0.20f));
            _lobbyLottoDot.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();

            // Right Card: 黑科技图纸库 (Honey-Jar Permanent Building & Role Unlocks)
            var vaultCard = CreatePanel(bottomTray.transform, "BlueprintVaultEntry", new Vector2(236f, 0f), new Vector2(452f, 248f), new Color(0.09f, 0.13f, 0.17f, 0.98f));
            AddOutline(vaultCard, new Color(0.36f, 0.76f, 0.88f), 2.6f);
            var vaultBtn = vaultCard.AddComponent<Button>();
            vaultBtn.onClick.AddListener(() => OpenBlackMarketModal(2));

            var vIc = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            vIc.transform.SetParent(vaultCard.transform, false);
            vIc.GetComponent<RectTransform>().anchoredPosition = new Vector2(-140f, 6f);
            vIc.GetComponent<RectTransform>().sizeDelta = new Vector2(148f, 148f);
            var vImg = vIc.GetComponent<Image>();
            vImg.sprite = ResourceBank.GetSprite("bld_drone_1");
            vImg.preserveAspect = true;

            CreateText(vaultCard.transform, "黑科技图纸库", new Vector2(78f, 70f), new Vector2(268f, 42f), 28, new Color(0.55f, 0.92f, 1f), TextAnchor.MiddleLeft, true);
            CreateText(vaultCard.transform, "蜜罐成长 · 永久解锁", new Vector2(78f, 24f), new Vector2(268f, 34f), 20, new Color(0.75f, 0.86f, 0.92f), TextAnchor.MiddleLeft);
            _lobbyVaultSubTxt = CreateText(vaultCard.transform, "建筑 3/10 · 职业 1/4", new Vector2(78f, -26f), new Vector2(268f, 40f), 19, new Color(1f, 0.88f, 0.46f), TextAnchor.MiddleLeft, true);
            var vaultGoTag = CreatePanel(vaultCard.transform, "GoTag", new Vector2(76f, -80f), new Vector2(236f, 44f), new Color(0.14f, 0.42f, 0.56f));
            CreateText(vaultGoTag.transform, "解锁新黑科技 ▶", Vector2.zero, new Vector2(228f, 38f), 21, Color.white, TextAnchor.MiddleCenter, true);

            BuildLobbyKeypadPopup();
            BuildServerIpKeypadPopup();
            RefreshLobbyMetaHud();
        }

        private string FormatRankStars(int stars)
        {
            string s = "";
            for (int i = 0; i < 3; i++) s += (i < stars ? "★" : "☆");
            return s;
        }

        private void RefreshLobbyMetaHud()
        {
            MetaSave.RefreshShopDay();
            if (_lobbyRankTxt != null)
                _lobbyRankTxt.text = $"段位: {MetaSave.RankName} {FormatRankStars(MetaSave.D.rankStars)}";
            if (_lobbyTicketTxt != null)
                _lobbyTicketTxt.text = $"幽票: {MetaSave.D.tickets}";
            if (_lobbyStipendBtn != null && _lobbyStipendTxt != null)
            {
                bool canClaim = MetaSave.CanClaimDailyStipend;
                _lobbyStipendBtn.interactable = canClaim;
                _lobbyStipendBtn.GetComponent<Image>().color = canClaim
                    ? new Color(0.16f, 0.50f, 0.28f)
                    : new Color(0.20f, 0.22f, 0.25f);
                _lobbyStipendTxt.text = canClaim ? $"领赏金 +{MetaSave.DailyStipendTickets}" : "今日赏金已领";
            }
            if (_lobbyShopSubTxt != null)
                _lobbyShopSubTxt.text = $"今日携行: 主动 {MetaSave.D.activeOn.Count}/{MetaSave.MaxActiveField} · 被动 {MetaSave.D.passiveOn.Count}/{MetaSave.MaxPassiveField}";
            if (_lobbyVaultSubTxt != null)
                _lobbyVaultSubTxt.text = $"已解锁: 建筑 {MetaSave.D.unlockedBuildings.Count}/10 · 职业 {MetaSave.D.unlockedRoles.Count}/4";
            if (_lobbyLottoDot != null)
                _lobbyLottoDot.SetActive(MetaSave.LottoLeft > 0);
        }

        private void ApplyServerHostFromUi(string host)
        {
            MultiplayerManager.Instance?.SetServerHost(host);
            if (_lobbyServerTxt != null) _lobbyServerTxt.text = $"联机服: {host}:2567";
            if (_lobbyStatusTxt != null)
            {
                _lobbyStatusTxt.text = $"已切换联机服务器为 ws://{host}:2567";
                _lobbyStatusTxt.color = new Color(0.45f, 0.96f, 0.7f);
            }
        }

        private void BuildServerIpKeypadPopup()
        {
            _ipKeypadPopup = CreateFullPanel("IpKeypadModal", new Color(0f, 0f, 0f, 0.85f), _lobbyScreen.transform);
            var box = CreatePanel(_ipKeypadPopup.transform, "Box", Vector2.zero, new Vector2(780f, 980f), new Color(0.1f, 0.13f, 0.17f));
            AddOutline(box, new Color(0.35f, 0.85f, 0.7f), 3f);

            CreateText(box.transform, "输入电脑局域网 IP (端口固定 2567)", new Vector2(0f, 415f), new Vector2(720f, 60f), 34, Color.white, TextAnchor.MiddleCenter, true);
            var disp = CreatePanel(box.transform, "Disp", new Vector2(0f, 315f), new Vector2(660f, 92f), new Color(0.05f, 0.07f, 0.1f));
            _ipDigitsTxt = CreateText(disp.transform, MultiplayerManager.DefaultLanHost, Vector2.zero, new Vector2(640f, 84f), 42, new Color(0.45f, 0.98f, 0.75f), TextAnchor.MiddleCenter, true);

            string[] keys = { "1", "2", "3", "4", "5", "6", "7", "8", "9", ".", "0", "退格" };
            for (int i = 0; i < keys.Length; i++)
            {
                string k = keys[i];
                int c = i % 3;
                int r = i / 3;
                CreateStyledButton(box.transform, k, new Vector2(-210f + c * 210f, 175f - r * 116f), new Vector2(190f, 98f), new Color(0.18f, 0.23f, 0.3f), Color.white, 34, () =>
                {
                    if (k == "退格")
                    {
                        if (_enteredIp.Length > 0) _enteredIp = _enteredIp.Substring(0, _enteredIp.Length - 1);
                    }
                    else if (_enteredIp.Length < 21)
                    {
                        _enteredIp += k;
                    }
                    _ipDigitsTxt.text = string.IsNullOrEmpty(_enteredIp) ? "请输入IP" : _enteredIp;
                });
            }

            CreateStyledButton(box.transform, "清空重输", new Vector2(-175f, -305f), new Vector2(280f, 82f), new Color(0.35f, 0.22f, 0.22f), Color.white, 28, () =>
            {
                _enteredIp = "192.168.";
                _ipDigitsTxt.text = "192.168.";
            });

            CreateStyledButton(box.transform, "保存确定", new Vector2(165f, -305f), new Vector2(310f, 82f), new Color(0.14f, 0.56f, 0.34f), Color.white, 30, () =>
            {
                if (!string.IsNullOrEmpty(_enteredIp)) ApplyServerHostFromUi(_enteredIp);
                _ipKeypadPopup.SetActive(false);
            });

            CreateStyledButton(box.transform, "取消关闭", new Vector2(0f, -415f), new Vector2(360f, 76f), new Color(0.26f, 0.3f, 0.35f), Color.white, 28, () =>
            {
                _ipKeypadPopup.SetActive(false);
            });
            _ipKeypadPopup.SetActive(false);
        }

        private void BuildLobbyKeypadPopup()
        {
            _keypadPopup = CreateFullPanel("KeypadModal", new Color(0f, 0f, 0f, 0.82f), _lobbyScreen.transform);
            var box = CreatePanel(_keypadPopup.transform, "Box", Vector2.zero, new Vector2(760f, 920f), new Color(0.1f, 0.13f, 0.17f));
            AddOutline(box, new Color(0.35f, 0.7f, 1f), 3f);

            CreateText(box.transform, "输入 6 位好友专列车次号", new Vector2(0f, 385f), new Vector2(680f, 64f), 38, Color.white, TextAnchor.MiddleCenter, true);
            var disp = CreatePanel(box.transform, "Disp", new Vector2(0f, 285f), new Vector2(620f, 96f), new Color(0.05f, 0.07f, 0.1f));
            _keypadDigitsTxt = CreateText(disp.transform, "_ _ _ _ _ _", Vector2.zero, new Vector2(600f, 88f), 50, new Color(1f, 0.86f, 0.28f), TextAnchor.MiddleCenter, true);

            string[] keys = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "清空", "0", "退格" };
            for (int i = 0; i < keys.Length; i++)
            {
                string k = keys[i];
                int c = i % 3;
                int r = i / 3;
                CreateStyledButton(box.transform, k, new Vector2(-205f + c * 205f, 145f - r * 120f), new Vector2(185f, 102f), new Color(0.18f, 0.23f, 0.3f), Color.white, 34, () =>
                {
                    if (k == "清空") _enteredCode = "";
                    else if (k == "退格" && _enteredCode.Length > 0) _enteredCode = _enteredCode.Substring(0, _enteredCode.Length - 1);
                    else if (k.Length == 1 && _enteredCode.Length < 6) _enteredCode += k;

                    _keypadDigitsTxt.text = FormatPaddedCode(_enteredCode);
                    if (_enteredCode.Length == 6)
                    {
                        string codeToJoin = _enteredCode;
                        _keypadPopup.SetActive(false);
                        MultiplayerManager.Instance.JoinFriendRoom(codeToJoin, _nickname);
                    }
                });
            }

            CreateStyledButton(box.transform, "关闭取消", new Vector2(0f, -375f), new Vector2(360f, 84f), new Color(0.28f, 0.32f, 0.38f), Color.white, 30, () =>
            {
                _keypadPopup.SetActive(false);
            });
            _keypadPopup.SetActive(false);
        }

        private string FormatPaddedCode(string code)
        {
            char[] arr = new char[11];
            for (int i = 0; i < 6; i++)
            {
                arr[i * 2] = i < code.Length ? code[i] : '_';
                if (i < 5) arr[i * 2 + 1] = ' ';
            }
            return new string(arr);
        }

        // ====================================================================
        // SCREEN 2: 1 CONDUCTOR VS 6 PASSENGERS + ROLE & PLAYABLE BOSS PICKER
        // ====================================================================
        private void BuildReady1v6Screen()
        {
            _ready1v6Screen = CreateFullPanel("Ready1v6Screen", new Color(0.03f, 0.02f, 0.04f, 1f));

            CreateStyledButton(_ready1v6Screen.transform, "◀", new Vector2(-440f, 875f), new Vector2(96f, 78f), new Color(0.18f, 0.05f, 0.06f), new Color(0.95f, 0.25f, 0.25f), 40, () =>
            {
                MultiplayerManager.Instance.LeaveRoom();
                ShowScreen("LOBBY");
            });

            _readyModeTitleTxt = CreateText(_ready1v6Screen.transform, "专列候车室", new Vector2(0f, 878f), new Vector2(600f, 76f), 54, new Color(0.96f, 0.2f, 0.2f), TextAnchor.MiddleCenter, true);
            _readySubStatusTxt = CreateText(_ready1v6Screen.transform, "正在检票登车...", new Vector2(0f, 815f), new Vector2(680f, 44f), 27, new Color(0.95f, 0.78f, 0.42f), TextAnchor.MiddleCenter);

            var codeBadge = CreatePanel(_ready1v6Screen.transform, "CodeBadge", new Vector2(0f, 754f), new Vector2(620f, 52f), new Color(0.12f, 0.16f, 0.22f));
            AddOutline(codeBadge, new Color(0.3f, 0.85f, 0.6f), 2f);
            _readyRoomCodeBadgeTxt = CreateText(codeBadge.transform, "车次房号: ------", Vector2.zero, new Vector2(600f, 48f), 23, new Color(0.45f, 0.98f, 0.72f), TextAnchor.MiddleCenter);

            // Faceless Conductor Top Slot + 1v6 Playable Boss Claim Button!
            var bossSlot = CreatePanel(_ready1v6Screen.transform, "BossSlot", new Vector2(-150f, 565f), new Vector2(196f, 196f), new Color(0.16f, 0.1f, 0.12f));
            AddOutline(bossSlot, new Color(0.75f, 0.18f, 0.2f), 4f);
            var bossImgGo = new GameObject("BossImg", typeof(RectTransform), typeof(Image));
            bossImgGo.transform.SetParent(bossSlot.transform, false);
            bossImgGo.GetComponent<RectTransform>().sizeDelta = new Vector2(174f, 174f);
            bossImgGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("conductor_boss");

            _readyBossStatusTxt = CreateText(_ready1v6Screen.transform, "无面乘务长 (AI托管)", new Vector2(155f, 625f), new Vector2(390f, 54f), 27, new Color(1f, 0.42f, 0.42f), TextAnchor.MiddleCenter, true);
            _claimBossBtn = CreateStyledButton(
                _ready1v6Screen.transform,
                "★扮演乘务长 (1v6对抗)",
                new Vector2(155f, 535f),
                new Vector2(360f, 76f),
                new Color(0.34f, 0.1f, 0.14f),
                new Color(1f, 0.82f, 0.45f),
                25,
                () => MultiplayerManager.Instance.SendSelectRole("conductor")
            );
            AddOutline(_claimBossBtn.gameObject, new Color(0.9f, 0.35f, 0.35f), 2.5f);
            _claimBossBtnTxt = _claimBossBtn.GetComponentInChildren<Text>();

            CreateText(_ready1v6Screen.transform, "VS", new Vector2(0f, 412f), new Vector2(200f, 64f), 52, new Color(0.96f, 0.15f, 0.15f), TextAnchor.MiddleCenter, true);

            // 6 Passenger Slots (3 cols x 2 rows)
            for (int i = 0; i < 6; i++)
            {
                int col = i % 3;
                int row = i / 3;
                Vector2 pos = new Vector2(-300f + col * 300f, 245f - row * 255f);

                var slotBox = CreatePanel(_ready1v6Screen.transform, $"SurvSlot_{i}", pos, new Vector2(195f, 195f), new Color(0.16f, 0.17f, 0.2f));
                _slotOutlines[i] = AddOutline(slotBox, new Color(0.35f, 0.36f, 0.4f), 3.5f);

                var pGo = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
                pGo.transform.SetParent(slotBox.transform, false);
                pGo.GetComponent<RectTransform>().sizeDelta = new Vector2(158f, 158f);
                _slotPortraits[i] = pGo.GetComponent<Image>();

                _slotNames[i] = CreateText(_ready1v6Screen.transform, "????", pos + new Vector2(0f, -122f), new Vector2(260f, 40f), 23, Color.white, TextAnchor.MiddleCenter);
            }

            // 4 Passenger Identity Selector Bar!
            var roleTray = CreatePanel(_ready1v6Screen.transform, "RoleTray", new Vector2(0f, -248f), new Vector2(940f, 152f), new Color(0.09f, 0.11f, 0.15f, 0.96f));
            AddOutline(roleTray, new Color(0.3f, 0.42f, 0.55f), 2f);
            CreateText(roleTray.transform, "选择你的乘车身份（各自拥有专属被动与技能加成）：", new Vector2(0f, 52f), new Vector2(880f, 32f), 21, new Color(0.72f, 0.85f, 0.96f), TextAnchor.MiddleCenter);

            for (int i = 0; i < GameCatalogClient.Roles.Length; i++)
            {
                var role = GameCatalogClient.Roles[i];
                string rid = role.roleId;
                var rBtn = CreateStyledButton(
                    roleTray.transform,
                    role.name,
                    new Vector2(-336f + i * 224f, 0f),
                    new Vector2(208f, 58f),
                    new Color(0.18f, 0.22f, 0.28f),
                    Color.white,
                    23,
                    () =>
                    {
                        if (!MetaSave.IsRoleUnlocked(rid))
                        {
                            var bp = MetaSave.GetBlueprint(rid);
                            int cost = bp != null ? bp.price : 120;
                            _roleDescTxt.text = $"【{role.name}】尚未解锁！请返回大厅【黑科技图纸库】花费 {cost} 幽票永久解锁。";
                            return;
                        }
                        MetaSave.D.preferredRole = rid;
                        MetaSave.Write();
                        MultiplayerManager.Instance.SendSelectRole(rid);
                    }
                );
                _roleBtnBgs[i] = rBtn.GetComponent<Image>();
            }
            _roleDescTxt = CreateText(roleTray.transform, GameCatalogClient.Roles[0].desc, new Vector2(0f, -52f), new Vector2(900f, 36f), 21, new Color(1f, 0.88f, 0.42f), TextAnchor.MiddleCenter);
            _readyLoadoutTxt = CreateText(_ready1v6Screen.transform, "", new Vector2(0f, -342f), new Vector2(920f, 34f), 20, new Color(0.55f, 0.96f, 0.78f), TextAnchor.MiddleCenter);

            // Force start friend room button
            var forceBtn = CreateStyledButton(
                _ready1v6Screen.transform,
                "立即发车（剩余空位由AI乘客补满）",
                new Vector2(0f, -395f),
                new Vector2(640f, 72f),
                new Color(0.12f, 0.28f, 0.2f),
                new Color(0.5f, 1f, 0.75f),
                25,
                () => MultiplayerManager.Instance.ForceStartFriendRoom()
            );
            _readyForceStartBtnGo = forceBtn.gameObject;

            // Main Red "准 备" Button
            _readyMainBtn = CreateStyledButton(
                _ready1v6Screen.transform,
                "准  备  发  车",
                new Vector2(0f, -545f),
                new Vector2(720f, 128f),
                new Color(0.18f, 0.04f, 0.05f),
                new Color(0.98f, 0.2f, 0.2f),
                46,
                () =>
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.6f);
                    MultiplayerManager.Instance.SetReady();
                }
            );
            AddOutline(_readyMainBtn.gameObject, new Color(0.92f, 0.16f, 0.16f), 4.5f);
            _readyMainBtnTxt = _readyMainBtn.GetComponentInChildren<Text>();
        }

        private void SyncReady1v6UI(StateSyncMsg state)
        {
            var mp = MultiplayerManager.Instance;
            bool isPriv = mp.MapData != null && mp.MapData.isPrivate;
            _readyModeTitleTxt.text = isPriv ? "好友专列包厢" : "404次专列候车室";
            _readyRoomCodeBadgeTxt.text = $"专列车次号: {state.inviteCode}（好友点【输入车次号同乘】即可上车）";
            _readyForceStartBtnGo.SetActive(isPriv);

            int count = state.players != null ? state.players.Length : 0;
            _readySubStatusTxt.text = count < 6 ? $"正在检票集结乘客 ({count}/6)..." : "全员已登车，请选好身份并点击准备！";

            PlayerStateDto[] bySlot = new PlayerStateDto[6];
            PlayerStateDto bossHuman = null;
            if (state.players != null)
            {
                foreach (var p in state.players)
                {
                    if (p.slotIndex >= 0 && p.slotIndex < 6) bySlot[p.slotIndex] = p;
                    if (p.isConductorPlayer) bossHuman = p;
                }
            }

            var me = mp.GetSelfPlayer();
            bool iAmBoss = me != null && me.isConductorPlayer;
            _readyBossStatusTxt.text = bossHuman != null
                ? $"无面乘务长：{bossHuman.name} (真人操控)"
                : "无面乘务长 (当前由AI托管)";
            _claimBossBtnTxt.text = iAmBoss ? "取消扮演乘务长 (切回乘客)" : "★抢当乘务长 (1v6对抗)";

            for (int i = 0; i < 6; i++)
            {
                var p = bySlot[i];
                if (p == null)
                {
                    _slotPortraits[i].enabled = false;
                    _slotNames[i].text = "等待上车";
                    _slotOutlines[i].effectColor = new Color(0.32f, 0.34f, 0.38f);
                }
                else
                {
                    _slotPortraits[i].enabled = true;
                    _slotPortraits[i].sprite = ResourceBank.GetSprite(
                        p.isConductorPlayer ? "conductor_boss" : (p.avatarIdx == 0 ? "male_idle" : "female_idle")
                    );
                    bool isMe = p.id == mp.SelfPlayerId;
                    string tag = p.isConductorPlayer ? "乘务长" : GameCatalogClient.GetRole(p.roleId).badge;
                    _slotNames[i].text = isMe ? $"▼ [{tag}]{p.name}" : $"[{tag}]{p.name}";
                    _slotOutlines[i].effectColor = p.isConductorPlayer
                        ? new Color(0.95f, 0.25f, 0.25f)
                        : (isMe ? Color.white : (!p.isBot ? new Color(0.3f, 0.95f, 0.6f) : new Color(0.45f, 0.48f, 0.52f)));
                }
            }

            if (me != null)
            {
                for (int i = 0; i < GameCatalogClient.Roles.Length; i++)
                {
                    var role = GameCatalogClient.Roles[i];
                    bool unlocked = MetaSave.IsRoleUnlocked(role.roleId);
                    bool sel = !me.isConductorPlayer && me.roleId == role.roleId;
                    _roleBtnBgs[i].color = !unlocked
                        ? new Color(0.12f, 0.12f, 0.15f)
                        : (sel ? new Color(0.2f, 0.58f, 0.36f) : new Color(0.18f, 0.22f, 0.28f));
                    var lbl = _roleBtnBgs[i].GetComponentInChildren<Text>();
                    if (lbl != null)
                    {
                        lbl.text = unlocked ? role.name : $"[锁]{role.name}";
                        lbl.color = unlocked ? Color.white : new Color(0.58f, 0.60f, 0.65f);
                    }
                    if (sel) _roleDescTxt.text = role.desc;
                }
                if (_readyLoadoutTxt != null)
                {
                    var actNames = new List<string>();
                    foreach (var id in MetaSave.D.activeOn) { var sp = MetaSave.GetItem(id); if (sp != null) actNames.Add(sp.name); }
                    var pasNames = new List<string>();
                    foreach (var id in MetaSave.D.passiveOn) { var sp = MetaSave.GetItem(id); if (sp != null) pasNames.Add(sp.name); }
                    _readyLoadoutTxt.text = (actNames.Count == 0 && pasNames.Count == 0)
                        ? "今日黑市携行：空（返回大厅逛【午夜黑市】可免费领1件当日神装！）"
                        : $"今日黑市携行 · 主动:[{(actNames.Count > 0 ? string.Join("、", actNames) : "无")}]  被动:[{(pasNames.Count > 0 ? string.Join("、", pasNames) : "无")}]";
                }
                if (me.isConductorPlayer)
                {
                    _roleDescTxt.text = "【真人乘务长】摇杆自由巡查车厢，拥有狂暴检票、断电咆哮、红雾瞬移三大主动技能！";
                }

                if (me.ready)
                {
                    _readyMainBtnTxt.text = "已 准 备";
                    _readyMainBtnTxt.color = new Color(0.55f, 0.55f, 0.58f);
                }
                else
                {
                    _readyMainBtnTxt.text = "准  备  发  车";
                    _readyMainBtnTxt.color = new Color(0.98f, 0.2f, 0.2f);
                }
            }
        }

        // ====================================================================
        // SCREEN 3: IN-GAME INFINITE TRAIN HUD + RULE COUNTERPLAY + ROGUELIKE
        // ====================================================================
        private void BuildInGameHudScreen()
        {
            _inGameHudScreen = new GameObject("InGameHudScreen", typeof(RectTransform));
            _inGameHudScreen.transform.SetParent(_canvas.transform, false);
            StretchFull(_inGameHudScreen.GetComponent<RectTransform>());

            // Top Translucent Dark-Ink Strip (Lunhui Temple atmospheric style!)
            var topStrip = CreatePanel(_inGameHudScreen.transform, "TopHudBar", new Vector2(0f, 800f), new Vector2(1080f, 310f), new Color(0.04f, 0.06f, 0.07f, 0.74f));

            // Row 1: Exit, Gold, Power, Fake Conductor Pass Talisman Pill, Camera Buttons
            CreateStyledButton(topStrip.transform, "◀", new Vector2(-488f, 116f), new Vector2(68f, 56f), new Color(0.14f, 0.12f, 0.12f, 0.90f), new Color(0.92f, 0.84f, 0.70f), 28, () =>
            {
                MultiplayerManager.Instance.LeaveRoom();
                QuarantineWorldController.Instance?.ClearWorld();
                ShowScreen("LOBBY");
            });

            var coinImg = new GameObject("CoinIcon", typeof(RectTransform), typeof(Image));
            coinImg.transform.SetParent(topStrip.transform, false);
            coinImg.GetComponent<RectTransform>().anchoredPosition = new Vector2(-416f, 116f);
            coinImg.GetComponent<RectTransform>().sizeDelta = new Vector2(40f, 40f);
            coinImg.GetComponent<Image>().sprite = ResourceBank.GetCoinSprite();
            _goldTxt = CreateText(topStrip.transform, "0", new Vector2(-315f, 116f), new Vector2(145f, 52f), 30, new Color(0.96f, 0.84f, 0.42f), TextAnchor.MiddleLeft, true);

            var boltImg = new GameObject("BoltIcon", typeof(RectTransform), typeof(Image));
            boltImg.transform.SetParent(topStrip.transform, false);
            boltImg.GetComponent<RectTransform>().anchoredPosition = new Vector2(-215f, 116f);
            boltImg.GetComponent<RectTransform>().sizeDelta = new Vector2(40f, 40f);
            boltImg.GetComponent<Image>().sprite = ResourceBank.GetBoltSprite();
            _powerTxt = CreateText(topStrip.transform, "0", new Vector2(-118f, 116f), new Vector2(135f, 52f), 30, new Color(0.52f, 0.90f, 0.96f), TextAnchor.MiddleLeft, true);

            var passPill = CreatePanel(topStrip.transform, "PassPill", new Vector2(58f, 116f), new Vector2(174f, 48f), new Color(0.16f, 0.14f, 0.10f, 0.90f));
            AddOutline(passPill, new Color(0.72f, 0.58f, 0.32f, 0.85f), 1.5f);
            _passBadgeTxt = CreateText(passPill.transform, "免检金章: 0", Vector2.zero, new Vector2(166f, 44f), 21, new Color(0.96f, 0.86f, 0.56f), TextAnchor.MiddleCenter, true);

            CreateStyledButton(topStrip.transform, "回包厢", new Vector2(262f, 116f), new Vector2(144f, 52f), new Color(0.13f, 0.18f, 0.21f, 0.90f), new Color(0.90f, 0.88f, 0.82f), 22, () =>
            {
                QuarantineWorldController.Instance?.FocusCameraOnMyRoomOrSelf();
            });

            CreateStyledButton(topStrip.transform, "看全车", new Vector2(428f, 116f), new Vector2(144f, 52f), new Color(0.15f, 0.22f, 0.26f, 0.90f), new Color(0.76f, 0.92f, 0.94f), 22, () =>
            {
                QuarantineWorldController.Instance?.ToggleFullMapOverview();
            });

            // Row 2: 6 Passenger Portraits + Conductor Boss Portrait
            for (int i = 0; i < 6; i++)
            {
                var frame = CreatePanel(topStrip.transform, $"HudSurv_{i}", new Vector2(-435f + i * 112f, 36f), new Vector2(82f, 76f), new Color(0.10f, 0.14f, 0.16f, 0.88f));
                AddOutline(frame, new Color(0.28f, 0.36f, 0.40f, 0.85f), 1.8f);

                var avGo = new GameObject("Img", typeof(RectTransform), typeof(Image));
                avGo.transform.SetParent(frame.transform, false);
                avGo.GetComponent<RectTransform>().sizeDelta = new Vector2(70f, 70f);
                _hudAvatarImgs[i] = avGo.GetComponent<Image>();
                _hudAvatarImgs[i].preserveAspect = true;

                var clawGo = new GameObject("DeadClaw", typeof(RectTransform), typeof(Image));
                clawGo.transform.SetParent(frame.transform, false);
                clawGo.GetComponent<RectTransform>().sizeDelta = new Vector2(74f, 74f);
                clawGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("fx_claw_slash");
                clawGo.SetActive(false);
                _hudDeadClaws[i] = clawGo;
            }

            var bossFrame = CreatePanel(topStrip.transform, "HudBoss", new Vector2(365f, 36f), new Vector2(210f, 76f), new Color(0.18f, 0.09f, 0.10f, 0.90f));
            AddOutline(bossFrame, new Color(0.68f, 0.26f, 0.24f, 0.90f), 2f);
            var bAv = new GameObject("BImg", typeof(RectTransform), typeof(Image));
            bAv.transform.SetParent(bossFrame.transform, false);
            bAv.GetComponent<RectTransform>().anchoredPosition = new Vector2(-62f, 0f);
            bAv.GetComponent<RectTransform>().sizeDelta = new Vector2(68f, 68f);
            bAv.GetComponent<Image>().sprite = ResourceBank.GetSprite("conductor_boss");
            bAv.GetComponent<Image>().preserveAspect = true;
            _hudTyrantLvlTxt = CreateText(bossFrame.transform, "乘务长\nLv.1", new Vector2(32f, 0f), new Vector2(120f, 70f), 21, new Color(0.96f, 0.56f, 0.50f), TextAnchor.MiddleCenter, true);

            // Row 3: Guided Quest Strip
            var questStrip = CreatePanel(topStrip.transform, "QuestStrip", new Vector2(0f, -42f), new Vector2(1040f, 52f), new Color(0.08f, 0.11f, 0.13f, 0.82f));
            _questBarTxt = CreateText(questStrip.transform, "1. 专列即将驶入红雾！快进空包厢锁门并上铺装睡", new Vector2(-80f, 0f), new Vector2(820f, 48f), 22, new Color(0.92f, 0.90f, 0.84f), TextAnchor.MiddleLeft);
            _questStatusTxt = CreateText(questStrip.transform, "进行中", new Vector2(420f, 0f), new Vector2(140f, 44f), 21, new Color(0.58f, 0.65f, 0.68f), TextAnchor.MiddleCenter);
            _questClaimBtn = CreateStyledButton(questStrip.transform, "领取赏金", new Vector2(415f, 0f), new Vector2(162f, 42f), new Color(0.20f, 0.54f, 0.34f), new Color(0.96f, 0.96f, 0.90f), 21, () =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.6f);
                MultiplayerManager.Instance.SendClaimQuest();
            });
            _questClaimBtn.gameObject.SetActive(false);

            // Row 4: Train Station / Red-Mist Tunnel Rule Live Status Bar!
            var cycleStrip = CreatePanel(topStrip.transform, "TrainCycleStrip", new Vector2(0f, -108f), new Vector2(1040f, 56f), new Color(0.10f, 0.18f, 0.18f, 0.85f));
            AddOutline(cycleStrip, new Color(0.32f, 0.52f, 0.50f, 0.70f), 1.5f);
            _trainCycleBarBg = cycleStrip.GetComponent<Image>();
            _trainCycleBarTxt = CreateText(cycleStrip.transform, "【发车】专列发车准备中...", Vector2.zero, new Vector2(1010f, 52f), 21, new Color(0.95f, 0.92f, 0.85f), TextAnchor.MiddleCenter, true);

            // Big Countdown during ROAMING
            _roamCountdownBigTxt = CreateText(_inGameHudScreen.transform, "22", new Vector2(0f, 510f), new Vector2(320f, 150f), 112, new Color(0.95f, 0.14f, 0.16f), TextAnchor.MiddleCenter, true);

            // Scheme A: Top-Left Train Topology Minimap + Screen-Edge Threat & Home Radar
            BuildMinimapAndEdgeRadar();

            // Center Event Toast Banner (shifted slightly right/down so it never collides with top-left minimap)
            _centerBannerGo = CreatePanel(_inGameHudScreen.transform, "CenterBanner", new Vector2(82f, 355f), new Vector2(700f, 84f), new Color(0.16f, 0.08f, 0.12f, 0.94f));
            AddOutline(_centerBannerGo, new Color(0.92f, 0.45f, 0.35f), 2.5f);
            _centerBannerTxt = CreateText(_centerBannerGo.transform, "", Vector2.zero, new Vector2(668f, 76f), 24, new Color(1f, 0.92f, 0.78f), TextAnchor.MiddleCenter, true);
            _centerBannerGo.SetActive(false);

            // Virtual Joystick + Walking Context Buttons
            _joystick = VirtualJoystick.Create(_inGameHudScreen.transform);

            _ctxDoorBtn = CreateStyledButton(_inGameHudScreen.transform, "锁 门", new Vector2(-260f, -340f), new Vector2(180f, 86f), new Color(0.65f, 0.16f, 0.18f, 0.94f), Color.white, 30, () =>
            {
                MultiplayerManager.Instance.SendToggleDoor();
            });
            AddOutline(_ctxDoorBtn.gameObject, new Color(1f, 0.4f, 0.4f), 3f);
            _ctxDoorBtnTxt = _ctxDoorBtn.GetComponentInChildren<Text>();

            _ctxBedBtn = CreateStyledButton(_inGameHudScreen.transform, "上铺装睡", new Vector2(260f, -340f), new Vector2(210f, 92f), new Color(0.14f, 0.58f, 0.3f, 0.95f), Color.white, 30, () =>
            {
                MultiplayerManager.Instance.SendEnterBed();
            });
            AddOutline(_ctxBedBtn.gameObject, new Color(0.4f, 1f, 0.6f), 3f);

            _ctxInteractBtn = CreateStyledButton(_inGameHudScreen.transform, "搜刮补给", new Vector2(320f, -540f), new Vector2(250f, 102f), new Color(0.55f, 0.36f, 0.08f, 0.96f), new Color(1f, 0.94f, 0.42f), 28, () =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.65f);
                MultiplayerManager.Instance.SendInteractWorld();
            });
            AddOutline(_ctxInteractBtn.gameObject, new Color(1f, 0.82f, 0.25f), 3.5f);
            _ctxInteractBtnTxt = _ctxInteractBtn.GetComponentInChildren<Text>();
            _ctxInteractBtn.gameObject.SetActive(false);

            // Right-Column In-Bed Action Stack (Zero overlap!)
            _repairSkillBtn = CreateStyledButton(_inGameHudScreen.transform, "符纸\n封门", new Vector2(425f, -755f), new Vector2(132f, 132f), new Color(0.1f, 0.42f, 0.22f, 0.94f), new Color(0.35f, 1f, 0.5f), 26, () =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.5f);
                MultiplayerManager.Instance.SendRepairSkill();
            });
            _repairSkillBtn.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
            _repairSkillTxt = _repairSkillBtn.GetComponentInChildren<Text>();

            _leaveBedBtn = CreateStyledButton(_inGameHudScreen.transform, "下铺\n探索", new Vector2(425f, -595f), new Vector2(128f, 128f), new Color(0.14f, 0.36f, 0.46f, 0.94f), new Color(0.55f, 0.98f, 1f), 26, () =>
            {
                AudioController.Instance?.PlaySfx("sfx_door_slam", 0.5f);
                MultiplayerManager.Instance.SendLeaveBed();
            });
            _leaveBedBtn.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
            _leaveBedTxt = _leaveBedBtn.GetComponentInChildren<Text>();

            _ruleActionBtn = CreateStyledButton(_inGameHudScreen.transform, "亮证\n反薅!", new Vector2(425f, -430f), new Vector2(140f, 140f), new Color(0.52f, 0.16f, 0.45f, 0.96f), new Color(1f, 0.92f, 0.35f), 26, () =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.7f);
                MultiplayerManager.Instance.SendRuleAction();
            });
            _ruleActionBtn.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
            _ruleActionTxt = _ruleActionBtn.GetComponentInChildren<Text>();

            _pingBtn = CreateStyledButton(_inGameHudScreen.transform, "呼叫\n室友", new Vector2(-430f, -755f), new Vector2(118f, 118f), new Color(0.14f, 0.24f, 0.38f, 0.9f), new Color(0.55f, 0.88f, 1f), 24, () =>
            {
                var me = MultiplayerManager.Instance.GetSelfPlayer();
                string roomLabel = (me != null && me.roomId >= 0 && MultiplayerManager.Instance.MapData != null)
                    ? MultiplayerManager.Instance.MapData.rooms[me.roomId].name
                    : "车厢过道";
                MultiplayerManager.Instance.SendQuickSignal($"我在【{roomLabel}】，请求交叉火力支援！");
            });
            _pingBtn.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();

            // Left-Flank Black Market Active Item Quick-Buttons (stacked cleanly above 呼叫室友!)
            for (int i = 0; i < 2; i++)
            {
                int slotIdx = i;
                var aBtn = CreateStyledButton(
                    _inGameHudScreen.transform,
                    "",
                    new Vector2(-430f, -592f + i * 144f),
                    new Vector2(124f, 124f),
                    new Color(0.16f, 0.11f, 0.22f, 0.94f),
                    Color.white,
                    18,
                    () =>
                    {
                        string id = _shopActItemIds[slotIdx];
                        if (!string.IsNullOrEmpty(id))
                        {
                            AudioController.Instance?.PlaySfx("sfx_upgrade", 0.65f);
                            MultiplayerManager.Instance.SendUseShopItem(id);
                        }
                    }
                );
                aBtn.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
                AddOutline(aBtn.gameObject, new Color(0.95f, 0.74f, 0.30f, 0.92f), 2.2f);

                var icGo = new GameObject("ItemIcon", typeof(RectTransform), typeof(Image));
                icGo.transform.SetParent(aBtn.transform, false);
                icGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 18f);
                icGo.GetComponent<RectTransform>().sizeDelta = new Vector2(62f, 62f);
                var icImg = icGo.GetComponent<Image>();
                icImg.preserveAspect = true;
                icImg.raycastTarget = false;
                _shopActIcons[i] = icImg;

                var lbl = aBtn.GetComponentInChildren<Text>();
                lbl.rectTransform.anchoredPosition = new Vector2(0f, -34f);
                lbl.rectTransform.sizeDelta = new Vector2(118f, 40f);
                lbl.fontSize = 18;
                _shopActTxts[i] = lbl;
                _shopActBtns[i] = aBtn;
                aBtn.gameObject.SetActive(false);
            }

            // 1v6 Human Conductor Skill Tray
            _conductorSkillTray = new GameObject("ConductorSkillTray", typeof(RectTransform));
            _conductorSkillTray.transform.SetParent(_inGameHudScreen.transform, false);
            StretchFull(_conductorSkillTray.GetComponent<RectTransform>());

            _bossSkill1Btn = CreateStyledButton(_conductorSkillTray.transform, "狂暴\n检票", new Vector2(415f, -755f), new Vector2(134f, 134f), new Color(0.52f, 0.1f, 0.12f, 0.95f), new Color(1f, 0.82f, 0.4f), 26, () => MultiplayerManager.Instance.SendBossSkill(1));
            _bossSkill1Btn.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
            _bossSkill1Txt = _bossSkill1Btn.GetComponentInChildren<Text>();

            _bossSkill2Btn = CreateStyledButton(_conductorSkillTray.transform, "断电\n咆哮", new Vector2(415f, -595f), new Vector2(134f, 134f), new Color(0.38f, 0.14f, 0.48f, 0.95f), new Color(0.85f, 0.78f, 1f), 26, () => MultiplayerManager.Instance.SendBossSkill(2));
            _bossSkill2Btn.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
            _bossSkill2Txt = _bossSkill2Btn.GetComponentInChildren<Text>();

            _bossSkill3Btn = CreateStyledButton(_conductorSkillTray.transform, "红雾\n瞬移", new Vector2(415f, -435f), new Vector2(134f, 134f), new Color(0.45f, 0.18f, 0.1f, 0.95f), new Color(1f, 0.65f, 0.55f), 26, () => MultiplayerManager.Instance.SendBossSkill(3));
            _bossSkill3Btn.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
            _bossSkill3Txt = _bossSkill3Btn.GetComponentInChildren<Text>();
            _conductorSkillTray.SetActive(false);
        }

        private void SyncInGameHud(StateSyncMsg state)
        {
            var mp = MultiplayerManager.Instance;
            var me = mp.GetSelfPlayer();

            // Train Cycle & Rule Strip
            if (state.phase == "ROAMING")
            {
                _trainCycleBarBg.color = new Color(0.32f, 0.18f, 0.1f, 0.95f);
                _trainCycleBarTxt.text = $"【发车】发车倒计时 {state.countdownSec}s：快找带特质的卧铺包厢锁门装睡！";
            }
            else if (state.trainCycle == "STATION")
            {
                _trainCycleBarBg.color = new Color(0.1f, 0.34f, 0.26f, 0.96f);
                string cabHint = state.headCabOpen ? $"车头已开({state.brakePct}%)" : $"车头破译({state.brakeDecryptPct}%)";
                _trainCycleBarTxt.text = $"【靠站】停靠【{state.stationName}】{state.cycleSec}s ｜ 侧门已开，可点[下铺探索]搜刮 ｜ {cabHint}";
            }
            else
            {
                _trainCycleBarBg.color = new Color(0.38f, 0.08f, 0.12f, 0.96f);
                _trainCycleBarTxt.text = $"【隧道】红雾隧道({state.cycleSec}s) ｜ {state.activeRuleText}";
            }

            if (me != null)
            {
                _goldTxt.text = me.gold.ToString();
                _powerTxt.text = me.power.ToString();
                _passBadgeTxt.text = $"免检金章: {me.hasPass}";
                _questBarTxt.text = me.isConductorPlayer
                    ? "【乘务长目标】摇杆巡查各节车厢，砸破包厢门淘汰所有逃票乘客！"
                    : (me.isGhost ? "【灵能纸鹤】自由飞行靠近队友包厢，点击右下[灵鹤护门]减速乘务长并修门！" : me.questText);
                _questClaimBtn.gameObject.SetActive(!me.isConductorPlayer && me.alive && me.questClaimable);
                _questStatusTxt.gameObject.SetActive(me.isConductorPlayer || !me.questClaimable);

                // Roguelike Ticket Imprint 3-Choice Popup check!
                if (me.alive && !me.isConductorPlayer && me.pendingChips != null && me.pendingChips.Length > 0)
                {
                    string key = $"{string.Join(",", me.pendingChips)}|{me.chipRerolls}";
                    if (!_chipModal.activeSelf || _lastRenderedChipKey != key)
                    {
                        _lastRenderedChipKey = key;
                        OpenChipSelectionModal(me.pendingChips, me.chipRerolls);
                    }
                }
                else if (_chipModal != null && _chipModal.activeSelf)
                {
                    _chipModal.SetActive(false);
                }

                // 1v6 Human Conductor UI vs Passenger / Ghost UI
                if (me.isConductorPlayer)
                {
                    _joystick.gameObject.SetActive(state.phase == "HUNTING");
                    _conductorSkillTray.SetActive(state.phase == "HUNTING");
                    _repairSkillBtn.gameObject.SetActive(false);
                    _leaveBedBtn.gameObject.SetActive(false);
                    _ruleActionBtn.gameObject.SetActive(false);
                    _ctxDoorBtn.gameObject.SetActive(false);
                    _ctxBedBtn.gameObject.SetActive(false);
                    _ctxInteractBtn.gameObject.SetActive(false);

                    if (state.tyrant != null)
                    {
                        _bossSkill1Txt.text = state.tyrant.skill1Cd > 0 ? $"狂暴\n{state.tyrant.skill1Cd}s" : "狂暴\n检票";
                        _bossSkill2Txt.text = state.tyrant.skill2Cd > 0 ? $"断电\n{state.tyrant.skill2Cd}s" : "断电\n咆哮";
                        _bossSkill3Txt.text = state.tyrant.skill3Cd > 0 ? $"瞬移\n{state.tyrant.skill3Cd}s" : "红雾\n瞬移";
                    }
                }
                else if (me.isGhost)
                {
                    _conductorSkillTray.SetActive(false);
                    _joystick.gameObject.SetActive(true);
                    _repairSkillBtn.gameObject.SetActive(false);
                    _leaveBedBtn.gameObject.SetActive(false);
                    _ruleActionBtn.gameObject.SetActive(false);
                    _ctxDoorBtn.gameObject.SetActive(false);
                    _ctxBedBtn.gameObject.SetActive(false);
                    _ctxInteractBtn.gameObject.SetActive(true);
                    _ctxInteractBtnTxt.text = me.repairSkillCd > 0 ? $"护门冷却({me.repairSkillCd}s)" : "✦灵鹤护门减速";
                }
                else
                {
                    _conductorSkillTray.SetActive(false);
                    bool walking = me.alive && !me.inBed;
                    _joystick.gameObject.SetActive(walking);
                    _repairSkillBtn.gameObject.SetActive(me.inBed && me.alive);
                    _leaveBedBtn.gameObject.SetActive(me.inBed && me.alive && state.phase == "HUNTING");

                    bool showRuleBtn = me.inBed && me.alive && state.phase == "HUNTING" && state.trainCycle == "TUNNEL" && !me.usedRuleThisWave;
                    _ruleActionBtn.gameObject.SetActive(showRuleBtn);
                    if (showRuleBtn)
                    {
                        if (me.hasPass > 0)
                        {
                            _ruleActionBtn.GetComponent<Image>().color = new Color(0.62f, 0.22f, 0.1f, 0.96f);
                            _ruleActionTxt.text = "★亮证\n反薅!";
                        }
                        else
                        {
                            _ruleActionBtn.GetComponent<Image>().color = new Color(0.2f, 0.28f, 0.52f, 0.95f);
                            _ruleActionTxt.text = "熄灯\n装睡";
                        }
                    }

                    if (me.inBed && me.alive)
                    {
                        _repairSkillTxt.text = me.repairSkillCd > 0 ? $"冷却\n{me.repairSkillCd}s" : "符纸\n封门";
                        _repairSkillBtn.interactable = me.repairSkillCd <= 0;
                        _leaveBedBtn.GetComponent<Image>().color = state.trainCycle == "STATION"
                            ? new Color(0.12f, 0.52f, 0.36f, 0.96f)
                            : new Color(0.32f, 0.22f, 0.18f, 0.92f);
                        _leaveBedTxt.text = state.trainCycle == "STATION" ? "下铺\n搜刮!" : "冒险\n下铺";
                    }

                    if (walking && mp.MapData?.rooms != null)
                    {
                        bool nearDoorRoom = false;
                        bool doorIsClosed = false;
                        bool nearEmptyBed = false;

                        for (int i = 0; i < mp.MapData.rooms.Length; i++)
                        {
                            var rd = mp.MapData.rooms[i];
                            var rs = state.rooms[i];
                            if (rs.doorBroken) continue;

                            if (Vector2.Distance(new Vector2(me.x, me.y), new Vector2(rd.insideCol + 0.5f, rd.insideRow + 0.5f)) < 2.3f ||
                                Vector2.Distance(new Vector2(me.x, me.y), new Vector2(rd.outsideCol + 0.5f, rd.outsideRow + 0.5f)) < 1.8f)
                            {
                                nearDoorRoom = true;
                                doorIsClosed = rs.doorClosed;
                            }

                            foreach (var b in rs.beds)
                            {
                                if (string.IsNullOrEmpty(b.occupantId) &&
                                    Vector2.Distance(new Vector2(me.x, me.y), new Vector2(b.col + 0.5f, b.row + 0.5f)) < 2.5f)
                                {
                                    nearEmptyBed = true;
                                }
                            }
                        }

                        _ctxDoorBtn.gameObject.SetActive(nearDoorRoom);
                        if (nearDoorRoom) _ctxDoorBtnTxt.text = doorIsClosed ? "开 门" : "锁 门";
                        _ctxBedBtn.gameObject.SetActive(nearEmptyBed);

                        // Loot Crates & Un-decrypted Bulkheads auto-progress via proximity Magnifying Glass!
                        // Only show manual button for tactical Bulkhead Gate slam or Head Brake!
                        string interactPrompt = "";
                        if (state.bulkheads != null)
                        {
                            foreach (var bh in state.bulkheads)
                            {
                                if (bh.decrypted && !bh.closed &&
                                    Vector2.Distance(new Vector2(me.x, me.y), new Vector2(bh.switchX, bh.switchY)) <= 2.3f)
                                {
                                    interactPrompt = "✦ 拉下风挡闸门";
                                    break;
                                }
                            }
                        }
                        if (string.IsNullOrEmpty(interactPrompt) && state.headCabOpen && mp.MapData != null)
                        {
                            if (Vector2.Distance(new Vector2(me.x, me.y), new Vector2(mp.MapData.headBrakeX, mp.MapData.headBrakeY)) <= 2.6f)
                            {
                                interactPrompt = $"【车头】拉紧急制动({state.brakePct}%)";
                            }
                        }

                        _ctxInteractBtn.gameObject.SetActive(!string.IsNullOrEmpty(interactPrompt));
                        if (!string.IsNullOrEmpty(interactPrompt)) _ctxInteractBtnTxt.text = interactPrompt;
                    }
                    else
                    {
                        _ctxDoorBtn.gameObject.SetActive(false);
                        _ctxBedBtn.gameObject.SetActive(false);
                        _ctxInteractBtn.gameObject.SetActive(false);
                    }
                }
            }

            _roamCountdownBigTxt.gameObject.SetActive(state.phase == "ROAMING" && state.countdownSec > 0);
            if (_roamCountdownBigTxt.gameObject.activeSelf)
            {
                _roamCountdownBigTxt.text = state.countdownSec.ToString();
            }

            if (state.players != null)
            {
                for (int i = 0; i < 6; i++)
                {
                    if (i < state.players.Length)
                    {
                        var p = state.players[i];
                        _hudAvatarImgs[i].enabled = true;
                        _hudAvatarImgs[i].sprite = ResourceBank.GetSprite(
                            p.isConductorPlayer ? "conductor_boss" : (p.isGhost ? "ghost_crane" : (p.avatarIdx == 0 ? "male_idle" : "female_idle"))
                        );
                        _hudAvatarImgs[i].color = p.alive ? Color.white : new Color(0.6f, 0.85f, 1f);
                        _hudDeadClaws[i].SetActive(!p.alive && !p.isGhost);
                    }
                }
            }

            if (state.tyrant != null)
            {
                float pct = Mathf.RoundToInt(100f * state.tyrant.hp / Mathf.Max(1, state.tyrant.maxHp));
                _hudTyrantLvlTxt.text = $"LV.{state.tyrant.level}\n{pct}%";
            }

            // Sync Left-Flank Black Market Active Item Quick-Buttons
            for (int i = 0; i < 2; i++)
            {
                if (_shopActBtns[i] == null) continue;
                bool show = me != null && me.alive && !me.isConductorPlayer && !me.isGhost &&
                            me.activeItems != null && i < me.activeItems.Length;
                _shopActBtns[i].gameObject.SetActive(show);
                if (!show) continue;

                var dto = me.activeItems[i];
                var spec = MetaSave.GetItem(dto.id);
                _shopActItemIds[i] = dto.id;
                bool hasCharge = dto.charges > 0;
                _shopActBtns[i].interactable = hasCharge;
                _shopActBtns[i].GetComponent<Image>().color = hasCharge
                    ? (spec != null ? spec.discColor : new Color(0.22f, 0.14f, 0.32f, 0.95f))
                    : new Color(0.16f, 0.17f, 0.20f, 0.72f);
                if (spec != null)
                {
                    _shopActIcons[i].sprite = ResourceBank.GetSprite(spec.iconKey);
                    _shopActIcons[i].color = hasCharge ? Color.white : new Color(1f, 1f, 1f, 0.35f);
                    _shopActTxts[i].text = hasCharge ? $"{spec.shortTag} ×{dto.charges}" : "已用尽";
                    _shopActTxts[i].color = hasCharge ? new Color(1f, 0.94f, 0.62f) : new Color(0.55f, 0.58f, 0.62f);
                }
            }

            SyncMinimapAndEdgeRadar(state);
        }

        // ====================================================================
        // MODAL C: VINTAGE TORN-PARCHMENT 3-CHOICE RELIC / TICKET MODAL (Ref Img 7)
        // ====================================================================
        private void BuildChipModal()
        {
            _chipModal = CreateFullPanel("ChipSelectModal", new Color(0.02f, 0.03f, 0.05f, 0.84f), _inGameHudScreen.transform);

            // Clean Top Ornamental Header ("—— 刻印选择 ——") matching Ref Img 7
            CreatePanel(_chipModal.transform, "HeaderLineL", new Vector2(-235f, 382f), new Vector2(165f, 2.5f), new Color(0.72f, 0.78f, 0.84f, 0.45f));
            CreatePanel(_chipModal.transform, "HeaderLineR", new Vector2(235f, 382f), new Vector2(165f, 2.5f), new Color(0.72f, 0.78f, 0.84f, 0.45f));
            CreatePanel(_chipModal.transform, "HeaderDotL", new Vector2(-146f, 382f), new Vector2(8f, 8f), new Color(0.85f, 0.88f, 0.92f, 0.7f));
            CreatePanel(_chipModal.transform, "HeaderDotR", new Vector2(146f, 382f), new Vector2(8f, 8f), new Color(0.85f, 0.88f, 0.92f, 0.7f));

            var titleTxt = CreateText(_chipModal.transform, "刻印选择", new Vector2(0f, 382f), new Vector2(300f, 68f), 46, new Color(0.96f, 0.94f, 0.88f), TextAnchor.MiddleCenter, true);
            var titleShadow = titleTxt.gameObject.AddComponent<Shadow>();
            titleShadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            titleShadow.effectDistance = new Vector2(0f, -3f);

            var cardsHolder = new GameObject("CardsHolder", typeof(RectTransform));
            cardsHolder.transform.SetParent(_chipModal.transform, false);
            cardsHolder.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 32f);
            cardsHolder.GetComponent<RectTransform>().sizeDelta = new Vector2(1020f, 540f);
            _chipCardsRoot = cardsHolder.transform;

            // Bottom Reroll Counter + Slate-Blue "换一批" Button (matching Ref Img 7!)
            _chipRerollCountTxt = CreateText(
                _chipModal.transform,
                "剩余次数：2",
                new Vector2(0f, -296f),
                new Vector2(360f, 44f),
                27,
                new Color(0.92f, 0.94f, 0.97f),
                TextAnchor.MiddleCenter,
                true
            );

            _chipRerollBtn = CreateStyledButton(
                _chipModal.transform,
                "换一批",
                new Vector2(0f, -372f),
                new Vector2(336f, 84f),
                new Color(0.18f, 0.39f, 0.58f, 0.98f),
                new Color(0.95f, 0.97f, 1f),
                34,
                () =>
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.55f);
                    MultiplayerManager.Instance.SendRerollChips();
                }
            );
            _chipRerollBtnBg = _chipRerollBtn.GetComponent<Image>();
            AddOutline(_chipRerollBtn.gameObject, new Color(0.36f, 0.64f, 0.86f, 0.85f), 2.5f);

            _chipModal.SetActive(false);
        }

        private void OpenChipSelectionModal(string[] chipIds, int rerollsLeft)
        {
            _buildModal.SetActive(false);
            _upgradeModal.SetActive(false);
            _chipModal.SetActive(true);

            if (_chipRerollCountTxt != null)
            {
                _chipRerollCountTxt.text = $"剩余次数：{Mathf.Max(0, rerollsLeft)}";
            }
            if (_chipRerollBtn != null && _chipRerollBtnBg != null)
            {
                bool canReroll = rerollsLeft > 0;
                _chipRerollBtn.interactable = canReroll;
                _chipRerollBtnBg.color = canReroll
                    ? new Color(0.18f, 0.39f, 0.58f, 0.98f)
                    : new Color(0.22f, 0.25f, 0.29f, 0.88f);
            }

            foreach (Transform c in _chipCardsRoot) Destroy(c.gameObject);

            for (int i = 0; i < chipIds.Length && i < 3; i++)
            {
                string cid = chipIds[i];
                var spec = GameCatalogClient.GetChip(cid);
                if (spec == null) continue;

                // Frameless Torn-Edge Vintage Parchment Card (clickable directly!)
                GameObject cardGo = new GameObject($"ParchmentCard_{cid}", typeof(RectTransform), typeof(Image), typeof(Button));
                cardGo.transform.SetParent(_chipCardsRoot, false);
                var crt = cardGo.GetComponent<RectTransform>();
                crt.anchoredPosition = new Vector2(-332f + i * 332f, 0f);
                crt.sizeDelta = new Vector2(310f, 506f);

                var cardImg = cardGo.GetComponent<Image>();
                cardImg.sprite = ResourceBank.GetSprite("ui_card_parchment");
                cardImg.color = Color.white;

                var cardShadow = cardGo.AddComponent<Shadow>();
                cardShadow.effectColor = new Color(0f, 0f, 0f, 0.68f);
                cardShadow.effectDistance = new Vector2(0f, -12f);

                var cardBtn = cardGo.GetComponent<Button>();
                cardBtn.targetGraphic = cardImg;
                var cb = cardBtn.colors;
                cb.normalColor = Color.white;
                cb.highlightedColor = new Color(1f, 0.98f, 0.92f, 1f);
                cb.pressedColor = new Color(0.88f, 0.84f, 0.76f, 1f);
                cardBtn.colors = cb;
                cardBtn.onClick.AddListener(() =>
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.7f);
                    MultiplayerManager.Instance.SendSelectChip(cid);
                    _chipModal.SetActive(false);
                });

                // Subtle quality aura behind top illustration
                Color auraCol = spec.rarity == "gold"
                    ? new Color(0.95f, 0.68f, 0.12f, 0.28f)
                    : (spec.rarity == "purple" ? new Color(0.62f, 0.28f, 0.88f, 0.22f) : new Color(0.24f, 0.58f, 0.78f, 0.18f));
                GameObject auraGo = new GameObject("RelicAura", typeof(RectTransform), typeof(Image));
                auraGo.transform.SetParent(cardGo.transform, false);
                var art = auraGo.GetComponent<RectTransform>();
                art.anchoredPosition = new Vector2(0f, 118f);
                art.sizeDelta = new Vector2(188f, 188f);
                var auraImg = auraGo.GetComponent<Image>();
                auraImg.sprite = ResourceBank.GetRadialGlowSprite();
                auraImg.color = auraCol;
                auraImg.raycastTarget = false;

                // Large Custom Hand-Drawn Relic Illustration at top
                GameObject iconGo = new GameObject("RelicIcon", typeof(RectTransform), typeof(Image));
                iconGo.transform.SetParent(cardGo.transform, false);
                var irt = iconGo.GetComponent<RectTransform>();
                irt.anchoredPosition = new Vector2(0f, 118f);
                irt.sizeDelta = new Vector2(158f, 158f);
                var iconImg = iconGo.GetComponent<Image>();
                iconImg.sprite = ResourceBank.GetSprite(spec.chipId);
                iconImg.preserveAspect = true;
                iconImg.raycastTarget = false;

                // Tattered Dark Charcoal-Ink Scroll Ribbon across middle
                GameObject ribGo = new GameObject("InkRibbon", typeof(RectTransform), typeof(Image));
                ribGo.transform.SetParent(cardGo.transform, false);
                var rrt = ribGo.GetComponent<RectTransform>();
                rrt.anchoredPosition = new Vector2(0f, -6f);
                rrt.sizeDelta = new Vector2(276f, 76f);
                var ribImg = ribGo.GetComponent<Image>();
                ribImg.sprite = ResourceBank.GetSprite("ui_card_ribbon");
                ribImg.color = Color.white;
                ribImg.raycastTarget = false;

                // Colored Element Octagon Seal + Element Character on left of ribbon
                GameObject sealGo = new GameObject("ElemSeal", typeof(RectTransform), typeof(Image));
                sealGo.transform.SetParent(ribGo.transform, false);
                var srt = sealGo.GetComponent<RectTransform>();
                srt.anchoredPosition = new Vector2(-68f, 2f);
                srt.sizeDelta = new Vector2(40f, 40f);
                var sealImg = sealGo.GetComponent<Image>();
                sealImg.sprite = ResourceBank.GetCircleSprite();
                sealImg.color = spec.elemColor;
                sealImg.raycastTarget = false;
                AddOutline(sealGo, new Color(1f, 0.94f, 0.78f, 0.85f), 1.8f);

                var elemTxt = CreateText(
                    sealGo.transform,
                    string.IsNullOrEmpty(spec.elemTag) ? "印" : spec.elemTag,
                    Vector2.zero,
                    new Vector2(38f, 38f),
                    21,
                    Color.white,
                    TextAnchor.MiddleCenter,
                    true
                );
                elemTxt.raycastTarget = false;

                // Relic Name on dark ink ribbon
                var nameTxt = CreateText(
                    ribGo.transform,
                    spec.name,
                    new Vector2(18f, 2f),
                    new Vector2(174f, 48f),
                    28,
                    new Color(0.97f, 0.95f, 0.90f),
                    TextAnchor.MiddleCenter,
                    true
                );
                nameTxt.raycastTarget = false;

                // Clean Dark Ink Description on lower aged parchment
                var descTxt = CreateText(
                    cardGo.transform,
                    spec.desc,
                    new Vector2(0f, -122f),
                    new Vector2(238f, 134f),
                    23,
                    new Color(0.17f, 0.14f, 0.11f, 0.96f),
                    TextAnchor.MiddleCenter,
                    true
                );
                descTxt.lineSpacing = 1.22f;
                descTxt.raycastTarget = false;
            }
        }

        // ====================================================================
        // MODAL A: 4-TAB BUILD FACILITY MODAL (With Scrollable Compact Cards!)
        // ====================================================================
        private void BuildBuildModal()
        {
            _buildModal = CreateFullPanel("BuildModal", new Color(0f, 0f, 0f, 0.45f), _inGameHudScreen.transform);
            var backdropBtn = _buildModal.AddComponent<Button>();
            backdropBtn.onClick.AddListener(CloseModals);

            var win = CreatePanel(_buildModal.transform, "BuildWin", new Vector2(0f, -40f), new Vector2(940f, 960f), new Color(0.11f, 0.12f, 0.16f, 0.98f));
            AddOutline(win, new Color(0.42f, 0.35f, 0.46f), 3f);
            win.AddComponent<Button>();

            CreateText(win.transform, "包厢改装装置", new Vector2(0f, 425f), new Vector2(420f, 64f), 42, new Color(0.98f, 0.78f, 0.32f), TextAnchor.MiddleCenter, true);
            CreateStyledButton(win.transform, "X", new Vector2(415f, 425f), new Vector2(72f, 64f), new Color(0.22f, 0.25f, 0.3f), Color.white, 30, CloseModals);

            string[] tabIds = { "basic", "energy", "hitech", "blacktech" };
            string[] tabNames = { "基础防卫", "灵能印钞", "符文装置", "专列黑科技" };
            for (int i = 0; i < 4; i++)
            {
                string tid = tabIds[i];
                var tBtn = CreateStyledButton(win.transform, tabNames[i], new Vector2(-322f + i * 215f, 340f), new Vector2(202f, 66f), new Color(0.22f, 0.26f, 0.3f), Color.white, 25, () =>
                {
                    _activeBuildTab = tid;
                    RefreshBuildModalItems();
                });
                _tabBgMap[tid] = tBtn.GetComponent<Image>();
            }

            var listContainer = new GameObject("ListContainer", typeof(RectTransform));
            listContainer.transform.SetParent(win.transform, false);
            var lrt = listContainer.GetComponent<RectTransform>();
            lrt.anchoredPosition = new Vector2(0f, -65f);
            lrt.sizeDelta = new Vector2(880f, 700f);
            _buildListRoot = listContainer.transform;

            _buildModal.SetActive(false);
        }

        private void RefreshBuildModalItems()
        {
            foreach (var kv in _tabBgMap)
            {
                kv.Value.color = kv.Key == _activeBuildTab
                    ? new Color(0.18f, 0.56f, 0.34f)
                    : new Color(0.22f, 0.26f, 0.3f);
            }

            foreach (Transform child in _buildListRoot) Destroy(child.gameObject);

            var me = MultiplayerManager.Instance?.GetSelfPlayer();
            int rowIdx = 0;
            foreach (var spec in GameCatalogClient.Buildings)
            {
                if (spec.category != _activeBuildTab) continue;
                var lv1 = spec.levels[0];

                bool unlocked = MetaSave.IsBuildingUnlocked(spec.typeId);
                var bpInfo = MetaSave.GetBlueprint(spec.typeId);
                int bpPrice = bpInfo != null ? bpInfo.price : 99;

                var card = CreatePanel(_buildListRoot, $"Item_{spec.typeId}", new Vector2(0f, 245f - rowIdx * 205f), new Vector2(870f, 186f),
                    unlocked ? new Color(0.18f, 0.2f, 0.25f) : new Color(0.12f, 0.12f, 0.15f));
                AddOutline(card, unlocked ? new Color(0.3f, 0.34f, 0.4f) : new Color(0.56f, 0.40f, 0.22f), 2f);

                var iconBox = CreatePanel(card.transform, "IconBox", new Vector2(-345f, 10f), new Vector2(124f, 124f), new Color(0.12f, 0.14f, 0.18f));
                var spGo = new GameObject("Sp", typeof(RectTransform), typeof(Image));
                spGo.transform.SetParent(iconBox.transform, false);
                spGo.GetComponent<RectTransform>().sizeDelta = new Vector2(110f, 110f);
                var spImg = spGo.GetComponent<Image>();
                spImg.sprite = ResourceBank.GetSprite(spec.spriteKey);
                if (!unlocked) spImg.color = new Color(0.55f, 0.55f, 0.60f, 0.72f);

                CreateText(card.transform, unlocked ? spec.name : $"[未解锁]{spec.name}", new Vector2(-345f, -68f), new Vector2(184f, 36f), 21,
                    unlocked ? new Color(0.45f, 0.95f, 0.55f) : new Color(0.92f, 0.68f, 0.36f), TextAnchor.MiddleCenter, true);
                CreateText(card.transform, lv1.statSummary, new Vector2(-22f, 34f), new Vector2(430f, 48f), 26, unlocked ? Color.white : new Color(0.75f, 0.78f, 0.82f), TextAnchor.MiddleLeft, true);
                CreateText(card.transform, spec.desc, new Vector2(-22f, -26f), new Vector2(430f, 68f), 21, new Color(0.75f, 0.8f, 0.86f), TextAnchor.MiddleLeft);

                string costLabel = !unlocked
                    ? $"未解锁\n图纸库{bpPrice}票"
                    : (lv1.costGold > 0 && lv1.costPower > 0
                        ? $"币 {lv1.costGold}\n电 {lv1.costPower}"
                        : (lv1.costPower > 0 ? $"电力 {lv1.costPower}" : $"列车币 {lv1.costGold}"));
                bool canAfford = unlocked && me != null && me.gold >= lv1.costGold && me.power >= lv1.costPower;

                string buildType = spec.typeId;
                var buyBtn = CreateStyledButton(
                    card.transform,
                    costLabel,
                    new Vector2(305f, 0f),
                    new Vector2(215f, 96f),
                    !unlocked ? new Color(0.28f, 0.20f, 0.14f) : (canAfford ? new Color(0.2f, 0.48f, 0.42f) : new Color(0.24f, 0.26f, 0.28f)),
                    !unlocked ? new Color(0.95f, 0.76f, 0.42f) : (canAfford ? new Color(1f, 0.92f, 0.35f) : new Color(0.62f, 0.65f, 0.68f)),
                    unlocked ? 28 : 23,
                    () =>
                    {
                        if (!unlocked)
                        {
                            ShowToastBanner($"【{spec.name}】需回大厅【黑科技图纸库】花费 {bpPrice} 幽票永久解锁！");
                            return;
                        }
                        AudioController.Instance?.PlaySfx("sfx_upgrade", 0.65f);
                        MultiplayerManager.Instance.SendBuild(_selectedCol, _selectedRow, buildType);
                        CloseModals();
                    }
                );
                AddOutline(buyBtn.gameObject, unlocked ? new Color(0.35f, 0.68f, 0.65f) : new Color(0.75f, 0.55f, 0.28f), 2f);
                rowIdx++;
            }
        }

        // ====================================================================
        // MODAL B: CONTEXTUAL UPGRADE / DEMOLISH CARD
        // ====================================================================
        private void BuildUpgradeModal()
        {
            _upgradeModal = CreateFullPanel("UpgradeModal", new Color(0f, 0f, 0f, 0.42f), _inGameHudScreen.transform);
            _upgradeModal.AddComponent<Button>().onClick.AddListener(CloseModals);

            var win = CreatePanel(_upgradeModal.transform, "UpgWin", new Vector2(0f, 40f), new Vector2(880f, 520f), new Color(0.1f, 0.12f, 0.15f, 0.98f));
            AddOutline(win, new Color(0.35f, 0.4f, 0.46f), 3f);
            win.AddComponent<Button>();

            _upgTitleHeader = CreateText(win.transform, "改 造 升 级", new Vector2(0f, 205f), new Vector2(360f, 60f), 42, new Color(0.98f, 0.78f, 0.32f), TextAnchor.MiddleCenter, true);
            CreateStyledButton(win.transform, "X", new Vector2(385f, 205f), new Vector2(68f, 58f), new Color(0.22f, 0.26f, 0.3f), Color.white, 28, CloseModals);

            var mainRow = CreatePanel(win.transform, "MainRow", new Vector2(0f, 55f), new Vector2(820f, 185f), new Color(0.18f, 0.21f, 0.25f));
            var iconFrame = CreatePanel(mainRow.transform, "IconFrame", new Vector2(-315f, 12f), new Vector2(124f, 124f), new Color(0.11f, 0.14f, 0.17f));
            var spGo = new GameObject("UpgSp", typeof(RectTransform), typeof(Image));
            spGo.transform.SetParent(iconFrame.transform, false);
            spGo.GetComponent<RectTransform>().sizeDelta = new Vector2(110f, 110f);
            _upgIconImg = spGo.GetComponent<Image>();

            _upgNameTxt = CreateText(mainRow.transform, "绒布软卧铺", new Vector2(-315f, -68f), new Vector2(190f, 36f), 21, new Color(0.45f, 0.96f, 0.52f), TextAnchor.MiddleCenter, true);
            _upgDescTxt = CreateText(mainRow.transform, "生产: 4列车币/s", new Vector2(-15f, 24f), new Vector2(390f, 54f), 27, Color.white, TextAnchor.MiddleLeft, true);
            _upgReqTxt = CreateText(mainRow.transform, "", new Vector2(-15f, -32f), new Vector2(390f, 46f), 23, new Color(1f, 0.45f, 0.45f), TextAnchor.MiddleLeft);

            _upgConfirmBtn = CreateStyledButton(mainRow.transform, "列车币 25", new Vector2(280f, 0f), new Vector2(215f, 98f), new Color(0.2f, 0.46f, 0.44f), new Color(1f, 0.9f, 0.35f), 29, OnUpgradeConfirmed);
            _upgConfirmBtnTxt = _upgConfirmBtn.GetComponentInChildren<Text>();

            _upgDemolishRow = CreatePanel(win.transform, "DemolishRow", new Vector2(0f, -145f), new Vector2(820f, 155f), new Color(0.18f, 0.2f, 0.23f));
            CreateText(_upgDemolishRow.transform, "回收装置", new Vector2(-315f, 0f), new Vector2(180f, 60f), 26, new Color(0.95f, 0.55f, 0.45f), TextAnchor.MiddleCenter, true);
            CreateText(_upgDemolishRow.transform, "拆除当前装置，返还 50% 列车币", new Vector2(-15f, 0f), new Vector2(390f, 64f), 23, new Color(0.75f, 0.8f, 0.85f), TextAnchor.MiddleLeft);
            _upgDemolishBtn = CreateStyledButton(_upgDemolishRow.transform, "+4 币", new Vector2(280f, 0f), new Vector2(215f, 88f), new Color(0.45f, 0.2f, 0.22f), Color.white, 28, () =>
            {
                AudioController.Instance?.PlaySfx("sfx_door_slam", 0.45f);
                MultiplayerManager.Instance.SendSellStructure(_selectedCol, _selectedRow);
                CloseModals();
            });
            _upgDemolishTxt = _upgDemolishBtn.GetComponentInChildren<Text>();

            _upgradeModal.SetActive(false);
        }

        private void OpenUpgradeModalForBed(BedStateDto bed, RoomStateDto room, PlayerStateDto me)
        {
            _buildModal.SetActive(false);
            _upgradeModal.SetActive(true);
            _upgDemolishRow.SetActive(false);
            _upgTargetKind = "bed";
            QuarantineWorldController.Instance?.SetSelectedTileHighlight(bed.col, bed.row, true);

            int previewBedLvl = Mathf.Clamp(bed.level >= GameCatalogClient.BedLevels.Length ? bed.level : bed.level + 1, 1, GameCatalogClient.BedLevels.Length);
            _upgIconImg.sprite = ResourceBank.GetSprite(GameCatalogClient.GetBedSpriteKey(previewBedLvl));
            if (bed.level >= GameCatalogClient.BedLevels.Length)
            {
                _upgNameTxt.text = "已满级";
                _upgDescTxt.text = GameCatalogClient.BedLevels[bed.level - 1].statSummary;
                _upgReqTxt.text = "因果卧铺已进化至最高形态";
                _upgConfirmBtnTxt.text = "MAX";
                _upgConfirmBtn.interactable = false;
                return;
            }

            var nxt = GameCatalogClient.BedLevels[bed.level];
            _upgNameTxt.text = nxt.name;
            _upgDescTxt.text = nxt.statSummary;
            bool doorOk = nxt.reqDoorLevel <= 0 || room.doorLevel >= nxt.reqDoorLevel;
            _upgReqTxt.text = nxt.reqDoorLevel > 0 ? $"前置: 包厢门 Lv.{nxt.reqDoorLevel}" : "无前置需求";
            _upgReqTxt.color = doorOk ? new Color(0.55f, 0.95f, 0.65f) : new Color(1f, 0.38f, 0.38f);
            _upgConfirmBtnTxt.text = FormatCost(nxt.costGold, nxt.costPower);
            _upgConfirmBtn.interactable = true;
        }

        private void OpenUpgradeModalForDoor(RoomStateDto room, PlayerStateDto me)
        {
            _buildModal.SetActive(false);
            _upgradeModal.SetActive(true);
            _upgDemolishRow.SetActive(false);
            _upgTargetKind = "door";
            var bp = MultiplayerManager.Instance.MapData.rooms[room.roomId];
            QuarantineWorldController.Instance?.SetSelectedTileHighlight(bp.doorCol, bp.doorRow, true);

            int previewDoorLvl = Mathf.Clamp(room.doorLevel >= GameCatalogClient.DoorLevels.Length ? room.doorLevel : room.doorLevel + 1, 1, GameCatalogClient.DoorLevels.Length);
            _upgIconImg.sprite = ResourceBank.GetSprite(GameCatalogClient.GetDoorSpriteKey(previewDoorLvl));
            if (room.doorLevel >= GameCatalogClient.DoorLevels.Length)
            {
                _upgNameTxt.text = "已满级";
                _upgDescTxt.text = $"当前血量: {room.doorHp}/{room.doorMaxHp}";
                _upgReqTxt.text = "";
                _upgConfirmBtnTxt.text = "MAX";
                _upgConfirmBtn.interactable = false;
                return;
            }

            var nxt = GameCatalogClient.DoorLevels[room.doorLevel];
            _upgNameTxt.text = nxt.name;
            _upgDescTxt.text = nxt.statSummary;
            _upgReqTxt.text = bp.isDualSuite ? $"包厢特质：{bp.traitLabel}（室友可共同加固）" : $"包厢特质：{bp.traitLabel}";
            _upgReqTxt.color = new Color(0.65f, 0.88f, 1f);
            _upgConfirmBtnTxt.text = FormatCost(nxt.costGold, nxt.costPower);
            _upgConfirmBtn.interactable = true;
        }

        private void OpenUpgradeModalForStructure(StructureStateDto st, PlayerStateDto me)
        {
            _buildModal.SetActive(false);
            _upgradeModal.SetActive(true);
            _selectedCol = st.col;
            _selectedRow = st.row;
            _upgTargetKind = "structure";
            QuarantineWorldController.Instance?.SetSelectedTileHighlight(st.col, st.row, true);

            var spec = GameCatalogClient.GetSpec(st.typeId);
            bool isMine = st.ownerId == me.id;
            _upgDemolishRow.SetActive(isMine);
            int refund = Mathf.Max(4, Mathf.FloorToInt(spec.levels[0].costGold * 0.5f * st.level));
            _upgDemolishTxt.text = $"返还 +{refund}";

            int previewStLvl = (!isMine || st.level >= spec.levels.Length) ? st.level : st.level + 1;
            _upgIconImg.sprite = ResourceBank.GetSprite(GameCatalogClient.GetStructureSpriteKey(st.typeId, previewStLvl));
            if (!isMine)
            {
                var curr = spec.levels[Mathf.Min(spec.levels.Length - 1, st.level - 1)];
                _upgNameTxt.text = curr.name;
                _upgDescTxt.text = curr.statSummary;
                _upgReqTxt.text = "同厢室友建造的装置";
                _upgReqTxt.color = new Color(0.6f, 0.85f, 1f);
                _upgConfirmBtnTxt.text = "室友所属";
                _upgConfirmBtn.interactable = false;
                return;
            }

            if (st.level >= spec.levels.Length)
            {
                var curr = spec.levels[spec.levels.Length - 1];
                _upgNameTxt.text = curr.name;
                _upgDescTxt.text = curr.statSummary;
                _upgReqTxt.text = "已升至最高阶形态";
                _upgConfirmBtnTxt.text = "MAX";
                _upgConfirmBtn.interactable = false;
                return;
            }

            var nxt = spec.levels[st.level];
            _upgNameTxt.text = nxt.name;
            _upgDescTxt.text = nxt.statSummary;
            _upgReqTxt.text = spec.desc;
            _upgReqTxt.color = new Color(0.75f, 0.82f, 0.88f);
            _upgConfirmBtnTxt.text = FormatCost(nxt.costGold, nxt.costPower);
            _upgConfirmBtn.interactable = true;
        }

        private void OnUpgradeConfirmed()
        {
            AudioController.Instance?.PlaySfx("sfx_upgrade", 0.65f);
            if (_upgTargetKind == "bed") MultiplayerManager.Instance.SendUpgradeBed();
            else if (_upgTargetKind == "door") MultiplayerManager.Instance.SendUpgradeDoor();
            else if (_upgTargetKind == "structure") MultiplayerManager.Instance.SendUpgradeStructure(_selectedCol, _selectedRow);
            CloseModals();
        }

        private string FormatCost(int g, int p)
        {
            if (g > 0 && p > 0) return $"币 {g}\n电 {p}";
            if (p > 0) return $"电力 {p}";
            return $"列车币 {g}";
        }

        // ====================================================================
        // SCREEN 4: END RESULT MODAL
        // ====================================================================
        private void BuildResultScreen()
        {
            _resultScreen = CreateFullPanel("ResultScreen", new Color(0.03f, 0.02f, 0.04f, 0.94f));

            var clawImg = new GameObject("ClawDecal", typeof(RectTransform), typeof(Image));
            clawImg.transform.SetParent(_resultScreen.transform, false);
            clawImg.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 340f);
            clawImg.GetComponent<RectTransform>().sizeDelta = new Vector2(250f, 250f);
            clawImg.GetComponent<Image>().sprite = ResourceBank.GetSprite("conductor_boss");

            _resultTitleTxt = CreateText(_resultScreen.transform, "专列破局到站", new Vector2(0f, 595f), new Vector2(920f, 106f), 62, new Color(0.95f, 0.16f, 0.18f), TextAnchor.MiddleCenter, true);
            _resultSubTxt = CreateText(_resultScreen.transform, "", new Vector2(0f, 165f), new Vector2(860f, 70f), 28, new Color(0.88f, 0.9f, 0.94f), TextAnchor.MiddleCenter);

            var rewardBox = CreatePanel(_resultScreen.transform, "RewardCard", new Vector2(0f, 38f), new Vector2(820f, 128f), new Color(0.11f, 0.13f, 0.17f, 0.96f));
            AddOutline(rewardBox, new Color(0.92f, 0.72f, 0.28f), 2.5f);
            _resultRewardTxt = CreateText(rewardBox.transform, "本局结算：+0 幽票", Vector2.zero, new Vector2(780f, 106f), 27, new Color(1f, 0.90f, 0.48f), TextAnchor.MiddleCenter, true);

            var shopCtaBtn = CreateStyledButton(_resultScreen.transform, "★ 逛 3 号车黑市（已刷新新货！）", new Vector2(0f, -125f), new Vector2(620f, 110f), new Color(0.68f, 0.38f, 0.10f), new Color(1f, 0.96f, 0.78f), 32, () =>
            {
                MultiplayerManager.Instance.LeaveRoom();
                QuarantineWorldController.Instance?.ClearWorld();
                ShowScreen("LOBBY");
                OpenBlackMarketModal(0);
            });
            AddOutline(shopCtaBtn.gameObject, new Color(1f, 0.84f, 0.36f), 3f);

            CreateStyledButton(_resultScreen.transform, "继续乘车（再来一局）", new Vector2(0f, -268f), new Vector2(620f, 102f), new Color(0.16f, 0.46f, 0.30f), Color.white, 32, () =>
            {
                MultiplayerManager.Instance.LeaveRoom();
                QuarantineWorldController.Instance?.ClearWorld();
                MultiplayerManager.Instance.StartQuickMatch(_nickname);
            });

            CreateStyledButton(_resultScreen.transform, "返回站台大厅", new Vector2(0f, -402f), new Vector2(620f, 94f), new Color(0.22f, 0.25f, 0.28f), new Color(0.85f, 0.88f, 0.9f), 30, () =>
            {
                MultiplayerManager.Instance.LeaveRoom();
                QuarantineWorldController.Instance?.ClearWorld();
                ShowScreen("LOBBY");
            });
        }

        // ====================================================================
        // UI HELPER BUILDERS
        // ====================================================================
        private GameObject CreateFullPanel(string name, Color bgCol, Transform parent = null)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent != null ? parent : _canvas.transform, false);
            StretchFull(go.GetComponent<RectTransform>());
            go.GetComponent<Image>().color = bgCol;
            return go;
        }

        private GameObject CreatePanel(Transform parent, string name, Vector2 anchoredPos, Vector2 size, Color bgCol)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = bgCol;
            return go;
        }

        private Text CreateText(Transform parent, string content, Vector2 pos, Vector2 size, int fontSize, Color col, TextAnchor anchor, bool bold = false)
        {
            GameObject go = new GameObject("Txt", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            Text t = go.GetComponent<Text>();
            t.font = ResourceBank.GetFont();
            t.text = content;
            t.fontSize = fontSize;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.color = col;
            t.alignment = anchor;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        private Button CreateStyledButton(Transform parent, string label, Vector2 pos, Vector2 size, Color bgCol, Color txtCol, int fontSize, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = CreatePanel(parent, "Btn_" + label, pos, size, bgCol);
            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = go.GetComponent<Image>();
            btn.onClick.AddListener(onClick);

            CreateText(go.transform, label, Vector2.zero, size - new Vector2(14f, 8f), fontSize, txtCol, TextAnchor.MiddleCenter, true);
            return btn;
        }

        private Outline AddOutline(GameObject go, Color col, float width)
        {
            Outline ol = go.AddComponent<Outline>();
            ol.effectColor = col;
            ol.effectDistance = new Vector2(width, -width);
            return ol;
        }

        // ====================================================================
        // SCHEME A: TRAIN TOPOLOGY MINIMAP + SONAR + SCREEN-EDGE RADAR
        // ====================================================================
        private void BuildMinimapAndEdgeRadar()
        {
            // 1. Subtle 4-edge crimson danger border strips (raycastTarget = false, pulses when Boss is close while walking)
            Vector2[] borderPos = { new Vector2(0f, 952f), new Vector2(0f, -952f), new Vector2(-532f, 0f), new Vector2(532f, 0f) };
            Vector2[] borderSize = { new Vector2(1080f, 16f), new Vector2(1080f, 16f), new Vector2(16f, 1920f), new Vector2(16f, 1920f) };
            for (int i = 0; i < 4; i++)
            {
                var bGo = CreatePanel(_inGameHudScreen.transform, $"DangerBorder_{i}", borderPos[i], borderSize[i], new Color(0.95f, 0.12f, 0.16f, 0f));
                _dangerScreenBorders[i] = bGo.GetComponent<Image>();
                _dangerScreenBorders[i].raycastTarget = false;
                bGo.SetActive(false);
            }

            // 2. Top-Left Train Topology Minimap Header & Collapsible Body (anchored cleanly below TopHudBar)
            var toggleBtn = CreateStyledButton(
                _inGameHudScreen.transform,
                "列车雷达 [收起]",
                new Vector2(-436f, 616f),
                new Vector2(174f, 34f),
                new Color(0.07f, 0.11f, 0.14f, 0.92f),
                new Color(0.82f, 0.92f, 0.94f),
                18,
                () =>
                {
                    _minimapCollapsed = !_minimapCollapsed;
                    if (_minimapBody != null) _minimapBody.SetActive(!_minimapCollapsed);
                    if (_minimapToggleTxt != null)
                        _minimapToggleTxt.text = _minimapCollapsed ? "列车雷达 [展开]" : "列车雷达 [收起]";
                }
            );
            AddOutline(toggleBtn.gameObject, new Color(0.32f, 0.48f, 0.54f, 0.85f), 1.4f);
            _minimapToggleTxt = toggleBtn.GetComponentInChildren<Text>();

            _minimapBody = CreatePanel(_inGameHudScreen.transform, "MinimapBody", new Vector2(-436f, 484f), new Vector2(174f, 224f), new Color(0.05f, 0.08f, 0.10f, 0.88f));
            AddOutline(_minimapBody, new Color(0.30f, 0.44f, 0.50f, 0.85f), 1.6f);

            // Carriage spine labels along the left margin (1车 / 2车 / 3车)
            CreateText(_minimapBody.transform, "1车", new Vector2(-73f, 68f), new Vector2(30f, 24f), 13, new Color(0.88f, 0.80f, 0.58f, 0.88f), TextAnchor.MiddleCenter, true);
            CreateText(_minimapBody.transform, "2车", new Vector2(-73f, -2f), new Vector2(30f, 24f), 13, new Color(0.62f, 0.86f, 0.90f, 0.88f), TextAnchor.MiddleCenter, true);
            CreateText(_minimapBody.transform, "3车", new Vector2(-73f, -72f), new Vector2(30f, 24f), 13, new Color(0.86f, 0.58f, 0.60f, 0.88f), TextAnchor.MiddleCenter, true);

            // 140 x 198 Train Map Viewport (matches 28 x 38 aspect ratio!)
            GameObject vpGo = new GameObject("MapViewport", typeof(RectTransform), typeof(RawImage), typeof(Button));
            vpGo.transform.SetParent(_minimapBody.transform, false);
            _minimapViewport = vpGo.GetComponent<RectTransform>();
            _minimapViewport.anchoredPosition = new Vector2(13f, 3f);
            _minimapViewport.sizeDelta = new Vector2(140f, 198f);

            _minimapBaseImg = vpGo.GetComponent<RawImage>();
            _minimapBaseImg.color = Color.white;

            // Tap minimap while in bed / overview to inspect that train section!
            var vpBtn = vpGo.GetComponent<Button>();
            vpBtn.transition = Selectable.Transition.None;
            vpBtn.onClick.AddListener(() =>
            {
                var mp = MultiplayerManager.Instance;
                var me = mp?.GetSelfPlayer();
                if (mp?.MapData == null || Camera.main == null) return;
                if (me == null || me.inBed || Camera.main.orthographicSize >= 14f)
                {
                    if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_minimapViewport, Input.mousePosition, null, out Vector2 lp))
                    {
                        float nx = Mathf.Clamp01((lp.x / _minimapViewport.sizeDelta.x) + 0.5f);
                        float ny = Mathf.Clamp01((lp.y / _minimapViewport.sizeDelta.y) + 0.5f);
                        float wx = Mathf.Clamp(nx * mp.MapData.cols, 4.5f, mp.MapData.cols - 4.5f);
                        float wy = Mathf.Clamp(ny * mp.MapData.rows, 4.5f, mp.MapData.rows - 3.5f);
                        Camera.main.transform.position = new Vector3(wx, wy, -10f);
                        if (Camera.main.orthographicSize >= 14f) Camera.main.orthographicSize = 6.5f;
                    }
                }
            });

            // Legend micro-footer inside minimap bottom
            CreateText(_minimapBody.transform, "绿:我  青:友  红:鬼", new Vector2(6f, -102f), new Vector2(154f, 18f), 12, new Color(0.68f, 0.78f, 0.82f, 0.78f), TextAnchor.MiddleCenter);

            // Pooled Tactical Overlay Icons inside _minimapViewport
            // A) Home Room Indicator ("家" + emerald ring)
            GameObject homeGo = new GameObject("HomeRoomRing", typeof(RectTransform), typeof(Image));
            homeGo.transform.SetParent(_minimapViewport, false);
            _mmHomeRing = homeGo.GetComponent<RectTransform>();
            _mmHomeRing.sizeDelta = new Vector2(20f, 20f);
            var homeRingImg = homeGo.GetComponent<Image>();
            homeRingImg.sprite = ResourceBank.GetHollowRingSprite();
            homeRingImg.color = new Color(0.28f, 1f, 0.56f, 0.92f);
            homeRingImg.raycastTarget = false;
            CreateText(homeGo.transform, "家", Vector2.zero, new Vector2(22f, 20f), 11, new Color(0.55f, 1f, 0.72f, 0.95f), TextAnchor.MiddleCenter, true);
            homeGo.SetActive(false);

            // B) Room Door Status Bars
            for (int i = 0; i < _mmDoorDots.Length; i++)
            {
                _mmDoorDots[i] = CreateMinimapDot($"Door_{i}", ResourceBank.GetWhiteSquare(), new Vector2(6f, 4f));
            }

            // C) Inter-Carriage Bulkhead Gates & Switches
            for (int i = 0; i < 2; i++)
            {
                _mmBulkheadBars[i] = CreateMinimapDot($"BhGate_{i}", ResourceBank.GetWhiteSquare(), new Vector2(32f, 3.5f));
                _mmBulkheadSwitchDots[i] = CreateMinimapDot($"BhSw_{i}", ResourceBank.GetCircleSprite(), new Vector2(6f, 6f));
            }

            // D) Unsearched Loot Crates
            for (int i = 0; i < _mmLootDots.Length; i++)
            {
                _mmLootDots[i] = CreateMinimapDot($"Loot_{i}", ResourceBank.GetCircleSprite(), new Vector2(4.5f, 4.5f));
            }

            // E) Head Emergency Brake Marker
            _mmHeadBrakeDot = CreateMinimapDot("HeadBrake", ResourceBank.GetHollowRingSprite(), new Vector2(10f, 10f));

            // F) Self Halo + 6 Passenger Dots
            GameObject haloGo = new GameObject("SelfHalo", typeof(RectTransform), typeof(Image));
            haloGo.transform.SetParent(_minimapViewport, false);
            _mmSelfHalo = haloGo.GetComponent<RectTransform>();
            _mmSelfHalo.sizeDelta = new Vector2(18f, 18f);
            var haloImg = haloGo.GetComponent<Image>();
            haloImg.sprite = ResourceBank.GetHollowRingSprite();
            haloImg.color = new Color(0.35f, 1f, 0.62f, 0.85f);
            haloImg.raycastTarget = false;
            haloGo.SetActive(false);

            for (int i = 0; i < _mmPlayerDots.Length; i++)
            {
                _mmPlayerDots[i] = CreateMinimapDot($"Plr_{i}", ResourceBank.GetCircleSprite(), new Vector2(7f, 7f));
            }

            // G) Conductor Boss Sonar Ripple Ring + Core Crimson Dot (rendered on top!)
            _mmBossSonarRing = CreateMinimapDot("BossSonarRing", ResourceBank.GetHollowRingSprite(), new Vector2(22f, 22f));
            _mmBossDot = CreateMinimapDot("BossDot", ResourceBank.GetCircleSprite(), new Vector2(11.5f, 11.5f));
            AddOutline(_mmBossDot.gameObject, new Color(0.12f, 0.02f, 0.03f, 0.95f), 1.4f);

            // 3. Screen-Edge Directional Indicators (Non-blocking raycastTarget = false!)
            // 3A) Emerald Home / Empty Room Waypoint Pill
            var homeEdgeGo = CreatePanel(_inGameHudScreen.transform, "HomeEdgeWaypoint", Vector2.zero, new Vector2(154f, 46f), new Color(0.05f, 0.18f, 0.13f, 0.90f));
            homeEdgeGo.GetComponent<Image>().raycastTarget = false;
            AddOutline(homeEdgeGo, new Color(0.28f, 0.92f, 0.56f, 0.88f), 1.6f);
            _homeEdgeRoot = homeEdgeGo.GetComponent<RectTransform>();

            GameObject hArrGo = new GameObject("Arrow", typeof(RectTransform), typeof(Image));
            hArrGo.transform.SetParent(_homeEdgeRoot, false);
            _homeEdgeArrow = hArrGo.GetComponent<RectTransform>();
            _homeEdgeArrow.anchoredPosition = new Vector2(-52f, 0f);
            _homeEdgeArrow.sizeDelta = new Vector2(26f, 26f);
            var hArrImg = hArrGo.GetComponent<Image>();
            hArrImg.sprite = ResourceBank.GetPointerChevronSprite();
            hArrImg.color = new Color(0.36f, 1f, 0.64f, 1f);
            hArrImg.raycastTarget = false;

            _homeEdgeTxt = CreateText(_homeEdgeRoot, "回包厢 8m", new Vector2(14f, 0f), new Vector2(116f, 40f), 20, new Color(0.75f, 1f, 0.86f), TextAnchor.MiddleCenter, true);
            homeEdgeGo.SetActive(false);

            // 3B) Crimson Conductor Threat Warning Pill
            var bossEdgeGo = CreatePanel(_inGameHudScreen.transform, "BossEdgeWarning", Vector2.zero, new Vector2(164f, 50f), new Color(0.24f, 0.05f, 0.07f, 0.93f));
            _bossEdgeBg = bossEdgeGo.GetComponent<Image>();
            _bossEdgeBg.raycastTarget = false;
            AddOutline(bossEdgeGo, new Color(1f, 0.25f, 0.28f, 0.95f), 2.0f);
            _bossEdgeRoot = bossEdgeGo.GetComponent<RectTransform>();

            GameObject bArrGo = new GameObject("Arrow", typeof(RectTransform), typeof(Image));
            bArrGo.transform.SetParent(_bossEdgeRoot, false);
            _bossEdgeArrow = bArrGo.GetComponent<RectTransform>();
            _bossEdgeArrow.anchoredPosition = new Vector2(-56f, 0f);
            _bossEdgeArrow.sizeDelta = new Vector2(30f, 30f);
            var bArrImg = bArrGo.GetComponent<Image>();
            bArrImg.sprite = ResourceBank.GetPointerChevronSprite();
            bArrImg.color = new Color(1f, 0.30f, 0.32f, 1f);
            bArrImg.raycastTarget = false;

            _bossEdgeTxt = CreateText(_bossEdgeRoot, "乘务长 9m", new Vector2(15f, 0f), new Vector2(124f, 44f), 21, new Color(1f, 0.86f, 0.86f), TextAnchor.MiddleCenter, true);
            bossEdgeGo.SetActive(false);
        }

        private Image CreateMinimapDot(string name, Sprite sp, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(_minimapViewport, false);
            go.GetComponent<RectTransform>().sizeDelta = size;
            Image img = go.GetComponent<Image>();
            img.sprite = sp;
            img.raycastTarget = false;
            go.SetActive(false);
            return img;
        }

        private void EnsureMinimapTextureBaked(MapInitMsg map)
        {
            if (map == null || map.tiles == null || map.cols <= 0 || map.rows <= 0) return;
            string key = $"{map.cols}x{map.rows}_{map.tiles.Length}";
            if (_minimapTex != null && _bakedMapKey == key) return;

            _bakedMapKey = key;
            int scale = 2;
            int tw = map.cols * scale;
            int th = map.rows * scale;
            if (_minimapTex != null) Destroy(_minimapTex);
            _minimapTex = new Texture2D(tw, th, TextureFormat.RGBA32, false);
            _minimapTex.filterMode = FilterMode.Point;
            _minimapTex.wrapMode = TextureWrapMode.Clamp;

            Color[] pixels = new Color[tw * th];
            for (int r = 0; r < map.rows; r++)
            {
                for (int c = 0; c < map.cols; c++)
                {
                    int code = map.tiles[r * map.cols + c];
                    Color col = Color.clear;
                    if (code == GameCatalogClient.TILE_WALL)
                        col = new Color(0.34f, 0.46f, 0.52f, 0.96f);
                    else if (code == GameCatalogClient.TILE_ROOM_FLOOR || code == GameCatalogClient.TILE_ROOM_WALKWAY || code == GameCatalogClient.TILE_BED)
                        col = new Color(0.18f, 0.28f, 0.33f, 0.94f);
                    else if (code == GameCatalogClient.TILE_CORRIDOR || code == GameCatalogClient.TILE_DOOR || code == GameCatalogClient.TILE_BULKHEAD)
                        col = new Color(0.11f, 0.16f, 0.20f, 0.94f);
                    else if (code == GameCatalogClient.TILE_CAGE_FLOOR)
                        col = new Color(0.26f, 0.13f, 0.16f, 0.94f);
                    else if (code == GameCatalogClient.TILE_PLATFORM)
                        col = new Color(0.16f, 0.40f, 0.42f, 0.95f);
                    else if (code == GameCatalogClient.TILE_HEAD_CAB)
                        col = new Color(0.42f, 0.34f, 0.16f, 0.95f);

                    for (int dy = 0; dy < scale; dy++)
                    {
                        for (int dx = 0; dx < scale; dx++)
                        {
                            pixels[(r * scale + dy) * tw + (c * scale + dx)] = col;
                        }
                    }
                }
            }
            _minimapTex.SetPixels(pixels);
            _minimapTex.Apply();
            if (_minimapBaseImg != null) _minimapBaseImg.texture = _minimapTex;
        }

        private Vector2 WorldToMinimapPos(float wx, float wy, int cols, int rows)
        {
            float w = _minimapViewport.sizeDelta.x;
            float h = _minimapViewport.sizeDelta.y;
            return new Vector2(
                ((wx / Mathf.Max(1f, cols)) - 0.5f) * w,
                ((wy / Mathf.Max(1f, rows)) - 0.5f) * h
            );
        }

        private Vector2 ComputeClampedEdgeBadgePos(Vector2 dir, float rx, float ry)
        {
            Vector2 p = new Vector2(dir.x * rx, dir.y * ry - 28f);
            // Keep cleanly clear of the top-left minimap panel when expanded!
            if (!_minimapCollapsed && p.x < -245f && p.y > 315f)
            {
                p.x = -245f;
            }
            p.y = Mathf.Clamp(p.y, -485f, 470f);
            p.x = Mathf.Clamp(p.x, -415f, 415f);
            return p;
        }

        private void SyncMinimapAndEdgeRadar(StateSyncMsg state)
        {
            var mp = MultiplayerManager.Instance;
            var map = mp?.MapData;
            if (map == null || _minimapViewport == null) return;

            EnsureMinimapTextureBaked(map);
            var me = mp.GetSelfPlayer();

            // Remember player's claimed home room even when stepping out of bed!
            if (me != null && me.roomId >= 0 && me.roomId < map.rooms.Length)
            {
                if (state.rooms == null || me.roomId >= state.rooms.Length || !state.rooms[me.roomId].doorBroken)
                {
                    _myHomeRoomId = me.roomId;
                }
                else if (state.rooms[me.roomId].doorBroken)
                {
                    _myHomeRoomId = -1;
                }
            }

            int cols = map.cols;
            int rows = map.rows;
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6.5f);

            // --- PART 1: Update Top-Left Train Topology Minimap ---
            if (!_minimapCollapsed && _minimapBody != null && _minimapBody.activeSelf)
            {
                // 1A) My Home Room Highlight Ring
                if (_myHomeRoomId >= 0 && _myHomeRoomId < map.rooms.Length && me != null && !me.isConductorPlayer)
                {
                    var hr = map.rooms[_myHomeRoomId];
                    float cx = hr.insideCol + 0.5f;
                    float cy = hr.insideRow + 0.5f;
                    if (hr.beds != null && hr.beds.Length > 0)
                    {
                        cx = (hr.insideCol + hr.beds[0].col + 1f) * 0.5f;
                        cy = (hr.insideRow + hr.beds[0].row + 1f) * 0.5f;
                    }
                    _mmHomeRing.gameObject.SetActive(true);
                    _mmHomeRing.anchoredPosition = WorldToMinimapPos(cx, cy, cols, rows);
                }
                else
                {
                    _mmHomeRing.gameObject.SetActive(false);
                }

                // 1B) 9 Room Door Status Bars
                int roomCount = (map.rooms != null && state.rooms != null) ? Mathf.Min(map.rooms.Length, Mathf.Min(state.rooms.Length, _mmDoorDots.Length)) : 0;
                for (int i = 0; i < _mmDoorDots.Length; i++)
                {
                    if (i < roomCount)
                    {
                        var rd = map.rooms[i];
                        var rs = state.rooms[i];
                        bool isVert = Mathf.Abs(rd.insideCol - rd.outsideCol) > 0;
                        _mmDoorDots[i].gameObject.SetActive(true);
                        _mmDoorDots[i].rectTransform.sizeDelta = isVert ? new Vector2(3.5f, 6.5f) : new Vector2(6.5f, 3.5f);
                        _mmDoorDots[i].rectTransform.anchoredPosition = WorldToMinimapPos(rd.doorCol + 0.5f, rd.doorRow + 0.5f, cols, rows);

                        bool underAttack = !rs.doorBroken && ((state.tyrant != null && state.tyrant.targetRoomId == rd.roomId) || rs.doorHp < rs.doorMaxHp);
                        if (rs.doorBroken)
                            _mmDoorDots[i].color = new Color(0.62f, 0.16f, 0.18f, 0.85f);
                        else if (underAttack)
                            _mmDoorDots[i].color = Color.Lerp(new Color(1f, 0.45f, 0.12f, 1f), new Color(1f, 0.88f, 0.25f, 1f), pulse);
                        else if (rs.doorClosed)
                            _mmDoorDots[i].color = new Color(0.24f, 0.92f, 0.52f, 0.95f);
                        else
                            _mmDoorDots[i].color = new Color(0.42f, 0.56f, 0.62f, 0.65f);
                    }
                    else
                    {
                        _mmDoorDots[i].gameObject.SetActive(false);
                    }
                }

                // 1C) Inter-Carriage Bulkhead Gates & Switches
                for (int i = 0; i < 2; i++)
                {
                    if (state.bulkheads != null && i < state.bulkheads.Length)
                    {
                        var bh = state.bulkheads[i];
                        _mmBulkheadBars[i].gameObject.SetActive(bh.closed);
                        if (bh.closed)
                        {
                            _mmBulkheadBars[i].rectTransform.anchoredPosition = WorldToMinimapPos(cols * 0.5f, bh.row + 0.5f, cols, rows);
                            _mmBulkheadBars[i].color = new Color(0.24f, 0.94f, 1f, 0.95f);
                        }

                        _mmBulkheadSwitchDots[i].gameObject.SetActive(!bh.closed);
                        if (!bh.closed)
                        {
                            _mmBulkheadSwitchDots[i].rectTransform.anchoredPosition = WorldToMinimapPos(bh.switchX, bh.switchY, cols, rows);
                            _mmBulkheadSwitchDots[i].color = bh.decrypted
                                ? new Color(0.32f, 0.95f, 0.68f, 0.9f)
                                : new Color(1f, 0.80f, 0.28f, 0.95f);
                        }
                    }
                    else
                    {
                        _mmBulkheadBars[i].gameObject.SetActive(false);
                        _mmBulkheadSwitchDots[i].gameObject.SetActive(false);
                    }
                }

                // 1D) Unsearched Supply Crates
                int lootIdx = 0;
                if (state.lootCrates != null)
                {
                    for (int i = 0; i < state.lootCrates.Length && lootIdx < _mmLootDots.Length; i++)
                    {
                        var lc = state.lootCrates[i];
                        if (lc.searched) continue;
                        _mmLootDots[lootIdx].gameObject.SetActive(true);
                        _mmLootDots[lootIdx].rectTransform.anchoredPosition = WorldToMinimapPos(lc.x, lc.y, cols, rows);
                        _mmLootDots[lootIdx].color = new Color(1f, 0.86f, 0.36f, 0.92f);
                        lootIdx++;
                    }
                }
                for (int i = lootIdx; i < _mmLootDots.Length; i++)
                {
                    _mmLootDots[i].gameObject.SetActive(false);
                }

                // 1E) Head Brake Console
                _mmHeadBrakeDot.gameObject.SetActive(state.headCabOpen);
                if (state.headCabOpen)
                {
                    _mmHeadBrakeDot.rectTransform.anchoredPosition = WorldToMinimapPos(map.headBrakeX, map.headBrakeY, cols, rows);
                    _mmHeadBrakeDot.color = Color.Lerp(new Color(1f, 0.82f, 0.22f, 0.85f), new Color(1f, 1f, 0.65f, 1f), pulse);
                }

                // 1F) Survivors & Self Beacon
                bool selfShown = false;
                int pIdx = 0;
                if (state.players != null)
                {
                    for (int i = 0; i < state.players.Length && pIdx < _mmPlayerDots.Length; i++)
                    {
                        var p = state.players[i];
                        if (p.isConductorPlayer || (!p.alive && !p.isGhost)) continue;

                        var dot = _mmPlayerDots[pIdx++];
                        dot.gameObject.SetActive(true);
                        Vector2 mPos = WorldToMinimapPos(p.x, p.y, cols, rows);
                        dot.rectTransform.anchoredPosition = mPos;

                        if (me != null && p.id == me.id)
                        {
                            dot.rectTransform.sizeDelta = new Vector2(9.5f, 9.5f);
                            dot.color = p.isGhost ? new Color(0.58f, 0.96f, 1f, 1f) : new Color(0.38f, 1f, 0.60f, 1f);
                            dot.transform.SetAsLastSibling();

                            selfShown = true;
                            _mmSelfHalo.gameObject.SetActive(true);
                            _mmSelfHalo.anchoredPosition = mPos;
                            float sScale = 0.88f + 0.28f * pulse;
                            _mmSelfHalo.localScale = new Vector3(sScale, sScale, 1f);
                        }
                        else
                        {
                            dot.rectTransform.sizeDelta = new Vector2(6.5f, 6.5f);
                            dot.color = p.isGhost ? new Color(0.62f, 0.84f, 1f, 0.58f) : new Color(0.36f, 0.88f, 1f, 0.94f);
                        }
                    }
                }
                for (int i = pIdx; i < _mmPlayerDots.Length; i++) _mmPlayerDots[i].gameObject.SetActive(false);
                if (!selfShown) _mmSelfHalo.gameObject.SetActive(false);

                // 1G) Scheme A Conductor Boss Marker (Real-Time when close/attacking/station, Sonar Pulse when prowling far in Tunnel!)
                if (state.phase == "HUNTING" && state.tyrant != null)
                {
                    float distToMe = me != null
                        ? Vector2.Distance(new Vector2(me.x, me.y), new Vector2(state.tyrant.x, state.tyrant.y))
                        : 99f;
                    bool bossRealtime = (me != null && me.isConductorPlayer) ||
                                        state.trainCycle == "STATION" ||
                                        state.tyrant.berserk ||
                                        state.tyrant.targetRoomId >= 0 ||
                                        state.tyrant.state == "ATTACK_DOOR" ||
                                        distToMe <= 14.0f;

                    _mmBossDot.gameObject.SetActive(true);
                    _mmBossSonarRing.gameObject.SetActive(true);
                    _mmBossSonarRing.transform.SetAsLastSibling();
                    _mmBossDot.transform.SetAsLastSibling();

                    if (bossRealtime)
                    {
                        _sonarLastWorldPos = new Vector2(state.tyrant.x, state.tyrant.y);
                        _sonarCycleTimer = 0f;
                        Vector2 bPos = WorldToMinimapPos(state.tyrant.x, state.tyrant.y, cols, rows);
                        _mmBossDot.rectTransform.anchoredPosition = bPos;
                        _mmBossDot.color = new Color(1f, 0.18f, 0.22f, 1f);

                        _mmBossSonarRing.rectTransform.anchoredPosition = bPos;
                        float rSz = 16f + 7f * pulse;
                        _mmBossSonarRing.rectTransform.sizeDelta = new Vector2(rSz, rSz);
                        _mmBossSonarRing.color = new Color(1f, 0.24f, 0.28f, 0.45f + 0.35f * pulse);
                    }
                    else
                    {
                        // Far-distance Red-Mist Tunnel Sonar Heartbeat Ping every 1.25s!
                        _sonarCycleTimer += Time.deltaTime;
                        if (_sonarCycleTimer >= 1.25f)
                        {
                            _sonarCycleTimer = 0f;
                            _sonarLastWorldPos = new Vector2(state.tyrant.x, state.tyrant.y);
                        }
                        float u = Mathf.Clamp01(_sonarCycleTimer / 1.25f);
                        Vector2 sPos = WorldToMinimapPos(_sonarLastWorldPos.x, _sonarLastWorldPos.y, cols, rows);
                        _mmBossDot.rectTransform.anchoredPosition = sPos;
                        _mmBossDot.color = new Color(1f, 0.20f, 0.24f, Mathf.Clamp01(1.15f - u * 1.15f));

                        _mmBossSonarRing.rectTransform.anchoredPosition = sPos;
                        float rippleSz = Mathf.Lerp(10f, 32f, u);
                        _mmBossSonarRing.rectTransform.sizeDelta = new Vector2(rippleSz, rippleSz);
                        _mmBossSonarRing.color = new Color(1f, 0.22f, 0.26f, Mathf.Clamp01(1.0f - u) * 0.85f);
                    }
                }
                else
                {
                    _mmBossDot.gameObject.SetActive(false);
                    _mmBossSonarRing.gameObject.SetActive(false);
                }
            }

            // --- PART 2: Screen-Edge Off-Screen Boss Threat Warning & Home Waypoint ---
            bool showBossEdge = false;
            Vector2 bossBadgePos = Vector2.zero;
            if (me != null && me.alive && !me.isConductorPlayer && state.phase == "HUNTING" && state.tyrant != null)
            {
                Vector2 myPos = new Vector2(me.x, me.y);
                Vector2 bossPos = new Vector2(state.tyrant.x, state.tyrant.y);
                Vector2 delta = bossPos - myPos;
                float dist = delta.magnitude;
                bool outWalking = !me.inBed;

                // Show whenever out of bed within 16.5m, or in bed when lurking within 8.5m outside viewport
                if ((outWalking && dist <= 16.5f) || (!outWalking && dist <= 8.5f && dist >= 4.2f))
                {
                    showBossEdge = true;
                    Vector2 dir = dist > 0.01f ? (delta / dist) : Vector2.up;
                    float rx = dist < 4.0f ? 225f : 380f;
                    float ry = dist < 4.0f ? 280f : 495f;
                    bossBadgePos = ComputeClampedEdgeBadgePos(dir, rx, ry);

                    _bossEdgeRoot.gameObject.SetActive(true);
                    _bossEdgeRoot.anchoredPosition = bossBadgePos;
                    float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                    _bossEdgeArrow.localRotation = Quaternion.Euler(0f, 0f, ang - 90f);
                    _bossEdgeTxt.text = $"乘务长 {Mathf.Max(1, Mathf.RoundToInt(dist))}m";

                    bool urgent = outWalking && dist <= 8.5f;
                    float urgPulse = urgent ? (1.0f + 0.09f * Mathf.Sin(Time.unscaledTime * 12f)) : 1.0f;
                    _bossEdgeRoot.localScale = new Vector3(urgPulse, urgPulse, 1f);
                    _bossEdgeBg.color = urgent
                        ? new Color(0.42f, 0.06f, 0.09f, 0.96f)
                        : new Color(0.24f, 0.05f, 0.07f, 0.92f);
                }

                // Subtle red border pulse when walking outside and Boss is dangerously close (< 9.5m)
                bool showDangerBorder = outWalking && dist <= 9.5f;
                float borderAlpha = showDangerBorder
                    ? Mathf.Clamp01((9.5f - dist) / 6.5f) * (0.22f + 0.25f * pulse)
                    : 0f;
                for (int i = 0; i < 4; i++)
                {
                    _dangerScreenBorders[i].gameObject.SetActive(showDangerBorder);
                    if (showDangerBorder)
                        _dangerScreenBorders[i].color = new Color(0.95f, 0.12f, 0.16f, borderAlpha);
                }
            }
            else
            {
                for (int i = 0; i < 4; i++) _dangerScreenBorders[i].gameObject.SetActive(false);
            }
            if (!showBossEdge && _bossEdgeRoot != null) _bossEdgeRoot.gameObject.SetActive(false);

            // Home Cabin / Nearest Empty Safe Room Edge Waypoint (when walking outside!)
            bool showHomeEdge = false;
            if (me != null && me.alive && !me.inBed && !me.isConductorPlayer && map.rooms != null && state.rooms != null)
            {
                Vector2 myPos = new Vector2(me.x, me.y);
                int targetRoom = -1;
                string labelPrefix = "回包厢";

                if (_myHomeRoomId >= 0 && _myHomeRoomId < state.rooms.Length && !state.rooms[_myHomeRoomId].doorBroken)
                {
                    targetRoom = _myHomeRoomId;
                    labelPrefix = "回包厢";
                }
                else
                {
                    // Find nearest intact room with at least one unoccupied bed!
                    labelPrefix = "空包厢";
                    float bestD = 999f;
                    for (int i = 0; i < Mathf.Min(map.rooms.Length, state.rooms.Length); i++)
                    {
                        var rs = state.rooms[i];
                        if (rs.doorBroken || rs.beds == null) continue;
                        bool hasEmpty = false;
                        for (int b = 0; b < rs.beds.Length; b++)
                        {
                            if (string.IsNullOrEmpty(rs.beds[b].occupantId)) { hasEmpty = true; break; }
                        }
                        if (!hasEmpty) continue;
                        var rd = map.rooms[i];
                        float d = Vector2.Distance(myPos, new Vector2(rd.doorCol + 0.5f, rd.doorRow + 0.5f));
                        if (d < bestD) { bestD = d; targetRoom = i; }
                    }
                }

                if (targetRoom >= 0)
                {
                    var tr = map.rooms[targetRoom];
                    Vector2 doorPos = new Vector2(tr.doorCol + 0.5f, tr.doorRow + 0.5f);
                    Vector2 delta = doorPos - myPos;
                    float dist = delta.magnitude;
                    if (dist >= 2.8f)
                    {
                        showHomeEdge = true;
                        Vector2 dir = delta / dist;
                        Vector2 homeBadgePos = ComputeClampedEdgeBadgePos(dir, 360f, 455f);
                        // Prevent collision if Boss Warning Badge is at the exact same angle!
                        if (showBossEdge && Vector2.Distance(homeBadgePos, bossBadgePos) < 76f)
                        {
                            homeBadgePos = ComputeClampedEdgeBadgePos(dir, 285f, 365f);
                            homeBadgePos.y -= 56f;
                        }
                        _homeEdgeRoot.gameObject.SetActive(true);
                        _homeEdgeRoot.anchoredPosition = homeBadgePos;
                        float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                        _homeEdgeArrow.localRotation = Quaternion.Euler(0f, 0f, ang - 90f);
                        _homeEdgeTxt.text = $"{labelPrefix} {Mathf.Max(1, Mathf.RoundToInt(dist))}m";
                    }
                }
            }
            if (!showHomeEdge && _homeEdgeRoot != null) _homeEdgeRoot.gameObject.SetActive(false);
        }

        private void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
