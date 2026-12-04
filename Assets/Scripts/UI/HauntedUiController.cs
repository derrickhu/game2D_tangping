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
        private Image[] _hudAvatarBgs = new Image[6];
        private Outline[] _hudAvatarOutlines = new Outline[6];
        private GameObject[] _hudAvatarTagBgs = new GameObject[6];
        private Text[] _hudAvatarTagTxts = new Text[6];
        private string[] _hudSlotPlayerIds = new string[6];
        private GameObject[] _hudDeadClaws = new GameObject[6];
        private GameObject _spectateBannerGo;
        private Text _spectateBannerTxt;
        private Text _hudTyrantLvlTxt;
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

            ShowScreen("LOBBY");
            StartInitialLoadingSequence();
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
                if (mode != "READY" && _guideModal != null) _guideModal.SetActive(false);
                _lastRenderedChipKey = "";
                _lastBuffDockKey = "";
                _hasAutoOpenedBmTabThisMatch = false;
                _myHomeRoomId = -1;
                _sonarCycleTimer = 99f;
            }
            if (mode == "READY")
            {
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
            TickShopToast();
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
            _lobbyRankTxt = CreateText(metaBar.transform, "段位: 见习乘客 ★☆☆", new Vector2(-285f, 0f), new Vector2(340f, 52f), 23, new Color(0.76f, 0.92f, 0.96f), TextAnchor.MiddleLeft, true);
            _lobbyTicketTxt = CreateText(metaBar.transform, "荣誉票: 80", new Vector2(45f, 0f), new Vector2(240f, 52f), 25, new Color(1f, 0.88f, 0.42f), TextAnchor.MiddleCenter, true);
            _lobbyStipendBtn = CreateStyledButton(metaBar.transform, "领每日赏金", new Vector2(342f, 0f), new Vector2(226f, 46f), new Color(0.16f, 0.48f, 0.28f), new Color(1f, 0.96f, 0.78f), 21, () =>
            {
                int amt = MetaSave.ClaimDailyStipend();
                if (amt > 0)
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.65f);
                    if (_lobbyStatusTxt != null)
                    {
                        _lobbyStatusTxt.text = $"已领取今日段位赏金 +{amt} 荣誉票！快去下方【列车补给站】淘神装！";
                        _lobbyStatusTxt.color = new Color(0.52f, 1f, 0.72f);
                    }
                    RefreshLobbyMetaHud();
                }
            });
            _lobbyStipendTxt = _lobbyStipendBtn.GetComponentInChildren<Text>();

            // Title & Tagline
            CreateText(_lobbyScreen.transform, GameCatalogClient.GameTitle, new Vector2(0f, 770f), new Vector2(960f, 105f), 72, new Color(0.98f, 0.24f, 0.24f), TextAnchor.MiddleCenter, true);
            CreateText(_lobbyScreen.transform, "1v6 怪谈列车联机塔防 · 补给站淘装 · 图纸养成 · 攻占车头下车", new Vector2(0f, 694f), new Vector2(960f, 48f), 24, new Color(0.92f, 0.84f, 0.72f), TextAnchor.MiddleCenter);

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

            _lobbyStatusTxt = CreateText(_lobbyScreen.transform, "提示：每打完一局【3号车补给站】刷新日抛神装，攒荣誉票去【图纸库】解锁永久黑科技！", new Vector2(0f, -496f), new Vector2(920f, 76f), 22, new Color(0.75f, 0.82f, 0.88f), TextAnchor.MiddleCenter);

            // Bottom Interactive Meta-Shop & Blueprint Vault Dock!
            var bottomTray = CreatePanel(_lobbyScreen.transform, "BottomMetaDock", new Vector2(0f, -728f), new Vector2(960f, 286f), new Color(0.08f, 0.09f, 0.12f, 0.94f));
            AddOutline(bottomTray, new Color(0.42f, 0.36f, 0.28f), 2.5f);

            // Left Card: 3号车 · 列车补给站 (Daily Shop + 9-Grid Lotto)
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

            CreateText(shopCard.transform, "3号车 · 列车补给站", new Vector2(78f, 70f), new Vector2(268f, 42f), 28, new Color(1f, 0.86f, 0.42f), TextAnchor.MiddleLeft, true);
            CreateText(shopCard.transform, "日抛神装 · 免费领 · 9宫格", new Vector2(78f, 24f), new Vector2(268f, 34f), 20, new Color(0.92f, 0.78f, 0.56f), TextAnchor.MiddleLeft);
            _lobbyShopSubTxt = CreateText(shopCard.transform, "今日携行: 主动 0/2 · 被动 0/4", new Vector2(78f, -26f), new Vector2(268f, 40f), 19, new Color(0.55f, 0.98f, 0.72f), TextAnchor.MiddleLeft, true);
            var shopGoTag = CreatePanel(shopCard.transform, "GoTag", new Vector2(76f, -80f), new Vector2(236f, 44f), new Color(0.62f, 0.36f, 0.12f));
            CreateText(shopGoTag.transform, "进入补给站淘货 ▶", Vector2.zero, new Vector2(228f, 38f), 21, Color.white, TextAnchor.MiddleCenter, true);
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
                _lobbyTicketTxt.text = $"荣誉票: {MetaSave.D.tickets}";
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
        // SCREEN 3: IN-GAME INFINITE TRAIN HUD + RULE COUNTERPLAY + ROGUELIKE
        // ====================================================================
        private void BuildInGameHudScreen()
        {
            _inGameHudScreen = new GameObject("InGameHudScreen", typeof(RectTransform));
            _inGameHudScreen.transform.SetParent(_canvas.transform, false);
            StretchFull(_inGameHudScreen.GetComponent<RectTransform>());

            // Top Translucent Dark-Ink Strip (Lunhui Temple atmospheric style!)
            var topStrip = CreatePanel(_inGameHudScreen.transform, "TopHudBar", new Vector2(0f, 800f), new Vector2(1080f, 310f), new Color(0.04f, 0.06f, 0.07f, 0.74f));

            // Row 1: Exit, Gold, Power, Fake Conductor Pass Pill, Quick Guide, Camera Buttons
            CreateStyledButton(topStrip.transform, "◀", new Vector2(-492f, 116f), new Vector2(62f, 54f), new Color(0.14f, 0.12f, 0.12f, 0.90f), new Color(0.92f, 0.84f, 0.70f), 26, () =>
            {
                MultiplayerManager.Instance.LeaveRoom();
                QuarantineWorldController.Instance?.ClearWorld();
                ShowScreen("LOBBY");
            });

            var coinImg = new GameObject("CoinIcon", typeof(RectTransform), typeof(Image));
            coinImg.transform.SetParent(topStrip.transform, false);
            coinImg.GetComponent<RectTransform>().anchoredPosition = new Vector2(-428f, 116f);
            coinImg.GetComponent<RectTransform>().sizeDelta = new Vector2(38f, 38f);
            coinImg.GetComponent<Image>().sprite = ResourceBank.GetCoinSprite();
            _goldTxt = CreateText(topStrip.transform, "0", new Vector2(-340f, 116f), new Vector2(128f, 50f), 29, new Color(0.96f, 0.84f, 0.42f), TextAnchor.MiddleLeft, true);

            var boltImg = new GameObject("BoltIcon", typeof(RectTransform), typeof(Image));
            boltImg.transform.SetParent(topStrip.transform, false);
            boltImg.GetComponent<RectTransform>().anchoredPosition = new Vector2(-246f, 116f);
            boltImg.GetComponent<RectTransform>().sizeDelta = new Vector2(38f, 38f);
            boltImg.GetComponent<Image>().sprite = ResourceBank.GetBoltSprite();
            _powerTxt = CreateText(topStrip.transform, "0", new Vector2(-162f, 116f), new Vector2(118f, 50f), 29, new Color(0.52f, 0.90f, 0.96f), TextAnchor.MiddleLeft, true);

            var passPill = CreatePanel(topStrip.transform, "PassPill", new Vector2(-10f, 116f), new Vector2(160f, 48f), new Color(0.16f, 0.14f, 0.10f, 0.90f));
            AddOutline(passPill, new Color(0.72f, 0.58f, 0.32f, 0.85f), 1.5f);
            _passBadgeTxt = CreateText(passPill.transform, "免检金章: 0", Vector2.zero, new Vector2(154f, 44f), 20, new Color(0.96f, 0.86f, 0.56f), TextAnchor.MiddleCenter, true);

            var guideBtn = CreateStyledButton(topStrip.transform, "玩法", new Vector2(134f, 116f), new Vector2(104f, 50f), new Color(0.28f, 0.21f, 0.10f, 0.94f), new Color(1f, 0.90f, 0.50f), 22, () =>
            {
                OpenHowToPlayModal();
            });
            AddOutline(guideBtn.gameObject, new Color(0.90f, 0.72f, 0.32f, 0.9f), 1.6f);

            CreateStyledButton(topStrip.transform, "回包厢", new Vector2(272f, 116f), new Vector2(140f, 50f), new Color(0.13f, 0.18f, 0.21f, 0.90f), new Color(0.90f, 0.88f, 0.82f), 22, () =>
            {
                QuarantineWorldController.Instance?.FocusCameraOnMyRoomOrSelf();
            });

            CreateStyledButton(topStrip.transform, "看全车", new Vector2(428f, 116f), new Vector2(140f, 50f), new Color(0.15f, 0.22f, 0.26f, 0.90f), new Color(0.76f, 0.92f, 0.94f), 22, () =>
            {
                QuarantineWorldController.Instance?.ToggleFullMapOverview();
            });

            // Row 2: 6 Clickable Passenger Portraits (tap to switch camera view!) + Conductor Boss Portrait
            for (int i = 0; i < 6; i++)
            {
                int slotIdx = i;
                var frame = CreatePanel(topStrip.transform, $"HudSurv_{i}", new Vector2(-435f + i * 112f, 36f), new Vector2(82f, 76f), new Color(0.10f, 0.14f, 0.16f, 0.90f));
                _hudAvatarBgs[i] = frame.GetComponent<Image>();
                _hudAvatarOutlines[i] = AddOutline(frame, new Color(0.28f, 0.36f, 0.40f, 0.85f), 1.8f);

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

                var avGo = new GameObject("Img", typeof(RectTransform), typeof(Image));
                avGo.transform.SetParent(frame.transform, false);
                avGo.GetComponent<RectTransform>().sizeDelta = new Vector2(68f, 68f);
                _hudAvatarImgs[i] = avGo.GetComponent<Image>();
                _hudAvatarImgs[i].preserveAspect = true;
                _hudAvatarImgs[i].raycastTarget = false;

                var clawGo = new GameObject("DeadClaw", typeof(RectTransform), typeof(Image));
                clawGo.transform.SetParent(frame.transform, false);
                clawGo.GetComponent<RectTransform>().sizeDelta = new Vector2(72f, 72f);
                var clawImg = clawGo.GetComponent<Image>();
                clawImg.sprite = ResourceBank.GetSprite("fx_claw_slash");
                clawImg.raycastTarget = false;
                clawGo.SetActive(false);
                _hudDeadClaws[i] = clawGo;

                var tagBg = CreatePanel(frame.transform, "SlotTag", new Vector2(26f, -24f), new Vector2(28f, 22f), new Color(0.12f, 0.56f, 0.34f, 0.96f));
                tagBg.GetComponent<Image>().raycastTarget = false;
                _hudAvatarTagBgs[i] = tagBg;
                _hudAvatarTagTxts[i] = CreateText(tagBg.transform, "我", Vector2.zero, new Vector2(28f, 22f), 15, Color.white, TextAnchor.MiddleCenter, true);
                tagBg.SetActive(false);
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

            // Row 3: Persistent 3-Choice Win Condition Tracker + Quest Reward Claim Button
            var questStrip = CreatePanel(topStrip.transform, "QuestStrip", new Vector2(0f, -40f), new Vector2(1040f, 50f), new Color(0.08f, 0.11f, 0.14f, 0.88f));
            AddOutline(questStrip, new Color(0.28f, 0.42f, 0.48f, 0.70f), 1.2f);
            _questBarTxt = CreateText(questStrip.transform, "胜法(3选1): 杀怪(血100%) | 熬黎明(3:30) | 车头拉闸(电箱0/2)", Vector2.zero, new Vector2(1000f, 46f), 22, new Color(0.95f, 0.92f, 0.78f), TextAnchor.MiddleCenter, true);
            _questStatusTxt = CreateText(questStrip.transform, "", new Vector2(420f, 0f), new Vector2(140f, 44f), 20, new Color(0.58f, 0.65f, 0.68f), TextAnchor.MiddleCenter);
            _questStatusTxt.gameObject.SetActive(false);
            _questClaimBtn = CreateStyledButton(questStrip.transform, "领任务奖", new Vector2(425f, 0f), new Vector2(160f, 40f), new Color(0.16f, 0.56f, 0.34f), new Color(1f, 0.98f, 0.85f), 21, () =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.6f);
                MultiplayerManager.Instance.SendClaimQuest();
            });
            AddOutline(_questClaimBtn.gameObject, new Color(0.55f, 1f, 0.75f), 1.8f);
            _questClaimBtn.gameObject.SetActive(false);

            // Row 4: High-Contrast Current Phase Action Directive Bar!
            var cycleStrip = CreatePanel(topStrip.transform, "TrainCycleStrip", new Vector2(0f, -108f), new Vector2(1040f, 62f), new Color(0.10f, 0.18f, 0.18f, 0.92f));
            AddOutline(cycleStrip, new Color(0.76f, 0.68f, 0.45f, 0.85f), 2f);
            _trainCycleBarBg = cycleStrip.GetComponent<Image>();
            _trainCycleBarTxt = CreateText(cycleStrip.transform, "【开局抢房】快摇杆进空包厢锁门上床！", Vector2.zero, new Vector2(1010f, 56f), 23, Color.white, TextAnchor.MiddleCenter, true);

            // Big Urgent Countdown (ROAMING or Final 6s Station Whistle Return!)
            _roamCountdownBigTxt = CreateText(_inGameHudScreen.transform, "14", new Vector2(0f, 515f), new Vector2(360f, 140f), 112, new Color(0.98f, 0.20f, 0.20f), TextAnchor.MiddleCenter, true);
            _roamCountdownSubTxt = CreateText(_inGameHudScreen.transform, "快进空包厢锁门上床！", new Vector2(0f, 432f), new Vector2(560f, 46f), 28, new Color(1f, 0.90f, 0.42f), TextAnchor.MiddleCenter, true);
            _roamCountdownSubTxt.gameObject.SetActive(false);

            // Scheme A: Top-Left Train Topology Minimap + Screen-Edge Threat & Home Radar
            BuildMinimapAndEdgeRadar();

            // Persistent Carried Black Market Gear & Picked Ticket Chips Dock (cleanly below Minimap)
            BuildBuffDock();

            // Center Event Toast Banner (shifted slightly right/down so it never collides with top-left minimap)
            _centerBannerGo = CreatePanel(_inGameHudScreen.transform, "CenterBanner", new Vector2(82f, 355f), new Vector2(700f, 84f), new Color(0.16f, 0.08f, 0.12f, 0.94f));
            AddOutline(_centerBannerGo, new Color(0.92f, 0.45f, 0.35f), 2.5f);
            _centerBannerTxt = CreateText(_centerBannerGo.transform, "", Vector2.zero, new Vector2(668f, 76f), 24, new Color(1f, 0.92f, 0.78f), TextAnchor.MiddleCenter, true);
            _centerBannerGo.SetActive(false);

            // Live Teammate Camera Spectate Pill (tap to snap right back to self!)
            _spectateBannerGo = CreatePanel(_inGameHudScreen.transform, "SpectateBanner", new Vector2(82f, 600f), new Vector2(680f, 54f), new Color(0.09f, 0.14f, 0.19f, 0.95f));
            AddOutline(_spectateBannerGo, new Color(1f, 0.84f, 0.32f, 0.95f), 2.2f);
            var specBtn = _spectateBannerGo.AddComponent<Button>();
            specBtn.targetGraphic = _spectateBannerGo.GetComponent<Image>();
            specBtn.onClick.AddListener(() =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.3f);
                QuarantineWorldController.Instance?.FocusCameraOnMyRoomOrSelf();
            });
            _spectateBannerTxt = CreateText(_spectateBannerGo.transform, "", Vector2.zero, new Vector2(656f, 46f), 21, new Color(1f, 0.93f, 0.62f), TextAnchor.MiddleCenter, true);
            _spectateBannerGo.SetActive(false);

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

            // Always-available Early Settlement Exit button for Ghost Paper Crane players
            _ghostEarlyExitBtn = CreateStyledButton(_inGameHudScreen.transform, "提前结算退出", new Vector2(320f, -425f), new Vector2(230f, 74f), new Color(0.36f, 0.15f, 0.15f, 0.94f), new Color(1f, 0.88f, 0.65f), 24, () =>
            {
                TriggerEarlyGhostSettlement();
            });
            AddOutline(_ghostEarlyExitBtn.gameObject, new Color(0.90f, 0.45f, 0.35f), 2.2f);
            _ghostEarlyExitBtn.gameObject.SetActive(false);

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

            // Row 4: High-Contrast Dynamic Action Directive Bar (plain Chinese, instant action!)
            float flash = Mathf.PingPong(Time.unscaledTime * 3.8f, 1f);
            if (state.phase == "ROAMING")
            {
                if (me != null && !me.inBed && !me.isConductorPlayer)
                {
                    _trainCycleBarBg.color = Color.Lerp(new Color(0.46f, 0.22f, 0.08f, 0.96f), new Color(0.64f, 0.30f, 0.08f, 0.98f), flash);
                    _trainCycleBarTxt.text = $"【开局抢房 {state.countdownSec}s】快摇杆进空包厢 -> 锁门 -> 上床躺平！";
                }
                else
                {
                    _trainCycleBarBg.color = new Color(0.10f, 0.28f, 0.28f, 0.96f);
                    _trainCycleBarTxt.text = $"【已安全躺平 {state.countdownSec}s】点地板【+】造炮台，红雾马上降临！";
                }
            }
            else if (state.trainCycle == "STATION")
            {
                if (state.cycleSec <= 6)
                {
                    _trainCycleBarBg.color = Color.Lerp(new Color(0.58f, 0.14f, 0.08f, 0.96f), new Color(0.84f, 0.24f, 0.10f, 0.98f), flash);
                    if (me != null && me.isGhost)
                    {
                        _trainCycleBarTxt.text = $"【汽笛警报！剩{state.cycleSec}秒】红雾将至！飞去帮存活队友修门减速！";
                    }
                    else
                    {
                        _trainCycleBarTxt.text = (me != null && me.inBed)
                            ? $"【汽笛警报！剩{state.cycleSec}秒】红雾将至！你已在包厢内，准备防卫！"
                            : $"【汽笛警报！剩{state.cycleSec}秒】立刻跟绿标跑回包厢锁门上床！";
                    }
                }
                else
                {
                    _trainCycleBarBg.color = new Color(0.08f, 0.40f, 0.25f, 0.96f);
                    if (me != null && me.isGhost)
                    {
                        _trainCycleBarTxt.text = $"【靠站 {state.cycleSec}s】灵能纸鹤可穿墙飞行，帮队友修门减速乘务长！";
                    }
                    else if (me != null && me.inBed)
                    {
                        _trainCycleBarTxt.text = $"【安全靠站 {state.cycleSec}s】点右下绿色【下铺搜刮】出门抢宝箱/破译电箱！";
                    }
                    else
                    {
                        _trainCycleBarTxt.text = $"【安全靠站 {state.cycleSec}s】靠近宝箱/电箱自动搜刮，最后6秒听到汽笛快回床！";
                    }
                }
            }
            else
            {
                // TUNNEL (Red-Mist Patrol)
                if (bossHittingMyDoor)
                {
                    _trainCycleBarBg.color = Color.Lerp(new Color(0.45f, 0.06f, 0.08f, 0.96f), new Color(0.82f, 0.12f, 0.14f, 0.98f), flash);
                    _trainCycleBarTxt.text = $"【急报！乘务长正砸你的门 (血{myDoorPct}%)】快点右下【符纸封门】或升铁门！";
                }
                else if (me != null && me.isGhost)
                {
                    _trainCycleBarBg.color = new Color(0.10f, 0.24f, 0.34f, 0.96f);
                    _trainCycleBarTxt.text = "【灵能纸鹤助战】穿墙飞到队友包厢旁，点右下【灵鹤护门】助队友获胜！";
                }
                else if (me != null && me.isConductorPlayer)
                {
                    _trainCycleBarBg.color = new Color(0.44f, 0.08f, 0.10f, 0.96f);
                    _trainCycleBarTxt.text = $"【红雾查票 {state.cycleSec}s】追击探险乘客，用右下技能砸破包厢门！";
                }
                else if (me != null && me.alive && !me.inBed)
                {
                    _trainCycleBarBg.color = Color.Lerp(new Color(0.55f, 0.08f, 0.10f, 0.96f), new Color(0.84f, 0.14f, 0.16f, 0.98f), flash);
                    _trainCycleBarTxt.text = $"【危险！红雾查票中({state.cycleSec}s)】走廊会被瞬杀！快跟绿标回包厢锁门！";
                }
                else
                {
                    _trainCycleBarBg.color = new Color(0.34f, 0.08f, 0.12f, 0.96f);
                    string passHint = (me != null && me.hasPass > 0 && !me.usedRuleThisWave) ? "（可点亮证反薅）" : "";
                    _trainCycleBarTxt.text = $"【红雾查票 {state.cycleSec}s】不要出门！躺床攒币，点地板【+】造炮台/升门{passHint}";
                }
            }

            if (me != null)
            {
                _goldTxt.text = me.gold.ToString();
                _powerTxt.text = me.power.ToString();
                _passBadgeTxt.text = $"免检金章: {me.hasPass}";

                // Row 3: Persistent 3-Choice Win Condition Tracker
                string cabShort = state.headCabOpen ? $"拉闸{state.brakePct}%" : $"电箱{decryptedCnt}/2";
                string dawnShort = FormatMinSec(state.remainSec);
                bool showClaim = !me.isConductorPlayer && me.alive && me.questClaimable;
                _questClaimBtn.gameObject.SetActive(showClaim);
                _questStatusTxt.gameObject.SetActive(false);

                var qrt = _questBarTxt.rectTransform;
                if (showClaim)
                {
                    qrt.anchoredPosition = new Vector2(-86f, 0f);
                    qrt.sizeDelta = new Vector2(835f, 46f);
                    _questBarTxt.alignment = TextAnchor.MiddleLeft;
                    _questBarTxt.fontSize = 20;
                }
                else
                {
                    qrt.anchoredPosition = Vector2.zero;
                    qrt.sizeDelta = new Vector2(1000f, 46f);
                    _questBarTxt.alignment = TextAnchor.MiddleCenter;
                    _questBarTxt.fontSize = 22;
                }

                if (me.isConductorPlayer)
                {
                    _questBarTxt.text = $"【乘务长目标】淘汰全部乘客即胜！  黎明倒计时 {dawnShort}  |  当前生还 {alivePassCnt}人";
                }
                else if (me.isGhost)
                {
                    _questBarTxt.text = $"【纸鹤助战】队友赢你就赢!  杀怪({bossPct}%) | 熬黎明({dawnShort}) | 拉闸({cabShort})";
                }
                else
                {
                    _questBarTxt.text = $"胜法(3选1): 杀怪(血{bossPct}%)  |  熬黎明({dawnShort})  |  车头拉闸({cabShort})";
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
                        bool isStation = state.trainCycle == "STATION";
                        _leaveBedBtn.GetComponent<Image>().color = isStation
                            ? new Color(0.10f, 0.58f, 0.34f, 0.98f)
                            : new Color(0.30f, 0.14f, 0.15f, 0.90f);
                        _leaveBedTxt.text = isStation ? "★下铺\n搜刮!" : "红雾\n勿出";
                        _leaveBedTxt.color = isStation ? new Color(1f, 0.98f, 0.72f) : new Color(0.95f, 0.65f, 0.65f);
                        float lbScale = isStation ? (1.0f + 0.06f * Mathf.Sin(Time.unscaledTime * 6f)) : 1.0f;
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
            SyncBuffDock(state, me);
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
        // MODAL A: 5-TAB BUILD FACILITY MODAL (With Golden Daily Black Market Tab!)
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

            string[] tabIds = { "basic", "energy", "hitech", "blacktech", "blackmarket" };
            string[] tabNames = { "基础防卫", "能量制币", "符文装置", "专列黑科技", "★今日限定" };
            for (int i = 0; i < tabIds.Length; i++)
            {
                string tid = tabIds[i];
                bool isBm = tid == "blackmarket";
                var tBtn = CreateStyledButton(
                    win.transform,
                    tabNames[i],
                    new Vector2(-360f + i * 180f, 344f),
                    new Vector2(170f, 64f),
                    isBm ? new Color(0.38f, 0.26f, 0.10f) : new Color(0.22f, 0.26f, 0.3f),
                    isBm ? new Color(1f, 0.92f, 0.56f) : Color.white,
                    21,
                    () =>
                    {
                        _activeBuildTab = tid;
                        RefreshBuildModalItems();
                    }
                );
                if (isBm)
                {
                    AddOutline(tBtn.gameObject, new Color(0.98f, 0.76f, 0.26f, 0.95f), 2.2f);
                    _bmTabBadgeDot = CreatePanel(tBtn.transform, "BmDot", new Vector2(74f, 24f), new Vector2(20f, 20f), new Color(0.28f, 0.98f, 0.54f));
                    _bmTabBadgeDot.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
                    _bmTabBadgeDot.SetActive(false);
                }
                _tabBgMap[tid] = tBtn.GetComponent<Image>();
            }

            var listContainer = new GameObject("ListContainer", typeof(RectTransform));
            listContainer.transform.SetParent(win.transform, false);
            var lrt = listContainer.GetComponent<RectTransform>();
            lrt.anchoredPosition = new Vector2(0f, -68f);
            lrt.sizeDelta = new Vector2(880f, 740f);
            _buildListRoot = listContainer.transform;

            _buildModal.SetActive(false);
        }

        private void RefreshBuildModalItems()
        {
            var me = MultiplayerManager.Instance?.GetSelfPlayer();
            bool hasBm = HasAnyBuildableBlackMarketItem(me);
            if (_bmTabBadgeDot != null) _bmTabBadgeDot.SetActive(hasBm);

            foreach (var kv in _tabBgMap)
            {
                if (kv.Key == "blackmarket")
                {
                    kv.Value.color = kv.Key == _activeBuildTab
                        ? new Color(0.72f, 0.48f, 0.12f)
                        : new Color(0.32f, 0.22f, 0.09f);
                }
                else
                {
                    kv.Value.color = kv.Key == _activeBuildTab
                        ? new Color(0.18f, 0.56f, 0.34f)
                        : new Color(0.22f, 0.26f, 0.3f);
                }
            }

            foreach (Transform child in _buildListRoot) Destroy(child.gameObject);

            bool isBmTab = _activeBuildTab == "blackmarket";
            var filtered = new List<BuildingSpec>();
            foreach (var spec in GameCatalogClient.Buildings)
            {
                if (spec.category == _activeBuildTab) filtered.Add(spec);
            }

            // On the Daily Black Market tab, sort CARRIED (unlocked) wonders to the top!
            if (isBmTab)
            {
                filtered.Sort((a, b) =>
                {
                    bool ua = me?.passiveItems != null && !string.IsNullOrEmpty(a.requiresPassiveItem) && System.Array.IndexOf(me.passiveItems, a.requiresPassiveItem) >= 0;
                    bool ub = me?.passiveItems != null && !string.IsNullOrEmpty(b.requiresPassiveItem) && System.Array.IndexOf(me.passiveItems, b.requiresPassiveItem) >= 0;
                    return ub.CompareTo(ua);
                });
            }

            float cardH = isBmTab ? 132f : 186f;
            float stride = isBmTab ? 142f : 205f;
            float startY = isBmTab ? 286f : 245f;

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
                    lockedBtnText = "未携带\n3号车补给站";
                    lockedToast = $"【{spec.name}】为今日限定奇观！请回大厅3号车补给站淘【{reqName}】携带入局解锁！";
                }
                else
                {
                    unlocked = MetaSave.IsBuildingUnlocked(spec.typeId);
                    var bpInfo = MetaSave.GetBlueprint(spec.typeId);
                    int bpPrice = bpInfo != null ? bpInfo.price : 99;
                    lockedBtnText = $"未解锁\n图纸库{bpPrice}票";
                    lockedToast = $"【{spec.name}】需回大厅【黑科技图纸库】花费 {bpPrice} 荣誉票永久解锁！";
                }

                Color cardBg = isBmTab
                    ? (unlocked ? new Color(0.22f, 0.17f, 0.10f, 0.98f) : new Color(0.11f, 0.11f, 0.14f, 0.94f))
                    : (unlocked ? new Color(0.18f, 0.2f, 0.25f) : new Color(0.12f, 0.12f, 0.15f));
                Color borderCol = isBmTab
                    ? (unlocked ? new Color(1f, 0.78f, 0.26f) : new Color(0.42f, 0.34f, 0.22f))
                    : (unlocked ? new Color(0.3f, 0.34f, 0.4f) : new Color(0.56f, 0.40f, 0.22f));

                var card = CreatePanel(_buildListRoot, $"Item_{spec.typeId}", new Vector2(0f, startY - rowIdx * stride), new Vector2(870f, cardH), cardBg);
                AddOutline(card, borderCol, isBmTab && unlocked ? 2.6f : 2f);

                float iconBoxSz = isBmTab ? 96f : 124f;
                var iconBox = CreatePanel(card.transform, "IconBox", new Vector2(-355f, isBmTab ? 0f : 10f), new Vector2(iconBoxSz, iconBoxSz), new Color(0.10f, 0.12f, 0.16f));
                if (isBmTab && unlocked) AddOutline(iconBox, new Color(1f, 0.80f, 0.28f, 0.9f), 1.8f);
                var spGo = new GameObject("Sp", typeof(RectTransform), typeof(Image));
                spGo.transform.SetParent(iconBox.transform, false);
                spGo.GetComponent<RectTransform>().sizeDelta = new Vector2(iconBoxSz - 12f, iconBoxSz - 12f);
                var spImg = spGo.GetComponent<Image>();
                spImg.sprite = ResourceBank.GetSprite(spec.spriteKey);
                spImg.preserveAspect = true;
                if (!unlocked) spImg.color = new Color(0.52f, 0.52f, 0.58f, 0.65f);

                string nameTag = isBmTab
                    ? (unlocked ? $"★{spec.name}" : $"[未带]{spec.name}")
                    : (unlocked ? spec.name : $"[未解锁]{spec.name}");
                Color nameCol = isBmTab
                    ? (unlocked ? new Color(1f, 0.88f, 0.38f) : new Color(0.75f, 0.62f, 0.42f))
                    : (unlocked ? new Color(0.45f, 0.95f, 0.55f) : new Color(0.92f, 0.68f, 0.36f));

                if (isBmTab)
                {
                    CreateText(card.transform, nameTag, new Vector2(-42f, 40f), new Vector2(465f, 34f), 23, nameCol, TextAnchor.MiddleLeft, true);
                    CreateText(card.transform, lv1.statSummary, new Vector2(-42f, 4f), new Vector2(465f, 34f), 22, unlocked ? Color.white : new Color(0.72f, 0.75f, 0.80f), TextAnchor.MiddleLeft, true);
                    CreateText(card.transform, spec.desc, new Vector2(-42f, -34f), new Vector2(465f, 42f), 18, new Color(0.78f, 0.84f, 0.88f), TextAnchor.MiddleLeft);
                }
                else
                {
                    CreateText(card.transform, nameTag, new Vector2(-345f, -68f), new Vector2(184f, 36f), 21, nameCol, TextAnchor.MiddleCenter, true);
                    CreateText(card.transform, lv1.statSummary, new Vector2(-22f, 34f), new Vector2(430f, 48f), 26, unlocked ? Color.white : new Color(0.75f, 0.78f, 0.82f), TextAnchor.MiddleLeft, true);
                    CreateText(card.transform, spec.desc, new Vector2(-22f, -26f), new Vector2(430f, 68f), 21, new Color(0.75f, 0.8f, 0.86f), TextAnchor.MiddleLeft);
                }

                string costLabel = !unlocked
                    ? lockedBtnText
                    : (lv1.costGold > 0 && lv1.costPower > 0
                        ? $"币 {lv1.costGold}\n电 {lv1.costPower}"
                        : (lv1.costPower > 0 ? $"电力 {lv1.costPower}" : $"列车币 {lv1.costGold}"));
                bool canAfford = unlocked && me != null && me.gold >= lv1.costGold && me.power >= lv1.costPower;

                string buildType = spec.typeId;
                string capToast = lockedToast;
                var buyBtn = CreateStyledButton(
                    card.transform,
                    costLabel,
                    new Vector2(305f, 0f),
                    new Vector2(215f, isBmTab ? 84f : 96f),
                    !unlocked ? new Color(0.24f, 0.18f, 0.14f) : (canAfford ? (isBmTab ? new Color(0.62f, 0.42f, 0.10f) : new Color(0.2f, 0.48f, 0.42f)) : new Color(0.24f, 0.26f, 0.28f)),
                    !unlocked ? new Color(0.95f, 0.76f, 0.42f) : (canAfford ? new Color(1f, 0.94f, 0.45f) : new Color(0.62f, 0.65f, 0.68f)),
                    unlocked ? (isBmTab ? 25 : 28) : 21,
                    () =>
                    {
                        if (!unlocked)
                        {
                            ShowToastBanner(capToast);
                            return;
                        }
                        AudioController.Instance?.PlaySfx("sfx_upgrade", 0.65f);
                        MultiplayerManager.Instance.SendBuild(_selectedCol, _selectedRow, buildType);
                        CloseModals();
                    }
                );
                AddOutline(buyBtn.gameObject, unlocked ? (isBmTab ? new Color(1f, 0.84f, 0.34f) : new Color(0.35f, 0.68f, 0.65f)) : new Color(0.65f, 0.48f, 0.26f), 2f);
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
            _upgIconImg.preserveAspect = true;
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

            string cdSuffix = (st.typeId == "bm_paper_altar" && st.altarCd > 0) ? $"（充能中:{st.altarCd}s）" : "";
            if (st.level >= spec.levels.Length)
            {
                var curr = spec.levels[spec.levels.Length - 1];
                _upgNameTxt.text = curr.name;
                _upgDescTxt.text = curr.statSummary;
                _upgReqTxt.text = "已升至最高阶形态" + cdSuffix;
                _upgConfirmBtnTxt.text = "MAX";
                _upgConfirmBtn.interactable = false;
                return;
            }

            var nxt = spec.levels[st.level];
            _upgNameTxt.text = nxt.name;
            _upgDescTxt.text = nxt.statSummary;
            _upgReqTxt.text = spec.desc + cdSuffix;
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
            _resultScreen = CreateFullPanel("ResultScreen", new Color(0.03f, 0.02f, 0.04f, 0.95f));

            _resultTitleTxt = CreateText(_resultScreen.transform, "专列破局到站", new Vector2(0f, 600f), new Vector2(940f, 96f), 54, new Color(1f, 0.86f, 0.28f), TextAnchor.MiddleCenter, true);

            var clawImg = new GameObject("ClawDecal", typeof(RectTransform), typeof(Image));
            clawImg.transform.SetParent(_resultScreen.transform, false);
            clawImg.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 410f);
            clawImg.GetComponent<RectTransform>().sizeDelta = new Vector2(204f, 204f);
            clawImg.GetComponent<Image>().sprite = ResourceBank.GetSprite("conductor_boss");

            var reasonBox = CreatePanel(_resultScreen.transform, "ReasonCard", new Vector2(0f, 224f), new Vector2(880f, 126f), new Color(0.10f, 0.12f, 0.16f, 0.96f));
            AddOutline(reasonBox, new Color(0.42f, 0.64f, 0.78f, 0.85f), 2.2f);
            _resultSubTxt = CreateText(reasonBox.transform, "", Vector2.zero, new Vector2(836f, 110f), 25, new Color(0.95f, 0.96f, 0.98f), TextAnchor.MiddleCenter, true);
            _resultSubTxt.lineSpacing = 1.18f;

            var statsBox = CreatePanel(_resultScreen.transform, "ResultStatsCard", new Vector2(0f, 88f), new Vector2(880f, 80f), new Color(0.08f, 0.11f, 0.14f, 0.95f));
            AddOutline(statsBox, new Color(0.32f, 0.44f, 0.50f, 0.80f), 1.8f);
            _resultStatsTxt = CreateText(statsBox.transform, "本局战报：用时 0:00  |  对怪伤害 0  |  生还 0/6人", Vector2.zero, new Vector2(840f, 66f), 24, new Color(0.76f, 0.94f, 1f), TextAnchor.MiddleCenter, true);

            var rewardBox = CreatePanel(_resultScreen.transform, "RewardCard", new Vector2(0f, -46f), new Vector2(880f, 122f), new Color(0.12f, 0.13f, 0.17f, 0.96f));
            AddOutline(rewardBox, new Color(0.92f, 0.72f, 0.28f), 2.5f);
            _resultRewardTxt = CreateText(rewardBox.transform, "本局结算：+0 荣誉票", Vector2.zero, new Vector2(840f, 104f), 26, new Color(1f, 0.90f, 0.48f), TextAnchor.MiddleCenter, true);

            var shopCtaBtn = CreateStyledButton(_resultScreen.transform, "★ 逛 3 号车补给站（已刷新新货！）", new Vector2(0f, -206f), new Vector2(640f, 102f), new Color(0.68f, 0.38f, 0.10f), new Color(1f, 0.96f, 0.78f), 31, () =>
            {
                MultiplayerManager.Instance.LeaveRoom();
                QuarantineWorldController.Instance?.ClearWorld();
                ShowScreen("LOBBY");
                OpenBlackMarketModal(0);
            });
            AddOutline(shopCtaBtn.gameObject, new Color(1f, 0.84f, 0.36f), 3f);

            CreateStyledButton(_resultScreen.transform, "继续乘车（再来一局）", new Vector2(0f, -338f), new Vector2(640f, 96f), new Color(0.16f, 0.46f, 0.30f), Color.white, 31, () =>
            {
                MultiplayerManager.Instance.LeaveRoom();
                QuarantineWorldController.Instance?.ClearWorld();
                MultiplayerManager.Instance.StartQuickMatch(_nickname);
            });

            CreateStyledButton(_resultScreen.transform, "返回站台大厅", new Vector2(0f, -462f), new Vector2(640f, 88f), new Color(0.22f, 0.25f, 0.28f), new Color(0.85f, 0.88f, 0.9f), 29, () =>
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
                    if (_buffDockGo != null)
                    {
                        var drt = _buffDockGo.GetComponent<RectTransform>();
                        drt.anchoredPosition = new Vector2(-436f, _minimapCollapsed ? 514f : 290f);
                    }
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
                        QuarantineWorldController.Instance?.ClearCameraFollow();
                        Camera.main.transform.position = new Vector3(wx, wy, -10f);
                        if (Camera.main.orthographicSize >= 14f) Camera.main.orthographicSize = 6.5f;
                    }
                }
            });

            // Legend micro-footer inside minimap bottom
            CreateText(_minimapBody.transform, "绿:我  青:友  红:守卫", new Vector2(6f, -102f), new Vector2(154f, 18f), 12, new Color(0.68f, 0.78f, 0.82f, 0.78f), TextAnchor.MiddleCenter);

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
        // PERSISTENT IN-GAME CARRIED LOADOUT & CHIPS BADGE DOCK
        // ====================================================================
        private void BuildBuffDock()
        {
            _buffDockGo = CreatePanel(_inGameHudScreen.transform, "BuffDock", new Vector2(-436f, 290f), new Vector2(174f, 146f), new Color(0.05f, 0.08f, 0.11f, 0.90f));
            AddOutline(_buffDockGo, new Color(0.84f, 0.66f, 0.28f, 0.85f), 1.6f);

            CreateText(_buffDockGo.transform, "携行神装 / 刻印", new Vector2(0f, 58f), new Vector2(166f, 24f), 15, new Color(1f, 0.88f, 0.46f), TextAnchor.MiddleCenter, true);

            var iconsGo = new GameObject("IconsGrid", typeof(RectTransform));
            iconsGo.transform.SetParent(_buffDockGo.transform, false);
            var irt = iconsGo.GetComponent<RectTransform>();
            irt.anchoredPosition = Vector2.zero;
            irt.sizeDelta = new Vector2(168f, 118f);
            _buffIconsRoot = iconsGo.transform;
            _buffDockGo.SetActive(false);

            // Tap-to-inspect Floating Tooltip Card beside the Buff Dock (cleanly below CenterBanner at y=355!)
            _buffTooltipGo = CreatePanel(_inGameHudScreen.transform, "BuffTooltip", new Vector2(-128f, 226f), new Vector2(416f, 154f), new Color(0.07f, 0.09f, 0.13f, 0.97f));
            AddOutline(_buffTooltipGo, new Color(0.98f, 0.78f, 0.30f, 0.95f), 2.2f);
            var tipBtn = _buffTooltipGo.AddComponent<Button>();
            tipBtn.targetGraphic = _buffTooltipGo.GetComponent<Image>();
            tipBtn.onClick.AddListener(() => _buffTooltipGo.SetActive(false));

            var tipIcBox = CreatePanel(_buffTooltipGo.transform, "TipIconBox", new Vector2(-152f, 0f), new Vector2(88f, 88f), new Color(0.12f, 0.14f, 0.18f));
            AddOutline(tipIcBox, new Color(0.85f, 0.68f, 0.30f, 0.85f), 1.6f);
            var tipIcGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            tipIcGo.transform.SetParent(tipIcBox.transform, false);
            tipIcGo.GetComponent<RectTransform>().sizeDelta = new Vector2(76f, 76f);
            _buffTooltipIcon = tipIcGo.GetComponent<Image>();
            _buffTooltipIcon.preserveAspect = true;
            _buffTooltipIcon.raycastTarget = false;

            _buffTooltipTitle = CreateText(_buffTooltipGo.transform, "", new Vector2(46f, 48f), new Vector2(292f, 32f), 22, new Color(1f, 0.92f, 0.56f), TextAnchor.MiddleLeft, true);
            _buffTooltipTag = CreateText(_buffTooltipGo.transform, "", new Vector2(46f, 18f), new Vector2(292f, 26f), 16, new Color(0.42f, 0.98f, 0.66f), TextAnchor.MiddleLeft, true);
            _buffTooltipDesc = CreateText(_buffTooltipGo.transform, "", new Vector2(46f, -32f), new Vector2(292f, 68f), 17, new Color(0.86f, 0.90f, 0.94f), TextAnchor.UpperLeft);
            _buffTooltipDesc.lineSpacing = 1.15f;
            _buffTooltipGo.SetActive(false);
        }

        private void ShowBuffTooltip(string spriteKey, string title, string statusTag, Color tagCol, string desc)
        {
            if (_buffTooltipGo == null) return;
            _buffTooltipIcon.sprite = ResourceBank.GetSprite(spriteKey);
            _buffTooltipTitle.text = title;
            _buffTooltipTag.text = statusTag;
            _buffTooltipTag.color = tagCol;
            _buffTooltipDesc.text = desc;
            var trt = _buffTooltipGo.GetComponent<RectTransform>();
            trt.anchoredPosition = new Vector2(-128f, _minimapCollapsed ? 514f : 226f);
            _buffTooltipGo.SetActive(true);
            _buffTooltipGo.transform.SetAsLastSibling();
            _buffTooltipTimer = 5.0f;
        }

        private void SyncBuffDock(StateSyncMsg state, PlayerStateDto me)
        {
            if (_buffDockGo == null || _buffIconsRoot == null) return;
            if (me == null || me.isConductorPlayer || (state.phase != "ROAMING" && state.phase != "HUNTING"))
            {
                _buffDockGo.SetActive(false);
                if (_buffTooltipGo != null) _buffTooltipGo.SetActive(false);
                return;
            }

            // Map which bm_* wonders this player currently has built (typeId -> max level)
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
            if (pLen == 0 && cLen == 0)
            {
                _buffDockGo.SetActive(false);
                return;
            }
            _buffDockGo.SetActive(true);

            // Build change-detection key so we never churn UI GameObjects per frame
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
            _lastBuffDockKey = key;

            foreach (Transform ch in _buffIconsRoot) Destroy(ch.gameObject);

            int slot = 0;
            const int maxSlots = 6;

            // 1. Carried Black Market items (buildable wonders + innate carry-ons)
            if (me.passiveItems != null)
            {
                for (int i = 0; i < me.passiveItems.Length && slot < maxSlots; i++)
                {
                    var sp = MetaSave.GetItem(me.passiveItems[i]);
                    if (sp == null) continue;
                    bool isBuildable = !string.IsNullOrEmpty(sp.buildsTypeId);
                    int builtLvl = (isBuildable && builtBmLevels.TryGetValue(sp.buildsTypeId, out int lv)) ? lv : 0;

                    string cornerTxt = isBuildable ? (builtLvl > 0 ? $"L{builtLvl}" : "造") : "效";
                    Color cornerBg = isBuildable
                        ? (builtLvl > 0 ? new Color(0.14f, 0.58f, 0.34f, 0.98f) : new Color(0.80f, 0.52f, 0.10f, 0.98f))
                        : new Color(0.14f, 0.44f, 0.62f, 0.96f);
                    string tipTag = isBuildable
                        ? (builtLvl > 0 ? $"[包厢已建成 Lv.{builtLvl} · 点建筑可继续升级]" : "[今日限定 · 点包厢地板+→今日补给建造]")
                        : "[随身补给神装 · 本局已生效]";
                    Color tipTagCol = isBuildable
                        ? (builtLvl > 0 ? new Color(0.42f, 0.98f, 0.66f) : new Color(1f, 0.84f, 0.32f))
                        : new Color(0.46f, 0.88f, 1f);

                    CreateBuffDockTile(slot, sp.iconKey, sp.rarityColor, cornerTxt, cornerBg, sp.name, tipTag, tipTagCol, sp.desc);
                    slot++;
                }
            }

            // 2. Picked 3-Choice Ticket Chips
            if (me.chips != null)
            {
                for (int i = 0; i < me.chips.Length && slot < maxSlots; i++)
                {
                    var chip = GameCatalogClient.GetChip(me.chips[i]);
                    if (chip == null) continue;
                    Color rCol = chip.rarity == "gold"
                        ? new Color(1f, 0.78f, 0.24f)
                        : (chip.rarity == "purple" ? new Color(0.76f, 0.44f, 0.96f) : new Color(0.32f, 0.78f, 0.98f));
                    CreateBuffDockTile(slot, chip.chipId, rCol, "印", new Color(0.44f, 0.22f, 0.64f, 0.96f), chip.name, "[车票刻印 · 本局永久生效]", rCol, chip.desc.Replace("\n", " "));
                    slot++;
                }
            }
        }

        private void CreateBuffDockTile(int slot, string spriteKey, Color borderCol, string badgeTxt, Color badgeBg, string title, string tipTag, Color tipTagCol, string desc)
        {
            int col = slot % 3;
            int row = slot / 3;
            Vector2 pos = new Vector2(-54f + col * 54f, 16f - row * 54f);

            var tile = CreatePanel(_buffIconsRoot, $"Buff_{slot}", pos, new Vector2(48f, 48f), new Color(0.11f, 0.14f, 0.18f, 0.96f));
            AddOutline(tile, borderCol, 1.8f);

            var btn = tile.AddComponent<Button>();
            btn.targetGraphic = tile.GetComponent<Image>();
            btn.onClick.AddListener(() =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.28f);
                ShowBuffTooltip(spriteKey, title, tipTag, tipTagCol, desc);
            });

            var icGo = new GameObject("Ic", typeof(RectTransform), typeof(Image));
            icGo.transform.SetParent(tile.transform, false);
            icGo.GetComponent<RectTransform>().sizeDelta = new Vector2(38f, 38f);
            var icImg = icGo.GetComponent<Image>();
            icImg.sprite = ResourceBank.GetSprite(spriteKey);
            icImg.preserveAspect = true;
            icImg.raycastTarget = false;

            var bGo = CreatePanel(tile.transform, "Tag", new Vector2(15f, -15f), new Vector2(22f, 18f), badgeBg);
            bGo.GetComponent<Image>().raycastTarget = false;
            var bt = CreateText(bGo.transform, badgeTxt, Vector2.zero, new Vector2(22f, 18f), 11, Color.white, TextAnchor.MiddleCenter, true);
            bt.raycastTarget = false;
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
