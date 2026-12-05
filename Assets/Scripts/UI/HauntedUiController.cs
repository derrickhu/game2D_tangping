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

        // Safe-Area Top / Bottom Edge Anchors (Width-First tall-phone adaptation)
        private RectTransform _lobbyTopAnchor;
        private RectTransform _lobbyBottomAnchor;
        private RectTransform _hudTopAnchor;
        private RectTransform _hudBottomAnchor;
        private RectTransform _prepTopAnchor;
        private readonly List<RectTransform> _bottomNavDocks = new List<RectTransform>();
        private int _lastSafeScreenW = -1;
        private int _lastSafeScreenH = -1;
        private float _lastSafeCanvasH = -1f;
        private Rect _lastSafeArea;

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
        private Image _lobbyHeroImg;
        private RectTransform _lobbyHeroRt;
        private Image _lobbyAvatarImg;
        private Image[] _lobbyNavHighlights = new Image[5];
        private GameObject _friendPopover;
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
        private RectTransform _goldGroupRt;
        private float _goldPulseTimer;
        private Text _powerTxt;
        private GameObject _passPillGo;
        private Text _passBadgeTxt;
        private Image[] _hudAvatarImgs = new Image[6];
        private Image[] _hudAvatarBgs = new Image[6];
        private Outline[] _hudAvatarOutlines = new Outline[6];
        private GameObject[] _hudAvatarTagBgs = new GameObject[6];
        private Text[] _hudAvatarTagTxts = new Text[6];
        private string[] _hudSlotPlayerIds = new string[6];
        private GameObject[] _hudDeadClaws = new GameObject[6];
        private GameObject _spectateBannerGo;
        private Text _spectateBannerTxt;
        private Text _hudPhaseTitleTxt;
        private Text _hudDawnTimerTxt;
        private Image _bloodOrbImg;
        private RectTransform _bloodOrbRt;
        private Text _hudTyrantLvlTxt;
        private Text _hudTyrantHpSubTxt;
        private GameObject _questOverlayGo;
        private GameObject _questOrbAlertDot;
        private Text _questBarTxt;
        private Button _questClaimBtn;
        private Text _questStatusTxt;
        private Image _trainCycleBarBg;
        private Text _trainCycleBarTxt;
        private Text _roamCountdownBigTxt;
        private Text _roamCountdownSubTxt;
        private GameObject _centerBannerGo;
        private Text _centerBannerTxt;
        private float _bannerTimer;
        private GameObject _toastSlipGo;
        private Image _toastSlipIcon;
        private Text _toastSlipTitle;
        private Text _toastSlipSub;
        private float _toastSlipTimer;
        private GameObject _pauseOverlayGo;
        private GameObject _inGameBagOverlay;
        private GameObject _bagBadgeGo;
        private Text _bagBadgeTxt;
        private Transform _bagCardsRoot;
        private Button _hudReturnRoomBtn;
        private Image _walkieIconImg;
        private Image _talismanIconImg;
        private Image _ruleIconImg;

        // Contextual Roaming & In-Bed Action Controls
        private VirtualJoystick _joystick;
        private Button _ctxDoorBtn;
        private Text _ctxDoorBtnTxt;
        private Button _ctxBedBtn;
        private Button _ctxInteractBtn;
        private Text _ctxInteractBtnTxt;
        private Button _ghostEarlyExitBtn;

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
        private readonly Dictionary<string, Text> _tabTxtMap = new Dictionary<string, Text>();
        private readonly Dictionary<string, RectTransform> _tabRtMap = new Dictionary<string, RectTransform>();
        private GameObject _bmTabBadgeDot;
        private bool _hasAutoOpenedBmTabThisMatch;
        private Transform _buildListRoot;
        private int _selectedCol = -1;
        private int _selectedRow = -1;

        // Persistent In-Game Carried Loadout & Chips Badge Dock (below Top-Left Minimap)
        private GameObject _buffDockGo;
        private Transform _buffIconsRoot;
        private string _lastBuffDockKey = "";
        private GameObject _buffTooltipGo;
        private Image _buffTooltipIcon;
        private Text _buffTooltipTitle;
        private Text _buffTooltipTag;
        private Text _buffTooltipDesc;
        private float _buffTooltipTimer;

        private GameObject _upgradeModal;
        private Image _upgIconImg;
        private Text _upgNameTxt;
        private Text _upgTitleHeader;
        private Image _upgStatPillBg;
        private Text _upgDescTxt;
        private Text _upgReqTxt;
        private Button _upgConfirmBtn;
        private Image _upgConfirmBtnImg;
        private Text _upgConfirmBtnTxt;
        private CostBtnWidgets _upgConfirmCost;
        private GameObject _upgDemolishRow;
        private Button _upgDemolishBtn;
        private Text _upgDemolishTxt;
        private CostBtnWidgets _upgDemolishCost;
        private string _upgTargetKind = "";
        private int _upgCostGold;
        private int _upgCostPower;
        private bool _upgPrereqOk = true;
        private int _upgReqDoorLvl;
        private bool _upgReadonly;
        private string _upgReadonlyLabel = "MAX";
        private int _lastBuildModalGold = -1;
        private int _lastBuildModalPower = -1;

        private struct CostBtnWidgets
        {
            public Text labelTxt;
            public GameObject rowGo;
            public Image coinImg;
            public Text coinTxt;
            public Image boltImg;
            public Text boltTxt;
        }

        private GameObject _chipModal;
        private Transform _chipCardsRoot;
        private Text _chipRerollCountTxt;
        private Button _chipRerollBtn;
        private Image _chipRerollBtnBg;
        private string _lastRenderedChipKey = "";

        // Result Screen
        private Text _resultTitleTxt;
        private Text _resultSubTxt;
        private Text _resultStatsTxt;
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
        private Text[] _shopActNames = new Text[2];
        private Image[] _shopActCountBgs = new Image[2];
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
            BuildLoadingScreen();
            ApplySafeAreaInsets(true);

            ShowScreen("LOBBY");
            StartInitialLoadingSequence();
            if (QuarantineWorldController.Instance != null)
            {
                QuarantineWorldController.Instance.OnGoldArcHitHud += PulseGoldCounter;
            }
        }

        public void PulseGoldCounter()
        {
            _goldPulseTimer = 0.20f;
        }

        public void ShowTornToastSlip(string spriteKey, string title, string subtitle)
        {
            if (_toastSlipGo == null) return;
            if (_toastSlipIcon != null) _toastSlipIcon.sprite = ResourceBank.GetSprite(spriteKey);
            if (_toastSlipTitle != null) _toastSlipTitle.text = title;
            if (_toastSlipSub != null) _toastSlipSub.text = subtitle;
            _toastSlipGo.SetActive(true);
            _toastSlipTimer = 3.2f;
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
                if (_ghostIntroModal != null) _ghostIntroModal.SetActive(false);
                if (_buffTooltipGo != null) _buffTooltipGo.SetActive(false);
                if (_pauseOverlayGo != null) _pauseOverlayGo.SetActive(false);
                if (_inGameBagOverlay != null) _inGameBagOverlay.SetActive(false);
                if (_questOverlayGo != null) _questOverlayGo.SetActive(false);
                if (_toastSlipGo != null) _toastSlipGo.SetActive(false);
                if (mode != "READY" && _guideModal != null) _guideModal.SetActive(false);
                _lastRenderedChipKey = "";
                _lastBuffDockKey = "";
                _hasAutoOpenedBmTabThisMatch = false;
                _myHomeRoomId = -1;
                _sonarCycleTimer = 99f;
            }
            if (mode == "READY")
            {
                if (_prepModal != null && _prepModal.activeSelf) _prepModal.SetActive(false);
                if (_friendPopover != null && _friendPopover.activeSelf) _friendPopover.SetActive(false);
                if (PlayerPrefs.GetInt("qtp_seen_guide_v1", 0) == 0 && !_shownFirstMatchGuide)
                {
                    _shownFirstMatchGuide = true;
                    OpenHowToPlayModal();
                }
            }
            if (mode == "GAME")
            {
                _settledThisMatch = false;
                _shownGhostModalThisMatch = false;
                if (_shopModal != null && _shopModal.activeSelf) _shopModal.SetActive(false);
                if (_prepModal != null && _prepModal.activeSelf) _prepModal.SetActive(false);
                if (_friendPopover != null && _friendPopover.activeSelf) _friendPopover.SetActive(false);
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
                if (!_hasAutoOpenedBmTabThisMatch && HasAnyBuildableBlackMarketItem(me))
                {
                    _activeBuildTab = "blackmarket";
                    _hasAutoOpenedBmTabThisMatch = true;
                }
                _buildModal.SetActive(true);
                RefreshBuildModalItems();
            }
            else
            {
                CloseModals();
            }
        }

        private bool HasAnyBuildableBlackMarketItem(PlayerStateDto me)
        {
            if (me?.passiveItems == null) return false;
            foreach (var spec in GameCatalogClient.Buildings)
            {
                if (spec.category == "blackmarket" && !string.IsNullOrEmpty(spec.requiresPassiveItem) &&
                    System.Array.IndexOf(me.passiveItems, spec.requiresPassiveItem) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        void Update()
        {
            ApplySafeAreaInsets(false);
            TickShopToast();
            TickPrepAnimations();
            if (_lobbyScreen != null && _lobbyScreen.activeSelf && _lobbyHeroRt != null)
            {
                float b = 1f + Mathf.Sin(Time.unscaledTime * 2.5f) * 0.022f;
                _lobbyHeroRt.localScale = new Vector3(1f, b, 1f);
            }
            if (_goldPulseTimer > 0f && _goldGroupRt != null)
            {
                _goldPulseTimer -= Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(_goldPulseTimer / 0.20f);
                float sc = 1f + Mathf.Sin(u * Mathf.PI) * 0.16f;
                _goldGroupRt.localScale = new Vector3(sc, sc, 1f);
            }
            if (_toastSlipTimer > 0f)
            {
                _toastSlipTimer -= Time.unscaledDeltaTime;
                if (_toastSlipTimer <= 0f && _toastSlipGo != null) _toastSlipGo.SetActive(false);
            }
            if (_buffTooltipTimer > 0f)
            {
                _buffTooltipTimer -= Time.deltaTime;
                if (_buffTooltipTimer <= 0f && _buffTooltipGo != null)
                {
                    _buffTooltipGo.SetActive(false);
                }
            }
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

                    string titleStr = !string.IsNullOrEmpty(state.endTitle)
                        ? state.endTitle
                        : (survivorsWon ? "专列破局到站 · 乘客生还！" : "全车沦陷 · 检票抹杀");
                    string reasonStr = !string.IsNullOrEmpty(state.endReason)
                        ? state.endReason
                        : (survivorsWon ? "你们成功破局并活到了黎明终点站！" : "全车包厢防线被无面乘务长攻破，无人幸存...");
                    if (me != null && me.isGhost && survivorsWon && !iAmBoss)
                    {
                        reasonStr += "\n（你虽中途化为灵能纸鹤，但队友赢了，你也一同获得胜利结算！）";
                    }

                    _resultTitleTxt.text = titleStr;
                    _resultTitleTxt.color = iWon ? new Color(1f, 0.86f, 0.28f) : new Color(0.96f, 0.24f, 0.26f);
                    _resultSubTxt.text = reasonStr;

                    if (_resultStatsTxt != null)
                    {
                        int aliveCnt = 0;
                        int totalPass = 0;
                        if (state.players != null)
                        {
                            foreach (var p in state.players)
                            {
                                if (p.isConductorPlayer) continue;
                                totalPass++;
                                if (p.alive) aliveCnt++;
                            }
                        }
                        int myDmg = me != null ? me.damageDealt : 0;
                        int myCrates = me != null ? me.cratesOpened : 0;
                        _resultStatsTxt.text = $"本局战报：用时 {FormatMinSec(state.elapsedSec)}  |  对怪伤害 {myDmg}  |  搜刮 {myCrates}次  |  生还 {aliveCnt}/{Mathf.Max(1, totalPass)}人";
                    }

                    if (!_settledThisMatch)
                    {
                        _settledThisMatch = true;
                        bool brakeWin = survivorsWon && (state.endKind == "BRAKE_ESCAPE" || state.brakePct >= 100);
                        MetaSave.RecordMatchSettlement(iWon, state.elapsedSec, brakeWin, out int earned, out bool firstWin, out bool promoted);
                        if (_resultRewardTxt != null)
                        {
                            string extra = (firstWin ? " [每日首胜+40]" : "") + (promoted ? $" [段位晋升:{MetaSave.RankName}!]" : "");
                            _resultRewardTxt.text = $"本局结算：+{earned} 荣誉票{extra}\n当前段位：{MetaSave.RankName} {FormatRankStars(MetaSave.D.rankStars)}   |   余额：{MetaSave.D.tickets} 荣誉票";
                        }
                    }
                }
            }
        }

        // ====================================================================
        // SCREEN 1: FULL-BLEED ATMOSPHERIC INFINITE TRAIN LOBBY (proto_01_lobby)
        // ====================================================================
        private void BuildLobbyScreen()
        {
            _lobbyScreen = CreateFullPanel("LobbyScreen", new Color(0.04f, 0.05f, 0.07f, 1f));

            // 1. Full-bleed hand-drawn midnight dark-teal doorway + crimson mist & Conductor silhouette
            var stageBg = new GameObject("LobbyStageBg", typeof(RectTransform), typeof(Image), typeof(AspectRatioFitter));
            stageBg.transform.SetParent(_lobbyScreen.transform, false);
            StretchFull(stageBg.GetComponent<RectTransform>());
            var stageImg = stageBg.GetComponent<Image>();
            stageImg.sprite = ResourceBank.GetSprite("ui_lobby_stage");
            stageImg.raycastTarget = false;
            var stageFit = stageBg.GetComponent<AspectRatioFitter>();
            stageFit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            stageFit.aspectRatio = 0.5625f;

            _lobbyTopAnchor = CreateTopAnchor(_lobbyScreen.transform, "LobbyTopAnchor");
            _lobbyBottomAnchor = CreateBottomAnchor(_lobbyScreen.transform, "LobbyBottomAnchor");

            // Smooth bottom mist gradient (anchored to bottom edge so tall phones stay seamless!)
            var lowGrad = CreatePanel(_lobbyBottomAnchor, "LowerMistShade", new Vector2(0f, 260f), new Vector2(1080f, 560f), new Color(0.03f, 0.04f, 0.05f, 0.86f));
            var lowImg = lowGrad.GetComponent<Image>();
            lowImg.sprite = ResourceBank.GetWallShadowTopSprite();
            lowImg.raycastTarget = false;
            lowGrad.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);

            // 2. Top-Left Frameless Player Identity & Resources (safe below status bar, clears WeChat top-right capsule!)
            var avBox = CreatePanel(_lobbyTopAnchor, "LobbyAvatarFrame", new Vector2(-452f, -72f), new Vector2(102f, 102f), new Color(0.11f, 0.14f, 0.16f, 0.94f));
            AddOutline(avBox, new Color(0.74f, 0.58f, 0.34f, 0.92f), 2.8f);
            var avBtn = avBox.AddComponent<Button>();
            avBtn.targetGraphic = avBox.GetComponent<Image>();
            avBtn.onClick.AddListener(() =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.28f);
                _nickname = RandomSurvivorNames[Random.Range(0, RandomSurvivorNames.Length)];
                PlayerPrefs.SetString("qtp_nick", _nickname);
                if (_lobbyNameTxt != null) _lobbyNameTxt.text = _nickname;
                if (_lobbyStatusTxt != null)
                {
                    _lobbyStatusTxt.text = $"已切换乘车化名为【{_nickname}】";
                    _lobbyStatusTxt.color = new Color(0.78f, 0.94f, 0.86f);
                }
            });
            avBox.AddComponent<UiPressBounce>();

            var avPicGo = new GameObject("AvPic", typeof(RectTransform), typeof(Image));
            avPicGo.transform.SetParent(avBox.transform, false);
            avPicGo.GetComponent<RectTransform>().sizeDelta = new Vector2(88f, 88f);
            _lobbyAvatarImg = avPicGo.GetComponent<Image>();
            _lobbyAvatarImg.sprite = ResourceBank.GetSprite("female_idle");
            _lobbyAvatarImg.preserveAspect = true;
            _lobbyAvatarImg.raycastTarget = false;

            _lobbyNameTxt = CreateText(_lobbyTopAnchor, _nickname, new Vector2(-282f, -48f), new Vector2(216f, 44f), 31, new Color(0.98f, 0.95f, 0.86f), TextAnchor.MiddleLeft, true);
            AddTextShadow(_lobbyNameTxt);

            _lobbyRankTxt = CreateText(_lobbyTopAnchor, "见习乘客 ★☆☆", new Vector2(-282f, -92f), new Vector2(226f, 34f), 20, new Color(0.72f, 0.90f, 0.88f), TextAnchor.MiddleLeft, true);
            AddTextShadow(_lobbyRankTxt);

            // Frameless Honor Ticket counter & compact Daily Stipend pill (strictly left of WeChat GameClub/Capsule x <= +156!)
            var tktIc = new GameObject("LobbyTktIc", typeof(RectTransform), typeof(Image));
            tktIc.transform.SetParent(_lobbyTopAnchor, false);
            tktIc.GetComponent<RectTransform>().anchoredPosition = new Vector2(-146f, -68f);
            tktIc.GetComponent<RectTransform>().sizeDelta = new Vector2(42f, 42f);
            var tktIcImg = tktIc.GetComponent<Image>();
            tktIcImg.sprite = ResourceBank.GetSprite("drop_pass_gold");
            tktIcImg.preserveAspect = true;
            tktIcImg.raycastTarget = false;

            _lobbyTicketTxt = CreateText(_lobbyTopAnchor, "80", new Vector2(-68f, -68f), new Vector2(110f, 44f), 29, new Color(1f, 0.88f, 0.44f), TextAnchor.MiddleLeft, true);
            AddTextShadow(_lobbyTicketTxt);

            _lobbyStipendBtn = CreateStyledButton(_lobbyTopAnchor, "领赏金", new Vector2(72f, -68f), new Vector2(156f, 46f), new Color(0.14f, 0.44f, 0.28f, 0.92f), new Color(1f, 0.96f, 0.76f), 20, () =>
            {
                int amt = MetaSave.ClaimDailyStipend();
                if (amt > 0)
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.65f);
                    if (_lobbyStatusTxt != null)
                    {
                        _lobbyStatusTxt.text = $"已领取今日段位赏金 +{amt} 荣誉票！快去【3号补给站】淘神装！";
                        _lobbyStatusTxt.color = new Color(0.52f, 1f, 0.72f);
                    }
                    RefreshLobbyMetaHud();
                }
            });
            AddOutline(_lobbyStipendBtn.gameObject, new Color(0.52f, 0.92f, 0.66f, 0.82f), 1.6f);
            _lobbyStipendBtn.gameObject.AddComponent<UiPressBounce>();
            _lobbyStipendTxt = _lobbyStipendBtn.GetComponentInChildren<Text>();

            // 3. Left & Right Floating Home-Screen Icons (Shop, Loadout/Blueprints, Rules — zero cluttered bottom bar!)
            var shopObjBtn = CreateObjectIconButton(_lobbyTopAnchor, "ui_obj_suitcase", "补给商店", new Vector2(-436f, -256f), new Vector2(114f, 114f), 22, () => OpenBlackMarketModal(0));
            shopObjBtn.name = "Btn_LobbyShopIcon";
            _lobbyLottoDot = CreatePanel(shopObjBtn.transform, "LottoDot", new Vector2(44f, 44f), new Vector2(28f, 28f), new Color(0.96f, 0.20f, 0.20f));
            _lobbyLottoDot.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
            _lobbyLottoDot.GetComponent<Image>().raycastTarget = false;
            CreateText(_lobbyLottoDot.transform, "!", Vector2.zero, new Vector2(24f, 24f), 18, Color.white, TextAnchor.MiddleCenter, true);
            _lobbyShopSubTxt = CreateText(_lobbyTopAnchor, "携行 0/6", new Vector2(-436f, -356f), new Vector2(160f, 26f), 17, new Color(0.55f, 0.96f, 0.72f), TextAnchor.MiddleCenter, true);
            AddTextShadow(_lobbyShopSubTxt);

            var prepObjBtn = CreateObjectIconButton(_lobbyTopAnchor, "ui_nav_role", "职业图纸", new Vector2(-436f, -458f), new Vector2(102f, 102f), 22, () => OpenLoadoutPrepModal(0));
            prepObjBtn.name = "Btn_LobbyPrepIcon";
            _lobbyVaultSubTxt = CreateText(_lobbyTopAnchor, "图纸 3/10", new Vector2(-436f, -552f), new Vector2(160f, 26f), 17, new Color(0.68f, 0.88f, 0.98f), TextAnchor.MiddleCenter, true);
            AddTextShadow(_lobbyVaultSubTxt);

            // Top-Right Floating Rules Shortcut (strictly below WeChat Capsule!)
            CreateObjectIconButton(_lobbyTopAnchor, "ui_obj_handbook", "玩法说明", new Vector2(436f, -256f), new Vector2(102f, 102f), 22, OpenHowToPlayModal);

            // 4. Center-Top Torn Parchment Train Mode Plaque ("404次专列 · 无限列车守则")
            var plaqueGo = new GameObject("TrainModePlaque", typeof(RectTransform), typeof(Image));
            plaqueGo.transform.SetParent(_lobbyTopAnchor, false);
            plaqueGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -200f);
            plaqueGo.GetComponent<RectTransform>().sizeDelta = new Vector2(540f, 108f);
            var plaqueImg = plaqueGo.GetComponent<Image>();
            plaqueImg.sprite = ResourceBank.GetSprite("ui_paper_card_warm");
            plaqueImg.raycastTarget = false;

            CreateText(plaqueGo.transform, GameCatalogClient.GameTitle, new Vector2(0f, 12f), new Vector2(500f, 54f), 40, new Color(0.14f, 0.10f, 0.08f), TextAnchor.MiddleCenter, true);
            CreateText(plaqueGo.transform, "404次午夜红雾专列 · 1v6联机塔防", new Vector2(0f, -28f), new Vector2(500f, 32f), 20, new Color(0.54f, 0.16f, 0.14f), TextAnchor.MiddleCenter, true);

            // 5. Centered Breathing Chibi Hero standing solidly on the doorway wooden threshold planks!
            var heroShadow = new GameObject("LobbyHeroShadow", typeof(RectTransform), typeof(Image));
            heroShadow.transform.SetParent(_lobbyBottomAnchor, false);
            heroShadow.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 486f);
            heroShadow.GetComponent<RectTransform>().sizeDelta = new Vector2(220f, 56f);
            var hshImg = heroShadow.GetComponent<Image>();
            hshImg.sprite = ResourceBank.GetSoftShadowSprite();
            hshImg.color = new Color(0f, 0f, 0f, 0.78f);
            hshImg.raycastTarget = false;

            GameObject heroGo = new GameObject("LobbySurvivor", typeof(RectTransform), typeof(Image));
            heroGo.transform.SetParent(_lobbyBottomAnchor, false);
            _lobbyHeroRt = heroGo.GetComponent<RectTransform>();
            _lobbyHeroRt.anchoredPosition = new Vector2(0f, 608f);
            _lobbyHeroRt.sizeDelta = new Vector2(288f, 288f);
            _lobbyHeroImg = heroGo.GetComponent<Image>();
            _lobbyHeroImg.sprite = ResourceBank.GetSprite("female_idle");
            _lobbyHeroImg.preserveAspect = true;
            _lobbyHeroImg.raycastTarget = false;

            // 6. Primary Direct Play Cluster (Start Game + Create Friend Room + Join Friend Room directly on Home Screen!)
            var startBtn = CreateImageButton(
                _lobbyBottomAnchor,
                "ui_btn_crimson_cloth",
                "开 始 游 戏",
                new Vector2(0f, 334f),
                new Vector2(580f, 146f),
                48,
                new Color(1f, 0.95f, 0.80f),
                () =>
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.6f);
                    if (_lobbyStatusTxt != null)
                    {
                        _lobbyStatusTxt.text = "正在检票登上 404 次专列...";
                        _lobbyStatusTxt.color = new Color(1f, 0.88f, 0.48f);
                    }
                    MultiplayerManager.Instance.StartQuickMatch(_nickname);
                }
            );
            startBtn.name = "Btn_StartBoarding";

            var coopCreateBtn = CreateImageButton(
                _lobbyBottomAnchor,
                "ui_btn_green_cloth",
                "好友组队开房",
                new Vector2(-208f, 180f),
                new Vector2(392f, 106f),
                32,
                new Color(1f, 0.98f, 0.88f),
                () =>
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.55f);
                    if (_lobbyStatusTxt != null)
                    {
                        _lobbyStatusTxt.text = "正在创建私密好友专列包厢...";
                        _lobbyStatusTxt.color = new Color(0.55f, 1f, 0.72f);
                    }
                    MultiplayerManager.Instance.CreateFriendRoom(_nickname);
                }
            );
            coopCreateBtn.name = "Btn_LobbyCreateFriend";

            var coopJoinBtn = CreateImageButton(
                _lobbyBottomAnchor,
                "ui_btn_gray_cloth",
                "加入好友房间",
                new Vector2(208f, 180f),
                new Vector2(392f, 106f),
                32,
                new Color(0.96f, 0.98f, 1f),
                () =>
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.45f);
                    _enteredCode = "";
                    _keypadDigitsTxt.text = "_ _ _ _ _ _";
                    _keypadPopup.SetActive(true);
                    _keypadPopup.transform.SetAsLastSibling();
                }
            );
            coopJoinBtn.name = "Btn_LobbyJoinFriend";
            coopJoinBtn.GetComponent<Image>().color = new Color(0.62f, 0.84f, 1f, 1f);

            // 7. Ultra-Slim Translucent Broadcast & Server Switch Strip (zero bottom nav dock clutter!)
            var statusStrip = CreatePanel(_lobbyBottomAnchor, "LobbyStatusStrip", new Vector2(0f, 62f), new Vector2(1004f, 52f), new Color(0.05f, 0.07f, 0.09f, 0.78f));
            AddOutline(statusStrip, new Color(0.32f, 0.40f, 0.44f, 0.45f), 1.2f);
            _lobbyStatusTxt = CreateText(statusStrip.transform, "【专列播报】点击左上【补给商店】淘免费神装，好友组队可一键开房！", new Vector2(-148f, 0f), new Vector2(680f, 44f), 20, new Color(0.86f, 0.90f, 0.86f), TextAnchor.MiddleLeft);

            string curHost = MultiplayerManager.Instance != null ? MultiplayerManager.Instance.GetServerHost() : MultiplayerManager.DefaultLanHost;
            var srvBtn = CreateStyledButton(statusStrip.transform, $"服:{curHost}", new Vector2(350f, 0f), new Vector2(276f, 38f), new Color(0.11f, 0.17f, 0.21f, 0.92f), new Color(0.56f, 0.92f, 0.98f), 18, OpenFriendCoopPopover);
            AddOutline(srvBtn.gameObject, new Color(0.30f, 0.56f, 0.64f, 0.75f), 1.2f);
            _lobbyServerTxt = srvBtn.GetComponentInChildren<Text>();

            // Popups (Server Switcher + 6-Digit Room Keypad + Custom IP Keypad)
            BuildFriendCoopPopover();
            BuildLobbyKeypadPopup();
            BuildServerIpKeypadPopup();
            RefreshLobbyMetaHud();
        }

        private void OpenFriendCoopPopover()
        {
            if (_prepModal != null && _prepModal.activeSelf) _prepModal.SetActive(false);
            if (_shopModal != null && _shopModal.activeSelf) _shopModal.SetActive(false);
            if (_friendPopover != null)
            {
                _friendPopover.SetActive(true);
                _friendPopover.transform.SetAsLastSibling();
            }
        }

        private void BuildFriendCoopPopover()
        {
            _friendPopover = CreateFullPanel("FriendCoopPopover", new Color(0f, 0f, 0f, 0.72f), _lobbyScreen.transform);
            _friendPopover.AddComponent<Button>().onClick.AddListener(() => _friendPopover.SetActive(false));

            var panelGo = new GameObject("FriendParchment", typeof(RectTransform), typeof(Image), typeof(Button));
            panelGo.transform.SetParent(_friendPopover.transform, false);
            var prt = panelGo.GetComponent<RectTransform>();
            prt.anchoredPosition = Vector2.zero;
            prt.sizeDelta = new Vector2(880f, 780f);
            panelGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_panel_cool");

            var ribGo = new GameObject("HeaderRibbon", typeof(RectTransform), typeof(Image));
            ribGo.transform.SetParent(panelGo.transform, false);
            ribGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 355f);
            ribGo.GetComponent<RectTransform>().sizeDelta = new Vector2(560f, 134f);
            ribGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_ribbon_indigo");
            CreateText(ribGo.transform, "好友专列 · 联机", new Vector2(0f, 6f), new Vector2(420f, 54f), 38, new Color(0.98f, 0.95f, 0.88f), TextAnchor.MiddleCenter, true);

            CreateStyledButton(panelGo.transform, "X", new Vector2(364f, 326f), new Vector2(64f, 60f), new Color(0.24f, 0.16f, 0.16f, 0.94f), Color.white, 28, () => _friendPopover.SetActive(false));

            // Create Friend Room (vivid emerald green!)
            CreateImageButton(panelGo.transform, "ui_btn_green_cloth", "创建好友包厢房", new Vector2(0f, 168f), new Vector2(580f, 128f), 36, new Color(1f, 0.98f, 0.88f), () =>
            {
                _friendPopover.SetActive(false);
                if (_lobbyStatusTxt != null) _lobbyStatusTxt.text = "正在创建私密专列包厢...";
                MultiplayerManager.Instance.CreateFriendRoom(_nickname);
            });

            // Join Friend Room by 6-digit code
            var joinBtn = CreateImageButton(panelGo.transform, "ui_btn_crimson_cloth", "输入 6 位车次号同乘", new Vector2(0f, 12f), new Vector2(580f, 128f), 36, new Color(1f, 0.96f, 0.88f), () =>
            {
                _friendPopover.SetActive(false);
                _enteredCode = "";
                _keypadDigitsTxt.text = "_ _ _ _ _ _";
                _keypadPopup.SetActive(true);
            });
            joinBtn.GetComponent<Image>().color = new Color(0.76f, 0.86f, 1f, 1f);

            // LAN / Local Server Switch Strip on warm card
            var srvCard = new GameObject("SrvCard", typeof(RectTransform), typeof(Image));
            srvCard.transform.SetParent(panelGo.transform, false);
            srvCard.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -182f);
            srvCard.GetComponent<RectTransform>().sizeDelta = new Vector2(760f, 196f);
            srvCard.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_card_warm");

            CreateText(srvCard.transform, "联机服务器切换（端口 2567）", new Vector2(0f, 52f), new Vector2(680f, 40f), 25, new Color(0.18f, 0.14f, 0.11f), TextAnchor.MiddleCenter, true);
            CreateStyledButton(srvCard.transform, "同WiFi真机", new Vector2(-224f, -24f), new Vector2(204f, 64f), new Color(0.14f, 0.40f, 0.28f), new Color(0.86f, 1f, 0.90f), 23, () =>
            {
                ApplyServerHostFromUi(MultiplayerManager.DefaultLanHost);
                _friendPopover.SetActive(false);
            });
            CreateStyledButton(srvCard.transform, "本机模拟", new Vector2(0f, -24f), new Vector2(198f, 64f), new Color(0.18f, 0.28f, 0.38f), Color.white, 23, () =>
            {
                ApplyServerHostFromUi("127.0.0.1");
                _friendPopover.SetActive(false);
            });
            CreateStyledButton(srvCard.transform, "自定义IP", new Vector2(224f, -24f), new Vector2(198f, 64f), new Color(0.46f, 0.30f, 0.14f), new Color(1f, 0.92f, 0.60f), 23, () =>
            {
                _friendPopover.SetActive(false);
                _enteredIp = MultiplayerManager.Instance != null ? MultiplayerManager.Instance.GetServerHost() : MultiplayerManager.DefaultLanHost;
                _ipDigitsTxt.text = _enteredIp;
                _ipKeypadPopup.SetActive(true);
            });

            _friendPopover.SetActive(false);
        }

        private void BuildBottomNavDock(Transform parent, Image[] outHighlights, int defaultActiveIdx)
        {
            var dock = CreatePanel(parent, "BottomNavDock", new Vector2(0f, 94f), new Vector2(1080f, 188f), new Color(0.05f, 0.07f, 0.08f, 0.96f));
            var drt = dock.GetComponent<RectTransform>();
            drt.anchorMin = new Vector2(0.5f, 0f);
            drt.anchorMax = new Vector2(0.5f, 0f);
            drt.pivot = new Vector2(0.5f, 0.5f);
            drt.anchoredPosition = new Vector2(0f, 94f);
            _bottomNavDocks.Add(drt);

            // Solid obsidian skirt below dock so home-indicator safe-area padding on tall phones is completely seamless
            var skirt = CreatePanel(dock.transform, "SafeSkirt", new Vector2(0f, -150f), new Vector2(1080f, 120f), new Color(0.05f, 0.07f, 0.08f, 0.98f));
            skirt.GetComponent<Image>().raycastTarget = false;

            var topLine = CreatePanel(dock.transform, "BrassTrimLine", new Vector2(0f, 92f), new Vector2(1080f, 4f), new Color(0.42f, 0.36f, 0.26f, 0.78f));
            topLine.GetComponent<Image>().raycastTarget = false;

            string[] icons = { "ui_nav_shop", "ui_nav_role", "ui_nav_blueprint", "ui_nav_depart_seal", "ui_nav_friends" };
            string[] labels = { "补给站", "职业", "图纸", "发车", "好友" };

            for (int i = 0; i < 5; i++)
            {
                int idx = i;
                float x = -428f + i * 214f;
                var slotGo = new GameObject($"NavItem_{i}", typeof(RectTransform), typeof(Image), typeof(Button));
                slotGo.transform.SetParent(dock.transform, false);
                var srt = slotGo.GetComponent<RectTransform>();
                srt.anchoredPosition = new Vector2(x, 2f);
                srt.sizeDelta = new Vector2(196f, 168f);
                var slotImg = slotGo.GetComponent<Image>();
                slotImg.color = new Color(0f, 0f, 0f, 0f);

                // Warm glow halo behind active icon
                var glowGo = new GameObject("ActiveGlow", typeof(RectTransform), typeof(Image));
                glowGo.transform.SetParent(slotGo.transform, false);
                glowGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 18f);
                glowGo.GetComponent<RectTransform>().sizeDelta = new Vector2(148f, 148f);
                var gImg = glowGo.GetComponent<Image>();
                gImg.sprite = ResourceBank.GetRadialGlowSprite();
                gImg.color = idx == 3 ? new Color(0.95f, 0.24f, 0.20f, 0.62f) : new Color(0.96f, 0.76f, 0.34f, 0.50f);
                gImg.raycastTarget = false;
                if (outHighlights != null && i < outHighlights.Length) outHighlights[i] = gImg;

                var icGo = new GameObject("NavIcon", typeof(RectTransform), typeof(Image));
                icGo.transform.SetParent(slotGo.transform, false);
                icGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 18f);
                icGo.GetComponent<RectTransform>().sizeDelta = idx == 3 ? new Vector2(118f, 118f) : new Vector2(102f, 102f);
                var icImg = icGo.GetComponent<Image>();
                icImg.sprite = ResourceBank.GetSprite(icons[i]);
                icImg.preserveAspect = true;
                icImg.raycastTarget = false;

                var lbl = CreateText(slotGo.transform, labels[i], new Vector2(0f, -56f), new Vector2(170f, 36f), 25, new Color(0.92f, 0.88f, 0.76f), TextAnchor.MiddleCenter, true);
                AddTextShadow(lbl);

                var btn = slotGo.GetComponent<Button>();
                btn.targetGraphic = icImg;
                btn.onClick.AddListener(() =>
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.30f);
                    if (idx == 0) OpenBlackMarketModal(0);
                    else if (idx == 1) OpenLoadoutPrepModal(0);
                    else if (idx == 2) OpenLoadoutPrepModal(3);
                    else if (idx == 3)
                    {
                        CloseLoadoutPrepModal();
                        CloseBlackMarketModal();
                        if (_friendPopover != null) _friendPopover.SetActive(false);
                    }
                    else if (idx == 4)
                    {
                        OpenFriendCoopPopover();
                    }
                });
                slotGo.AddComponent<UiPressBounce>();
            }
            UpdateBottomNavHighlight(outHighlights, defaultActiveIdx);
        }

        private void UpdateBottomNavHighlight(Image[] highlights, int activeIdx)
        {
            if (highlights == null) return;
            for (int i = 0; i < highlights.Length; i++)
            {
                if (highlights[i] != null) highlights[i].gameObject.SetActive(i == activeIdx);
            }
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
                _lobbyRankTxt.text = $"{MetaSave.RankName} {FormatRankStars(MetaSave.D.rankStars)}";
            if (_lobbyTicketTxt != null)
                _lobbyTicketTxt.text = MetaSave.D.tickets.ToString();
            if (_lobbyHeroImg != null)
                _lobbyHeroImg.sprite = ResourceBank.GetSprite(GetRoleSpriteKey(MetaSave.D.preferredRole));
            if (_lobbyAvatarImg != null)
                _lobbyAvatarImg.sprite = ResourceBank.GetSprite(GetRoleSpriteKey(MetaSave.D.preferredRole));
            if (_lobbyStipendBtn != null && _lobbyStipendTxt != null)
            {
                bool canClaim = MetaSave.CanClaimDailyStipend;
                _lobbyStipendBtn.interactable = canClaim;
                _lobbyStipendBtn.GetComponent<Image>().color = canClaim
                    ? new Color(0.14f, 0.46f, 0.28f, 0.94f)
                    : new Color(0.18f, 0.20f, 0.22f, 0.78f);
                _lobbyStipendTxt.text = canClaim ? $"赏金+{MetaSave.DailyStipendTickets}" : "已领赏金";
            }
            if (_lobbyShopSubTxt != null)
                _lobbyShopSubTxt.text = $"携行 {MetaSave.D.activeOn.Count + MetaSave.D.passiveOn.Count}/{MetaSave.MaxActiveField + MetaSave.MaxPassiveField}";
            if (_lobbyVaultSubTxt != null)
                _lobbyVaultSubTxt.text = $"图纸 {MetaSave.D.unlockedBuildings.Count}/10";
            if (_lobbyLottoDot != null)
                _lobbyLottoDot.SetActive(MetaSave.LottoLeft > 0);
            UpdateBottomNavHighlight(_lobbyNavHighlights, 3);
        }

        private void ApplyServerHostFromUi(string host)
        {
            MultiplayerManager.Instance?.SetServerHost(host);
            if (_lobbyServerTxt != null) _lobbyServerTxt.text = $"服:{host}";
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
                            _roleDescTxt.text = $"【{role.name}】尚未解锁！请返回大厅【黑科技图纸库】花费 {cost} 荣誉票永久解锁。";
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
                        ? "今日补给携行：空（返回大厅逛【列车补给站】可免费领1件当日神装！）"
                        : $"今日补给携行 · 主动:[{(actNames.Count > 0 ? string.Join("、", actNames) : "无")}]  被动:[{(pasNames.Count > 0 ? string.Join("、", pasNames) : "无")}]";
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
        // SCREEN 3: FRAMELESS ATMOSPHERIC IN-GAME HUD (proto_02_ingame_hud)
        // ====================================================================
        private void BuildInGameHudScreen()
        {
            _inGameHudScreen = new GameObject("InGameHudScreen", typeof(RectTransform));
            _inGameHudScreen.transform.SetParent(_canvas.transform, false);
            StretchFull(_inGameHudScreen.GetComponent<RectTransform>());

            // Edge-anchored top & bottom safe containers so 9:16, 19.5:9, 20:9, and 21:9 phones NEVER clip or leave awkward gaps!
            _hudTopAnchor = CreateTopAnchor(_inGameHudScreen.transform, "HudTopAnchor");
            _hudBottomAnchor = CreateBottomAnchor(_inGameHudScreen.transform, "HudBottomAnchor");

            // ── 1. TOP ROW 1: PAUSE + RESOURCES + STAGE HEADER (Strictly left of WeChat GameClub/Capsule x <= +126!) ──
            var pauseBtn = CreateStyledButton(_hudTopAnchor, "||", new Vector2(-474f, -54f), new Vector2(70f, 70f), new Color(0.11f, 0.13f, 0.15f, 0.88f), new Color(0.95f, 0.90f, 0.78f), 27, () =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.25f);
                if (_pauseOverlayGo != null)
                {
                    _pauseOverlayGo.SetActive(!_pauseOverlayGo.activeSelf);
                    if (_pauseOverlayGo.activeSelf) _pauseOverlayGo.transform.SetAsLastSibling();
                }
            });
            pauseBtn.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
            AddOutline(pauseBtn.gameObject, new Color(0.70f, 0.58f, 0.36f, 0.85f), 2.2f);
            pauseBtn.gameObject.AddComponent<UiPressBounce>();

            // Gold counter group (pulses when arcing gold coins land!)
            var goldGroup = new GameObject("GoldGroup", typeof(RectTransform));
            goldGroup.transform.SetParent(_hudTopAnchor, false);
            _goldGroupRt = goldGroup.GetComponent<RectTransform>();
            _goldGroupRt.anchoredPosition = new Vector2(-346f, -36f);
            _goldGroupRt.sizeDelta = new Vector2(176f, 42f);

            var coinImg = new GameObject("CoinIcon", typeof(RectTransform), typeof(Image));
            coinImg.transform.SetParent(goldGroup.transform, false);
            coinImg.GetComponent<RectTransform>().anchoredPosition = new Vector2(-58f, 0f);
            coinImg.GetComponent<RectTransform>().sizeDelta = new Vector2(38f, 38f);
            var cImg = coinImg.GetComponent<Image>();
            cImg.sprite = ResourceBank.GetCoinSprite();
            cImg.raycastTarget = false;
            _goldTxt = CreateText(goldGroup.transform, "0", new Vector2(26f, 0f), new Vector2(126f, 42f), 31, new Color(1f, 0.88f, 0.42f), TextAnchor.MiddleLeft, true);
            AddTextShadow(_goldTxt);

            // Power counter (frameless)
            var boltImg = new GameObject("BoltIcon", typeof(RectTransform), typeof(Image));
            boltImg.transform.SetParent(_hudTopAnchor, false);
            boltImg.GetComponent<RectTransform>().anchoredPosition = new Vector2(-404f, -76f);
            boltImg.GetComponent<RectTransform>().sizeDelta = new Vector2(34f, 34f);
            var bImg = boltImg.GetComponent<Image>();
            bImg.sprite = ResourceBank.GetBoltSprite();
            bImg.raycastTarget = false;
            _powerTxt = CreateText(_hudTopAnchor, "0", new Vector2(-320f, -76f), new Vector2(126f, 40f), 28, new Color(0.50f, 0.92f, 0.98f), TextAnchor.MiddleLeft, true);
            AddTextShadow(_powerTxt);

            // Frameless Pass badge (only shown when > 0)
            _passPillGo = CreatePanel(_hudTopAnchor, "PassPill", new Vector2(-212f, -54f), new Vector2(118f, 32f), new Color(0.18f, 0.13f, 0.06f, 0.84f));
            AddOutline(_passPillGo, new Color(0.92f, 0.72f, 0.28f, 0.85f), 1.4f);
            _passBadgeTxt = CreateText(_passPillGo.transform, "金章×0", Vector2.zero, new Vector2(112f, 28f), 17, new Color(1f, 0.90f, 0.48f), TextAnchor.MiddleCenter, true);
            _passPillGo.SetActive(false);

            // Stage Header & Dawn Timer (shifted slightly left of WeChat GameClub + Capsule!)
            _hudPhaseTitleTxt = CreateText(_hudTopAnchor, "开局抢房", new Vector2(-24f, -34f), new Vector2(300f, 38f), 25, new Color(0.96f, 0.93f, 0.84f), TextAnchor.MiddleCenter, true);
            AddTextShadow(_hudPhaseTitleTxt);
            _hudDawnTimerTxt = CreateText(_hudTopAnchor, "03:30", new Vector2(-24f, -74f), new Vector2(200f, 42f), 34, Color.white, TextAnchor.MiddleCenter, true);
            AddTextShadow(_hudDawnTimerTxt);

            // ── 2. TOP ROW 2 (Strictly below WeChat Capsule): 6 LARGE TEAMMATE PORTRAITS + BLOOD-MIST ORB ──
            for (int i = 0; i < 6; i++)
            {
                int slotIdx = i;
                var frame = CreatePanel(_hudTopAnchor, $"HudSurv_{i}", new Vector2(-462f + i * 100f, -164f), new Vector2(86f, 86f), new Color(0.08f, 0.11f, 0.14f, 0.92f));
                _hudAvatarBgs[i] = frame.GetComponent<Image>();
                _hudAvatarOutlines[i] = AddOutline(frame, new Color(0.36f, 0.46f, 0.50f, 0.90f), 2.4f);

                var btn = frame.AddComponent<Button>();
                btn.targetGraphic = _hudAvatarBgs[i];
                btn.onClick.AddListener(() =>
                {
                    string pid = _hudSlotPlayerIds[slotIdx];
                    if (string.IsNullOrEmpty(pid)) return;
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.28f);
                    CloseModals();
                    QuarantineWorldController.Instance?.FocusCameraOnPlayer(pid);
                });
                frame.AddComponent<UiPressBounce>();

                var avGo = new GameObject("Img", typeof(RectTransform), typeof(Image));
                avGo.transform.SetParent(frame.transform, false);
                avGo.GetComponent<RectTransform>().sizeDelta = new Vector2(72f, 72f);
                _hudAvatarImgs[i] = avGo.GetComponent<Image>();
                _hudAvatarImgs[i].preserveAspect = true;
                _hudAvatarImgs[i].raycastTarget = false;

                var clawGo = new GameObject("DeadClaw", typeof(RectTransform), typeof(Image));
                clawGo.transform.SetParent(frame.transform, false);
                clawGo.GetComponent<RectTransform>().sizeDelta = new Vector2(76f, 76f);
                var clawImg = clawGo.GetComponent<Image>();
                clawImg.sprite = ResourceBank.GetSprite("fx_claw_slash");
                clawImg.raycastTarget = false;
                clawGo.SetActive(false);
                _hudDeadClaws[i] = clawGo;

                var tagBg = CreatePanel(frame.transform, "SlotTag", new Vector2(28f, -29f), new Vector2(28f, 24f), new Color(0.12f, 0.58f, 0.34f, 0.96f));
                tagBg.GetComponent<Image>().raycastTarget = false;
                _hudAvatarTagBgs[i] = tagBg;
                _hudAvatarTagTxts[i] = CreateText(tagBg.transform, "我", Vector2.zero, new Vector2(26f, 22f), 15, Color.white, TextAnchor.MiddleCenter, true);
                tagBg.SetActive(false);
            }

            // Glowing Blood-Mist Crystal Orb on right side of Row 2 (tapping toggles Win-Conditions & Quest panel!)
            var orbGo = new GameObject("BloodMistOrb", typeof(RectTransform), typeof(Image), typeof(Button));
            orbGo.transform.SetParent(_hudTopAnchor, false);
            _bloodOrbRt = orbGo.GetComponent<RectTransform>();
            _bloodOrbRt.anchoredPosition = new Vector2(270f, -164f);
            _bloodOrbRt.sizeDelta = new Vector2(102f, 102f);
            _bloodOrbImg = orbGo.GetComponent<Image>();
            _bloodOrbImg.sprite = ResourceBank.GetSprite("ui_blood_orb");
            _bloodOrbImg.preserveAspect = true;

            var orbBtn = orbGo.GetComponent<Button>();
            orbBtn.targetGraphic = _bloodOrbImg;
            orbBtn.onClick.AddListener(() =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.25f);
                if (_questOverlayGo != null)
                {
                    _questOverlayGo.SetActive(!_questOverlayGo.activeSelf);
                    if (_questOverlayGo.activeSelf) _questOverlayGo.transform.SetAsLastSibling();
                }
            });
            orbGo.AddComponent<UiPressBounce>();

            _hudTyrantLvlTxt = CreateText(orbGo.transform, "1", new Vector2(0f, 2f), new Vector2(84f, 54f), 42, new Color(1f, 0.96f, 0.88f), TextAnchor.MiddleCenter, true);
            AddTextShadow(_hudTyrantLvlTxt);

            _questOrbAlertDot = CreatePanel(orbGo.transform, "QuestAlertDot", new Vector2(36f, 36f), new Vector2(24f, 24f), new Color(0.24f, 0.96f, 0.50f));
            _questOrbAlertDot.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
            _questOrbAlertDot.GetComponent<Image>().raycastTarget = false;
            _questOrbAlertDot.SetActive(false);

            var orbLbl = CreateText(_hudTopAnchor, "危警等级", new Vector2(418f, -144f), new Vector2(166f, 32f), 22, new Color(0.95f, 0.90f, 0.80f), TextAnchor.MiddleLeft, true);
            AddTextShadow(orbLbl);
            _hudTyrantHpSubTxt = CreateText(_hudTopAnchor, "守卫 100%", new Vector2(418f, -180f), new Vector2(166f, 30f), 20, new Color(1f, 0.66f, 0.58f), TextAnchor.MiddleLeft, true);
            AddTextShadow(_hudTyrantHpSubTxt);

            // ── 3. ROW 3+: LEFT MINIMAP, CENTER WAVE SMOKE BANNER & RIGHT HEX SLOTS (Zero Overlaps!) ──
            BuildMinimapAndEdgeRadar();

            // Painted Crimson Smoke Wave Banner centered cleanly between Minimap (-332) and Right Hex Slots (+386)
            var smokeGo = new GameObject("PaintedSmokeBanner", typeof(RectTransform), typeof(Image));
            smokeGo.transform.SetParent(_hudTopAnchor, false);
            var smRt = smokeGo.GetComponent<RectTransform>();
            smRt.anchoredPosition = new Vector2(22f, -270f);
            smRt.sizeDelta = new Vector2(520f, 98f);
            _trainCycleBarBg = smokeGo.GetComponent<Image>();
            _trainCycleBarBg.sprite = ResourceBank.GetSprite("ui_smoke_wave_banner");
            _trainCycleBarBg.raycastTarget = false;
            _trainCycleBarTxt = CreateText(smokeGo.transform, "开局抢房 · 14", new Vector2(0f, 2f), new Vector2(440f, 64f), 26, new Color(1f, 0.96f, 0.88f), TextAnchor.MiddleCenter, true);
            AddTextShadow(_trainCycleBarTxt);

            // Non-Blocking Torn Parchment Toast Slip (Left Margin cleanly below Minimap!)
            _toastSlipGo = new GameObject("TornToastSlip", typeof(RectTransform), typeof(Image));
            _toastSlipGo.transform.SetParent(_hudTopAnchor, false);
            var tsRt = _toastSlipGo.GetComponent<RectTransform>();
            tsRt.anchoredPosition = new Vector2(-308f, -486f);
            tsRt.sizeDelta = new Vector2(392f, 104f);
            var tsImg = _toastSlipGo.GetComponent<Image>();
            tsImg.sprite = ResourceBank.GetSprite("ui_paper_card_warm");
            tsImg.raycastTarget = false;

            var tsIcGo = new GameObject("SlipIcon", typeof(RectTransform), typeof(Image));
            tsIcGo.transform.SetParent(_toastSlipGo.transform, false);
            tsIcGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(-108f, 0f);
            tsIcGo.GetComponent<RectTransform>().sizeDelta = new Vector2(56f, 56f);
            _toastSlipIcon = tsIcGo.GetComponent<Image>();
            _toastSlipIcon.preserveAspect = true;
            _toastSlipIcon.raycastTarget = false;

            _toastSlipTitle = CreateText(_toastSlipGo.transform, "", new Vector2(36f, 18f), new Vector2(224f, 34f), 20, new Color(0.16f, 0.11f, 0.08f), TextAnchor.MiddleLeft, true);
            _toastSlipSub = CreateText(_toastSlipGo.transform, "", new Vector2(36f, -18f), new Vector2(224f, 34f), 17, new Color(0.42f, 0.24f, 0.14f), TextAnchor.MiddleLeft, true);
            _toastSlipGo.SetActive(false);

            // Big Urgent Countdown (ROAMING or Final 6s Station Whistle Return!)
            _roamCountdownBigTxt = CreateText(_hudTopAnchor, "14", new Vector2(0f, -484f), new Vector2(360f, 136f), 108, new Color(0.98f, 0.24f, 0.22f), TextAnchor.MiddleCenter, true);
            AddTextShadow(_roamCountdownBigTxt);
            _roamCountdownSubTxt = CreateText(_hudTopAnchor, "快进空包厢锁门上床！", new Vector2(0f, -564f), new Vector2(560f, 44f), 27, new Color(1f, 0.90f, 0.46f), TextAnchor.MiddleCenter, true);
            AddTextShadow(_roamCountdownSubTxt);
            _roamCountdownSubTxt.gameObject.SetActive(false);

            // Center Painted Event Toast Banner (wide text box so announcements never orphan-wrap closing parentheses!)
            _centerBannerGo = new GameObject("CenterBanner", typeof(RectTransform), typeof(Image));
            _centerBannerGo.transform.SetParent(_hudTopAnchor, false);
            _centerBannerGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(22f, -372f);
            _centerBannerGo.GetComponent<RectTransform>().sizeDelta = new Vector2(740f, 104f);
            var cbImg = _centerBannerGo.GetComponent<Image>();
            cbImg.sprite = ResourceBank.GetSprite("ui_smoke_wave_banner");
            cbImg.color = new Color(0.95f, 0.92f, 0.92f, 0.96f);
            cbImg.raycastTarget = false;
            _centerBannerTxt = CreateText(_centerBannerGo.transform, "", Vector2.zero, new Vector2(644f, 76f), 21, new Color(1f, 0.95f, 0.84f), TextAnchor.MiddleCenter, true);
            AddTextShadow(_centerBannerTxt);
            _centerBannerGo.SetActive(false);

            // Live Teammate Camera Spectate Pill (tap to snap right back to self!)
            _spectateBannerGo = CreatePanel(_hudTopAnchor, "SpectateBanner", new Vector2(22f, -346f), new Vector2(580f, 48f), new Color(0.08f, 0.12f, 0.15f, 0.92f));
            AddOutline(_spectateBannerGo, new Color(1f, 0.84f, 0.32f, 0.95f), 2f);
            var specBtn = _spectateBannerGo.AddComponent<Button>();
            specBtn.targetGraphic = _spectateBannerGo.GetComponent<Image>();
            specBtn.onClick.AddListener(() =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.3f);
                QuarantineWorldController.Instance?.FocusCameraOnMyRoomOrSelf();
            });
            _spectateBannerTxt = CreateText(_spectateBannerGo.transform, "", Vector2.zero, new Vector2(556f, 42f), 19, new Color(1f, 0.93f, 0.62f), TextAnchor.MiddleCenter, true);
            _spectateBannerGo.SetActive(false);

            // Collapsible 3-Choice Win Condition & Quest Reward Popover (toggled via Blood Orb)
            _questOverlayGo = CreatePanel(_hudTopAnchor, "QuestOverlay", new Vector2(0f, -304f), new Vector2(780f, 118f), new Color(0.06f, 0.08f, 0.10f, 0.94f));
            AddOutline(_questOverlayGo, new Color(0.76f, 0.62f, 0.34f, 0.88f), 2f);
            _questBarTxt = CreateText(_questOverlayGo.transform, "胜法(3选1): 杀怪(血100%) | 熬黎明(3:30) | 车头拉闸(电箱0/2)", new Vector2(0f, 20f), new Vector2(740f, 52f), 21, new Color(0.96f, 0.92f, 0.78f), TextAnchor.MiddleCenter, true);
            _questStatusTxt = CreateText(_questOverlayGo.transform, "点击上方红雾水晶球可收起/展开目标面板", new Vector2(0f, -30f), new Vector2(720f, 32f), 17, new Color(0.68f, 0.78f, 0.80f), TextAnchor.MiddleCenter);
            _questClaimBtn = CreateStyledButton(_questOverlayGo.transform, "★ 领取局内任务奖", new Vector2(0f, -26f), new Vector2(260f, 44f), new Color(0.14f, 0.54f, 0.32f), new Color(1f, 0.96f, 0.78f), 21, () =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.6f);
                MultiplayerManager.Instance.SendClaimQuest();
            });
            AddOutline(_questClaimBtn.gameObject, new Color(0.55f, 1f, 0.75f), 1.8f);
            _questClaimBtn.gameObject.SetActive(false);
            _questOverlayGo.SetActive(false);

            // ── 4. RIGHT MARGIN SLIM HEXAGONAL ACTIVE ITEM SLOTS (Below Blood Orb & Danger Level!) ──
            for (int i = 0; i < 2; i++)
            {
                int slotIdx = i;
                var slotGo = new GameObject($"HexActiveSlot_{i}", typeof(RectTransform), typeof(Image), typeof(Button));
                slotGo.transform.SetParent(_hudTopAnchor, false);
                var hrt = slotGo.GetComponent<RectTransform>();
                hrt.anchoredPosition = new Vector2(444f, -300f - i * 156f);
                hrt.sizeDelta = new Vector2(112f, 112f);
                var hexImg = slotGo.GetComponent<Image>();
                hexImg.sprite = ResourceBank.GetSprite("ui_slot_hex");
                hexImg.preserveAspect = true;

                var aBtn = slotGo.GetComponent<Button>();
                aBtn.targetGraphic = hexImg;
                aBtn.onClick.AddListener(() =>
                {
                    string id = _shopActItemIds[slotIdx];
                    if (!string.IsNullOrEmpty(id))
                    {
                        AudioController.Instance?.PlaySfx("sfx_upgrade", 0.65f);
                        MultiplayerManager.Instance.SendUseShopItem(id);
                    }
                });
                slotGo.AddComponent<UiPressBounce>();

                var icGo = new GameObject("ItemIcon", typeof(RectTransform), typeof(Image));
                icGo.transform.SetParent(slotGo.transform, false);
                icGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 3f);
                icGo.GetComponent<RectTransform>().sizeDelta = new Vector2(66f, 66f);
                var icImg = icGo.GetComponent<Image>();
                icImg.preserveAspect = true;
                icImg.raycastTarget = false;
                _shopActIcons[i] = icImg;

                // Opaque dark-brass charge count pill inside bottom-right of hex (never collides with world props behind!)
                var cntPill = CreatePanel(slotGo.transform, "CountPill", new Vector2(34f, -32f), new Vector2(46f, 26f), new Color(0.06f, 0.08f, 0.11f, 0.96f));
                cntPill.GetComponent<Image>().raycastTarget = false;
                AddOutline(cntPill, new Color(0.84f, 0.68f, 0.34f, 0.95f), 1.6f);
                _shopActCountBgs[i] = cntPill.GetComponent<Image>();

                var cntLbl = CreateText(cntPill.transform, "×1", Vector2.zero, new Vector2(44f, 24f), 18, new Color(1f, 0.95f, 0.72f), TextAnchor.MiddleCenter, true);
                _shopActTxts[i] = cntLbl;

                // Short crisp item name caption below hex slot
                var nameLbl = CreateText(slotGo.transform, "道具", new Vector2(0f, -68f), new Vector2(126f, 28f), 18, new Color(0.95f, 0.92f, 0.82f), TextAnchor.MiddleCenter, true);
                AddTextShadow(nameLbl);
                _shopActNames[i] = nameLbl;

                _shopActBtns[i] = aBtn;
                slotGo.SetActive(false);
            }

            // Compact Right-Margin "回包厢" Camera Shortcut (when panning / overview)
            _hudReturnRoomBtn = CreateStyledButton(_hudTopAnchor, "回包厢", new Vector2(444f, -572f), new Vector2(112f, 46f), new Color(0.08f, 0.13f, 0.15f, 0.88f), new Color(0.88f, 0.94f, 0.88f), 21, () =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.25f);
                QuarantineWorldController.Instance?.FocusCameraOnMyRoomOrSelf();
            });
            AddOutline(_hudReturnRoomBtn.gameObject, new Color(0.45f, 0.64f, 0.62f, 0.78f), 1.6f);

            // ── 5. BOTTOM-ANCHORED THUMBSTICK, WALKING CONTEXT BUTTONS, BACKPACK & TANGIBLE SKILL OBJECTS ──
            _joystick = VirtualJoystick.Create(_hudBottomAnchor);

            _ctxDoorBtn = CreateImageButton(_hudBottomAnchor, "ui_btn_crimson_cloth", "锁  门", new Vector2(-248f, 495f), new Vector2(216f, 88f), 30, Color.white, () =>
            {
                MultiplayerManager.Instance.SendToggleDoor();
            });
            _ctxDoorBtnTxt = _ctxDoorBtn.GetComponentInChildren<Text>();

            _ctxBedBtn = CreateImageButton(_hudBottomAnchor, "ui_btn_green_cloth", "上铺装睡", new Vector2(248f, 495f), new Vector2(236f, 92f), 30, new Color(1f, 0.98f, 0.90f), () =>
            {
                MultiplayerManager.Instance.SendEnterBed();
            });

            _ctxInteractBtn = CreateImageButton(_hudBottomAnchor, "ui_btn_green_cloth", "拉下风挡", new Vector2(300f, 345f), new Vector2(280f, 98f), 27, new Color(1f, 0.96f, 0.72f), () =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.65f);
                MultiplayerManager.Instance.SendInteractWorld();
            });
            _ctxInteractBtnTxt = _ctxInteractBtn.GetComponentInChildren<Text>();
            _ctxInteractBtn.gameObject.SetActive(false);

            _ghostEarlyExitBtn = CreateImageButton(_hudBottomAnchor, "ui_btn_crimson_cloth", "提前结算退出", new Vector2(310f, 485f), new Vector2(256f, 82f), 24, new Color(1f, 0.90f, 0.76f), TriggerEarlyGhostSettlement);
            _ghostEarlyExitBtn.gameObject.SetActive(false);

            // Bottom-Left Frameless Weathered Leather Backpack ("行囊") — 34px safe left margin!
            var bagBtn = CreateObjectIconButton(_hudBottomAnchor, "ui_obj_backpack", "行囊", new Vector2(-434f, 134f), new Vector2(144f, 144f), 25, () =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.28f);
                if (_inGameBagOverlay != null)
                {
                    _inGameBagOverlay.SetActive(!_inGameBagOverlay.activeSelf);
                    if (_inGameBagOverlay.activeSelf) _inGameBagOverlay.transform.SetAsLastSibling();
                }
            });
            bagBtn.name = "Btn_LeatherBackpack";
            _bagBadgeGo = CreatePanel(bagBtn.transform, "BagCountDot", new Vector2(52f, 50f), new Vector2(38f, 38f), new Color(0.88f, 0.16f, 0.16f, 0.98f));
            _bagBadgeGo.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
            _bagBadgeGo.GetComponent<Image>().raycastTarget = false;
            AddOutline(_bagBadgeGo, new Color(1f, 0.92f, 0.78f, 0.9f), 1.6f);
            _bagBadgeTxt = CreateText(_bagBadgeGo.transform, "0", Vector2.zero, new Vector2(34f, 34f), 21, Color.white, TextAnchor.MiddleCenter, true);
            _bagBadgeGo.SetActive(false);

            // Bottom-Right Frameless Tangible Object Buttons (Talisman Seal + Walkie-Talkie + Rule Counterplay)
            _repairSkillBtn = CreateObjectIconButton(_hudBottomAnchor, "ui_obj_talisman_seal", "符纸封门", new Vector2(434f, 322f), new Vector2(122f, 142f), 24, () =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.5f);
                MultiplayerManager.Instance.SendRepairSkill();
            });
            _repairSkillBtn.name = "Btn_TalismanSeal";
            _talismanIconImg = _repairSkillBtn.GetComponent<Image>();
            _repairSkillTxt = _repairSkillBtn.GetComponentInChildren<Text>();

            _leaveBedBtn = CreateObjectIconButton(_hudBottomAnchor, "ui_obj_walkie", "下铺探索", new Vector2(434f, 134f), new Vector2(122f, 142f), 24, () =>
            {
                AudioController.Instance?.PlaySfx("sfx_door_slam", 0.5f);
                MultiplayerManager.Instance.SendLeaveBed();
            });
            _leaveBedBtn.name = "Btn_WalkieExplore";
            _walkieIconImg = _leaveBedBtn.GetComponent<Image>();
            _leaveBedTxt = _leaveBedBtn.GetComponentInChildren<Text>();

            _ruleActionBtn = CreateObjectIconButton(_hudBottomAnchor, "ui_obj_lamp_off", "熄灯装睡", new Vector2(434f, 502f), new Vector2(124f, 134f), 23, () =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.7f);
                MultiplayerManager.Instance.SendRuleAction();
            });
            _ruleActionBtn.name = "Btn_RuleCounterplay";
            _ruleIconImg = _ruleActionBtn.GetComponent<Image>();
            _ruleActionTxt = _ruleActionBtn.GetComponentInChildren<Text>();
            _ruleActionBtn.gameObject.SetActive(false);

            // 1v6 Human Conductor Skill Tray (bottom-anchored cleanly on bottom-right)
            _conductorSkillTray = new GameObject("ConductorSkillTray", typeof(RectTransform));
            _conductorSkillTray.transform.SetParent(_hudBottomAnchor, false);
            var ctRt = _conductorSkillTray.GetComponent<RectTransform>();
            ctRt.anchorMin = new Vector2(0.5f, 0f);
            ctRt.anchorMax = new Vector2(0.5f, 0f);
            ctRt.pivot = new Vector2(0.5f, 0f);
            ctRt.anchoredPosition = Vector2.zero;
            ctRt.sizeDelta = new Vector2(1080f, 0f);

            _bossSkill1Btn = CreateStyledButton(_conductorSkillTray.transform, "狂暴\n检票", new Vector2(426f, 154f), new Vector2(132f, 132f), new Color(0.52f, 0.1f, 0.12f, 0.95f), new Color(1f, 0.82f, 0.4f), 26, () => MultiplayerManager.Instance.SendBossSkill(1));
            _bossSkill1Btn.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
            _bossSkill1Txt = _bossSkill1Btn.GetComponentInChildren<Text>();

            _bossSkill2Btn = CreateStyledButton(_conductorSkillTray.transform, "断电\n咆哮", new Vector2(426f, 316f), new Vector2(132f, 132f), new Color(0.38f, 0.14f, 0.48f, 0.95f), new Color(0.85f, 0.78f, 1f), 26, () => MultiplayerManager.Instance.SendBossSkill(2));
            _bossSkill2Btn.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
            _bossSkill2Txt = _bossSkill2Btn.GetComponentInChildren<Text>();

            _bossSkill3Btn = CreateStyledButton(_conductorSkillTray.transform, "红雾\n瞬移", new Vector2(426f, 478f), new Vector2(132f, 132f), new Color(0.45f, 0.18f, 0.1f, 0.95f), new Color(1f, 0.65f, 0.55f), 26, () => MultiplayerManager.Instance.SendBossSkill(3));
            _bossSkill3Btn.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
            _bossSkill3Txt = _bossSkill3Btn.GetComponentInChildren<Text>();
            _conductorSkillTray.SetActive(false);

            // Build Tactical Bag Overlay & Pause Overlay
            BuildBuffDock();
            BuildPauseOverlay();
        }

        private void BuildPauseOverlay()
        {
            _pauseOverlayGo = CreateFullPanel("PauseOverlay", new Color(0f, 0f, 0f, 0.70f), _inGameHudScreen.transform);
            _pauseOverlayGo.AddComponent<Button>().onClick.AddListener(() => _pauseOverlayGo.SetActive(false));

            var sheet = new GameObject("PauseParchment", typeof(RectTransform), typeof(Image), typeof(Button));
            sheet.transform.SetParent(_pauseOverlayGo.transform, false);
            sheet.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            sheet.GetComponent<RectTransform>().sizeDelta = new Vector2(760f, 760f);
            sheet.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_panel_cool");

            var rib = new GameObject("PauseRib", typeof(RectTransform), typeof(Image));
            rib.transform.SetParent(sheet.transform, false);
            rib.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 344f);
            rib.GetComponent<RectTransform>().sizeDelta = new Vector2(490f, 128f);
            rib.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_ribbon_indigo");
            CreateText(rib.transform, "专列指挥菜单", new Vector2(0f, 4f), new Vector2(360f, 52f), 36, new Color(0.98f, 0.95f, 0.88f), TextAnchor.MiddleCenter, true);

            CreateImageButton(sheet.transform, "ui_btn_crimson_cloth", "继 续 乘 车", new Vector2(0f, 190f), new Vector2(460f, 102f), 32, Color.white, () => _pauseOverlayGo.SetActive(false));

            var b1 = CreateImageButton(sheet.transform, "ui_paper_card_warm", "查看 30秒 玩法守则", new Vector2(0f, 68f), new Vector2(540f, 88f), 27, new Color(0.16f, 0.12f, 0.09f), () =>
            {
                _pauseOverlayGo.SetActive(false);
                OpenHowToPlayModal();
            });
            b1.GetComponentInChildren<Shadow>().enabled = false;

            var b2 = CreateImageButton(sheet.transform, "ui_paper_card_warm", "切换全车全景视野", new Vector2(0f, -44f), new Vector2(540f, 88f), 27, new Color(0.16f, 0.12f, 0.09f), () =>
            {
                _pauseOverlayGo.SetActive(false);
                QuarantineWorldController.Instance?.ToggleFullMapOverview();
            });
            b2.GetComponentInChildren<Shadow>().enabled = false;

            var b3 = CreateImageButton(sheet.transform, "ui_paper_card_warm", "聚焦回到自己包厢", new Vector2(0f, -156f), new Vector2(540f, 88f), 27, new Color(0.16f, 0.12f, 0.09f), () =>
            {
                _pauseOverlayGo.SetActive(false);
                QuarantineWorldController.Instance?.FocusCameraOnMyRoomOrSelf();
            });
            b3.GetComponentInChildren<Shadow>().enabled = false;

            CreateStyledButton(sheet.transform, "退出本局返回大厅", new Vector2(0f, -278f), new Vector2(420f, 76f), new Color(0.32f, 0.12f, 0.12f, 0.95f), new Color(1f, 0.84f, 0.82f), 25, () =>
            {
                _pauseOverlayGo.SetActive(false);
                MultiplayerManager.Instance.LeaveRoom();
                QuarantineWorldController.Instance?.ClearWorld();
                ShowScreen("LOBBY");
            });

            _pauseOverlayGo.SetActive(false);
        }

        private void SyncInGameHud(StateSyncMsg state)
        {
            var mp = MultiplayerManager.Instance;
            var me = mp.GetSelfPlayer();

            // Precompute match win telemetry & whether Boss is currently banging MY door!
            int bossPct = state.tyrant != null ? Mathf.RoundToInt(100f * state.tyrant.hp / Mathf.Max(1, state.tyrant.maxHp)) : 100;
            int decryptedCnt = 0;
            if (state.bulkheads != null)
            {
                foreach (var b in state.bulkheads) if (b.decrypted) decryptedCnt++;
            }
            int alivePassCnt = 0;
            if (state.players != null)
            {
                foreach (var p in state.players) if (!p.isConductorPlayer && p.alive) alivePassCnt++;
            }

            bool bossHittingMyDoor = false;
            int myDoorPct = 100;
            if (me != null && me.alive && !me.isConductorPlayer && state.tyrant != null && state.rooms != null &&
                me.roomId >= 0 && me.roomId < state.rooms.Length && state.tyrant.targetRoomId == me.roomId)
            {
                var myRoomSt = state.rooms[me.roomId];
                myDoorPct = Mathf.RoundToInt(100f * myRoomSt.doorHp / Mathf.Max(1, myRoomSt.doorMaxHp));
                if (mp.MapData?.rooms != null && me.roomId < mp.MapData.rooms.Length)
                {
                    var rd = mp.MapData.rooms[me.roomId];
                    float dDoor = Vector2.Distance(new Vector2(state.tyrant.x, state.tyrant.y), new Vector2(rd.doorCol + 0.5f, rd.doorRow + 0.5f));
                    bossHittingMyDoor = dDoor <= 3.6f;
                }
            }

            // Top-Center Stage Title, Dawn Survival Timer & Painted Smoke Wave Banner
            float flash = Mathf.PingPong(Time.unscaledTime * 3.8f, 1f);
            string dawnShort = FormatMinSec(state.remainSec);
            if (_hudDawnTimerTxt != null) _hudDawnTimerTxt.text = dawnShort;

            if (state.phase == "ROAMING")
            {
                if (_hudPhaseTitleTxt != null) _hudPhaseTitleTxt.text = "发车前 · 抢占包厢";
                if (me != null && !me.inBed && !me.isConductorPlayer)
                {
                    _trainCycleBarBg.color = Color.Lerp(new Color(0.95f, 0.56f, 0.28f, 0.94f), new Color(1f, 0.72f, 0.34f, 0.98f), flash);
                    _trainCycleBarTxt.text = $"开局抢房 · {state.countdownSec}";
                }
                else
                {
                    _trainCycleBarBg.color = new Color(0.32f, 0.76f, 0.66f, 0.92f);
                    _trainCycleBarTxt.text = $"已锁门躺平 · {state.countdownSec}";
                }
            }
            else if (state.trainCycle == "STATION")
            {
                if (_hudPhaseTitleTxt != null) _hudPhaseTitleTxt.text = "安全靠站 · 搜刮期";
                if (state.cycleSec <= 6)
                {
                    _trainCycleBarBg.color = Color.Lerp(new Color(0.96f, 0.32f, 0.22f, 0.96f), new Color(1f, 0.52f, 0.24f, 1f), flash);
                    _trainCycleBarTxt.text = (me != null && me.inBed)
                        ? $"汽笛警报 · {state.cycleSec}（已安全）"
                        : $"汽笛警报 · {state.cycleSec} 快回包厢!";
                }
                else
                {
                    _trainCycleBarBg.color = new Color(0.24f, 0.80f, 0.54f, 0.92f);
                    if (me != null && me.isGhost)
                        _trainCycleBarTxt.text = $"安全靠站 · {state.cycleSec} 纸鹤护门";
                    else if (me != null && me.inBed)
                        _trainCycleBarTxt.text = $"安全靠站 · {state.cycleSec} 可下铺搜刮";
                    else
                        _trainCycleBarTxt.text = $"安全靠站 · {state.cycleSec} 搜刮中";
                }
            }
            else
            {
                // TUNNEL (Red-Mist Patrol)
                int stationNum = Mathf.Max(1, (state.elapsedSec / 45) + 1);
                if (_hudPhaseTitleTxt != null) _hudPhaseTitleTxt.text = $"第{stationNum}站 · 红雾查票";
                if (bossHittingMyDoor)
                {
                    _trainCycleBarBg.color = Color.Lerp(new Color(0.92f, 0.20f, 0.22f, 0.96f), new Color(1f, 0.36f, 0.30f, 1f), flash);
                    _trainCycleBarTxt.text = $"乘务长砸门 · 门血{myDoorPct}%!";
                }
                else if (me != null && me.isGhost)
                {
                    _trainCycleBarBg.color = new Color(0.32f, 0.68f, 0.88f, 0.92f);
                    _trainCycleBarTxt.text = $"灵能纸鹤 · 穿墙助战";
                }
                else if (me != null && me.isConductorPlayer)
                {
                    _trainCycleBarBg.color = new Color(0.96f, 0.26f, 0.28f, 0.96f);
                    _trainCycleBarTxt.text = $"红雾查票 · {state.cycleSec} 追捕中";
                }
                else if (me != null && me.alive && !me.inBed)
                {
                    _trainCycleBarBg.color = Color.Lerp(new Color(0.96f, 0.18f, 0.22f, 0.96f), new Color(1f, 0.42f, 0.32f, 1f), flash);
                    _trainCycleBarTxt.text = $"红雾危险 · {state.cycleSec} 速回包厢!";
                }
                else
                {
                    _trainCycleBarBg.color = new Color(0.96f, 0.88f, 0.88f, 0.94f);
                    _trainCycleBarTxt.text = $"红雾查票 · {state.cycleSec}";
                }
            }

            if (me != null)
            {
                _goldTxt.text = me.gold.ToString();
                _powerTxt.text = me.power.ToString();
                if (_passPillGo != null)
                {
                    _passPillGo.SetActive(me.hasPass > 0);
                    _passBadgeTxt.text = $"免检金章 ×{me.hasPass}";
                }

                // Collapsible 3-Choice Win Condition Tracker inside Blood Orb overlay
                string cabShort = state.headCabOpen ? $"拉闸{state.brakePct}%" : $"电箱{decryptedCnt}/2";
                bool showClaim = !me.isConductorPlayer && me.alive && me.questClaimable;
                _questClaimBtn.gameObject.SetActive(showClaim);
                if (_questStatusTxt != null) _questStatusTxt.gameObject.SetActive(!showClaim);
                if (_questOrbAlertDot != null) _questOrbAlertDot.SetActive(showClaim);

                if (me.isConductorPlayer)
                {
                    _questBarTxt.text = $"【乘务长目标】淘汰全部乘客即胜！ 黎明 {dawnShort} | 生还 {alivePassCnt}人";
                }
                else if (me.isGhost)
                {
                    _questBarTxt.text = $"【纸鹤助战】队友赢你就赢! 杀怪({bossPct}%) | 熬黎明({dawnShort}) | 拉闸({cabShort})";
                }
                else
                {
                    _questBarTxt.text = $"胜法(3选1): 杀怪({bossPct}%) | 熬黎明({dawnShort}) | 拉闸({cabShort})";
                }

                // Trigger Ghost Paper Crane Explanation Modal ONCE immediately on elimination!
                if (!_shownGhostModalThisMatch && me.isGhost && !me.alive)
                {
                    _shownGhostModalThisMatch = true;
                    CloseModals();
                    if (_chipModal != null) _chipModal.SetActive(false);
                    OpenGhostTransformModal(me.deathReason);
                }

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
                    _conductorSkillTray.SetActive(state.phase == "HUNTING");
                    _joystick.gameObject.SetActive(state.phase == "HUNTING");
                    _repairSkillBtn.gameObject.SetActive(false);
                    _leaveBedBtn.gameObject.SetActive(false);
                    _ruleActionBtn.gameObject.SetActive(false);
                    _ctxDoorBtn.gameObject.SetActive(false);
                    _ctxBedBtn.gameObject.SetActive(false);
                    _ctxInteractBtn.gameObject.SetActive(false);
                    if (_ghostEarlyExitBtn != null) _ghostEarlyExitBtn.gameObject.SetActive(false);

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
                    _ctxInteractBtnTxt.text = me.repairSkillCd > 0 ? $"护门冷却({me.repairSkillCd}s)" : "★灵鹤护门减速";
                    if (_ghostEarlyExitBtn != null) _ghostEarlyExitBtn.gameObject.SetActive(true);
                }
                else
                {
                    _conductorSkillTray.SetActive(false);
                    if (_ghostEarlyExitBtn != null) _ghostEarlyExitBtn.gameObject.SetActive(false);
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
                            if (_ruleIconImg != null)
                            {
                                _ruleIconImg.sprite = ResourceBank.GetSprite("ui_obj_golden_pass");
                                _ruleIconImg.color = Color.white;
                            }
                            _ruleActionTxt.text = "亮证反薅";
                            _ruleActionTxt.color = new Color(1f, 0.92f, 0.40f);
                        }
                        else
                        {
                            if (_ruleIconImg != null)
                            {
                                _ruleIconImg.sprite = ResourceBank.GetSprite("ui_obj_lamp_off");
                                _ruleIconImg.color = Color.white;
                            }
                            _ruleActionTxt.text = "熄灯装睡";
                            _ruleActionTxt.color = new Color(0.76f, 0.90f, 1f);
                        }
                    }

                    if (me.inBed && me.alive)
                    {
                        bool repReady = me.repairSkillCd <= 0;
                        _repairSkillTxt.text = repReady ? "符纸封门" : $"冷却 {me.repairSkillCd}s";
                        _repairSkillTxt.color = repReady ? new Color(1f, 0.94f, 0.72f) : new Color(0.66f, 0.68f, 0.72f);
                        _repairSkillBtn.interactable = repReady;
                        if (_talismanIconImg != null)
                        {
                            _talismanIconImg.color = repReady ? Color.white : new Color(0.55f, 0.56f, 0.60f, 0.68f);
                        }

                        bool isStation = state.trainCycle == "STATION";
                        if (_walkieIconImg != null)
                        {
                            _walkieIconImg.color = isStation
                                ? new Color(0.78f, 1f, 0.82f, 1f)
                                : new Color(0.62f, 0.64f, 0.68f, 0.72f);
                        }
                        _leaveBedTxt.text = isStation ? "下铺探索" : "红雾勿出";
                        _leaveBedTxt.color = isStation ? new Color(0.55f, 1f, 0.72f) : new Color(0.92f, 0.68f, 0.68f);
                        float lbScale = isStation ? (1.0f + 0.055f * Mathf.Sin(Time.unscaledTime * 6f)) : 1.0f;
                        _leaveBedBtn.transform.localScale = new Vector3(lbScale, lbScale, 1f);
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
                                    interactPrompt = "★ 拉下风挡闸门";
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

            bool showRoamCd = state.phase == "ROAMING" && state.countdownSec > 0;
            bool showWhistleCd = state.phase == "HUNTING" && state.trainCycle == "STATION" && state.cycleSec > 0 && state.cycleSec <= 6 &&
                                 me != null && me.alive && !me.inBed && !me.isConductorPlayer;
            _roamCountdownBigTxt.gameObject.SetActive(showRoamCd || showWhistleCd);
            if (_roamCountdownSubTxt != null) _roamCountdownSubTxt.gameObject.SetActive(showRoamCd || showWhistleCd);
            if (showRoamCd)
            {
                _roamCountdownBigTxt.text = state.countdownSec.ToString();
                _roamCountdownBigTxt.color = (me != null && me.inBed) ? new Color(0.45f, 0.95f, 0.72f) : new Color(0.98f, 0.20f, 0.20f);
                if (_roamCountdownSubTxt != null)
                {
                    _roamCountdownSubTxt.text = (me != null && me.inBed) ? "已锁门上床！准备抵御红雾" : "快进空包厢锁门上床！";
                }
            }
            else if (showWhistleCd)
            {
                _roamCountdownBigTxt.text = state.cycleSec.ToString();
                _roamCountdownBigTxt.color = new Color(1f, 0.38f, 0.16f);
                if (_roamCountdownSubTxt != null)
                {
                    _roamCountdownSubTxt.text = "汽笛警报！快回包厢锁门！";
                }
            }

            string followId = QuarantineWorldController.Instance != null ? QuarantineWorldController.Instance.CameraFollowPlayerId : "";
            PlayerStateDto spectatedPlayer = null;
            if (state.players != null)
            {
                for (int i = 0; i < 6; i++)
                {
                    if (i < state.players.Length)
                    {
                        var p = state.players[i];
                        _hudSlotPlayerIds[i] = p.id;
                        _hudAvatarImgs[i].enabled = true;
                        _hudAvatarImgs[i].sprite = ResourceBank.GetSprite(
                            p.isConductorPlayer ? "conductor_boss" : (p.isGhost ? "ghost_crane" : (p.avatarIdx == 0 ? "male_idle" : "female_idle"))
                        );
                        _hudAvatarImgs[i].color = p.alive ? Color.white : new Color(0.6f, 0.85f, 1f);
                        _hudDeadClaws[i].SetActive(!p.alive && !p.isGhost);

                        bool isMeSlot = p.id == mp.SelfPlayerId;
                        bool isWatching = !string.IsNullOrEmpty(followId) && p.id == followId;
                        if (isWatching) spectatedPlayer = p;

                        if (_hudAvatarOutlines[i] != null && _hudAvatarBgs[i] != null)
                        {
                            if (isWatching)
                            {
                                _hudAvatarOutlines[i].effectColor = new Color(1f, 0.86f, 0.28f, 1f);
                                _hudAvatarOutlines[i].effectDistance = new Vector2(3.2f, -3.2f);
                                _hudAvatarBgs[i].color = new Color(0.24f, 0.20f, 0.08f, 0.96f);
                            }
                            else if (isMeSlot && string.IsNullOrEmpty(followId))
                            {
                                _hudAvatarOutlines[i].effectColor = new Color(0.32f, 0.96f, 0.62f, 0.96f);
                                _hudAvatarOutlines[i].effectDistance = new Vector2(2.6f, -2.6f);
                                _hudAvatarBgs[i].color = new Color(0.08f, 0.20f, 0.16f, 0.94f);
                            }
                            else
                            {
                                _hudAvatarOutlines[i].effectColor = new Color(0.28f, 0.36f, 0.40f, 0.85f);
                                _hudAvatarOutlines[i].effectDistance = new Vector2(1.8f, -1.8f);
                                _hudAvatarBgs[i].color = new Color(0.10f, 0.14f, 0.16f, 0.90f);
                            }
                        }

                        if (_hudAvatarTagBgs[i] != null && _hudAvatarTagTxts[i] != null)
                        {
                            if (isWatching)
                            {
                                _hudAvatarTagBgs[i].SetActive(true);
                                _hudAvatarTagBgs[i].GetComponent<Image>().color = new Color(0.84f, 0.56f, 0.10f, 0.98f);
                                _hudAvatarTagTxts[i].text = "看";
                            }
                            else if (isMeSlot)
                            {
                                _hudAvatarTagBgs[i].SetActive(true);
                                _hudAvatarTagBgs[i].GetComponent<Image>().color = new Color(0.12f, 0.58f, 0.34f, 0.96f);
                                _hudAvatarTagTxts[i].text = "我";
                            }
                            else
                            {
                                _hudAvatarTagBgs[i].SetActive(false);
                            }
                        }
                    }
                    else
                    {
                        _hudSlotPlayerIds[i] = "";
                        if (_hudAvatarTagBgs[i] != null) _hudAvatarTagBgs[i].SetActive(false);
                    }
                }
            }

            if (_spectateBannerGo != null && _spectateBannerTxt != null)
            {
                bool showSpec = spectatedPlayer != null && spectatedPlayer.id != mp.SelfPlayerId;
                _spectateBannerGo.SetActive(showSpec);
                if (showSpec)
                {
                    string actDesc;
                    if (spectatedPlayer.isConductorPlayer)
                    {
                        actDesc = "扮演乘务长巡查中";
                    }
                    else if (spectatedPlayer.isGhost)
                    {
                        actDesc = "灵能纸鹤飞行助战中";
                    }
                    else if (!spectatedPlayer.alive)
                    {
                        actDesc = "已淘汰";
                    }
                    else if (spectatedPlayer.inBed)
                    {
                        string rName = (spectatedPlayer.roomId >= 0 && mp.MapData?.rooms != null && spectatedPlayer.roomId < mp.MapData.rooms.Length)
                            ? mp.MapData.rooms[spectatedPlayer.roomId].name
                            : "包厢内";
                        actDesc = $"{rName} 躺床发育中";
                    }
                    else
                    {
                        actDesc = state.trainCycle == "STATION" ? "靠站搜刮探索中" : "走廊移动中";
                    }
                    _spectateBannerTxt.text = $"正在看【{spectatedPlayer.name}】· {actDesc}  [点此回自己]";
                }
            }

            if (state.tyrant != null)
            {
                float pct = Mathf.RoundToInt(100f * state.tyrant.hp / Mathf.Max(1, state.tyrant.maxHp));
                _hudTyrantLvlTxt.text = state.tyrant.level.ToString();
                if (_hudTyrantHpSubTxt != null) _hudTyrantHpSubTxt.text = $"守卫 {pct}%";
                if (_bloodOrbRt != null && _bloodOrbImg != null)
                {
                    bool danger = state.phase == "HUNTING" && state.trainCycle == "TUNNEL";
                    float orbPulse = danger ? (1f + 0.045f * Mathf.Sin(Time.unscaledTime * (bossHittingMyDoor ? 9f : 4.2f))) : 1f;
                    _bloodOrbRt.localScale = new Vector3(orbPulse, orbPulse, 1f);
                    _bloodOrbImg.color = state.trainCycle == "STATION"
                        ? new Color(0.56f, 0.92f, 0.76f, 0.92f)
                        : Color.white;
                }
            }

            // Sync Right-Margin Hexagonal Black Market Active Item Slots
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
                    ? Color.white
                    : new Color(0.62f, 0.64f, 0.68f, 0.58f);
                if (spec != null)
                {
                    _shopActIcons[i].sprite = ResourceBank.GetSprite(spec.iconKey);
                    _shopActIcons[i].color = hasCharge ? Color.white : new Color(1f, 1f, 1f, 0.35f);
                    _shopActTxts[i].text = hasCharge ? $"×{dto.charges}" : "×0";
                    _shopActTxts[i].color = hasCharge ? new Color(1f, 0.95f, 0.72f) : new Color(0.55f, 0.58f, 0.62f);
                    if (_shopActCountBgs[i] != null)
                        _shopActCountBgs[i].color = hasCharge ? new Color(0.06f, 0.08f, 0.11f, 0.96f) : new Color(0.10f, 0.10f, 0.12f, 0.80f);
                    if (_shopActNames[i] != null)
                    {
                        _shopActNames[i].text = GetShortActiveItemName(spec);
                        _shopActNames[i].color = hasCharge ? new Color(0.95f, 0.92f, 0.82f) : new Color(0.55f, 0.58f, 0.62f);
                    }
                }
            }

            if (_hudReturnRoomBtn != null)
            {
                bool showRet = (!string.IsNullOrEmpty(followId) && followId != mp.SelfPlayerId) ||
                               (Camera.main != null && Camera.main.orthographicSize >= 13f);
                _hudReturnRoomBtn.gameObject.SetActive(showRet);
            }

            SyncMinimapAndEdgeRadar(state);
            SyncBuffDock(state, me);

            // Live real-time affordability refresh while Build or Upgrade modals stay open!
            if (me != null)
            {
                if (_buildModal != null && _buildModal.activeSelf &&
                    (me.gold != _lastBuildModalGold || me.power != _lastBuildModalPower))
                {
                    RefreshBuildModalItems();
                }
                if (_upgradeModal != null && _upgradeModal.activeSelf)
                {
                    RoomStateDto myRoom = (me.roomId >= 0 && state.rooms != null && me.roomId < state.rooms.Length)
                        ? state.rooms[me.roomId]
                        : null;
                    RefreshUpgradeModalAffordability(me, myRoom);
                }
            }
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
        // MODAL A: AGED TORN-PARCHMENT BUILD DRAWER (proto_03_build_drawer)
        // ====================================================================
        private void BuildBuildModal()
        {
            _buildModal = CreateFullPanel("BuildModal", new Color(0.01f, 0.02f, 0.03f, 0.60f), _inGameHudScreen.transform);
            var backdropBtn = _buildModal.AddComponent<Button>();
            backdropBtn.onClick.AddListener(CloseModals);

            // Hanging Bookmark Paper Tabs rendered BEHIND the main torn parchment sheet so they tuck naturally underneath!
            var tabsHolder = new GameObject("HangingBookmarkTabs", typeof(RectTransform));
            tabsHolder.transform.SetParent(_buildModal.transform, false);
            tabsHolder.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -490f);
            tabsHolder.GetComponent<RectTransform>().sizeDelta = new Vector2(920f, 220f);

            string[] tabIds = { "basic", "energy", "hitech", "blacktech", "blackmarket" };
            string[] tabNames = { "基\n础\n防\n卫", "能\n量\n制\n币", "符\n文\n装\n置", "专\n列\n黑\n科", "★\n今\n日\n限\n定" };
            for (int i = 0; i < tabIds.Length; i++)
            {
                string tid = tabIds[i];
                bool isBm = tid == "blackmarket";
                var tabGo = new GameObject($"BookmarkTab_{tid}", typeof(RectTransform), typeof(Image), typeof(Button));
                tabGo.transform.SetParent(tabsHolder.transform, false);
                var trt = tabGo.GetComponent<RectTransform>();
                trt.anchoredPosition = new Vector2(-336f + i * 168f, 12f);
                trt.sizeDelta = new Vector2(154f, 212f);

                var tImg = tabGo.GetComponent<Image>();
                tImg.sprite = ResourceBank.GetSprite("ui_tab_bookmark_idle");
                var tBtn = tabGo.GetComponent<Button>();
                tBtn.targetGraphic = tImg;
                tBtn.onClick.AddListener(() =>
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.28f);
                    _activeBuildTab = tid;
                    RefreshBuildModalItems();
                });
                tabGo.AddComponent<UiPressBounce>();

                var tTxt = CreateText(tabGo.transform, tabNames[i], new Vector2(0f, isBm ? 14f : 4f), new Vector2(124f, 168f), isBm ? 21 : 25, new Color(0.18f, 0.14f, 0.11f), TextAnchor.MiddleCenter, true);
                tTxt.lineSpacing = isBm ? 0.84f : 0.92f;

                if (isBm)
                {
                    _bmTabBadgeDot = CreatePanel(tabGo.transform, "BmDot", new Vector2(38f, -42f), new Vector2(22f, 22f), new Color(0.24f, 0.96f, 0.50f));
                    _bmTabBadgeDot.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
                    _bmTabBadgeDot.GetComponent<Image>().raycastTarget = false;
                    _bmTabBadgeDot.SetActive(false);
                }
                _tabBgMap[tid] = tImg;
                _tabTxtMap[tid] = tTxt;
                _tabRtMap[tid] = trt;
            }

            // Main Aged Cool-Gray Torn Parchment Sheet (ui_paper_panel_cool)
            var win = new GameObject("BuildWinParchment", typeof(RectTransform), typeof(Image), typeof(Button));
            win.transform.SetParent(_buildModal.transform, false);
            var wrt = win.GetComponent<RectTransform>();
            wrt.anchoredPosition = new Vector2(0f, 34f);
            wrt.sizeDelta = new Vector2(968f, 940f);
            var winImg = win.GetComponent<Image>();
            winImg.sprite = ResourceBank.GetSprite("ui_paper_panel_cool");
            winImg.color = new Color(0.96f, 0.95f, 0.92f, 1f);

            // Painted Dark Slate-Indigo Header Ribbon ("包厢改装") overlapping top edge
            var ribGo = new GameObject("BuildHeaderRibbon", typeof(RectTransform), typeof(Image));
            ribGo.transform.SetParent(win.transform, false);
            ribGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 444f);
            ribGo.GetComponent<RectTransform>().sizeDelta = new Vector2(616f, 150f);
            ribGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_ribbon_indigo");
            var hTxt = CreateText(ribGo.transform, "包 厢 改 装", new Vector2(0f, 6f), new Vector2(420f, 64f), 44, new Color(0.98f, 0.96f, 0.90f), TextAnchor.MiddleCenter, true);
            AddTextShadow(hTxt);

            // Hand-drawn close X neatly seated inside top-right corner
            var closeBtn = CreateStyledButton(win.transform, "X", new Vector2(384f, 394f), new Vector2(64f, 58f), new Color(0.20f, 0.22f, 0.26f, 0.92f), new Color(0.98f, 0.95f, 0.88f), 30, CloseModals);
            AddOutline(closeBtn.gameObject, new Color(0.10f, 0.10f, 0.12f, 0.9f), 2f);

            var listContainer = new GameObject("ListContainer", typeof(RectTransform));
            listContainer.transform.SetParent(win.transform, false);
            var lrt = listContainer.GetComponent<RectTransform>();
            lrt.anchoredPosition = new Vector2(0f, -20f);
            lrt.sizeDelta = new Vector2(880f, 770f);
            _buildListRoot = listContainer.transform;

            // Clean bottom close hint
            var closeHint = CreateText(_buildModal.transform, "点击空白处关闭", new Vector2(0f, -662f), new Vector2(420f, 40f), 24, new Color(0.86f, 0.88f, 0.84f, 0.82f), TextAnchor.MiddleCenter, true);
            AddTextShadow(closeHint);

            _buildModal.SetActive(false);
        }

        private void RefreshBuildModalItems()
        {
            var me = MultiplayerManager.Instance?.GetSelfPlayer();
            _lastBuildModalGold = me != null ? me.gold : -1;
            _lastBuildModalPower = me != null ? me.power : -1;
            bool hasBm = HasAnyBuildableBlackMarketItem(me);
            if (_bmTabBadgeDot != null) _bmTabBadgeDot.SetActive(hasBm);

            int idxTab = 0;
            foreach (var kv in _tabBgMap)
            {
                bool active = kv.Key == _activeBuildTab;
                kv.Value.sprite = ResourceBank.GetSprite(active ? "ui_tab_bookmark_active" : "ui_tab_bookmark_idle");
                kv.Value.color = active ? Color.white : new Color(0.90f, 0.92f, 0.94f, 0.95f);
                if (_tabTxtMap.TryGetValue(kv.Key, out Text tt))
                {
                    tt.color = active ? new Color(0.16f, 0.10f, 0.06f) : new Color(0.92f, 0.94f, 0.95f, 0.88f);
                }
                if (_tabRtMap.TryGetValue(kv.Key, out RectTransform rt))
                {
                    Vector2 ap = rt.anchoredPosition;
                    ap.y = active ? -8f : 16f;
                    rt.anchoredPosition = ap;
                }
                idxTab++;
            }

            foreach (Transform child in _buildListRoot) Destroy(child.gameObject);

            bool isBmTab = _activeBuildTab == "blackmarket";
            var filtered = new List<BuildingSpec>();
            foreach (var spec in GameCatalogClient.Buildings)
            {
                if (spec.category == _activeBuildTab) filtered.Add(spec);
            }

            if (isBmTab)
            {
                filtered.Sort((a, b) =>
                {
                    bool ua = me?.passiveItems != null && !string.IsNullOrEmpty(a.requiresPassiveItem) && System.Array.IndexOf(me.passiveItems, a.requiresPassiveItem) >= 0;
                    bool ub = me?.passiveItems != null && !string.IsNullOrEmpty(b.requiresPassiveItem) && System.Array.IndexOf(me.passiveItems, b.requiresPassiveItem) >= 0;
                    return ub.CompareTo(ua);
                });
            }

            float cardH = isBmTab ? 142f : 198f;
            float stride = isBmTab ? 148f : 210f;
            float startY = isBmTab ? 296f : 240f;

            int rowIdx = 0;
            foreach (var spec in filtered)
            {
                var lv1 = spec.levels[0];

                bool unlocked;
                string lockedBtnText;
                string lockedToast;
                if (isBmTab)
                {
                    unlocked = me?.passiveItems != null && !string.IsNullOrEmpty(spec.requiresPassiveItem) &&
                               System.Array.IndexOf(me.passiveItems, spec.requiresPassiveItem) >= 0;
                    var mSpec = MetaSave.GetItem(spec.requiresPassiveItem);
                    string reqName = mSpec != null ? mSpec.name : "补给神装";
                    lockedBtnText = "未携带";
                    lockedToast = $"【{spec.name}】为今日限定奇观！请回大厅3号补给站淘【{reqName}】携带入局解锁！";
                }
                else
                {
                    unlocked = MetaSave.IsBuildingUnlocked(spec.typeId);
                    var bpInfo = MetaSave.GetBlueprint(spec.typeId);
                    int bpPrice = bpInfo != null ? bpInfo.price : 99;
                    lockedBtnText = $"图纸{bpPrice}票";
                    lockedToast = $"【{spec.name}】需回大厅【图纸库】花费 {bpPrice} 荣誉票永久解锁！";
                }

                // Warm Hand-Drawn Torn Parchment Item Card (ui_paper_card_warm)
                var card = new GameObject($"Item_{spec.typeId}", typeof(RectTransform), typeof(Image));
                card.transform.SetParent(_buildListRoot, false);
                var crt = card.GetComponent<RectTransform>();
                crt.anchoredPosition = new Vector2(0f, startY - rowIdx * stride);
                crt.sizeDelta = new Vector2(864f, cardH);
                var cardImg = card.GetComponent<Image>();
                cardImg.sprite = ResourceBank.GetSprite("ui_paper_card_warm");
                cardImg.color = unlocked
                    ? (isBmTab ? new Color(1f, 0.96f, 0.84f, 1f) : new Color(0.98f, 0.96f, 0.90f, 1f))
                    : new Color(0.80f, 0.78f, 0.74f, 0.92f);

                // Place icon strictly INSIDE the warm parchment card's inner dark border (inner left = -309)
                float iconSz = isBmTab ? 84f : 104f;
                float iconX = isBmTab ? -250f : -242f;
                var spGo = new GameObject("Sp", typeof(RectTransform), typeof(Image));
                spGo.transform.SetParent(card.transform, false);
                spGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(iconX, 0f);
                spGo.GetComponent<RectTransform>().sizeDelta = new Vector2(iconSz, iconSz);
                var spImg = spGo.GetComponent<Image>();
                spImg.sprite = ResourceBank.GetSprite(spec.spriteKey);
                spImg.preserveAspect = true;
                spImg.raycastTarget = false;
                if (!unlocked) spImg.color = new Color(0.50f, 0.48f, 0.46f, 0.72f);

                string nameTag = isBmTab
                    ? (unlocked ? spec.name : $"[未带]{spec.name}")
                    : (unlocked ? spec.name : $"[未解锁]{spec.name}");
                Color inkDark = new Color(0.15f, 0.11f, 0.09f);
                Color inkMid = new Color(0.30f, 0.24f, 0.19f);

                // Terracotta/Emerald highlight pill for stat summary (matches proto_03!)
                Color pillCol = isBmTab
                    ? (unlocked ? new Color(0.68f, 0.40f, 0.14f, 0.92f) : new Color(0.42f, 0.36f, 0.32f, 0.82f))
                    : (unlocked ? new Color(0.18f, 0.46f, 0.34f, 0.92f) : new Color(0.42f, 0.36f, 0.32f, 0.82f));

                if (isBmTab)
                {
                    CreateText(card.transform, nameTag, new Vector2(-24f, 38f), new Vector2(344f, 34f), 25, inkDark, TextAnchor.MiddleLeft, true);
                    var statPill = CreatePanel(card.transform, "StatPill", new Vector2(-52f, 4f), new Vector2(288f, 28f), pillCol);
                    CreateText(statPill.transform, lv1.statSummary, Vector2.zero, new Vector2(276f, 26f), 17, new Color(1f, 0.96f, 0.86f), TextAnchor.MiddleCenter, true);
                    CreateText(card.transform, spec.desc, new Vector2(-24f, -34f), new Vector2(344f, 38f), 16, inkMid, TextAnchor.MiddleLeft);
                }
                else
                {
                    CreateText(card.transform, nameTag, new Vector2(-14f, 50f), new Vector2(324f, 40f), 30, inkDark, TextAnchor.MiddleLeft, true);
                    var statPill = CreatePanel(card.transform, "StatPill", new Vector2(-36f, 4f), new Vector2(280f, 34f), pillCol);
                    CreateText(statPill.transform, lv1.statSummary, Vector2.zero, new Vector2(268f, 30f), 19, new Color(1f, 0.96f, 0.88f), TextAnchor.MiddleCenter, true);
                    CreateText(card.transform, spec.desc, new Vector2(-14f, -46f), new Vector2(324f, 54f), 18, inkMid, TextAnchor.MiddleLeft);
                }

                int curG = me != null ? me.gold : 0;
                int curP = me != null ? me.power : 0;
                bool canAfford = unlocked && me != null && curG >= lv1.costGold && curP >= lv1.costPower;

                string btnSprite = canAfford ? "ui_btn_green_cloth" : "ui_btn_gray_cloth";
                Color btnTxtCol = canAfford
                    ? new Color(1f, 0.99f, 0.88f)
                    : (!unlocked ? new Color(0.76f, 0.74f, 0.72f) : new Color(0.84f, 0.86f, 0.88f));

                string buildType = spec.typeId;
                string buildName = spec.name;
                string buildSprite = spec.spriteKey;
                string buildSummary = lv1.statSummary;
                string capToast = lockedToast;
                bool capCanAfford = canAfford;
                int capCostG = lv1.costGold;
                int capCostP = lv1.costPower;
                var buyBtn = CreateImageButton(
                    card.transform,
                    btnSprite,
                    "",
                    new Vector2(264f, 0f),
                    new Vector2(204f, isBmTab ? 80f : 90f),
                    24,
                    btnTxtCol,
                    () =>
                    {
                        if (!unlocked)
                        {
                            ShowToastBanner(capToast);
                            return;
                        }
                        if (!capCanAfford)
                        {
                            var liveMe = MultiplayerManager.Instance?.GetSelfPlayer();
                            int lg = liveMe != null ? liveMe.gold : 0;
                            int lp = liveMe != null ? liveMe.power : 0;
                            if (lg < capCostG || lp < capCostP)
                            {
                                string lack = (lg < capCostG && lp < capCostP)
                                    ? $"还差 {capCostG - lg} 金币、{capCostP - lp} 电力"
                                    : (lg < capCostG ? $"还差 {capCostG - lg} 金币" : $"还差 {capCostP - lp} 电力");
                                ShowToastBanner($"资源不足：{lack}，稍等片刻即可建造【{buildName}】！");
                                return;
                            }
                        }
                        AudioController.Instance?.PlaySfx("sfx_upgrade", 0.65f);
                        MultiplayerManager.Instance.SendBuild(_selectedCol, _selectedRow, buildType);
                        if (buildType.StartsWith("bm_"))
                        {
                            ShowTornToastSlip(buildSprite, $"{buildName} Lv.1", buildSummary);
                        }
                        CloseModals();
                    }
                );
                buyBtn.GetComponent<Image>().color = !unlocked
                    ? new Color(0.84f, 0.82f, 0.80f, 0.92f)
                    : Color.white;
                var buyCostVis = AttachCostVisual(buyBtn);
                if (!unlocked)
                {
                    SetCostVisualText(buyCostVis, lockedBtnText, 22, new Color(0.76f, 0.74f, 0.72f));
                }
                else
                {
                    SetCostVisualCurrency(buyCostVis, lv1.costGold, lv1.costPower, canAfford);
                }
                rowIdx++;
            }
        }

        // ====================================================================
        // MODAL B: TORN-PARCHMENT UPGRADE / DEMOLISH CARD
        // ====================================================================
        private void BuildUpgradeModal()
        {
            _upgradeModal = CreateFullPanel("UpgradeModal", new Color(0.01f, 0.02f, 0.03f, 0.58f), _inGameHudScreen.transform);
            _upgradeModal.AddComponent<Button>().onClick.AddListener(CloseModals);

            var win = new GameObject("UpgWinParchment", typeof(RectTransform), typeof(Image), typeof(Button));
            win.transform.SetParent(_upgradeModal.transform, false);
            win.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 36f);
            win.GetComponent<RectTransform>().sizeDelta = new Vector2(912f, 580f);
            win.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_panel_cool");

            var ribGo = new GameObject("UpgRib", typeof(RectTransform), typeof(Image));
            ribGo.transform.SetParent(win.transform, false);
            ribGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 266f);
            ribGo.GetComponent<RectTransform>().sizeDelta = new Vector2(540f, 136f);
            ribGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_ribbon_indigo");
            _upgTitleHeader = CreateText(ribGo.transform, "改 造 升 级", new Vector2(0f, 6f), new Vector2(360f, 56f), 40, new Color(0.98f, 0.96f, 0.88f), TextAnchor.MiddleCenter, true);
            AddTextShadow(_upgTitleHeader);

            CreateStyledButton(win.transform, "X", new Vector2(392f, 232f), new Vector2(64f, 58f), new Color(0.20f, 0.22f, 0.26f, 0.92f), Color.white, 28, CloseModals);

            var mainRow = new GameObject("MainRow", typeof(RectTransform), typeof(Image));
            mainRow.transform.SetParent(win.transform, false);
            mainRow.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 64f);
            mainRow.GetComponent<RectTransform>().sizeDelta = new Vector2(856f, 216f);
            mainRow.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_card_warm");

            // Left Icon strictly INSIDE inner parchment frame (inner border at x = -308)
            var spGo = new GameObject("UpgSp", typeof(RectTransform), typeof(Image));
            spGo.transform.SetParent(mainRow.transform, false);
            spGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(-242f, 0f);
            spGo.GetComponent<RectTransform>().sizeDelta = new Vector2(110f, 110f);
            _upgIconImg = spGo.GetComponent<Image>();
            _upgIconImg.preserveAspect = true;
            _upgIconImg.raycastTarget = false;

            // Prominent Bold Item Name at top of middle column (matching BuildModal hierarchy!)
            _upgNameTxt = CreateText(mainRow.transform, "绒布软卧铺", new Vector2(-4f, 50f), new Vector2(340f, 44f), 32, new Color(0.12f, 0.08f, 0.06f), TextAnchor.MiddleLeft, true);

            // Colored Stat Summary Pill directly below item name
            var statPillGo = CreatePanel(mainRow.transform, "UpgStatPill", new Vector2(-28f, 2f), new Vector2(292f, 34f), new Color(0.16f, 0.46f, 0.34f, 0.94f));
            statPillGo.GetComponent<Image>().raycastTarget = false;
            _upgStatPillBg = statPillGo.GetComponent<Image>();
            _upgDescTxt = CreateText(statPillGo.transform, "生产: 4金币/s", Vector2.zero, new Vector2(280f, 30f), 20, new Color(1f, 0.96f, 0.88f), TextAnchor.MiddleCenter, true);

            // Crisp single-line description / prereq below stat pill
            _upgReqTxt = CreateText(mainRow.transform, "", new Vector2(-4f, -46f), new Vector2(340f, 40f), 17, new Color(0.32f, 0.24f, 0.18f), TextAnchor.MiddleLeft);

            // Compact Icon + Number Upgrade Button (Emerald Green when affordable, Opaque Stone Gray when not!)
            _upgConfirmBtn = CreateImageButton(mainRow.transform, "ui_btn_green_cloth", "", new Vector2(288f, 0f), new Vector2(214f, 94f), 26, new Color(1f, 0.99f, 0.88f), OnUpgradeConfirmed);
            var upgColors = _upgConfirmBtn.colors;
            upgColors.disabledColor = new Color(0.92f, 0.92f, 0.92f, 1f);
            _upgConfirmBtn.colors = upgColors;
            _upgConfirmBtnImg = _upgConfirmBtn.GetComponent<Image>();
            _upgConfirmBtnTxt = _upgConfirmBtn.GetComponentInChildren<Text>();
            _upgConfirmCost = AttachCostVisual(_upgConfirmBtn);

            _upgDemolishRow = new GameObject("DemolishRow", typeof(RectTransform), typeof(Image));
            _upgDemolishRow.transform.SetParent(win.transform, false);
            _upgDemolishRow.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -154f);
            _upgDemolishRow.GetComponent<RectTransform>().sizeDelta = new Vector2(856f, 146f);
            _upgDemolishRow.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_card_warm");
            _upgDemolishRow.GetComponent<Image>().color = new Color(0.92f, 0.88f, 0.84f, 0.96f);

            // Strictly inside left inner border (-290 > -308) with zero border-line overlap!
            CreateText(_upgDemolishRow.transform, "回收装置", new Vector2(-212f, 0f), new Vector2(156f, 52f), 28, new Color(0.56f, 0.16f, 0.14f), TextAnchor.MiddleLeft, true);
            CreateText(_upgDemolishRow.transform, "拆除装置，返还 50% 金币", new Vector2(20f, 0f), new Vector2(296f, 52f), 21, new Color(0.28f, 0.22f, 0.18f), TextAnchor.MiddleLeft);
            _upgDemolishBtn = CreateImageButton(_upgDemolishRow.transform, "ui_btn_crimson_cloth", "", new Vector2(288f, 0f), new Vector2(214f, 84f), 26, new Color(1f, 0.94f, 0.86f), () =>
            {
                AudioController.Instance?.PlaySfx("sfx_door_slam", 0.45f);
                MultiplayerManager.Instance.SendSellStructure(_selectedCol, _selectedRow);
                CloseModals();
            });
            _upgDemolishTxt = _upgDemolishBtn.GetComponentInChildren<Text>();
            _upgDemolishCost = AttachCostVisual(_upgDemolishBtn);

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
                _upgReqTxt.color = new Color(0.14f, 0.48f, 0.24f);
                _upgReadonly = true;
                _upgReadonlyLabel = "MAX";
                _upgReqDoorLvl = 0;
                RefreshUpgradeModalAffordability(me, room);
                return;
            }

            var nxt = GameCatalogClient.BedLevels[bed.level];
            _upgNameTxt.text = nxt.name;
            _upgDescTxt.text = nxt.statSummary;
            _upgReqDoorLvl = nxt.reqDoorLevel;
            bool doorOk = nxt.reqDoorLevel <= 0 || room.doorLevel >= nxt.reqDoorLevel;
            _upgReqTxt.text = nxt.reqDoorLevel > 0 ? $"前置: 包厢门 Lv.{nxt.reqDoorLevel}" : "无前置需求";
            _upgReqTxt.color = doorOk ? new Color(0.14f, 0.48f, 0.24f) : new Color(0.72f, 0.16f, 0.14f);
            _upgReadonly = false;
            _upgPrereqOk = doorOk;
            _upgCostGold = nxt.costGold;
            _upgCostPower = nxt.costPower;
            RefreshUpgradeModalAffordability(me, room);
        }

        private void OpenUpgradeModalForDoor(RoomStateDto room, PlayerStateDto me)
        {
            _buildModal.SetActive(false);
            _upgradeModal.SetActive(true);
            _upgDemolishRow.SetActive(false);
            _upgTargetKind = "door";
            _upgReqDoorLvl = 0;
            var bp = MultiplayerManager.Instance.MapData.rooms[room.roomId];
            QuarantineWorldController.Instance?.SetSelectedTileHighlight(bp.doorCol, bp.doorRow, true);

            int previewDoorLvl = Mathf.Clamp(room.doorLevel >= GameCatalogClient.DoorLevels.Length ? room.doorLevel : room.doorLevel + 1, 1, GameCatalogClient.DoorLevels.Length);
            _upgIconImg.sprite = ResourceBank.GetSprite(GameCatalogClient.GetDoorSpriteKey(previewDoorLvl));
            if (room.doorLevel >= GameCatalogClient.DoorLevels.Length)
            {
                _upgNameTxt.text = "已满级";
                _upgDescTxt.text = $"当前血量: {room.doorHp}/{room.doorMaxHp}";
                _upgReqTxt.text = "";
                _upgReadonly = true;
                _upgReadonlyLabel = "MAX";
                RefreshUpgradeModalAffordability(me, room);
                return;
            }

            var nxt = GameCatalogClient.DoorLevels[room.doorLevel];
            _upgNameTxt.text = nxt.name;
            _upgDescTxt.text = nxt.statSummary;
            _upgReqTxt.text = bp.isDualSuite ? $"包厢特质：{bp.traitLabel}（室友可共同加固）" : $"包厢特质：{bp.traitLabel}";
            _upgReqTxt.color = new Color(0.18f, 0.36f, 0.48f);
            _upgReadonly = false;
            _upgPrereqOk = true;
            _upgCostGold = nxt.costGold;
            _upgCostPower = nxt.costPower;
            RefreshUpgradeModalAffordability(me, room);
        }

        private void OpenUpgradeModalForStructure(StructureStateDto st, PlayerStateDto me)
        {
            _buildModal.SetActive(false);
            _upgradeModal.SetActive(true);
            _selectedCol = st.col;
            _selectedRow = st.row;
            _upgTargetKind = "structure";
            _upgReqDoorLvl = 0;
            QuarantineWorldController.Instance?.SetSelectedTileHighlight(st.col, st.row, true);

            var spec = GameCatalogClient.GetSpec(st.typeId);
            bool isMine = st.ownerId == me.id;
            _upgDemolishRow.SetActive(isMine);
            int refund = Mathf.Max(4, Mathf.FloorToInt(spec.levels[0].costGold * 0.5f * st.level));
            SetCostVisualRefund(_upgDemolishCost, refund);

            int previewStLvl = (!isMine || st.level >= spec.levels.Length) ? st.level : st.level + 1;
            _upgIconImg.sprite = ResourceBank.GetSprite(GameCatalogClient.GetStructureSpriteKey(st.typeId, previewStLvl));
            _upgIconImg.preserveAspect = true;
            if (!isMine)
            {
                var curr = spec.levels[Mathf.Min(spec.levels.Length - 1, st.level - 1)];
                _upgNameTxt.text = curr.name;
                _upgDescTxt.text = curr.statSummary;
                _upgReqTxt.text = "同厢室友建造的装置";
                _upgReqTxt.color = new Color(0.18f, 0.36f, 0.48f);
                _upgReadonly = true;
                _upgReadonlyLabel = "室友所属";
                RefreshUpgradeModalAffordability(me, null);
                return;
            }

            string cdSuffix = (st.typeId == "bm_paper_altar" && st.altarCd > 0) ? $"（充能中:{st.altarCd}s）" : "";
            if (st.level >= spec.levels.Length)
            {
                var curr = spec.levels[spec.levels.Length - 1];
                _upgNameTxt.text = curr.name;
                _upgDescTxt.text = curr.statSummary;
                _upgReqTxt.text = "已升至最高阶形态" + cdSuffix;
                _upgReqTxt.color = new Color(0.14f, 0.48f, 0.24f);
                _upgReadonly = true;
                _upgReadonlyLabel = "MAX";
                RefreshUpgradeModalAffordability(me, null);
                return;
            }

            var nxt = spec.levels[st.level];
            _upgNameTxt.text = nxt.name;
            _upgDescTxt.text = nxt.statSummary;
            _upgReqTxt.text = spec.desc + cdSuffix;
            _upgReqTxt.color = new Color(0.28f, 0.22f, 0.18f);
            _upgReadonly = false;
            _upgPrereqOk = true;
            _upgCostGold = nxt.costGold;
            _upgCostPower = nxt.costPower;
            RefreshUpgradeModalAffordability(me, null);
        }

        private void RefreshUpgradeModalAffordability(PlayerStateDto me, RoomStateDto room)
        {
            if (_upgConfirmBtn == null || _upgConfirmBtnImg == null) return;

            if (_upgReadonly)
            {
                _upgConfirmBtnImg.sprite = ResourceBank.GetSprite("ui_btn_gray_cloth");
                _upgConfirmBtnImg.color = new Color(0.86f, 0.86f, 0.86f, 0.92f);
                SetCostVisualText(_upgConfirmCost, _upgReadonlyLabel, 25, new Color(0.80f, 0.82f, 0.84f));
                _upgConfirmBtn.interactable = false;
                return;
            }

            if (_upgTargetKind == "bed" && _upgReqDoorLvl > 0 && room != null)
            {
                _upgPrereqOk = room.doorLevel >= _upgReqDoorLvl;
                _upgReqTxt.color = _upgPrereqOk ? new Color(0.14f, 0.48f, 0.24f) : new Color(0.72f, 0.16f, 0.14f);
            }

            if (!_upgPrereqOk)
            {
                _upgConfirmBtnImg.sprite = ResourceBank.GetSprite("ui_btn_gray_cloth");
                _upgConfirmBtnImg.color = Color.white;
                SetCostVisualText(_upgConfirmCost, $"需门Lv.{_upgReqDoorLvl}", 23, new Color(0.96f, 0.78f, 0.72f));
                _upgConfirmBtn.interactable = false;
                return;
            }

            int curG = me != null ? me.gold : 0;
            int curP = me != null ? me.power : 0;
            bool canAfford = me != null && curG >= _upgCostGold && curP >= _upgCostPower;
            if (canAfford)
            {
                _upgConfirmBtnImg.sprite = ResourceBank.GetSprite("ui_btn_green_cloth");
                _upgConfirmBtnImg.color = Color.white;
                SetCostVisualCurrency(_upgConfirmCost, _upgCostGold, _upgCostPower, true);
                _upgConfirmBtn.interactable = true;
            }
            else
            {
                _upgConfirmBtnImg.sprite = ResourceBank.GetSprite("ui_btn_gray_cloth");
                _upgConfirmBtnImg.color = Color.white;
                SetCostVisualCurrency(_upgConfirmCost, _upgCostGold, _upgCostPower, false);
                _upgConfirmBtn.interactable = false;
            }
        }

        private CostBtnWidgets AttachCostVisual(Button btn)
        {
            var w = new CostBtnWidgets();
            w.labelTxt = btn.GetComponentInChildren<Text>();

            var row = new GameObject("CostRow", typeof(RectTransform));
            row.transform.SetParent(btn.transform, false);
            var rrt = row.GetComponent<RectTransform>();
            rrt.anchoredPosition = Vector2.zero;
            rrt.sizeDelta = new Vector2(204f, 54f);
            w.rowGo = row;

            var cIcGo = new GameObject("CoinIc", typeof(RectTransform), typeof(Image));
            cIcGo.transform.SetParent(row.transform, false);
            w.coinImg = cIcGo.GetComponent<Image>();
            w.coinImg.sprite = ResourceBank.GetCoinSprite();
            w.coinImg.preserveAspect = true;
            w.coinImg.raycastTarget = false;

            w.coinTxt = CreateText(row.transform, "0", Vector2.zero, new Vector2(96f, 46f), 32, new Color(1f, 0.99f, 0.88f), TextAnchor.MiddleLeft, true);
            AddTextShadow(w.coinTxt);

            var bIcGo = new GameObject("BoltIc", typeof(RectTransform), typeof(Image));
            bIcGo.transform.SetParent(row.transform, false);
            w.boltImg = bIcGo.GetComponent<Image>();
            w.boltImg.sprite = ResourceBank.GetBoltSprite();
            w.boltImg.preserveAspect = true;
            w.boltImg.raycastTarget = false;

            w.boltTxt = CreateText(row.transform, "0", Vector2.zero, new Vector2(88f, 46f), 28, new Color(0.76f, 0.96f, 1f), TextAnchor.MiddleLeft, true);
            AddTextShadow(w.boltTxt);

            row.SetActive(false);
            return w;
        }

        private void SetCostVisualText(CostBtnWidgets w, string label, int fontSize, Color col)
        {
            if (w.rowGo != null) w.rowGo.SetActive(false);
            if (w.labelTxt != null)
            {
                w.labelTxt.gameObject.SetActive(true);
                w.labelTxt.text = label;
                w.labelTxt.fontSize = fontSize;
                w.labelTxt.color = col;
            }
        }

        private void SetCostVisualCurrency(CostBtnWidgets w, int costGold, int costPower, bool affordable)
        {
            if (w.labelTxt != null) w.labelTxt.gameObject.SetActive(false);
            if (w.rowGo == null) return;
            w.rowGo.SetActive(true);

            bool hasG = costGold > 0;
            bool hasP = costPower > 0;
            if (!hasG && !hasP) hasG = true;

            Color numCol = affordable ? new Color(1f, 0.99f, 0.88f) : new Color(0.84f, 0.86f, 0.88f);
            Color icCol = affordable ? Color.white : new Color(0.74f, 0.76f, 0.78f, 0.92f);

            w.coinImg.gameObject.SetActive(hasG);
            w.coinTxt.gameObject.SetActive(hasG);
            w.boltImg.gameObject.SetActive(hasP);
            w.boltTxt.gameObject.SetActive(hasP);

            if (hasG && hasP)
            {
                string gs = costGold.ToString();
                string ps = costPower.ToString();
                float icSz = 26f, gap = 4f, midGap = 14f;
                float gw = Mathf.Max(28f, gs.Length * 15f);
                float pw = Mathf.Max(28f, ps.Length * 15f);
                float totalW = icSz + gap + gw + midGap + icSz + gap + pw;
                float x = -totalW * 0.5f;

                w.coinImg.rectTransform.sizeDelta = new Vector2(icSz, icSz);
                w.coinImg.rectTransform.anchoredPosition = new Vector2(x + icSz * 0.5f, 0f);
                w.coinImg.color = icCol;
                x += icSz + gap;

                w.coinTxt.text = gs;
                w.coinTxt.fontSize = 24;
                w.coinTxt.color = numCol;
                w.coinTxt.rectTransform.sizeDelta = new Vector2(gw + 8f, 40f);
                w.coinTxt.rectTransform.anchoredPosition = new Vector2(x + (gw + 8f) * 0.5f, 0f);
                x += gw + midGap;

                w.boltImg.rectTransform.sizeDelta = new Vector2(icSz, icSz);
                w.boltImg.rectTransform.anchoredPosition = new Vector2(x + icSz * 0.5f, 0f);
                w.boltImg.color = icCol;
                x += icSz + gap;

                w.boltTxt.text = ps;
                w.boltTxt.fontSize = 24;
                w.boltTxt.color = affordable ? new Color(0.82f, 0.97f, 1f) : numCol;
                w.boltTxt.rectTransform.sizeDelta = new Vector2(pw + 8f, 40f);
                w.boltTxt.rectTransform.anchoredPosition = new Vector2(x + (pw + 8f) * 0.5f, 0f);
            }
            else if (hasG)
            {
                string gs = costGold.ToString();
                float icSz = 36f, gap = 8f;
                float gw = Mathf.Max(36f, gs.Length * 21f);
                float totalW = icSz + gap + gw;
                float x = -totalW * 0.5f;

                w.coinImg.rectTransform.sizeDelta = new Vector2(icSz, icSz);
                w.coinImg.rectTransform.anchoredPosition = new Vector2(x + icSz * 0.5f, 0f);
                w.coinImg.color = icCol;
                x += icSz + gap;

                w.coinTxt.text = gs;
                w.coinTxt.fontSize = 33;
                w.coinTxt.color = numCol;
                w.coinTxt.rectTransform.sizeDelta = new Vector2(gw + 12f, 48f);
                w.coinTxt.rectTransform.anchoredPosition = new Vector2(x + (gw + 12f) * 0.5f, 0f);
            }
            else
            {
                string ps = costPower.ToString();
                float icSz = 36f, gap = 8f;
                float pw = Mathf.Max(36f, ps.Length * 21f);
                float totalW = icSz + gap + pw;
                float x = -totalW * 0.5f;

                w.boltImg.rectTransform.sizeDelta = new Vector2(icSz, icSz);
                w.boltImg.rectTransform.anchoredPosition = new Vector2(x + icSz * 0.5f, 0f);
                w.boltImg.color = icCol;
                x += icSz + gap;

                w.boltTxt.text = ps;
                w.boltTxt.fontSize = 33;
                w.boltTxt.color = affordable ? new Color(0.82f, 0.97f, 1f) : numCol;
                w.boltTxt.rectTransform.sizeDelta = new Vector2(pw + 12f, 48f);
                w.boltTxt.rectTransform.anchoredPosition = new Vector2(x + (pw + 12f) * 0.5f, 0f);
            }
        }

        private void SetCostVisualRefund(CostBtnWidgets w, int refundGold)
        {
            if (w.labelTxt != null) w.labelTxt.gameObject.SetActive(false);
            if (w.rowGo == null) return;
            w.rowGo.SetActive(true);
            w.boltImg.gameObject.SetActive(false);
            w.boltTxt.gameObject.SetActive(false);
            w.coinImg.gameObject.SetActive(true);
            w.coinTxt.gameObject.SetActive(true);

            string rs = "+" + refundGold;
            float icSz = 32f, gap = 7f;
            float rw = Mathf.Max(46f, rs.Length * 20f);
            float totalW = icSz + gap + rw;
            float x = -totalW * 0.5f;

            w.coinImg.rectTransform.sizeDelta = new Vector2(icSz, icSz);
            w.coinImg.rectTransform.anchoredPosition = new Vector2(x + icSz * 0.5f, 0f);
            w.coinImg.color = Color.white;
            x += icSz + gap;

            w.coinTxt.text = rs;
            w.coinTxt.fontSize = 31;
            w.coinTxt.color = new Color(1f, 0.95f, 0.80f);
            w.coinTxt.rectTransform.sizeDelta = new Vector2(rw + 10f, 44f);
            w.coinTxt.rectTransform.anchoredPosition = new Vector2(x + (rw + 10f) * 0.5f, 0f);
        }

        private string GetShortActiveItemName(MarketItemSpec spec)
        {
            if (spec == null) return "";
            switch (spec.id)
            {
                case "act_decoy_lamp": return "诱饵灯";
                case "act_cinnabar": return "护盾包";
                case "act_lockpick": return "开箱器";
                case "act_brake_ring": return "制动环";
                case "act_fake_pass": return "通行证";
                case "act_gate_key": return "闸门钥";
                default: return spec.name.Length > 4 ? spec.name.Substring(0, 4) : spec.name;
            }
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
        // SCREEN 4: TORN-PARCHMENT END RESULT MODAL
        // ====================================================================
        private void BuildResultScreen()
        {
            _resultScreen = CreateFullPanel("ResultScreen", new Color(0.02f, 0.03f, 0.04f, 0.86f));

            var sheet = new GameObject("ResultParchment", typeof(RectTransform), typeof(Image));
            sheet.transform.SetParent(_resultScreen.transform, false);
            sheet.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -20f);
            sheet.GetComponent<RectTransform>().sizeDelta = new Vector2(960f, 1340f);
            sheet.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_panel_cool");

            var ribGo = new GameObject("ResultRib", typeof(RectTransform), typeof(Image));
            ribGo.transform.SetParent(sheet.transform, false);
            ribGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 646f);
            ribGo.GetComponent<RectTransform>().sizeDelta = new Vector2(680f, 162f);
            ribGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_ribbon_indigo");
            _resultTitleTxt = CreateText(ribGo.transform, "专列破局到站", new Vector2(0f, 6f), new Vector2(560f, 74f), 44, new Color(1f, 0.90f, 0.48f), TextAnchor.MiddleCenter, true);
            AddTextShadow(_resultTitleTxt);

            var clawImg = new GameObject("ClawDecal", typeof(RectTransform), typeof(Image));
            clawImg.transform.SetParent(sheet.transform, false);
            clawImg.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 446f);
            clawImg.GetComponent<RectTransform>().sizeDelta = new Vector2(188f, 188f);
            var clImg = clawImg.GetComponent<Image>();
            clImg.sprite = ResourceBank.GetSprite("conductor_boss");
            clImg.preserveAspect = true;

            var reasonBox = new GameObject("ReasonCard", typeof(RectTransform), typeof(Image));
            reasonBox.transform.SetParent(sheet.transform, false);
            reasonBox.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 260f);
            reasonBox.GetComponent<RectTransform>().sizeDelta = new Vector2(846f, 138f);
            reasonBox.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_card_warm");
            _resultSubTxt = CreateText(reasonBox.transform, "", Vector2.zero, new Vector2(786f, 114f), 25, new Color(0.16f, 0.12f, 0.09f), TextAnchor.MiddleCenter, true);
            _resultSubTxt.lineSpacing = 1.18f;

            var statsBox = new GameObject("ResultStatsCard", typeof(RectTransform), typeof(Image));
            statsBox.transform.SetParent(sheet.transform, false);
            statsBox.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 122f);
            statsBox.GetComponent<RectTransform>().sizeDelta = new Vector2(846f, 94f);
            statsBox.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_card_warm");
            _resultStatsTxt = CreateText(statsBox.transform, "本局战报：用时 0:00  |  对怪伤害 0  |  生还 0/6人", Vector2.zero, new Vector2(790f, 74f), 23, new Color(0.16f, 0.34f, 0.40f), TextAnchor.MiddleCenter, true);

            var rewardBox = new GameObject("RewardCard", typeof(RectTransform), typeof(Image));
            rewardBox.transform.SetParent(sheet.transform, false);
            rewardBox.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -14f);
            rewardBox.GetComponent<RectTransform>().sizeDelta = new Vector2(846f, 136f);
            rewardBox.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_card_warm");
            rewardBox.GetComponent<Image>().color = new Color(1f, 0.96f, 0.82f, 1f);
            _resultRewardTxt = CreateText(rewardBox.transform, "本局结算：+0 荣誉票", Vector2.zero, new Vector2(790f, 112f), 26, new Color(0.54f, 0.24f, 0.08f), TextAnchor.MiddleCenter, true);

            var shopCtaBtn = CreateImageButton(sheet.transform, "ui_btn_crimson_cloth", "★ 逛 3 号车补给站（已刷新新货！）", new Vector2(0f, -196f), new Vector2(670f, 124f), 30, new Color(1f, 0.96f, 0.78f), () =>
            {
                MultiplayerManager.Instance.LeaveRoom();
                QuarantineWorldController.Instance?.ClearWorld();
                ShowScreen("LOBBY");
                OpenBlackMarketModal(0);
            });
            shopCtaBtn.GetComponent<Image>().color = new Color(1f, 0.86f, 0.56f, 1f);

            CreateImageButton(sheet.transform, "ui_btn_green_cloth", "继续乘车（再来一局）", new Vector2(0f, -342f), new Vector2(640f, 118f), 32, Color.white, () =>
            {
                MultiplayerManager.Instance.LeaveRoom();
                QuarantineWorldController.Instance?.ClearWorld();
                MultiplayerManager.Instance.StartQuickMatch(_nickname);
            });

            CreateStyledButton(sheet.transform, "返回站台大厅", new Vector2(0f, -482f), new Vector2(520f, 84f), new Color(0.18f, 0.22f, 0.26f, 0.94f), new Color(0.92f, 0.94f, 0.90f), 28, () =>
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

        private Shadow AddTextShadow(Text txt)
        {
            if (txt == null) return null;
            var sh = txt.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.88f);
            sh.effectDistance = new Vector2(2f, -2f);
            return sh;
        }

        private Button CreateImageButton(Transform parent, string spriteKey, string label, Vector2 pos, Vector2 size, int fontSize, Color txtCol, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject("ImgBtn_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.sprite = ResourceBank.GetSprite(spriteKey);
            img.color = Color.white;
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);
            go.AddComponent<UiPressBounce>();

            var txt = CreateText(go.transform, label, Vector2.zero, size - new Vector2(36f, 16f), fontSize, txtCol, TextAnchor.MiddleCenter, true);
            AddTextShadow(txt);
            return btn;
        }

        private Button CreateObjectIconButton(Transform parent, string spriteKey, string caption, Vector2 pos, Vector2 iconSize, int fontSize, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject("ObjBtn_" + caption, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = iconSize;
            var img = go.GetComponent<Image>();
            img.sprite = ResourceBank.GetSprite(spriteKey);
            img.preserveAspect = true;
            img.color = Color.white;

            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);
            go.AddComponent<UiPressBounce>();

            var lbl = CreateText(go.transform, caption, new Vector2(0f, -(iconSize.y * 0.5f + 18f)), new Vector2(Mathf.Max(iconSize.x + 56f, 150f), 38f), fontSize, new Color(0.96f, 0.93f, 0.84f), TextAnchor.MiddleCenter, true);
            AddTextShadow(lbl);
            return btn;
        }

        // ====================================================================
        // SCHEME A: TRAIN TOPOLOGY MINIMAP + SONAR + SCREEN-EDGE RADAR
        // ====================================================================
        private void BuildMinimapAndEdgeRadar()
        {
            // 1. Subtle 4-edge crimson danger border strips (edge-stretched so they hug physical edges on every tall aspect ratio!)
            for (int i = 0; i < 4; i++)
            {
                var bGo = new GameObject($"DangerBorder_{i}", typeof(RectTransform), typeof(Image));
                bGo.transform.SetParent(_inGameHudScreen.transform, false);
                var brt = bGo.GetComponent<RectTransform>();
                if (i == 0) { brt.anchorMin = new Vector2(0f, 1f); brt.anchorMax = new Vector2(1f, 1f); brt.pivot = new Vector2(0.5f, 1f); brt.sizeDelta = new Vector2(0f, 16f); }
                else if (i == 1) { brt.anchorMin = new Vector2(0f, 0f); brt.anchorMax = new Vector2(1f, 0f); brt.pivot = new Vector2(0.5f, 0f); brt.sizeDelta = new Vector2(0f, 16f); }
                else if (i == 2) { brt.anchorMin = new Vector2(0f, 0f); brt.anchorMax = new Vector2(0f, 1f); brt.pivot = new Vector2(0f, 0.5f); brt.sizeDelta = new Vector2(16f, 0f); }
                else { brt.anchorMin = new Vector2(1f, 0f); brt.anchorMax = new Vector2(1f, 1f); brt.pivot = new Vector2(1f, 0.5f); brt.sizeDelta = new Vector2(16f, 0f); }
                brt.anchoredPosition = Vector2.zero;
                _dangerScreenBorders[i] = bGo.GetComponent<Image>();
                _dangerScreenBorders[i].color = new Color(0.95f, 0.12f, 0.16f, 0f);
                _dangerScreenBorders[i].raycastTarget = false;
                bGo.SetActive(false);
            }

            // 2. Top-Left Compact Translucent Train Minimap (Tucked neatly below the 6 large Top-Row Teammate Portraits!)
            var toggleBtn = CreateStyledButton(
                _hudTopAnchor,
                "雷达 [收]",
                new Vector2(-460f, -236f),
                new Vector2(96f, 28f),
                new Color(0.05f, 0.08f, 0.10f, 0.80f),
                new Color(0.84f, 0.92f, 0.92f),
                15,
                () =>
                {
                    _minimapCollapsed = !_minimapCollapsed;
                    if (_minimapBody != null) _minimapBody.SetActive(!_minimapCollapsed);
                    if (_minimapToggleTxt != null)
                        _minimapToggleTxt.text = _minimapCollapsed ? "雷达 [展]" : "雷达 [收]";
                }
            );
            AddOutline(toggleBtn.gameObject, new Color(0.32f, 0.48f, 0.52f, 0.72f), 1.2f);
            _minimapToggleTxt = toggleBtn.GetComponentInChildren<Text>();

            var overviewMiniBtn = CreateStyledButton(
                _hudTopAnchor,
                "全图",
                new Vector2(-368f, -236f),
                new Vector2(72f, 28f),
                new Color(0.08f, 0.14f, 0.17f, 0.84f),
                new Color(0.68f, 0.94f, 0.96f),
                15,
                () => QuarantineWorldController.Instance?.ToggleFullMapOverview()
            );
            AddOutline(overviewMiniBtn.gameObject, new Color(0.32f, 0.52f, 0.58f, 0.72f), 1.2f);

            _minimapBody = CreatePanel(_hudTopAnchor, "MinimapBody", new Vector2(-420f, -334f), new Vector2(176f, 156f), new Color(0.04f, 0.07f, 0.09f, 0.78f));
            AddOutline(_minimapBody, new Color(0.36f, 0.48f, 0.52f, 0.72f), 1.4f);

            // Carriage spine labels along the left margin (1车 / 2车 / 3车)
            CreateText(_minimapBody.transform, "1车", new Vector2(-75f, 52f), new Vector2(28f, 20f), 12, new Color(0.88f, 0.80f, 0.58f, 0.88f), TextAnchor.MiddleCenter, true);
            CreateText(_minimapBody.transform, "2车", new Vector2(-75f, 0f), new Vector2(28f, 20f), 12, new Color(0.62f, 0.86f, 0.90f, 0.88f), TextAnchor.MiddleCenter, true);
            CreateText(_minimapBody.transform, "3车", new Vector2(-75f, -52f), new Vector2(28f, 20f), 12, new Color(0.86f, 0.58f, 0.60f, 0.88f), TextAnchor.MiddleCenter, true);

            // 138 x 146 Compact Train Map Viewport
            GameObject vpGo = new GameObject("MapViewport", typeof(RectTransform), typeof(RawImage), typeof(Button));
            vpGo.transform.SetParent(_minimapBody.transform, false);
            _minimapViewport = vpGo.GetComponent<RectTransform>();
            _minimapViewport.anchoredPosition = new Vector2(14f, 0f);
            _minimapViewport.sizeDelta = new Vector2(138f, 146f);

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
                        QuarantineWorldController.Instance?.ClearCameraFollow();
                        Camera.main.transform.position = new Vector3(wx, wy, -10f);
                        if (Camera.main.orthographicSize >= 14f) Camera.main.orthographicSize = 6.5f;
                    }
                }
            });

            // Legend micro-footer hidden in compact mode for sleek reference look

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

                // Crimson border pulse when walking dangerously close (< 9.5m) OR when Boss is attacking MY room door!
                bool bossAtMyDoor = me.roomId >= 0 && state.tyrant.targetRoomId == me.roomId && dist <= 5.5f;
                bool showDangerBorder = (outWalking && dist <= 9.5f) || bossAtMyDoor;
                float borderAlpha = showDangerBorder
                    ? (bossAtMyDoor ? (0.30f + 0.32f * pulse) : Mathf.Clamp01((9.5f - dist) / 6.5f) * (0.22f + 0.25f * pulse))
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

        // ====================================================================
        // TACTICAL LEATHER BACKPACK OVERLAY (Replaces cluttered left BuffDock!)
        // ====================================================================
        private void BuildBuffDock()
        {
            _inGameBagOverlay = CreateFullPanel("InGameBagOverlay", new Color(0.01f, 0.02f, 0.03f, 0.68f), _inGameHudScreen.transform);
            _inGameBagOverlay.AddComponent<Button>().onClick.AddListener(() => _inGameBagOverlay.SetActive(false));

            var bagSheet = new GameObject("BagParchment", typeof(RectTransform), typeof(Image), typeof(Button));
            bagSheet.transform.SetParent(_inGameBagOverlay.transform, false);
            bagSheet.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -24f);
            bagSheet.GetComponent<RectTransform>().sizeDelta = new Vector2(910f, 820f);
            bagSheet.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_panel_cool");

            var ribGo = new GameObject("BagRibbon", typeof(RectTransform), typeof(Image));
            ribGo.transform.SetParent(bagSheet.transform, false);
            ribGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 386f);
            ribGo.GetComponent<RectTransform>().sizeDelta = new Vector2(540f, 136f);
            ribGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_ribbon_indigo");
            var bTit = CreateText(ribGo.transform, "随 身 行 囊", new Vector2(0f, 6f), new Vector2(360f, 54f), 40, new Color(0.98f, 0.96f, 0.88f), TextAnchor.MiddleCenter, true);
            AddTextShadow(bTit);

            CreateStyledButton(bagSheet.transform, "X", new Vector2(356f, 336f), new Vector2(62f, 56f), new Color(0.20f, 0.22f, 0.26f, 0.92f), Color.white, 28, () => _inGameBagOverlay.SetActive(false));

            var iconsGo = new GameObject("BagCardsGrid", typeof(RectTransform));
            iconsGo.transform.SetParent(bagSheet.transform, false);
            var irt = iconsGo.GetComponent<RectTransform>();
            irt.anchoredPosition = new Vector2(0f, 32f);
            irt.sizeDelta = new Vector2(820f, 540f);
            _bagCardsRoot = iconsGo.transform;
            _buffIconsRoot = iconsGo.transform;
            _buffDockGo = _inGameBagOverlay;

            // Quick Co-op Signal button neatly tucked inside the bag drawer (removes blue ping circle from playfield!)
            _pingBtn = CreateImageButton(bagSheet.transform, "ui_btn_crimson_cloth", "发信号 · 呼叫室友支援", new Vector2(0f, -310f), new Vector2(480f, 96f), 28, new Color(1f, 0.95f, 0.80f), () =>
            {
                var me = MultiplayerManager.Instance.GetSelfPlayer();
                string roomLabel = (me != null && me.roomId >= 0 && MultiplayerManager.Instance.MapData != null)
                    ? MultiplayerManager.Instance.MapData.rooms[me.roomId].name
                    : "车厢过道";
                MultiplayerManager.Instance.SendQuickSignal($"我在【{roomLabel}】，请求交叉火力支援！");
                _inGameBagOverlay.SetActive(false);
            });
            _pingBtn.GetComponent<Image>().color = new Color(0.68f, 0.86f, 0.96f, 1f);

            // Clean Tooltip Card at bottom of Bag Overlay
            _buffTooltipGo = CreatePanel(bagSheet.transform, "BagItemDetail", new Vector2(0f, -214f), new Vector2(800f, 108f), new Color(0.10f, 0.13f, 0.16f, 0.96f));
            AddOutline(_buffTooltipGo, new Color(0.76f, 0.62f, 0.34f, 0.90f), 1.8f);
            var tipIcGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            tipIcGo.transform.SetParent(_buffTooltipGo.transform, false);
            tipIcGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(-342f, 0f);
            tipIcGo.GetComponent<RectTransform>().sizeDelta = new Vector2(76f, 76f);
            _buffTooltipIcon = tipIcGo.GetComponent<Image>();
            _buffTooltipIcon.preserveAspect = true;
            _buffTooltipIcon.raycastTarget = false;

            _buffTooltipTitle = CreateText(_buffTooltipGo.transform, "点击上方行囊道具查看详情", new Vector2(-108f, 26f), new Vector2(360f, 32f), 22, new Color(1f, 0.90f, 0.48f), TextAnchor.MiddleLeft, true);
            _buffTooltipTag = CreateText(_buffTooltipGo.transform, "", new Vector2(220f, 26f), new Vector2(280f, 28f), 17, new Color(0.45f, 0.98f, 0.66f), TextAnchor.MiddleRight, true);
            _buffTooltipDesc = CreateText(_buffTooltipGo.transform, "本局携带的补给神装、限定奇观建造状态与车票刻印将在此统一展示。", new Vector2(46f, -18f), new Vector2(680f, 48f), 18, new Color(0.88f, 0.92f, 0.94f), TextAnchor.MiddleLeft);

            _inGameBagOverlay.SetActive(false);
        }

        private void ShowBuffTooltip(string spriteKey, string title, string statusTag, Color tagCol, string desc)
        {
            if (_buffTooltipGo == null) return;
            _buffTooltipIcon.sprite = ResourceBank.GetSprite(spriteKey);
            _buffTooltipTitle.text = title;
            _buffTooltipTag.text = statusTag;
            _buffTooltipTag.color = tagCol;
            _buffTooltipDesc.text = desc;
            _buffTooltipGo.SetActive(true);
            _buffTooltipTimer = 999f;
        }

        private void SyncBuffDock(StateSyncMsg state, PlayerStateDto me)
        {
            if (_bagCardsRoot == null) return;
            if (me == null || me.isConductorPlayer || (state.phase != "ROAMING" && state.phase != "HUNTING"))
            {
                if (_bagBadgeGo != null) _bagBadgeGo.SetActive(false);
                return;
            }

            var builtBmLevels = new Dictionary<string, int>();
            if (me.roomId >= 0 && state.rooms != null && me.roomId < state.rooms.Length)
            {
                var myRoom = state.rooms[me.roomId];
                if (myRoom.structures != null)
                {
                    foreach (var st in myRoom.structures)
                    {
                        if (st.ownerId == me.id && st.typeId != null && st.typeId.StartsWith("bm_"))
                        {
                            if (!builtBmLevels.TryGetValue(st.typeId, out int cur) || st.level > cur)
                                builtBmLevels[st.typeId] = st.level;
                        }
                    }
                }
            }

            int pLen = me.passiveItems != null ? me.passiveItems.Length : 0;
            int cLen = me.chips != null ? me.chips.Length : 0;
            int totalCount = pLen + cLen;
            if (_bagBadgeGo != null && _bagBadgeTxt != null)
            {
                _bagBadgeGo.SetActive(totalCount > 0);
                _bagBadgeTxt.text = totalCount.ToString();
            }

            var sb = new System.Text.StringBuilder();
            if (me.passiveItems != null)
            {
                for (int i = 0; i < me.passiveItems.Length; i++)
                {
                    string pid = me.passiveItems[i];
                    var sp = MetaSave.GetItem(pid);
                    int bLvl = (sp != null && !string.IsNullOrEmpty(sp.buildsTypeId) && builtBmLevels.TryGetValue(sp.buildsTypeId, out int lv)) ? lv : 0;
                    sb.Append(pid).Append(':').Append(bLvl).Append('|');
                }
            }
            if (me.chips != null)
            {
                for (int i = 0; i < me.chips.Length; i++)
                    sb.Append(me.chips[i]).Append(',');
            }
            string key = sb.ToString();
            if (key == _lastBuffDockKey) return;
            bool hadPrev = !string.IsNullOrEmpty(_lastBuffDockKey);
            _lastBuffDockKey = key;

            foreach (Transform ch in _bagCardsRoot) Destroy(ch.gameObject);

            if (totalCount == 0)
            {
                CreateText(_bagCardsRoot, "当前行囊暂无被动神装或刻印\n靠站搜刮宝箱或大厅逛【3号补给站】可获取！", Vector2.zero, new Vector2(760f, 120f), 25, new Color(0.28f, 0.22f, 0.18f), TextAnchor.MiddleCenter, true);
                return;
            }

            int slot = 0;
            const int maxSlots = 8;
            if (me.passiveItems != null)
            {
                for (int i = 0; i < me.passiveItems.Length && slot < maxSlots; i++)
                {
                    var sp = MetaSave.GetItem(me.passiveItems[i]);
                    if (sp == null) continue;
                    bool isBuildable = !string.IsNullOrEmpty(sp.buildsTypeId);
                    int builtLvl = (isBuildable && builtBmLevels.TryGetValue(sp.buildsTypeId, out int lv)) ? lv : 0;

                    string cornerTxt = isBuildable ? (builtLvl > 0 ? $"Lv.{builtLvl}" : "可建造") : "生效中";
                    Color cornerBg = isBuildable
                        ? (builtLvl > 0 ? new Color(0.14f, 0.58f, 0.34f, 0.98f) : new Color(0.76f, 0.46f, 0.10f, 0.98f))
                        : new Color(0.14f, 0.44f, 0.62f, 0.96f);
                    string tipTag = isBuildable
                        ? (builtLvl > 0 ? $"已建成 Lv.{builtLvl}" : "点地板+→今日限定建造")
                        : "随身神装已生效";
                    Color tipTagCol = isBuildable
                        ? (builtLvl > 0 ? new Color(0.42f, 0.98f, 0.66f) : new Color(1f, 0.84f, 0.32f))
                        : new Color(0.46f, 0.88f, 1f);

                    CreateBuffDockTile(slot, sp.iconKey, sp.rarity, cornerTxt, cornerBg, sp.name, tipTag, tipTagCol, sp.desc);
                    if (slot == 0)
                    {
                        ShowBuffTooltip(sp.iconKey, sp.name, tipTag, tipTagCol, sp.desc);
                        if (!hadPrev) ShowTornToastSlip(sp.iconKey, $"{sp.name} {(builtLvl > 0 ? $"Lv.{builtLvl}" : "")}".Trim(), tipTag);
                    }
                    slot++;
                }
            }

            if (me.chips != null)
            {
                for (int i = 0; i < me.chips.Length && slot < maxSlots; i++)
                {
                    var chip = GameCatalogClient.GetChip(me.chips[i]);
                    if (chip == null) continue;
                    Color rCol = chip.rarity == "gold"
                        ? new Color(1f, 0.78f, 0.24f)
                        : (chip.rarity == "purple" ? new Color(0.76f, 0.44f, 0.96f) : new Color(0.32f, 0.78f, 0.98f));
                    CreateBuffDockTile(slot, chip.chipId, chip.rarity, "刻印", new Color(0.44f, 0.22f, 0.64f, 0.96f), chip.name, "车票刻印永久生效", rCol, chip.desc.Replace("\n", " "));
                    if (hadPrev && i == me.chips.Length - 1)
                    {
                        ShowTornToastSlip(chip.chipId, $"获得刻印 · {chip.name}", chip.desc.Replace("\n", " "));
                    }
                    slot++;
                }
            }
        }

        private void CreateBuffDockTile(int slot, string spriteKey, string rarity, string badgeTxt, Color badgeBg, string title, string tipTag, Color tipTagCol, string desc)
        {
            int col = slot % 4;
            int row = slot / 4;
            Vector2 pos = new Vector2(-300f + col * 200f, 128f - row * 224f);

            var cardGo = new GameObject($"BagCard_{slot}", typeof(RectTransform), typeof(Image), typeof(Button));
            cardGo.transform.SetParent(_bagCardsRoot, false);
            var crt = cardGo.GetComponent<RectTransform>();
            crt.anchoredPosition = pos;
            crt.sizeDelta = new Vector2(186f, 204f);
            var cImg = cardGo.GetComponent<Image>();
            cImg.sprite = ResourceBank.GetSprite(GetRaritySquareTileSpriteKey(rarity));

            var btn = cardGo.GetComponent<Button>();
            btn.targetGraphic = cImg;
            btn.onClick.AddListener(() =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.28f);
                ShowBuffTooltip(spriteKey, title, tipTag, tipTagCol, desc);
            });
            cardGo.AddComponent<UiPressBounce>();

            var icGo = new GameObject("Ic", typeof(RectTransform), typeof(Image));
            icGo.transform.SetParent(cardGo.transform, false);
            icGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 16f);
            icGo.GetComponent<RectTransform>().sizeDelta = new Vector2(106f, 106f);
            var icImg = icGo.GetComponent<Image>();
            icImg.sprite = ResourceBank.GetSprite(spriteKey);
            icImg.preserveAspect = true;
            icImg.raycastTarget = false;

            CreateText(cardGo.transform, title, new Vector2(0f, -68f), new Vector2(174f, 38f), 20, new Color(0.16f, 0.11f, 0.08f), TextAnchor.MiddleCenter, true);

            var bGo = CreatePanel(cardGo.transform, "Tag", new Vector2(40f, 76f), new Vector2(88f, 28f), badgeBg);
            bGo.GetComponent<Image>().raycastTarget = false;
            CreateText(bGo.transform, badgeTxt, Vector2.zero, new Vector2(84f, 26f), 15, Color.white, TextAnchor.MiddleCenter, true);
        }

        private RectTransform CreateTopAnchor(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(1080f, 0f);
            rt.anchoredPosition = Vector2.zero;
            return rt;
        }

        private RectTransform CreateBottomAnchor(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(1080f, 0f);
            rt.anchoredPosition = Vector2.zero;
            return rt;
        }

        private void ApplySafeAreaInsets(bool force)
        {
            float canvasH = 1920f;
            if (_canvas != null)
            {
                var crt = _canvas.transform as RectTransform;
                if (crt != null && crt.rect.height > 100f) canvasH = crt.rect.height;
            }
            else if (Screen.width > 0 && Screen.height > 0)
            {
                canvasH = 1080f * ((float)Screen.height / Screen.width);
            }

            Rect sa = Screen.safeArea;
            if (!force && Screen.width == _lastSafeScreenW && Screen.height == _lastSafeScreenH &&
                Mathf.Abs(canvasH - _lastSafeCanvasH) < 1f && sa == _lastSafeArea)
            {
                return;
            }
            _lastSafeScreenW = Screen.width;
            _lastSafeScreenH = Screen.height;
            _lastSafeCanvasH = canvasH;
            _lastSafeArea = sa;

            float extraH = Mathf.Max(0f, canvasH - 1920f);
            float reportedTop = Screen.height > 0 ? ((Screen.height - sa.yMax) / Screen.height) * canvasH : 0f;
            // Smart notch / Dynamic Island safe margin on tall fullscreen phones (19.5:9 / 20:9+) even if WebGL returns full safeArea
            float fallbackTop = extraH > 120f ? Mathf.Clamp(extraH * 0.28f, 68f, 128f) : 0f;
            float topSafePx = Mathf.Clamp(Mathf.Max(reportedTop, fallbackTop), 0f, 156f);

            float reportedBot = Screen.height > 0 ? (sa.yMin / Screen.height) * canvasH : 0f;
            float fallbackBot = extraH > 120f ? Mathf.Clamp(extraH * 0.09f, 24f, 44f) : 0f;
            float botSafePx = Mathf.Clamp(Mathf.Max(reportedBot, fallbackBot), 0f, 84f);

            if (_lobbyTopAnchor != null) _lobbyTopAnchor.anchoredPosition = new Vector2(0f, -topSafePx);
            if (_hudTopAnchor != null) _hudTopAnchor.anchoredPosition = new Vector2(0f, -topSafePx);
            if (_prepTopAnchor != null) _prepTopAnchor.anchoredPosition = new Vector2(0f, -topSafePx);

            if (_lobbyBottomAnchor != null) _lobbyBottomAnchor.anchoredPosition = new Vector2(0f, botSafePx);
            if (_hudBottomAnchor != null) _hudBottomAnchor.anchoredPosition = new Vector2(0f, botSafePx);

            for (int i = 0; i < _bottomNavDocks.Count; i++)
            {
                if (_bottomNavDocks[i] != null)
                {
                    _bottomNavDocks[i].anchoredPosition = new Vector2(0f, 94f + botSafePx);
                }
            }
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
