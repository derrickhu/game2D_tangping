using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using QuarantineTp.Core;
using QuarantineTp.Network;

namespace QuarantineTp.Gameplay
{
    public class QuarantineWorldController : MonoBehaviour
    {
        private static QuarantineWorldController _instance;
        public static QuarantineWorldController Instance => _instance != null ? _instance : (_instance = FindObjectOfType<QuarantineWorldController>());

        public event Action<int, int> OnRoomTileClicked;
        public event Action OnGoldArcHitHud;

        private Transform _mapRoot;
        private Transform _dynamicRoot;
        private Transform _fxRoot;
        private SpriteRenderer _tileSelectionHighlight;

        private class InspectIndicator
        {
            public Transform root;
            public SpriteRenderer badgeBg;
            public SpriteRenderer ringSr;
            public SpriteRenderer magSr;
        }

        private class DoorVisual
        {
            public Transform root;
            public Transform spritePivot;
            public SpriteRenderer doorSr;
            public Transform shieldDomeRoot;
            public SpriteRenderer shieldDomeSr;
            public SpriteRenderer shieldRingSr;
            public bool shielded;
            public Transform hpBarRoot;
            public Transform hpTrail;
            public Transform hpFill;
            public float trailPct = 1f;
            public SpriteRenderer upgradeArrow;
            public Vector3 closedPos;
            public Vector3 openPos;
            public bool isVerticalWall;
            public int lastLevel;
            public float hitFlashTimer;
        }

        private class BedVisual
        {
            public Transform root;
            public SpriteRenderer bedSr;
            public SpriteRenderer sleeperSr;
            public SpriteRenderer lampLightSr;
            public SpriteRenderer upgradeArrow;
            public int lastLevel;
            public float zzzTimer;
        }

        private class StructureVisual
        {
            public Transform root;
            public Transform turretHead;
            public SpriteRenderer sr;
            public SpriteRenderer bmAuraSr;
            public TextMesh lvlText;
            public SpriteRenderer upgradeArrow;
            public string lastType;
            public int lastLevel;
            public int lastAltarCd;
            public float aimAngleDeg;
            public float recoilTimer;
            public float popTimer;
            public int col;
            public int row;
        }

        private class SurvivorVisual
        {
            public Transform root;
            public SpriteRenderer sr;
            public SpriteRenderer shadowSr;
            public TextMesh nameText;
            public Vector3 targetPos;
            public int avatarIdx;
            public bool isGhost;
            public float walkTimer;
        }

        private class LootVisual
        {
            public Transform root;
            public SpriteRenderer sr;
            public InspectIndicator inspect;
            public bool searched;
            public int searchPct;
            public float popTimer;
            public Color baseTint;
        }

        private class GroundDropVisual
        {
            public Transform root;
            public Transform itemPivot;
            public SpriteRenderer itemSr;
            public SpriteRenderer glowPoolSr;
            public SpriteRenderer glowBeamSr;
            public Vector3 originPos;
            public Vector3 landPos;
            public string kind;
            public float spawnElapsed;
        }

        private class PickupFlyFx
        {
            public Transform tr;
            public Vector3 startPos;
            public string targetPlayerId;
            public Vector3 fallbackEnd;
            public float elapsed;
            public float duration;
        }

        private class BulkheadVisual
        {
            public Transform switchRoot;
            public InspectIndicator inspect;
            public TextMesh switchLabel;
            public GameObject leftBarrier;
            public GameObject rightBarrier;
            public bool decrypted;
            public bool closed;
            public int searchPct;
        }

        private class BulletTracer
        {
            public Transform tr;
            public Vector3 start;
            public Vector3 end;
            public float elapsed;
            public float duration;
        }

        private class FloatingWorldText
        {
            public Transform tr;
            public TextMesh tm;
            public Vector2 vel;
            public float gravity;
            public float baseScale;
            public float elapsed;
            public float duration;
        }

        private class PuffFx
        {
            public Transform tr;
            public SpriteRenderer sr;
            public Vector3 start;
            public Vector3 end;
            public float startScale;
            public float endScale;
            public float elapsed;
            public float duration;
        }

        private class CoinArcFx
        {
            public Transform tr;
            public SpriteRenderer sr;
            public Vector3 startPos;
            public Vector3 ctrlOffset;
            public float delay;
            public float elapsed;
            public float duration;
        }

        private readonly Dictionary<int, DoorVisual> _doors = new Dictionary<int, DoorVisual>();
        private readonly Dictionary<string, BedVisual> _beds = new Dictionary<string, BedVisual>();
        private readonly Dictionary<string, StructureVisual> _structures = new Dictionary<string, StructureVisual>();
        private readonly Dictionary<string, SurvivorVisual> _survivors = new Dictionary<string, SurvivorVisual>();
        private readonly Dictionary<string, StructureVisual> _turretByCoord = new Dictionary<string, StructureVisual>();
        private readonly Dictionary<string, LootVisual> _loots = new Dictionary<string, LootVisual>();
        private readonly Dictionary<string, GroundDropVisual> _groundDrops = new Dictionary<string, GroundDropVisual>();
        private readonly Dictionary<int, BulkheadVisual> _bulkheads = new Dictionary<int, BulkheadVisual>();
        private readonly List<Transform> _passingStreaks = new List<Transform>();
        private readonly List<PickupFlyFx> _pickupFliers = new List<PickupFlyFx>();

        private Transform _stationGateVisual;
        private TextMesh _headBrakeLabel;
        private float _currentTrainSpeed = 12f;

        // Visible Corridor Decoy Lantern Entity (act_decoy_lamp)
        private Transform _decoyRoot;
        private Transform _decoyBodyPivot;
        private SpriteRenderer _decoyBodySr;
        private SpriteRenderer _decoyGlowSr;
        private SpriteRenderer _decoyRingSr;
        private TextMesh _decoyLabel;

        private Transform _tyrantRoot;
        private SpriteRenderer _tyrantSr;
        private SpriteRenderer _tyrantAuraSr;
        private TextMesh _tyrantLabel;
        private Transform _tyrantHpTrail;
        private Transform _tyrantHpFill;
        private float _tyrantTrailPct = 1f;
        private float _tyrantTargetPct = 1f;
        private float _tyrantHitFlashTimer;
        private Vector3 _tyrantTargetPos;
        private Vector3 _tyrantAttackDoorDir = Vector3.up;
        private float _tyrantAnimTimer;
        private float _tyrantStrikePulseTimer;
        private int _tyrantLevel = 1;
        private string _tyrantState = "HUNTING";
        private bool _tyrantBerserk;

        private readonly List<BulletTracer> _tracers = new List<BulletTracer>();
        private readonly List<PuffFx> _puffs = new List<PuffFx>();
        private readonly List<FloatingWorldText> _floaters = new List<FloatingWorldText>();
        private readonly List<CoinArcFx> _coinArcs = new List<CoinArcFx>();

        private static int GetDepthOrder(float worldY)
        {
            return Mathf.Clamp(100 + Mathf.RoundToInt((42f - worldY) * 10f), 20, 820);
        }

        // Camera state
        private Camera _cam;
        private bool _hasFocusedMyBed;
        private bool _isDragging;
        private Vector3 _dragMouseStart;
        private Vector3 _dragCamStart;
        private float _shakeTimer;
        private float _moveSendTimer;
        public string CameraFollowPlayerId { get; private set; } = "";
        public Vector2 JoystickDir { get; set; }

        void Awake()
        {
            _instance = this;
            _cam = Camera.main;
            _mapRoot = new GameObject("StaticTrainMap").transform;
            _mapRoot.SetParent(transform, false);
            _dynamicRoot = new GameObject("DynamicEntities").transform;
            _dynamicRoot.SetParent(transform, false);
            _fxRoot = new GameObject("WorldEffects").transform;
            _fxRoot.SetParent(transform, false);

            GameObject selGo = new GameObject("SelectionFrame");
            selGo.transform.SetParent(_fxRoot, false);
            _tileSelectionHighlight = selGo.AddComponent<SpriteRenderer>();
            _tileSelectionHighlight.sprite = ResourceBank.GetWhiteSquare();
            _tileSelectionHighlight.color = new Color(0.25f, 0.95f, 0.55f, 0.34f);
            _tileSelectionHighlight.sortingOrder = 15;
            selGo.transform.localScale = new Vector3(0.96f, 0.96f, 1f);
            selGo.SetActive(false);

            if (_cam != null)
            {
                _cam.backgroundColor = new Color(0.035f, 0.055f, 0.068f, 1f);
            }
        }

        public void SetSelectedTileHighlight(int col, int row, bool visible)
        {
            if (_tileSelectionHighlight == null) return;
            _tileSelectionHighlight.gameObject.SetActive(visible);
            if (visible)
            {
                _tileSelectionHighlight.transform.position = new Vector3(col + 0.5f, row + 0.5f, 0f);
            }
        }

        public void ClearCameraFollow()
        {
            CameraFollowPlayerId = "";
        }

        public void FocusCameraOnPlayer(string playerId)
        {
            var mp = MultiplayerManager.Instance;
            if (mp == null || _cam == null || string.IsNullOrEmpty(playerId)) return;

            if (playerId == mp.SelfPlayerId)
            {
                FocusCameraOnMyRoomOrSelf();
                return;
            }

            var st = mp.LatestState;
            if (st?.players == null) return;
            PlayerStateDto target = null;
            for (int i = 0; i < st.players.Length; i++)
            {
                if (st.players[i].id == playerId) { target = st.players[i]; break; }
            }
            if (target == null) return;

            CameraFollowPlayerId = playerId;
            if (TryGetPlayerFocusCamera(target, mp.MapData, out Vector3 focusPos, out float focusSize))
            {
                _cam.transform.position = focusPos;
                _cam.orthographicSize = focusSize;
            }
        }

        private static float AdaptOrthoForAspect(float design9x16Size)
        {
            var cam = Camera.main;
            float aspect = (cam != null && cam.pixelHeight > 0)
                ? ((float)cam.pixelWidth / cam.pixelHeight)
                : (Screen.height > 0 ? (float)Screen.width / Screen.height : 0.5625f);
            // On tall phones (19.5:9 / 20:9 / 21:9, aspect < 9/16 = 0.5625), scale orthoSize up so horizontal cabin width is NEVER cropped!
            return aspect < 0.5625f ? design9x16Size * (0.5625f / Mathf.Max(0.35f, aspect)) : design9x16Size;
        }

        private bool TryGetPlayerFocusCamera(PlayerStateDto p, MapInitMsg map, out Vector3 focusPos, out float focusSize)
        {
            focusPos = new Vector3(p.x, p.y, -10f);
            focusSize = AdaptOrthoForAspect(6.8f);

            if (p.isConductorPlayer && _tyrantRoot != null)
            {
                focusPos = new Vector3(_tyrantRoot.position.x, _tyrantRoot.position.y, -10f);
                focusSize = AdaptOrthoForAspect(7.0f);
                return true;
            }

            if (p.inBed && p.roomId >= 0 && map?.rooms != null && p.roomId < map.rooms.Length)
            {
                var r = map.rooms[p.roomId];
                float cx = r.insideCol + 0.5f;
                float cy = r.insideRow + 0.5f;
                if (r.interiorTiles != null && r.interiorTiles.Length > 0)
                {
                    float minC = 999f, maxC = -999f, minR = 999f, maxR = -999f;
                    for (int i = 0; i < r.interiorTiles.Length; i++)
                    {
                        var it = r.interiorTiles[i];
                        if (it.col < minC) minC = it.col;
                        if (it.col > maxC) maxC = it.col;
                        if (it.row < minR) minR = it.row;
                        if (it.row > maxR) maxR = it.row;
                    }
                    cx = (minC + maxC + 1f) * 0.5f;
                    cy = (minR + maxR + 1f) * 0.5f - 0.5f;
                }
                focusPos = new Vector3(cx, cy, -10f);
                focusSize = AdaptOrthoForAspect(r.isDualSuite ? 7.4f : 6.6f);
                return true;
            }

            if (_survivors.TryGetValue(p.id, out SurvivorVisual vis) && vis.root != null)
            {
                focusPos = new Vector3(vis.root.position.x, vis.root.position.y, -10f);
                focusSize = AdaptOrthoForAspect(6.8f);
                return true;
            }

            return true;
        }

        public void FocusCameraOnMyRoomOrSelf()
        {
            CameraFollowPlayerId = "";
            var mp = MultiplayerManager.Instance;
            var me = mp?.GetSelfPlayer();
            if (me == null || _cam == null) return;

            if (TryGetPlayerFocusCamera(me, mp.MapData, out Vector3 pos, out float sz))
            {
                _cam.transform.position = pos;
                _cam.orthographicSize = sz;
            }
        }

        public void ToggleFullMapOverview()
        {
            if (_cam == null || MultiplayerManager.Instance?.MapData == null) return;
            CameraFollowPlayerId = "";
            if (_cam.orthographicSize < 14f)
            {
                // Fits entire 28x38 3-carriage train edge-to-edge inside portrait phones (both 9:16 & 20:9)!
                _cam.transform.position = new Vector3(14.0f, 20.6f, -10f);
                _cam.orthographicSize = AdaptOrthoForAspect(24.4f);
            }
            else
            {
                FocusCameraOnMyRoomOrSelf();
            }
        }

        public void BuildWorldFromMapInit(MapInitMsg map)
        {
            ClearWorld();
            _hasFocusedMyBed = false;

            bool IsInteriorOrCorridor(int tc) =>
                tc != GameCatalogClient.TILE_VOID &&
                tc != GameCatalogClient.TILE_WALL &&
                tc != GameCatalogClient.TILE_TRACK;

            // 1. Render 2.5D Lunhui-Style Diorama Architecture:
            //    - Contiguous solid dark-slate ceiling cutaway mass (ZERO noisy [ ] square buttons!)
            //    - Tall 2.5D vertical青灰 plaster & timber back-walls + eerie moonlight train windows on south-facing walls
            //    - Seamless painterly muted slate-teal cabin floors & deep charcoal-slate corridors
            for (int r = 0; r < map.rows; r++)
            {
                for (int c = 0; c < map.cols; c++)
                {
                    int code = map.tiles[r * map.cols + c];
                    if (code == GameCatalogClient.TILE_VOID) continue;

                    GameObject tGo = new GameObject($"T_{c}_{r}");
                    tGo.transform.SetParent(_mapRoot, false);
                    tGo.transform.position = new Vector3(c + 0.5f, r + 0.5f, 0f);
                    SpriteRenderer sr = tGo.AddComponent<SpriteRenderer>();

                    if (code == GameCatalogClient.TILE_WALL)
                    {
                        int southCode = (r - 1 >= 0) ? map.tiles[(r - 1) * map.cols + c] : GameCatalogClient.TILE_VOID;
                        // IMPORTANT: Do NOT treat a vertical-wall TILE_DOOR below (c,r) as room floor,
                        // otherwise the vertical wall pillar above a side doorway turns into a horizontal front-wall panel!
                        bool hasFloorSouth = IsInteriorOrCorridor(southCode) && southCode != GameCatalogClient.TILE_DOOR;

                        if (hasFloorSouth)
                        {
                            // True 2.5D Vertical Room Back-Wall Facade!
                            bool inCabin = southCode == GameCatalogClient.TILE_ROOM_FLOOR ||
                                           southCode == GameCatalogClient.TILE_BED ||
                                           southCode == GameCatalogClient.TILE_ROOM_WALKWAY;
                            bool placeWindow = inCabin && ((c + r * 3) % 4 == 1);
                            sr.sprite = ResourceBank.GetSprite(placeWindow ? "wall_facade_window" : "wall_facade_train");
                            sr.color = Color.white;
                            tGo.transform.position = new Vector3(c + 0.5f, r + 0.52f, 0f);
                            tGo.transform.localScale = new Vector3(1.015f, 1.08f, 1f);
                            sr.sortingOrder = GetDepthOrder(r + 0.45f);
                        }
                        else
                        {
                            // Seamless Solid Cutaway Wall Cross-Section Cap (#11161B) — never clips wide character silhouettes on side walls!
                            sr.sprite = ResourceBank.GetWhiteSquare();
                            sr.color = new Color(0.067f, 0.086f, 0.106f, 1f);
                            tGo.transform.localScale = new Vector3(1.03f, 1.03f, 1f);
                            sr.sortingOrder = 45;

                            // Crisp continuous architectural edge trim only where bordering walkable space
                            Color trimCol = new Color(0.24f, 0.32f, 0.36f, 1f);
                            int trimOrd = 46;
                            if (c - 1 >= 0 && IsInteriorOrCorridor(map.tiles[r * map.cols + (c - 1)]))
                            {
                                var trL = new GameObject("TrimL");
                                trL.transform.SetParent(tGo.transform, false);
                                trL.transform.localPosition = new Vector3(-0.46f, 0f, 0f);
                                trL.transform.localScale = new Vector3(0.08f, 1.02f, 1f);
                                var tSr = trL.AddComponent<SpriteRenderer>();
                                tSr.sprite = ResourceBank.GetWhiteSquare();
                                tSr.color = trimCol;
                                tSr.sortingOrder = trimOrd;
                            }
                            if (c + 1 < map.cols && IsInteriorOrCorridor(map.tiles[r * map.cols + (c + 1)]))
                            {
                                var trR = new GameObject("TrimR");
                                trR.transform.SetParent(tGo.transform, false);
                                trR.transform.localPosition = new Vector3(0.46f, 0f, 0f);
                                trR.transform.localScale = new Vector3(0.08f, 1.02f, 1f);
                                var tSr = trR.AddComponent<SpriteRenderer>();
                                tSr.sprite = ResourceBank.GetWhiteSquare();
                                tSr.color = trimCol;
                                tSr.sortingOrder = trimOrd;
                            }
                            if (r + 1 < map.rows && IsInteriorOrCorridor(map.tiles[(r + 1) * map.cols + c]))
                            {
                                var trT = new GameObject("TrimTop");
                                trT.transform.SetParent(tGo.transform, false);
                                trT.transform.localPosition = new Vector3(0f, 0.46f, 0f);
                                trT.transform.localScale = new Vector3(1.02f, 0.08f, 1f);
                                var tSr = trT.AddComponent<SpriteRenderer>();
                                tSr.sprite = ResourceBank.GetWhiteSquare();
                                tSr.color = trimCol;
                                tSr.sortingOrder = trimOrd;
                            }
                            if (southCode == GameCatalogClient.TILE_DOOR)
                            {
                                // Clean south jamb trim right above a vertical side doorway!
                                var trB = new GameObject("TrimDoorJambSouth");
                                trB.transform.SetParent(tGo.transform, false);
                                trB.transform.localPosition = new Vector3(0f, -0.45f, 0f);
                                trB.transform.localScale = new Vector3(1.02f, 0.10f, 1f);
                                var tSr = trB.AddComponent<SpriteRenderer>();
                                tSr.sprite = ResourceBank.GetWhiteSquare();
                                tSr.color = trimCol;
                                tSr.sortingOrder = trimOrd;
                            }
                        }
                        continue;
                    }

                    string spName = "tile_train_aisle";
                    int order = 1;
                    Color tint = Color.white;
                    tGo.transform.localScale = new Vector3(1.015f, 1.015f, 1f);

                    if (code == GameCatalogClient.TILE_ROOM_FLOOR || code == GameCatalogClient.TILE_ROOM_WALKWAY || code == GameCatalogClient.TILE_BED)
                    {
                        spName = "tile_train_cabin";
                        order = 2;
                        tint = new Color(0.86f, 0.93f, 0.94f, 1f);
                    }
                    else if (code == GameCatalogClient.TILE_CORRIDOR || code == GameCatalogClient.TILE_BULKHEAD)
                    {
                        bool nCorr = r + 1 < map.rows && (map.tiles[(r + 1) * map.cols + c] == GameCatalogClient.TILE_CORRIDOR || map.tiles[(r + 1) * map.cols + c] == GameCatalogClient.TILE_BULKHEAD);
                        bool sCorr = r - 1 >= 0 && (map.tiles[(r - 1) * map.cols + c] == GameCatalogClient.TILE_CORRIDOR || map.tiles[(r - 1) * map.cols + c] == GameCatalogClient.TILE_BULKHEAD);
                        bool wCorr = c - 1 >= 0 && (map.tiles[r * map.cols + (c - 1)] == GameCatalogClient.TILE_CORRIDOR || map.tiles[r * map.cols + (c - 1)] == GameCatalogClient.TILE_BULKHEAD);
                        bool eCorr = c + 1 < map.cols && (map.tiles[r * map.cols + (c + 1)] == GameCatalogClient.TILE_CORRIDOR || map.tiles[r * map.cols + (c + 1)] == GameCatalogClient.TILE_BULKHEAD);
                        bool isVertLane = (nCorr || sCorr) && !(wCorr && eCorr);
                        bool isHorizLane = (wCorr && eCorr) && !(nCorr && sCorr);
                        if (isVertLane)
                        {
                            spName = "tile_train_aisle";
                            order = 1;
                            tint = new Color(0.90f, 0.88f, 0.88f, 1f);
                        }
                        else if (isHorizLane)
                        {
                            spName = "tile_train_aisle";
                            order = 1;
                            tint = new Color(0.88f, 0.86f, 0.86f, 1f);
                            tGo.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                        }
                        else
                        {
                            spName = "tile_train_cabin";
                            order = 1;
                            tint = new Color(0.64f, 0.56f, 0.58f, 1f);
                        }
                    }
                    else if (code == GameCatalogClient.TILE_DOOR)
                    {
                        spName = "tile_train_cabin";
                        order = 1;
                        tint = new Color(0.62f, 0.66f, 0.70f, 1f);
                    }
                    else if (code == GameCatalogClient.TILE_CAGE_FLOOR)
                    {
                        spName = "tile_train_cabin";
                        order = 1;
                        tint = new Color(0.58f, 0.48f, 0.52f, 1f);
                    }
                    else if (code == GameCatalogClient.TILE_TRACK)
                    {
                        // Deep atmospheric dark abyss outside the train carriages (like Lunhui Temple dark cliff framing!)
                        sr.sprite = ResourceBank.GetWhiteSquare();
                        sr.color = new Color(0.048f, 0.062f, 0.076f, 1f);
                        sr.sortingOrder = -3;
                        tGo.transform.localScale = new Vector3(1.03f, 1.03f, 1f);
                        if (c == 1 || c == 26)
                        {
                            var rail = new GameObject("DarkRail");
                            rail.transform.SetParent(tGo.transform, false);
                            rail.transform.localScale = new Vector3(0.10f, 1.02f, 1f);
                            var rSr = rail.AddComponent<SpriteRenderer>();
                            rSr.sprite = ResourceBank.GetWhiteSquare();
                            rSr.color = new Color(0.14f, 0.18f, 0.22f, 0.85f);
                            rSr.sortingOrder = -2;
                        }
                        continue;
                    }
                    else if (code == GameCatalogClient.TILE_PLATFORM)
                    {
                        spName = "tile_train_cabin";
                        order = 1;
                        tint = new Color(0.68f, 0.82f, 0.84f, 1f);
                    }
                    else if (code == GameCatalogClient.TILE_HEAD_CAB)
                    {
                        spName = "tile_train_cabin";
                        order = 2;
                        tint = new Color(0.80f, 0.92f, 0.96f, 1f);
                    }

                    sr.sprite = ResourceBank.GetSprite(spName);
                    sr.color = tint;
                    sr.sortingOrder = order;

                    // Soft 2.5D Wall Base Ambient Occlusion Drop Shadows onto floors
                    if (r + 1 < map.rows && map.tiles[(r + 1) * map.cols + c] == GameCatalogClient.TILE_WALL)
                    {
                        GameObject aoTop = new GameObject("WallShadowTop");
                        aoTop.transform.SetParent(tGo.transform, false);
                        aoTop.transform.localPosition = new Vector3(0f, 0.5f, 0f);
                        aoTop.transform.localScale = new Vector3(4.02f, 0.52f, 1f);
                        var aoSr = aoTop.AddComponent<SpriteRenderer>();
                        aoSr.sprite = ResourceBank.GetWallShadowTopSprite();
                        aoSr.sortingOrder = 4;
                    }
                    if (c - 1 >= 0 && map.tiles[r * map.cols + (c - 1)] == GameCatalogClient.TILE_WALL)
                    {
                        GameObject aoLeft = new GameObject("WallShadowL");
                        aoLeft.transform.SetParent(tGo.transform, false);
                        aoLeft.transform.localPosition = new Vector3(-0.5f, 0f, 0f);
                        aoLeft.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                        aoLeft.transform.localScale = new Vector3(4.02f, 0.26f, 1f);
                        var aoSr = aoLeft.AddComponent<SpriteRenderer>();
                        aoSr.sprite = ResourceBank.GetWallShadowTopSprite();
                        aoSr.color = new Color(1f, 1f, 1f, 0.65f);
                        aoSr.sortingOrder = 4;
                    }
                    if (c + 1 < map.cols && map.tiles[r * map.cols + (c + 1)] == GameCatalogClient.TILE_WALL)
                    {
                        GameObject aoRight = new GameObject("WallShadowR");
                        aoRight.transform.SetParent(tGo.transform, false);
                        aoRight.transform.localPosition = new Vector3(0.5f, 0f, 0f);
                        aoRight.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
                        aoRight.transform.localScale = new Vector3(4.02f, 0.26f, 1f);
                        var aoSr = aoRight.AddComponent<SpriteRenderer>();
                        aoSr.sprite = ResourceBank.GetWallShadowTopSprite();
                        aoSr.color = new Color(1f, 1f, 1f, 0.65f);
                        aoSr.sortingOrder = 4;
                    }

                    // Ultra-subtle buildable slot cross on cabin floor so rooms stay calm & painterly
                    if (code == GameCatalogClient.TILE_ROOM_FLOOR)
                    {
                        CreateBuildPlusDecal(tGo.transform);
                    }
                }
            }

            // 2. Spawn scrolling exterior trackside signal lamps & passing blur streaks on x=0.8 & x=27.2!
            for (int side = 0; side < 2; side++)
            {
                float sx = side == 0 ? 0.85f : 27.15f;
                for (int i = 0; i < 9; i++)
                {
                    GameObject streak = new GameObject($"TrackStreak_{side}_{i}");
                    streak.transform.SetParent(_mapRoot, false);
                    streak.transform.position = new Vector3(sx, i * 4.4f + (side * 2.1f), 0f);
                    streak.transform.localScale = new Vector3(0.18f, 1.65f, 1f);
                    var ssr = streak.AddComponent<SpriteRenderer>();
                    ssr.sprite = ResourceBank.GetWhiteSquare();
                    ssr.color = (i % 3 == 0)
                        ? new Color(1f, 0.28f, 0.24f, 0.52f)
                        : new Color(0.85f, 0.72f, 0.45f, 0.28f);
                    ssr.sortingOrder = -1;
                    _passingStreaks.Add(streak.transform);
                }
            }

            // 3. Station Sliding Side-Door & Platform Sign (Carriage 2 Left Vestibule x=2.5, y=15.5)
            GameObject stDoor = new GameObject("StationSideDoor");
            stDoor.transform.SetParent(_dynamicRoot, false);
            stDoor.transform.position = new Vector3(2.5f, 16.0f, 0f);
            stDoor.transform.localScale = new Vector3(0.45f, 2.0f, 1f);
            var stSr = stDoor.AddComponent<SpriteRenderer>();
            stSr.sprite = ResourceBank.GetWhiteSquare();
            stSr.color = new Color(0.95f, 0.22f, 0.22f, 0.85f);
            stSr.sortingOrder = 14;
            _stationGateVisual = stDoor.transform;

            var stLbl = CreateWorldLandmarkLabel(new Vector3(1.1f, 17.6f, 0f), "【靠站】站台补给区", new Color(0.45f, 0.98f, 0.85f, 0.65f), 0.075f);
            stLbl.GetComponent<MeshRenderer>().sortingOrder = 3;
            var dinLbl = CreateWorldLandmarkLabel(new Vector3(14.0f, 17.2f, 0f), "2号车·午夜餐车大厅", new Color(1f, 0.86f, 0.52f, 0.36f), 0.078f);
            dinLbl.GetComponent<MeshRenderer>().sortingOrder = 3;

            // 4. Locomotive Head Master Emergency Brake Console (Top Nose)
            float hbX = map.headBrakeX > 0 ? map.headBrakeX : 14.0f;
            float hbY = map.headBrakeY > 0 ? map.headBrakeY : 35.0f;
            GameObject brakeGo = new GameObject("HeadBrakeConsole");
            brakeGo.transform.SetParent(_mapRoot, false);
            brakeGo.transform.position = new Vector3(hbX, hbY, 0f);
            brakeGo.transform.localScale = Vector3.one * 1.18f;
            CreateGroundShadow(brakeGo.transform, new Vector3(0f, -0.38f, 0f), new Vector2(1.04f, 0.40f), 7);
            var brkSr = brakeGo.AddComponent<SpriteRenderer>();
            brkSr.sprite = ResourceBank.GetSprite("prop_brake_console");
            brkSr.sortingOrder = GetDepthOrder(hbY);
            _headBrakeLabel = CreateWorldLandmarkLabel(
                new Vector3(hbX, hbY + 1.05f, 0f),
                "【车头】车头紧急制动阀 [锁死: 需破译2座风挡电箱]",
                new Color(1f, 0.88f, 0.35f, 0.95f),
                0.082f
            );
            _headBrakeLabel.GetComponent<MeshRenderer>().sortingOrder = 890;

            // 5. Two Inter-Carriage Bulkhead Switches & Barrier Gates (y=13 & y=25)
            InitBulkheadVisual(0, 13, 10.5f, 14.5f);
            InitBulkheadVisual(1, 25, 17.5f, 24.5f);

            // 6. Build 9 Sleeper Compartments (2.5D Upright Front & Side Doors, 2.5D Berths, Subtle Floor Labels)
            foreach (var rd in map.rooms)
            {
                GameObject arrowGo = new GameObject($"EntryArrow_{rd.roomId}");
                arrowGo.transform.SetParent(_mapRoot, false);
                arrowGo.transform.position = new Vector3(rd.outsideCol + 0.5f, rd.outsideRow + 0.5f, 0f);
                arrowGo.transform.localScale = Vector3.one * 0.58f;
                float dxIn = rd.insideCol - rd.outsideCol;
                float dyIn = rd.insideRow - rd.outsideRow;
                float angle = Mathf.Atan2(dyIn, dxIn) * Mathf.Rad2Deg;
                arrowGo.transform.rotation = Quaternion.Euler(0f, 0f, angle);
                var arrowSr = arrowGo.AddComponent<SpriteRenderer>();
                arrowSr.sprite = ResourceBank.GetSprite("decal_entry_arrow");
                arrowSr.color = new Color(1f, 1f, 1f, 0.55f);
                arrowSr.sortingOrder = 5;

                string traitStr = !string.IsNullOrEmpty(rd.traitLabel) ? $"[{rd.traitLabel}]" : (rd.isDualSuite ? "[2人合住]" : "");
                var rtm = CreateWorldLandmarkLabel(
                    new Vector3(rd.insideCol + 0.5f, rd.insideRow + 0.5f, 0f),
                    $"{rd.name}\n{traitStr}",
                    rd.isDualSuite ? new Color(0.45f, 0.95f, 0.72f, 0.36f) : new Color(0.88f, 0.84f, 0.72f, 0.32f),
                    0.075f
                );
                rtm.GetComponent<MeshRenderer>().sortingOrder = 5;

                // Dusty hand-drawn corner cobwebs in upper corners of each sleeper compartment
                if (rd.interiorTiles != null && rd.interiorTiles.Length > 0)
                {
                    int minC = int.MaxValue, maxC = int.MinValue, maxR = int.MinValue;
                    for (int k = 0; k < rd.interiorTiles.Length; k++)
                    {
                        var it = rd.interiorTiles[k];
                        if (it.col < minC) minC = it.col;
                        if (it.col > maxC) maxC = it.col;
                        if (it.row > maxR) maxR = it.row;
                    }
                    SpawnCornerCobweb(minC + 0.42f, maxR + 0.58f, false);
                    if (maxC > minC) SpawnCornerCobweb(maxC + 0.58f, maxR + 0.58f, true);
                }

                bool isVerticalWall = Mathf.Abs(rd.insideCol - rd.outsideCol) > 0;
                Vector3 closedPos = isVerticalWall
                    ? new Vector3(rd.doorCol + 0.5f, rd.doorRow + 0.5f, 0f)
                    : new Vector3(rd.doorCol + 0.5f, rd.doorRow + 0.39f, 0f);
                // Pocket-door slide: retracts inside the adjacent wall pocket so only jamb/handle peeks out!
                Vector3 slideDir = isVerticalWall ? new Vector3(0f, 0.82f, 0f) : new Vector3(0.84f, 0f, 0f);

                GameObject sillGo = new GameObject($"DoorSill_{rd.roomId}");
                sillGo.transform.SetParent(_mapRoot, false);
                sillGo.transform.position = new Vector3(rd.doorCol + 0.5f, rd.doorRow + (isVerticalWall ? 0.5f : 0.32f), 0f);
                sillGo.transform.localScale = isVerticalWall ? new Vector3(0.68f, 1.02f, 1f) : new Vector3(1.02f, 0.42f, 1f);
                var sillSr = sillGo.AddComponent<SpriteRenderer>();
                sillSr.sprite = ResourceBank.GetWhiteSquare();
                sillSr.color = new Color(0.09f, 0.12f, 0.15f, 0.72f);
                sillSr.sortingOrder = 5;

                GameObject doorRoot = new GameObject($"Door_{rd.roomId}");
                doorRoot.transform.SetParent(_dynamicRoot, false);
                doorRoot.transform.position = closedPos + slideDir;
                CreateGroundShadow(
                    doorRoot.transform,
                    isVerticalWall ? new Vector3(0f, -0.04f, 0f) : new Vector3(0f, -0.26f, 0f),
                    isVerticalWall ? new Vector2(0.82f, 1.04f) : new Vector2(1.04f, 0.38f),
                    7
                );

                // Strict 0°-yaw 45°-overhead Top-Down Oblique Doors (pocket-sorted under adjacent wall cap/facade!)
                GameObject doorSpGo = new GameObject("Sprite");
                doorSpGo.transform.SetParent(doorRoot.transform, false);
                doorSpGo.transform.localRotation = Quaternion.identity;
                doorSpGo.transform.localPosition = Vector3.zero;
                doorSpGo.transform.localScale = isVerticalWall ? new Vector3(1.20f, 1.04f, 1f) : new Vector3(1.04f, 0.83f, 1f);
                SpriteRenderer dSr = doorSpGo.AddComponent<SpriteRenderer>();
                dSr.sprite = ResourceBank.GetSprite(GameCatalogClient.GetDoorSpriteKey(1, isVerticalWall));
                dSr.flipX = false;
                dSr.sortingOrder = isVerticalWall ? 42 : (GetDepthOrder(rd.doorRow + 0.45f) - 2);

                var hpPair = CreateWorldHpBar(doorRoot.transform, new Vector3(0f, 0.68f, 0f), 0.88f, new Color(0.24f, 0.92f, 0.48f));
                hpPair.barRoot.gameObject.SetActive(false);

                // Visible Crimson-Gold Shield Dome Barrier when room.shieldSec > 0 (act_cinnabar / Obey Rule / Paper Altar)
                GameObject shRoot = new GameObject("ShieldDome");
                shRoot.transform.SetParent(doorRoot.transform, false);
                shRoot.transform.localPosition = new Vector3(0f, 0.04f, 0f);
                GameObject shGlowGo = new GameObject("Glow");
                shGlowGo.transform.SetParent(shRoot.transform, false);
                shGlowGo.transform.localScale = Vector3.one * 1.55f;
                var shGlowSr = shGlowGo.AddComponent<SpriteRenderer>();
                shGlowSr.sprite = ResourceBank.GetRadialGlowSprite();
                shGlowSr.color = new Color(1f, 0.72f, 0.22f, 0.52f);
                shGlowSr.sortingOrder = 840;
                GameObject shRingGo = new GameObject("Ring");
                shRingGo.transform.SetParent(shRoot.transform, false);
                shRingGo.transform.localScale = Vector3.one * 1.24f;
                var shRingSr = shRingGo.AddComponent<SpriteRenderer>();
                shRingSr.sprite = ResourceBank.GetHollowRingSprite();
                shRingSr.color = new Color(1f, 0.36f, 0.24f, 0.92f);
                shRingSr.sortingOrder = 842;
                shRoot.SetActive(false);

                var upArrow = CreateUpgradeBadge(doorRoot.transform, new Vector3(0.32f, 0.42f, 0f));

                _doors[rd.roomId] = new DoorVisual
                {
                    root = doorRoot.transform,
                    spritePivot = doorSpGo.transform,
                    doorSr = dSr,
                    shieldDomeRoot = shRoot.transform,
                    shieldDomeSr = shGlowSr,
                    shieldRingSr = shRingSr,
                    shielded = false,
                    hpBarRoot = hpPair.barRoot,
                    hpTrail = hpPair.trail,
                    hpFill = hpPair.fill,
                    trailPct = 1f,
                    upgradeArrow = upArrow,
                    closedPos = closedPos,
                    openPos = closedPos + slideDir,
                    isVerticalWall = isVerticalWall,
                    lastLevel = 1,
                    hitFlashTimer = 0f,
                };

                foreach (var b in rd.beds)
                {
                    GameObject bRoot = new GameObject($"Bed_{rd.roomId}_{b.bedIndex}");
                    bRoot.transform.SetParent(_dynamicRoot, false);
                    bRoot.transform.position = new Vector3(b.col + 0.5f, b.row + 0.52f, 0f);

                    CreateGroundShadow(bRoot.transform, new Vector3(0f, -0.32f, 0f), new Vector2(0.98f, 0.54f), 7);

                    SpriteRenderer bSr = bRoot.AddComponent<SpriteRenderer>();
                    bSr.sprite = ResourceBank.GetSprite("bed_lv1");
                    bSr.sortingOrder = GetDepthOrder(b.row + 0.52f);
                    bRoot.transform.localScale = Vector3.one * 1.08f;

                    GameObject slGo = new GameObject("Sleeper");
                    slGo.transform.SetParent(bRoot.transform, false);
                    slGo.transform.localPosition = new Vector3(0f, 0.14f, 0f);
                    slGo.transform.localScale = Vector3.one * 0.78f;
                    SpriteRenderer slSr = slGo.AddComponent<SpriteRenderer>();
                    slSr.sprite = ResourceBank.GetSprite("male_sleep");
                    slSr.sortingOrder = bSr.sortingOrder + 2;
                    slGo.SetActive(false);

                    GameObject lampGo = new GameObject("BedsideWarmLampPool");
                    lampGo.transform.SetParent(bRoot.transform, false);
                    lampGo.transform.localPosition = new Vector3(0f, -0.04f, 0f);
                    lampGo.transform.localScale = new Vector3(3.45f, 3.05f, 1f);
                    SpriteRenderer lampSr = lampGo.AddComponent<SpriteRenderer>();
                    lampSr.sprite = ResourceBank.GetRadialGlowSprite();
                    lampSr.color = new Color(1f, 0.72f, 0.30f, 0.36f);
                    lampSr.sortingOrder = 6;
                    lampGo.SetActive(false);

                    var bedArrow = CreateUpgradeBadge(bRoot.transform, new Vector3(0.34f, 0.36f, 0f));
                    _beds[$"{rd.roomId}_{b.bedIndex}"] = new BedVisual
                    {
                        root = bRoot.transform,
                        bedSr = bSr,
                        sleeperSr = slSr,
                        lampLightSr = lampSr,
                        upgradeArrow = bedArrow,
                        lastLevel = 1,
                        zzzTimer = UnityEngine.Random.Range(1.0f, 3.5f),
                    };
                }
            }

            var tailLbl = CreateWorldLandmarkLabel(new Vector3(14.0f, 3.2f, 0f), "[3号尾车] 红雾检票口", new Color(1f, 0.42f, 0.42f, 0.55f), 0.085f);
            tailLbl.GetComponent<MeshRenderer>().sortingOrder = 5;

            // 7. Init Faceless Conductor Boss visual
            InitTyrantVisual();

            if (_cam != null)
            {
                _cam.transform.position = new Vector3(14.0f, 16.0f, -10f);
                _cam.orthographicSize = AdaptOrthoForAspect(6.5f);
            }
        }

        private void SpawnCornerCobweb(float wx, float wy, bool flipX)
        {
            GameObject webGo = new GameObject("CobwebDecal");
            webGo.transform.SetParent(_mapRoot, false);
            webGo.transform.position = new Vector3(wx, wy, 0f);
            webGo.transform.localScale = Vector3.one * 0.92f;
            var wSr = webGo.AddComponent<SpriteRenderer>();
            wSr.sprite = ResourceBank.GetSprite("decal_cobweb_corner");
            wSr.flipX = flipX;
            wSr.color = new Color(0.86f, 0.90f, 0.92f, 0.54f);
            wSr.sortingOrder = 5;
        }

        private void CreateBuildPlusDecal(Transform tileTransform)
        {
            Color plusCol = new Color(0.75f, 0.86f, 0.90f, 0.13f);
            GameObject hBar = new GameObject("PlusH");
            hBar.transform.SetParent(tileTransform, false);
            hBar.transform.localScale = new Vector3(0.14f, 0.026f, 1f);
            var hSr = hBar.AddComponent<SpriteRenderer>();
            hSr.sprite = ResourceBank.GetWhiteSquare();
            hSr.color = plusCol;
            hSr.sortingOrder = 3;

            GameObject vBar = new GameObject("PlusV");
            vBar.transform.SetParent(tileTransform, false);
            vBar.transform.localScale = new Vector3(0.026f, 0.14f, 1f);
            var vSr = vBar.AddComponent<SpriteRenderer>();
            vSr.sprite = ResourceBank.GetWhiteSquare();
            vSr.color = plusCol;
            vSr.sortingOrder = 3;
        }

        private SpriteRenderer CreateGroundShadow(Transform parent, Vector3 localPos, Vector2 scale, int sortingOrder)
        {
            GameObject shGo = new GameObject("GroundShadow");
            shGo.transform.SetParent(parent, false);
            shGo.transform.localPosition = localPos;
            shGo.transform.localScale = new Vector3(scale.x, scale.y, 1f);
            SpriteRenderer sr = shGo.AddComponent<SpriteRenderer>();
            sr.sprite = ResourceBank.GetSoftShadowSprite();
            sr.sortingOrder = sortingOrder;
            return sr;
        }

        private InspectIndicator CreateInspectIndicator(Transform parent, Vector3 localOffset)
        {
            GameObject root = new GameObject("InspectBadge");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localOffset;

            GameObject bgGo = new GameObject("BadgeBg");
            bgGo.transform.SetParent(root.transform, false);
            bgGo.transform.localScale = Vector3.one * 0.56f;
            var bgSr = bgGo.AddComponent<SpriteRenderer>();
            bgSr.sprite = ResourceBank.GetInspectBadgeSprite();
            bgSr.sortingOrder = 910;

            GameObject ringGo = new GameObject("ProgressRing");
            ringGo.transform.SetParent(root.transform, false);
            ringGo.transform.localScale = Vector3.one * 0.60f;
            var ringSr = ringGo.AddComponent<SpriteRenderer>();
            ringSr.sprite = ResourceBank.GetProgressArcSprite(0);
            ringSr.sortingOrder = 911;

            GameObject magGo = new GameObject("Magnifier");
            magGo.transform.SetParent(root.transform, false);
            magGo.transform.localScale = Vector3.one * 0.72f;
            var magSr = magGo.AddComponent<SpriteRenderer>();
            magSr.sprite = ResourceBank.GetSprite("ui_magnifier");
            magSr.sortingOrder = 912;

            return new InspectIndicator
            {
                root = root.transform,
                badgeBg = bgSr,
                ringSr = ringSr,
                magSr = magSr,
            };
        }

        private void UpdateInspectIndicator(InspectIndicator ind, bool searched, int searchPct, Vector3 baseLocalPos)
        {
            if (ind == null || ind.root == null) return;
            float bob = Mathf.Sin(Time.time * 4.2f + ind.root.GetInstanceID() * 0.1f) * 0.055f;

            if (searched)
            {
                // State 3 (Ref Img 5): Sleek purple spent octagonal badge + purple magnifier!
                ind.root.localPosition = baseLocalPos + new Vector3(0f, 0.06f, 0f);
                ind.badgeBg.gameObject.SetActive(true);
                ind.badgeBg.color = new Color(0.85f, 0.55f, 1f, 0.90f);
                ind.ringSr.gameObject.SetActive(true);
                ind.ringSr.sprite = ResourceBank.GetProgressArcSprite(100);
                ind.ringSr.color = new Color(0.66f, 0.24f, 0.95f, 0.88f);
                ind.magSr.color = new Color(0.78f, 0.38f, 1f, 0.95f);
                ind.magSr.transform.localScale = Vector3.one * 0.44f;
            }
            else if (searchPct > 0)
            {
                // State 2 (Ref Img 4): Dark octagonal badge + glowing emerald green 360° progress ring!
                ind.root.localPosition = baseLocalPos + new Vector3(0f, 0.10f, 0f);
                ind.badgeBg.gameObject.SetActive(true);
                ind.badgeBg.color = Color.white;
                ind.ringSr.gameObject.SetActive(true);
                ind.ringSr.sprite = ResourceBank.GetProgressArcSprite(searchPct);
                ind.ringSr.color = new Color(0.20f, 0.96f, 0.46f, 1f);
                ind.magSr.color = new Color(0.32f, 1f, 0.56f, 1f);
                float pulse = 0.48f + Mathf.Sin(Time.time * 12f) * 0.025f;
                ind.magSr.transform.localScale = Vector3.one * pulse;
            }
            else
            {
                // State 1 (Ref Img 3): Clean floating vintage hand-drawn magnifying glass!
                ind.root.localPosition = baseLocalPos + new Vector3(0f, bob, 0f);
                ind.badgeBg.gameObject.SetActive(false);
                ind.ringSr.gameObject.SetActive(false);
                ind.magSr.color = Color.white;
                ind.magSr.transform.localScale = Vector3.one * 0.72f;
            }
        }

        private TextMesh CreateWorldLandmarkLabel(Vector3 pos, string text, Color col, float charSize)
        {
            GameObject go = new GameObject("LandmarkLbl");
            go.transform.SetParent(_mapRoot, false);
            go.transform.position = pos;
            TextMesh tm = go.AddComponent<TextMesh>();
            tm.font = ResourceBank.GetFont();
            tm.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
            tm.GetComponent<MeshRenderer>().sortingOrder = 15;
            tm.text = text;
            tm.fontSize = 26;
            tm.characterSize = charSize;
            tm.fontStyle = FontStyle.Bold;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = col;
            return tm;
        }

        private void InitBulkheadVisual(int gateId, int row, float swX, float swY)
        {
            GameObject swGo = new GameObject($"BulkheadSwitch_{gateId}");
            swGo.transform.SetParent(_dynamicRoot, false);
            swGo.transform.position = new Vector3(swX, swY, 0f);
            swGo.transform.localScale = Vector3.one * 0.98f;
            CreateGroundShadow(swGo.transform, new Vector3(0f, -0.38f, 0f), new Vector2(0.88f, 0.36f), 7);
            var swSr = swGo.AddComponent<SpriteRenderer>();
            swSr.sprite = ResourceBank.GetSprite("prop_gate_switch");
            swSr.sortingOrder = GetDepthOrder(swY);

            var inspect = CreateInspectIndicator(swGo.transform, new Vector3(0f, 0.64f, 0f));
            var lbl = CreateWorldLandmarkLabel(new Vector3(swX, swY - 0.56f, 0f), "风挡破译闸", new Color(0.58f, 0.88f, 0.94f, 0.55f), 0.065f);
            lbl.GetComponent<MeshRenderer>().sortingOrder = 6;

            GameObject leftB = CreateBarrierBeam(new Vector3(9.0f, row + 0.5f, 0f));
            GameObject rightB = CreateBarrierBeam(new Vector3(19.0f, row + 0.5f, 0f));

            _bulkheads[gateId] = new BulkheadVisual
            {
                switchRoot = swGo.transform,
                inspect = inspect,
                switchLabel = lbl,
                leftBarrier = leftB,
                rightBarrier = rightB,
                decrypted = false,
                closed = false,
                searchPct = 0,
            };
        }

        private GameObject CreateBarrierBeam(Vector3 pos)
        {
            GameObject b = new GameObject("BulkheadBeam");
            b.transform.SetParent(_dynamicRoot, false);
            b.transform.position = pos;
            b.transform.localScale = new Vector3(2.0f, 0.55f, 1f);
            var sr = b.AddComponent<SpriteRenderer>();
            sr.sprite = ResourceBank.GetWhiteSquare();
            sr.color = new Color(0.2f, 0.92f, 1f, 0.78f);
            sr.sortingOrder = GetDepthOrder(pos.y);
            b.SetActive(false);
            return b;
        }

        private void InitTyrantVisual()
        {
            GameObject go = new GameObject("ConductorBoss");
            go.transform.SetParent(_dynamicRoot, false);
            go.transform.position = new Vector3(14.0f, 3.5f, 0f);
            _tyrantRoot = go.transform;
            _tyrantTargetPos = go.transform.position;

            CreateGroundShadow(go.transform, new Vector3(0f, -0.46f, 0f), new Vector2(1.18f, 0.44f), 8);

            GameObject auraGo = new GameObject("BossCrimsonAura");
            auraGo.transform.SetParent(go.transform, false);
            auraGo.transform.localPosition = new Vector3(0f, -0.18f, 0f);
            auraGo.transform.localScale = new Vector3(2.85f, 2.15f, 1f);
            _tyrantAuraSr = auraGo.AddComponent<SpriteRenderer>();
            _tyrantAuraSr.sprite = ResourceBank.GetRadialGlowSprite();
            _tyrantAuraSr.color = new Color(0.76f, 0.14f, 0.16f, 0.34f);
            _tyrantAuraSr.sortingOrder = 7;

            GameObject spGo = new GameObject("BossSprite");
            spGo.transform.SetParent(go.transform, false);
            spGo.transform.localScale = Vector3.one * 1.48f;
            _tyrantSr = spGo.AddComponent<SpriteRenderer>();
            _tyrantSr.sprite = ResourceBank.GetSprite("conductor_walk_1");
            _tyrantSr.sortingOrder = GetDepthOrder(3.5f);

            var hpPair = CreateWorldHpBar(go.transform, new Vector3(0f, 0.96f, 0f), 1.24f, new Color(0.95f, 0.96f, 0.98f));
            _tyrantHpTrail = hpPair.trail;
            _tyrantHpFill = hpPair.fill;
            _tyrantTrailPct = 1f;
            _tyrantTargetPct = 1f;

            GameObject lblGo = new GameObject("BossTitle");
            lblGo.transform.SetParent(go.transform, false);
            lblGo.transform.localPosition = new Vector3(0f, 1.24f, 0f);
            _tyrantLabel = lblGo.AddComponent<TextMesh>();
            _tyrantLabel.font = ResourceBank.GetFont();
            _tyrantLabel.GetComponent<MeshRenderer>().sharedMaterial = _tyrantLabel.font.material;
            _tyrantLabel.GetComponent<MeshRenderer>().sortingOrder = 892;
            _tyrantLabel.text = "无面检票员 Lv.1";
            _tyrantLabel.fontSize = 28;
            _tyrantLabel.characterSize = 0.088f;
            _tyrantLabel.fontStyle = FontStyle.Bold;
            _tyrantLabel.anchor = TextAnchor.MiddleCenter;
            _tyrantLabel.color = new Color(1f, 0.46f, 0.42f);
        }

        public void SyncState(StateSyncMsg state)
        {
            if (state == null || MultiplayerManager.Instance?.MapData == null) return;
            string myId = MultiplayerManager.Instance.SelfPlayerId;
            PlayerStateDto me = MultiplayerManager.Instance.GetSelfPlayer();

            // 1. Sync Station Gate, Head Cab Label & Bulkheads
            if (_stationGateVisual != null)
            {
                _stationGateVisual.gameObject.SetActive(!state.stationOpen);
            }
            if (_headBrakeLabel != null)
            {
                _headBrakeLabel.text = state.headCabOpen
                    ? $"【车头】车头制动阀 [已开启! 拉闸进度 {state.brakePct}%]"
                    : $"【车头】车头制动阀 [锁死: 电箱破译 {state.brakeDecryptPct}%]";
                _headBrakeLabel.color = state.headCabOpen
                    ? new Color(0.35f, 1f, 0.65f, 1f)
                    : new Color(1f, 0.85f, 0.35f, 0.9f);
            }
            if (state.bulkheads != null)
            {
                foreach (var bh in state.bulkheads)
                {
                    if (_bulkheads.TryGetValue(bh.gateId, out BulkheadVisual bv))
                    {
                        bv.leftBarrier.SetActive(bh.closed);
                        bv.rightBarrier.SetActive(bh.closed);
                        bv.decrypted = bh.decrypted;
                        bv.closed = bh.closed;
                        bv.searchPct = bh.searchPct;
                        bv.switchLabel.text = bh.closed
                            ? $"气密落锁({bh.closedSec}s)"
                            : (bh.decrypted ? "风挡电闸[已破译]" : "风挡破译闸");
                    }
                }
            }

            // 2. Sync Loot Crates (Station & Dining Car)
            HashSet<string> activeLootIds = new HashSet<string>();
            if (state.lootCrates != null)
            {
                foreach (var lc in state.lootCrates)
                {
                    activeLootIds.Add(lc.id);
                    if (!_loots.TryGetValue(lc.id, out LootVisual lv))
                    {
                        lv = CreateLootVisual(lc);
                        _loots[lc.id] = lv;
                    }
                    lv.root.position = new Vector3(lc.x, lc.y, 0f);
                    lv.searched = lc.searched;
                    lv.searchPct = lc.searchPct;
                    lv.sr.color = lc.searched ? new Color(0.62f, 0.62f, 0.68f, 0.82f) : lv.baseTint;
                }
            }
            List<string> staleLoots = new List<string>();
            foreach (var kv in _loots)
            {
                if (!activeLootIds.Contains(kv.Key))
                {
                    Destroy(kv.Value.root.gameObject);
                    staleLoots.Add(kv.Key);
                }
            }
            foreach (var k in staleLoots) _loots.Remove(k);

            // 2B. Sync Physical Ground Loot Drops (with Quality Light Pools!)
            HashSet<string> activeDropIds = new HashSet<string>();
            if (state.groundDrops != null)
            {
                foreach (var gd in state.groundDrops)
                {
                    activeDropIds.Add(gd.id);
                    if (!_groundDrops.TryGetValue(gd.id, out GroundDropVisual gdv))
                    {
                        gdv = CreateGroundDropVisual(gd);
                        _groundDrops[gd.id] = gdv;
                    }
                    gdv.landPos = new Vector3(gd.x, gd.y, 0f);
                }
            }
            List<string> staleDrops = new List<string>();
            foreach (var kv in _groundDrops)
            {
                if (!activeDropIds.Contains(kv.Key))
                {
                    Destroy(kv.Value.root.gameObject);
                    staleDrops.Add(kv.Key);
                }
            }
            foreach (var k in staleDrops) _groundDrops.Remove(k);

            // 3. Sync Survivors & Ghost Paper Cranes
            HashSet<string> activePlayers = new HashSet<string>();
            var playerMap = new Dictionary<string, PlayerStateDto>();
            if (state.players != null)
            {
                foreach (var p in state.players)
                {
                    playerMap[p.id] = p;
                    activePlayers.Add(p.id);
                    if (!_survivors.TryGetValue(p.id, out SurvivorVisual sv))
                    {
                        sv = CreateSurvivorVisual(p, p.id == myId);
                        _survivors[p.id] = sv;
                    }
                    sv.avatarIdx = p.avatarIdx;
                    sv.isGhost = p.isGhost;
                    bool showChar = state.phase != "MATCHING" && !p.isConductorPlayer && ((p.alive && !p.inBed) || p.isGhost);
                    sv.root.gameObject.SetActive(showChar);
                    sv.targetPos = new Vector3(p.x, p.y, 0f);
                    if (Vector3.Distance(sv.root.position, sv.targetPos) > 4.5f)
                    {
                        sv.root.position = sv.targetPos;
                    }

                    string roleBadge = GameCatalogClient.GetRole(p.roleId).badge;
                    if (p.isGhost)
                    {
                        sv.nameText.text = $"★灵鹤·{p.name}";
                        sv.nameText.color = new Color(0.5f, 0.95f, 1f);
                    }
                    else
                    {
                        sv.nameText.text = p.id == myId ? $"▼ [{roleBadge}]{p.name}" : $"[{roleBadge}]{p.name}";
                        sv.nameText.color = p.id == myId
                            ? new Color(0.35f, 1f, 0.55f)
                            : (!p.isBot ? new Color(0.4f, 0.85f, 1f) : new Color(0.92f, 0.95f, 1f));
                    }
                }
            }

            List<string> deadKeys = new List<string>();
            foreach (var kv in _survivors)
            {
                if (!activePlayers.Contains(kv.Key))
                {
                    Destroy(kv.Value.root.gameObject);
                    deadKeys.Add(kv.Key);
                }
            }
            foreach (var k in deadKeys) _survivors.Remove(k);

            if (me != null && me.inBed && !_hasFocusedMyBed)
            {
                _hasFocusedMyBed = true;
                FocusCameraOnMyRoomOrSelf();
            }
            else if (me != null && !me.inBed)
            {
                _hasFocusedMyBed = false;
            }

            // 4. Sync Rooms, Doors, Beds, and Structures
            HashSet<string> activeStructKeys = new HashSet<string>();
            _turretByCoord.Clear();
            if (state.rooms != null)
            {
                foreach (var rm in state.rooms)
                {
                    bool isMyRoom = me != null && me.inBed && me.roomId == rm.roomId && me.alive;

                    if (_doors.TryGetValue(rm.roomId, out DoorVisual dv))
                    {
                        dv.root.gameObject.SetActive(!rm.doorBroken);
                        if (!rm.doorBroken)
                        {
                            dv.doorSr.sprite = ResourceBank.GetSprite(GameCatalogClient.GetDoorSpriteKey(rm.doorLevel, dv.isVerticalWall));
                            dv.lastLevel = rm.doorLevel;
                            Vector3 desiredDoorPos = rm.doorClosed ? dv.closedPos : dv.openPos;
                            dv.root.position = Vector3.Lerp(dv.root.position, desiredDoorPos, 0.35f);
                            dv.doorSr.sortingOrder = dv.isVerticalWall ? 42 : (GetDepthOrder(Mathf.Floor(dv.closedPos.y) + 0.45f) - 2);

                            bool showHp = rm.doorHp < rm.doorMaxHp || rm.repairing;
                            dv.hpBarRoot.gameObject.SetActive(showHp);
                            if (showHp)
                            {
                                float pct = Mathf.Clamp01((float)rm.doorHp / Mathf.Max(1, rm.doorMaxHp));
                                if (pct > dv.trailPct) dv.trailPct = pct;
                                dv.hpFill.localScale = new Vector3(pct, 1f, 1f);
                                dv.hpFill.localPosition = new Vector3((pct - 1f) * 0.5f, 0f, 0f);
                            }

                            dv.shielded = rm.shieldSec > 0;
                            if (dv.shieldDomeRoot != null)
                            {
                                dv.shieldDomeRoot.gameObject.SetActive(dv.shielded);
                            }

                            bool canUpgDoor = false;
                            if (isMyRoom && rm.doorLevel < GameCatalogClient.DoorLevels.Length)
                            {
                                var nxt = GameCatalogClient.DoorLevels[rm.doorLevel];
                                canUpgDoor = me.gold >= nxt.costGold && me.power >= nxt.costPower;
                            }
                            dv.upgradeArrow.gameObject.SetActive(canUpgDoor);
                        }
                    }

                    if (rm.beds != null)
                    {
                        foreach (var b in rm.beds)
                        {
                            if (_beds.TryGetValue($"{rm.roomId}_{b.bedIndex}", out BedVisual bv))
                            {
                                bv.bedSr.sprite = ResourceBank.GetSprite(GameCatalogClient.GetBedSpriteKey(b.level));
                                bv.lastLevel = b.level;

                                bool occupied = !string.IsNullOrEmpty(b.occupantId) && playerMap.ContainsKey(b.occupantId) && playerMap[b.occupantId].alive;
                                bv.sleeperSr.gameObject.SetActive(occupied);
                                if (bv.lampLightSr != null) bv.lampLightSr.gameObject.SetActive(occupied);
                                if (occupied)
                                {
                                    var occ = playerMap[b.occupantId];
                                    bv.sleeperSr.sprite = ResourceBank.GetSprite(occ.avatarIdx == 0 ? "male_sleep" : "female_sleep");
                                }

                                bool canUpgBed = false;
                                if (isMyRoom && b.occupantId == myId && b.level < GameCatalogClient.BedLevels.Length)
                                {
                                    var nxt = GameCatalogClient.BedLevels[b.level];
                                    bool doorOk = nxt.reqDoorLevel <= 0 || rm.doorLevel >= nxt.reqDoorLevel;
                                    canUpgBed = doorOk && me.gold >= nxt.costGold && me.power >= nxt.costPower;
                                }
                                bv.upgradeArrow.gameObject.SetActive(canUpgBed);
                            }
                        }
                    }

                    if (rm.structures != null)
                    {
                        foreach (var st in rm.structures)
                        {
                            string sKey = $"{rm.roomId}_{st.col}_{st.row}";
                            activeStructKeys.Add(sKey);
                            if (!_structures.TryGetValue(sKey, out StructureVisual stv))
                            {
                                stv = CreateStructureVisual(st.col, st.row);
                                _structures[sKey] = stv;
                            }

                            bool isBmWonder = st.typeId != null && st.typeId.StartsWith("bm_");
                            if (stv.lastType != st.typeId || stv.lastLevel != st.level || stv.lastAltarCd != st.altarCd)
                            {
                                if (stv.lastLevel > 0 && st.level > stv.lastLevel)
                                {
                                    stv.popTimer = 0.24f;
                                }
                                stv.lastType = st.typeId;
                                stv.lastLevel = st.level;
                                stv.lastAltarCd = st.altarCd;
                                stv.sr.sprite = ResourceBank.GetSprite(GameCatalogClient.GetStructureSpriteKey(st.typeId, st.level));
                                stv.lvlText.text = (st.typeId == "bm_paper_altar" && st.altarCd > 0)
                                    ? $"Lv.{st.level}({st.altarCd}s)"
                                    : (isBmWonder ? $"★Lv.{st.level}" : $"Lv.{st.level}");
                                stv.lvlText.color = isBmWonder
                                    ? new Color(1f, 0.88f, 0.36f, 0.98f)
                                    : new Color(0.88f, 0.92f, 0.95f, 0.90f);
                                if (stv.bmAuraSr != null) stv.bmAuraSr.gameObject.SetActive(isBmWonder);
                            }
                            stv.sr.color = st.stunned ? new Color(0.5f, 0.5f, 0.6f, 0.8f) : Color.white;

                            if (st.typeId == "sentry_gun" || st.typeId == "steam_valve" || st.typeId == "eye_drone" || st.typeId == "bm_flare_cannon")
                            {
                                _turretByCoord[$"{st.col}_{st.row}"] = stv;
                            }

                            bool canUpgSt = false;
                            if (isMyRoom && st.ownerId == myId)
                            {
                                var spec = GameCatalogClient.GetSpec(st.typeId);
                                if (st.level < spec.levels.Length)
                                {
                                    var nxt = spec.levels[st.level];
                                    canUpgSt = me.gold >= nxt.costGold && me.power >= nxt.costPower;
                                }
                            }
                            stv.upgradeArrow.gameObject.SetActive(canUpgSt);
                        }
                    }
                }
            }

            List<string> staleStructs = new List<string>();
            foreach (var kv in _structures)
            {
                if (!activeStructKeys.Contains(kv.Key))
                {
                    Destroy(kv.Value.root.gameObject);
                    staleStructs.Add(kv.Key);
                }
            }
            foreach (var k in staleStructs) _structures.Remove(k);

            // 5. Sync Faceless Conductor Boss
            if (state.tyrant != null && _tyrantRoot != null)
            {
                bool visible = state.phase != "MATCHING" && state.tyrant.state != "DEAD";
                _tyrantRoot.gameObject.SetActive(visible);
                if (visible)
                {
                    _tyrantTargetPos = new Vector3(state.tyrant.x, state.tyrant.y, 0f);
                    if (Vector3.Distance(_tyrantRoot.position, _tyrantTargetPos) > 5f)
                    {
                        _tyrantRoot.position = _tyrantTargetPos;
                    }
                    _tyrantLevel = Mathf.Max(1, state.tyrant.level);
                    _tyrantState = state.tyrant.state ?? "HUNTING";
                    _tyrantBerserk = state.tyrant.berserk;

                    if (state.tyrant.targetRoomId >= 0 && _doors.TryGetValue(state.tyrant.targetRoomId, out DoorVisual tdv))
                    {
                        Vector3 d = tdv.closedPos - _tyrantTargetPos;
                        if (d.sqrMagnitude > 0.01f) _tyrantAttackDoorDir = d.normalized;
                    }

                    string bossOwnerTag = "";
                    if (!string.IsNullOrEmpty(state.conductorPlayerId) && playerMap.TryGetValue(state.conductorPlayerId, out PlayerStateDto cp))
                    {
                        bossOwnerTag = $" ({cp.name})";
                    }
                    _tyrantLabel.text = state.tyrant.berserk ? $"{state.tyrant.title}{bossOwnerTag} [狂暴!]" : $"{state.tyrant.title}{bossOwnerTag}";

                    float pct = Mathf.Clamp01((float)state.tyrant.hp / Mathf.Max(1, state.tyrant.maxHp));
                    _tyrantTargetPct = pct;
                    if (pct > _tyrantTrailPct) _tyrantTrailPct = pct;
                    _tyrantHpFill.localScale = new Vector3(pct, 1f, 1f);
                    _tyrantHpFill.localPosition = new Vector3((pct - 1f) * 0.5f, 0f, 0f);
                }
            }

            // 6. Sync Visible Corridor Decoy Lantern Entity (act_decoy_lamp)
            SyncDecoyBeaconVisual(state);
        }

        private void SyncDecoyBeaconVisual(StateSyncMsg state)
        {
            bool show = state != null && state.decoySec > 0 && state.decoyX > 0.1f && state.decoyY > 0.1f;
            if (!show)
            {
                if (_decoyRoot != null) _decoyRoot.gameObject.SetActive(false);
                return;
            }
            if (_decoyRoot == null)
            {
                GameObject root = new GameObject("DecoyLanternWorld");
                root.transform.SetParent(_dynamicRoot, false);

                GameObject poolGo = new GameObject("CyanPool");
                poolGo.transform.SetParent(root.transform, false);
                poolGo.transform.localPosition = new Vector3(0f, -0.22f, 0f);
                poolGo.transform.localScale = new Vector3(1.85f, 0.92f, 1f);
                _decoyGlowSr = poolGo.AddComponent<SpriteRenderer>();
                _decoyGlowSr.sprite = ResourceBank.GetRadialGlowSprite();
                _decoyGlowSr.color = new Color(0.18f, 0.96f, 0.88f, 0.62f);
                _decoyGlowSr.sortingOrder = 10;

                GameObject ringGo = new GameObject("LureRing");
                ringGo.transform.SetParent(root.transform, false);
                ringGo.transform.localPosition = new Vector3(0f, -0.22f, 0f);
                ringGo.transform.localScale = new Vector3(1.65f, 0.88f, 1f);
                _decoyRingSr = ringGo.AddComponent<SpriteRenderer>();
                _decoyRingSr.sprite = ResourceBank.GetHollowRingSprite();
                _decoyRingSr.color = new Color(0.28f, 1f, 0.92f, 0.90f);
                _decoyRingSr.sortingOrder = 11;

                GameObject bodyGo = new GameObject("LanternBody");
                bodyGo.transform.SetParent(root.transform, false);
                bodyGo.transform.localScale = Vector3.one * 1.12f;
                _decoyBodySr = bodyGo.AddComponent<SpriteRenderer>();
                _decoyBodySr.sprite = ResourceBank.GetSprite("fx_decoy_lamp_world");
                _decoyBodySr.sortingOrder = 830;
                _decoyBodyPivot = bodyGo.transform;

                GameObject lblGo = new GameObject("DecoyLabel");
                lblGo.transform.SetParent(root.transform, false);
                lblGo.transform.localPosition = new Vector3(0f, 0.78f, 0f);
                _decoyLabel = lblGo.AddComponent<TextMesh>();
                _decoyLabel.font = ResourceBank.GetFont();
                _decoyLabel.GetComponent<MeshRenderer>().sharedMaterial = _decoyLabel.font.material;
                _decoyLabel.GetComponent<MeshRenderer>().sortingOrder = 935;
                _decoyLabel.fontSize = 26;
                _decoyLabel.characterSize = 0.082f;
                _decoyLabel.fontStyle = FontStyle.Bold;
                _decoyLabel.anchor = TextAnchor.MiddleCenter;
                _decoyLabel.color = new Color(0.45f, 1f, 0.94f, 1f);

                _decoyRoot = root.transform;
            }
            _decoyRoot.gameObject.SetActive(true);
            _decoyRoot.position = new Vector3(state.decoyX, state.decoyY, 0f);
            _decoyBodySr.sortingOrder = GetDepthOrder(state.decoyY) + 12;
            _decoyLabel.text = $"★星蓝诱饵灯 {state.decoySec}s";
        }

        private LootVisual CreateLootVisual(LootCrateDto lc)
        {
            GameObject go = new GameObject($"Loot_{lc.id}");
            go.transform.SetParent(_dynamicRoot, false);
            go.transform.position = new Vector3(lc.x, lc.y, 0f);
            go.transform.localScale = Vector3.one * 0.98f;

            CreateGroundShadow(go.transform, new Vector3(0f, -0.36f, 0f), new Vector2(0.98f, 0.38f), 7);

            bool isPassBox = lc.kind == "pass_box";
            bool isTicketChest = lc.kind == "ticket_chest";
            Color tint = Color.white;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ResourceBank.GetSprite(isPassBox ? "prop_pass_box" : "prop_vending");
            sr.color = tint;
            sr.sortingOrder = GetDepthOrder(lc.y);

            // Crisp micro-label so each randomized crate type is recognizable at a glance
            GameObject lblGo = new GameObject("CrateLabel");
            lblGo.transform.SetParent(go.transform, false);
            lblGo.transform.localPosition = new Vector3(0f, -0.52f, 0f);
            TextMesh tm = lblGo.AddComponent<TextMesh>();
            tm.font = ResourceBank.GetFont();
            tm.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
            tm.GetComponent<MeshRenderer>().sortingOrder = sr.sortingOrder + 4;
            tm.text = isPassBox ? "秘藏票匣" : (isTicketChest ? "遗失行李箱" : "补给箱");
            tm.fontSize = 22;
            tm.characterSize = 0.068f;
            tm.fontStyle = FontStyle.Bold;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.color = isPassBox
                ? new Color(1f, 0.86f, 0.36f, 0.95f)
                : (isTicketChest ? new Color(0.92f, 0.92f, 0.86f, 0.90f) : new Color(0.58f, 0.95f, 0.82f, 0.92f));

            var inspect = CreateInspectIndicator(go.transform, new Vector3(0f, 0.58f, 0f));

            return new LootVisual
            {
                root = go.transform,
                sr = sr,
                inspect = inspect,
                searched = lc.searched,
                searchPct = lc.searchPct,
                popTimer = 0.28f,
                baseTint = tint,
            };
        }

        private GroundDropVisual CreateGroundDropVisual(GroundDropDto gd)
        {
            Vector3 origin = (gd.originX > 0.1f || gd.originY > 0.1f)
                ? new Vector3(gd.originX, gd.originY, 0f)
                : new Vector3(gd.x, gd.y, 0f);
            Vector3 land = new Vector3(gd.x, gd.y, 0f);

            GameObject root = new GameObject($"GroundDrop_{gd.id}");
            root.transform.SetParent(_dynamicRoot, false);
            root.transform.position = origin;

            Color qualityCol = gd.kind == "soul_blue"
                ? new Color(0.10f, 0.65f, 1.0f, 0.92f)
                : (gd.kind == "pass_gold" ? new Color(1.0f, 0.76f, 0.18f, 0.95f) : new Color(0.24f, 0.94f, 0.54f, 0.90f));

            string spriteName = gd.kind == "soul_blue"
                ? "drop_soul_blue"
                : (gd.kind == "pass_gold" ? "drop_pass_gold" : "drop_gold_bag");

            GameObject poolGo = new GameObject("QualityPool");
            poolGo.transform.SetParent(root.transform, false);
            poolGo.transform.localPosition = new Vector3(0f, -0.24f, 0f);
            poolGo.transform.localScale = new Vector3(1.12f, 0.46f, 1f);
            var poolSr = poolGo.AddComponent<SpriteRenderer>();
            poolSr.sprite = ResourceBank.GetRadialGlowSprite();
            poolSr.color = qualityCol;
            poolSr.sortingOrder = 10;

            GameObject beamGo = new GameObject("QualityBeam");
            beamGo.transform.SetParent(root.transform, false);
            beamGo.transform.localPosition = new Vector3(0f, 0.12f, 0f);
            beamGo.transform.localScale = new Vector3(0.56f, 0.92f, 1f);
            var beamSr = beamGo.AddComponent<SpriteRenderer>();
            beamSr.sprite = ResourceBank.GetRadialGlowSprite();
            beamSr.color = new Color(qualityCol.r, qualityCol.g, qualityCol.b, 0.36f);
            beamSr.sortingOrder = 11;

            CreateGroundShadow(root.transform, new Vector3(0f, -0.25f, 0f), new Vector2(0.58f, 0.22f), 9);

            GameObject pivot = new GameObject("ItemPivot");
            pivot.transform.SetParent(root.transform, false);
            pivot.transform.localScale = Vector3.one * 0.72f;
            var itemSr = pivot.AddComponent<SpriteRenderer>();
            itemSr.sprite = ResourceBank.GetSprite(spriteName);
            itemSr.sortingOrder = GetDepthOrder(land.y);

            return new GroundDropVisual
            {
                root = root.transform,
                itemPivot = pivot.transform,
                itemSr = itemSr,
                glowPoolSr = poolSr,
                glowBeamSr = beamSr,
                originPos = origin,
                landPos = land,
                kind = gd.kind,
                spawnElapsed = 0f,
            };
        }

        public void PlayWorldFx(FxMsg fx)
        {
            if (fx == null) return;

            switch (fx.fxType)
            {
                case "countdown_beep":
                    AudioController.Instance?.PlaySfx("sfx_countdown_beep", 0.55f, 0.2f);
                    break;
                case "door_slam":
                    AudioController.Instance?.PlaySfx("sfx_door_slam", 0.7f, 0.15f);
                    break;
                case "tyrant_roar":
                    AudioController.Instance?.PlaySfx("sfx_tyrant_roar", 0.8f, 0.4f);
                    _shakeTimer = 0.28f;
                    break;
                case "claw_hit":
                {
                    _tyrantStrikePulseTimer = 0.28f;
                    SpawnClawSlashFx(new Vector3(fx.x, fx.y, 0f));
                    SpawnFloatingText(new Vector3(fx.x, fx.y + 0.35f, 0f), $"-{fx.val}", new Color(1f, 0.25f, 0.25f), 0.75f);

                    foreach (var dv in _doors.Values)
                    {
                        if (Vector2.Distance(dv.closedPos, new Vector2(fx.x, fx.y)) < 0.9f)
                        {
                            dv.hitFlashTimer = 0.18f;
                            break;
                        }
                    }

                    if (_cam != null && Vector2.Distance(_cam.transform.position, new Vector2(fx.x, fx.y)) < 12f)
                    {
                        AudioController.Instance?.PlaySfx("sfx_claw_door", 0.75f, 0.12f);
                        _shakeTimer = 0.14f;
                    }
                    break;
                }
                case "bullet_shot":
                {
                    string[] parts = (fx.extra ?? "").Split(',');
                    if (parts.Length >= 2 &&
                        float.TryParse(parts[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float tx) &&
                        float.TryParse(parts[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float ty))
                    {
                        int lvl = parts.Length >= 3 && int.TryParse(parts[2], out int pl) ? pl : 1;
                        Vector3 fromPos = new Vector3(fx.x, fx.y, 0f);
                        Vector3 toPos = new Vector3(tx, ty, 0f);
                        Vector3 aimDir = (toPos - fromPos).sqrMagnitude > 0.001f ? (toPos - fromPos).normalized : Vector3.up;

                        int tc = Mathf.FloorToInt(fx.x);
                        int tr = Mathf.FloorToInt(fx.y);
                        bool isSteam = false;
                        if (_turretByCoord.TryGetValue($"{tc}_{tr}", out StructureVisual stv))
                        {
                            stv.recoilTimer = 0.16f;
                            isSteam = stv.lastType == "steam_valve";
                        }

                        _tyrantHitFlashTimer = 0.085f;
                        if (isSteam)
                        {
                            // Billowing frost/steam cloud spray just like Lunhui Temple Img 6!
                            SpawnSteamSprayFx(fromPos + new Vector3(aimDir.x * 0.38f, 0.10f, 0f), toPos);
                        }
                        else
                        {
                            SpawnMuzzleFlashFx(fromPos + aimDir * 0.38f, aimDir, lvl);
                            SpawnBulletTracer(fromPos + aimDir * 0.30f, toPos, lvl);
                        }
                        SpawnImpactSlashFx(toPos + new Vector3(UnityEngine.Random.Range(-0.14f, 0.14f), UnityEngine.Random.Range(-0.10f, 0.16f), 0f));
                        SpawnDamagePopup(new Vector3(tx + UnityEngine.Random.Range(-0.18f, 0.18f), ty + 0.48f, 0f), fx.val.ToString());
                        if (_cam != null && Vector2.Distance(_cam.transform.position, new Vector2(fx.x, fx.y)) < 11f)
                        {
                            AudioController.Instance?.PlaySfx("sfx_gunfire", 0.38f, 0.08f);
                        }
                    }
                    break;
                }
                case "res_pop":
                {
                    if (_cam != null && Vector2.Distance(_cam.transform.position, new Vector2(fx.x, fx.y)) < 13f)
                    {
                        if (fx.extra == "heal")
                        {
                            SpawnFloatingText(new Vector3(fx.x, fx.y + 0.35f, 0f), $"+{fx.val}% 门护佑", new Color(0.4f, 1f, 0.65f), 0.9f);
                        }
                        else
                        {
                            bool isGold = fx.extra == "gold";
                            Color col = isGold ? new Color(1f, 0.86f, 0.25f) : new Color(0.3f, 0.9f, 1f);
                            string prefix = isGold ? $"+{fx.val} 币" : $"+{fx.val} 电";
                            SpawnFloatingText(new Vector3(fx.x, fx.y + 0.35f, 0f), prefix, col, 0.85f);
                            if (isGold && fx.val > 0)
                            {
                                var selfP = MultiplayerManager.Instance?.GetSelfPlayer();
                                if (selfP != null && Vector2.Distance(new Vector2(selfP.x, selfP.y), new Vector2(fx.x, fx.y)) < 6.5f)
                                {
                                    SpawnGoldCoinArcStream(new Vector3(fx.x, fx.y + 0.15f, 0f), Mathf.Clamp(fx.val >= 20 ? 3 : 2, 1, 3));
                                }
                            }
                        }
                    }
                    break;
                }
                case "crate_burst":
                {
                    if (_cam != null && Vector2.Distance(_cam.transform.position, new Vector2(fx.x, fx.y)) < 14f)
                    {
                        AudioController.Instance?.PlaySfx("sfx_upgrade", 0.55f, 0.12f);
                    }
                    break;
                }
                case "loot_pickup":
                {
                    string[] parts = (fx.extra ?? "").Split(',');
                    string pickerId = parts.Length >= 1 ? parts[0] : "";
                    string kind = parts.Length >= 2 ? parts[1] : "gold_bag";
                    Vector3 fromPos = new Vector3(fx.x, fx.y, 0f);
                    SpawnPickupMagnetFx(fromPos, pickerId, kind);

                    if (_cam != null && Vector2.Distance(_cam.transform.position, new Vector2(fx.x, fx.y)) < 14f)
                    {
                        AudioController.Instance?.PlaySfx("sfx_upgrade", 0.65f, 0.08f);
                        if (kind == "soul_blue")
                        {
                            SpawnFloatingText(fromPos + new Vector3(0f, 0.42f, 0f), $"+{fx.val} 灵能", new Color(0.32f, 0.88f, 1f), 0.95f);
                        }
                        else if (kind == "pass_gold")
                        {
                            SpawnFloatingText(fromPos + new Vector3(0f, 0.48f, 0f), "+1 免检金章!", new Color(1f, 0.86f, 0.28f), 1.15f);
                        }
                        else
                        {
                            SpawnFloatingText(fromPos + new Vector3(0f, 0.42f, 0f), $"+{fx.val} 列车币", new Color(0.42f, 1f, 0.66f), 0.95f);
                            if (pickerId == MultiplayerManager.Instance?.SelfPlayerId)
                            {
                                SpawnGoldCoinArcStream(fromPos + new Vector3(0f, 0.25f, 0f), 4);
                            }
                        }
                    }
                    break;
                }
                case "flare_shot":
                {
                    string[] parts = (fx.extra ?? "").Split(',');
                    if (parts.Length >= 2 &&
                        float.TryParse(parts[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float tx) &&
                        float.TryParse(parts[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float ty))
                    {
                        int lvl = parts.Length >= 3 && int.TryParse(parts[2], out int pl) ? pl : 1;
                        bool isCrit = parts.Length >= 4 && parts[3] == "1";
                        Vector3 fromPos = new Vector3(fx.x, fx.y, 0f);
                        Vector3 toPos = new Vector3(tx, ty, 0f);
                        Vector3 aimDir = (toPos - fromPos).sqrMagnitude > 0.001f ? (toPos - fromPos).normalized : Vector3.up;

                        int tc = Mathf.FloorToInt(fx.x);
                        int tr = Mathf.FloorToInt(fx.y);
                        if (_turretByCoord.TryGetValue($"{tc}_{tr}", out StructureVisual stv))
                        {
                            stv.recoilTimer = 0.18f;
                        }
                        _tyrantHitFlashTimer = 0.11f;
                        SpawnMuzzleFlashFx(fromPos + aimDir * 0.40f, aimDir, 6);
                        SpawnBulletTracer(fromPos + aimDir * 0.30f, toPos, 6);
                        SpawnExpandingRingFx(toPos, isCrit ? new Color(1f, 0.36f, 0.14f, 0.95f) : new Color(0.24f, 0.96f, 1f, 0.90f), 0.28f, isCrit ? 1.55f : 0.95f, 0.28f);
                        SpawnImpactSlashFx(toPos);
                        if (isCrit)
                        {
                            SpawnFloatingText(new Vector3(tx, ty + 0.65f, 0f), $"★斩杀暴击 -{fx.val}!", new Color(1f, 0.42f, 0.16f), 0.95f);
                        }
                        else
                        {
                            SpawnDamagePopup(new Vector3(tx + UnityEngine.Random.Range(-0.16f, 0.16f), ty + 0.52f, 0f), $"-{fx.val}");
                        }
                        if (_cam != null && Vector2.Distance(_cam.transform.position, new Vector2(fx.x, fx.y)) < 12f)
                        {
                            AudioController.Instance?.PlaySfx("sfx_gunfire", 0.46f, 0.08f);
                        }
                    }
                    break;
                }
                case "brake_wave":
                {
                    Vector3 p = new Vector3(fx.x, fx.y, 0f);
                    SpawnExpandingRingFx(p, new Color(1f, 0.22f, 0.18f, 0.98f), 0.45f, 3.8f, 0.48f);
                    SpawnExpandingRingFx(p, new Color(1f, 0.72f, 0.22f, 0.92f), 0.25f, 2.6f, 0.36f);
                    SpawnFloatingText(p + new Vector3(0f, 0.85f, 0f), "★紧急制动震退! 定身3.5s", new Color(1f, 0.46f, 0.26f), 1.35f);
                    AudioController.Instance?.PlaySfx("sfx_tyrant_roar", 0.8f, 0.2f);
                    _shakeTimer = 0.28f;
                    break;
                }
                case "cinnabar_shield":
                {
                    Vector3 p = new Vector3(fx.x, fx.y, 0f);
                    SpawnExpandingRingFx(p, new Color(1f, 0.32f, 0.20f, 0.96f), 0.35f, 2.2f, 0.45f);
                    SpawnExpandingRingFx(p, new Color(1f, 0.84f, 0.28f, 0.92f), 0.20f, 1.55f, 0.38f);
                    SpawnFloatingText(p + new Vector3(0f, 0.75f, 0f), "+45%门血 · 朱砂护盾5s!", new Color(1f, 0.82f, 0.34f), 1.35f);
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.75f, 0.12f);
                    break;
                }
                case "decoy_drop":
                {
                    Vector3 p = new Vector3(fx.x, fx.y, 0f);
                    SpawnExpandingRingFx(p, new Color(0.24f, 1f, 0.92f, 0.96f), 0.35f, 3.0f, 0.55f);
                    SpawnExpandingRingFx(p, new Color(0.55f, 1f, 0.98f, 0.90f), 0.20f, 1.8f, 0.40f);
                    SpawnFloatingText(p + new Vector3(0f, 0.95f, 0f), "★星蓝诱饵灯 诱敌9s!", new Color(0.38f, 1f, 0.92f), 1.4f);
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.75f, 0.12f);
                    break;
                }
                case "lockpick_buff":
                {
                    Vector3 p = new Vector3(fx.x, fx.y, 0f);
                    SpawnExpandingRingFx(p, new Color(0.32f, 0.98f, 0.58f, 0.95f), 0.25f, 1.85f, 0.42f);
                    SpawnFloatingText(p + new Vector3(0f, 0.65f, 0f), "+35币 · 极速搜刮×2!", new Color(0.45f, 1f, 0.66f), 1.3f);
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.7f, 0.12f);
                    break;
                }
                case "gate_shock":
                {
                    Vector3 p = new Vector3(fx.x, fx.y, 0f);
                    SpawnExpandingRingFx(p, new Color(0.28f, 0.86f, 1f, 0.96f), 0.4f, 3.2f, 0.45f);
                    SpawnFloatingText(p + new Vector3(0f, 0.75f, 0f), "★风挡落闸 封路10s!", new Color(0.42f, 0.92f, 1f), 1.35f);
                    AudioController.Instance?.PlaySfx("sfx_door_slam", 0.8f, 0.15f);
                    _shakeTimer = 0.20f;
                    break;
                }
                case "altar_revive":
                {
                    Vector3 p = new Vector3(fx.x, fx.y, 0f);
                    SpawnExpandingRingFx(p, new Color(1f, 0.22f, 0.24f, 0.98f), 0.35f, 2.8f, 0.52f);
                    SpawnExpandingRingFx(p, new Color(1f, 0.86f, 0.32f, 0.95f), 0.20f, 1.8f, 0.40f);
                    SpawnFloatingText(p + new Vector3(0f, 0.78f, 0f), $"★千纸替身免死! +{fx.val}%门血", new Color(1f, 0.74f, 0.32f), 1.6f);
                    AudioController.Instance?.PlaySfx("sfx_tyrant_roar", 0.8f, 0.2f);
                    _shakeTimer = 0.25f;
                    break;
                }
                case "rivet_spark":
                {
                    Vector3 p = new Vector3(fx.x, fx.y, 0f);
                    SpawnExpandingRingFx(p, new Color(0.32f, 0.96f, 0.64f, 0.90f), 0.22f, 1.25f, 0.32f);
                    if (fx.val >= 10)
                    {
                        SpawnFloatingText(p + new Vector3(0f, 0.52f, 0f), $"铆钉减伤 -{fx.val}%", new Color(0.42f, 1f, 0.72f), 0.9f);
                    }
                    break;
                }
                case "shop_buff_pop":
                {
                    Vector3 p = new Vector3(fx.x, fx.y, 0f);
                    bool isGoldTicket = fx.extra == "pas_double_ticket";
                    Color col = isGoldTicket ? new Color(1f, 0.88f, 0.28f) : new Color(0.45f, 0.98f, 0.68f);
                    string msg = isGoldTicket ? $"+{fx.val}币 [双倍餐车票]" : $"移速+{fx.val}% [旧怀表]";
                    SpawnExpandingRingFx(p, col, 0.28f, 1.6f, 0.48f);
                    SpawnFloatingText(p + new Vector3(0f, isGoldTicket ? 0.72f : 1.05f, 0f), msg, col, 1.8f);
                    break;
                }
                case "bm_build":
                {
                    Vector3 p = new Vector3(fx.x, fx.y, 0f);
                    SpawnExpandingRingFx(p, new Color(1f, 0.82f, 0.26f, 0.96f), 0.25f, 1.65f, 0.44f);
                    SpawnFloatingText(p + new Vector3(0f, 0.65f, 0f), fx.val > 1 ? $"★限定奇观 Lv.{fx.val}!" : "★今日限定建成!", new Color(1f, 0.90f, 0.36f), 1.35f);
                    break;
                }
            }
        }

        private void SpawnPickupMagnetFx(Vector3 fromPos, string pickerId, string kind)
        {
            string spName = kind == "soul_blue"
                ? "drop_soul_blue"
                : (kind == "pass_gold" ? "drop_pass_gold" : "drop_gold_bag");
            GameObject go = new GameObject("PickupMagnet");
            go.transform.SetParent(_fxRoot, false);
            go.transform.position = fromPos;
            go.transform.localScale = Vector3.one * 0.68f;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ResourceBank.GetSprite(spName);
            sr.sortingOrder = 918;

            Vector3 fallback = fromPos + new Vector3(0f, 0.6f, 0f);
            if (!string.IsNullOrEmpty(pickerId) && _survivors.TryGetValue(pickerId, out SurvivorVisual sv))
            {
                fallback = sv.root.position;
            }
            _pickupFliers.Add(new PickupFlyFx
            {
                tr = go.transform,
                startPos = fromPos,
                targetPlayerId = pickerId,
                fallbackEnd = fallback,
                elapsed = 0f,
                duration = 0.22f,
            });
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (_cam == null) _cam = Camera.main;
            if (_mapRoot == null) _mapRoot = transform.Find("StaticTrainMap");
            if (_dynamicRoot == null) _dynamicRoot = transform.Find("DynamicEntities");
            if (_fxRoot == null) _fxRoot = transform.Find("WorldEffects");

            var mp = MultiplayerManager.Instance;
            var state = mp?.LatestState;
            if (state == null || state.phase == "MATCHING") return;

            if (_mapRoot != null && (_mapRoot.childCount < 100 || _doors.Count == 0) && mp.MapData != null && mp.MapData.tiles != null && mp.MapData.tiles.Length > 0)
            {
                BuildWorldFromMapInit(mp.MapData);
            }
            SyncState(state);

            PlayerStateDto me = mp.GetSelfPlayer();

            // 0. Animate Scrolling Exterior Train Tracks & Tunnel Red-Mist Lighting!
            bool inTunnel = state.phase == "HUNTING" && state.trainCycle == "TUNNEL";
            float targetTrainSpeed = (state.phase == "HUNTING" && state.trainCycle == "STATION") ? 0f : (inTunnel ? 18.5f : 11.0f);
            _currentTrainSpeed = Mathf.Lerp(_currentTrainSpeed, targetTrainSpeed, Mathf.Clamp01(dt * 2.8f));

            for (int i = 0; i < _passingStreaks.Count; i++)
            {
                var st = _passingStreaks[i];
                if (st == null) continue;
                Vector3 p = st.position;
                p.y -= _currentTrainSpeed * dt;
                if (p.y < -1.5f) p.y += 39.6f;
                st.position = p;
            }

            float bounceY = Mathf.Sin(Time.time * 5.5f) * 0.06f;

            // Grounded loot crates + pop-in spawn bounce + 3-state Magnifying Glass & Radial Progress Ring!
            foreach (var lv in _loots.Values)
            {
                float sc = 0.98f;
                if (lv.popTimer > 0f)
                {
                    lv.popTimer = Mathf.Max(0f, lv.popTimer - dt);
                    float u = 1f - (lv.popTimer / 0.28f);
                    sc = 0.98f * (u < 0.7f ? Mathf.Lerp(0.15f, 1.18f, u / 0.7f) : Mathf.Lerp(1.18f, 1.0f, (u - 0.7f) / 0.3f));
                }
                lv.root.localScale = Vector3.one * sc;
                UpdateInspectIndicator(lv.inspect, lv.searched, lv.searchPct, new Vector3(0f, 0.58f, 0f));
            }

            // Bulkhead switches + Magnifying Glass & Radial Progress Ring!
            foreach (var bv in _bulkheads.Values)
            {
                UpdateInspectIndicator(bv.inspect, bv.decrypted && !bv.closed, bv.searchPct, new Vector3(0f, 0.62f, 0f));
            }

            // Animate Physical Ground Loot Drops (pop-out arc + floating hover + pulsing quality light pool!)
            foreach (var gdv in _groundDrops.Values)
            {
                gdv.spawnElapsed += dt;
                float arcT = Mathf.Clamp01(gdv.spawnElapsed / 0.34f);
                Vector3 groundPos = Vector3.Lerp(gdv.originPos, gdv.landPos, arcT);
                float arcHeight = arcT < 1f ? Mathf.Sin(arcT * Mathf.PI) * 0.68f : 0f;
                float hover = arcT >= 1f ? (0.06f + Mathf.Sin(Time.time * 4.4f + gdv.root.GetInstanceID() * 0.2f) * 0.06f) : 0f;

                gdv.root.position = groundPos;
                gdv.itemPivot.localPosition = new Vector3(0f, arcHeight + hover, 0f);
                gdv.itemSr.sortingOrder = GetDepthOrder(groundPos.y);

                float pulse = 1f + Mathf.Sin(Time.time * 5.2f + gdv.root.GetInstanceID() * 0.3f) * 0.10f;
                gdv.glowPoolSr.transform.localScale = new Vector3(1.12f * pulse, 0.46f * pulse, 1f);
                gdv.glowBeamSr.transform.localScale = new Vector3(0.54f * pulse, 0.92f, 1f);
            }

            // 1. Survivors & Ghost Spirit Cranes Animations (with Dynamic 2.5D Y-Sorting!)
            foreach (var kv in _survivors)
            {
                var sv = kv.Value;
                if (!sv.root.gameObject.activeSelf) continue;

                Vector3 prev = sv.root.position;
                sv.root.position = Vector3.Lerp(prev, sv.targetPos, Mathf.Clamp01(dt * 14f));
                sv.sr.sortingOrder = GetDepthOrder(sv.root.position.y);
                Vector3 vel = sv.targetPos - prev;
                float moveDist = vel.magnitude;

                if (sv.isGhost)
                {
                    sv.sr.sprite = ResourceBank.GetSprite("ghost_crane");
                    if (Mathf.Abs(vel.x) > 0.01f) sv.sr.flipX = vel.x < 0f;
                    sv.sr.transform.localPosition = new Vector3(0f, Mathf.Sin(Time.time * 4.5f) * 0.1f, 0f);
                    sv.sr.transform.localScale = Vector3.one * 0.92f;
                    sv.sr.color = new Color(0.86f, 0.99f, 1f, 0.92f);
                    continue;
                }

                sv.sr.color = Color.white;
                string prefix = sv.avatarIdx == 0 ? "male" : "female";
                if (moveDist > 0.015f)
                {
                    sv.walkTimer += dt * 9.5f;
                    int phase = Mathf.FloorToInt(sv.walkTimer) % 4;
                    string frameName = phase == 1 ? $"{prefix}_walk_1" : (phase == 3 ? $"{prefix}_walk_2" : $"{prefix}_idle");
                    sv.sr.sprite = ResourceBank.GetSprite(frameName);

                    if (Mathf.Abs(vel.x) > 0.015f)
                    {
                        sv.sr.flipX = vel.x < 0f;
                    }
                    float bob = Mathf.Abs(Mathf.Sin(sv.walkTimer * Mathf.PI * 0.5f)) * 0.07f;
                    float tiltZ = Mathf.Sin(sv.walkTimer * Mathf.PI * 0.5f) * 3.2f;
                    sv.sr.transform.localPosition = new Vector3(0f, bob, 0f);
                    sv.sr.transform.localRotation = Quaternion.Euler(0f, 0f, tiltZ);
                    sv.sr.transform.localScale = Vector3.one * 0.96f;
                }
                else
                {
                    sv.sr.sprite = ResourceBank.GetSprite($"{prefix}_idle");
                    sv.sr.transform.localPosition = Vector3.zero;
                    sv.sr.transform.localRotation = Quaternion.identity;
                    float breath = 1f + Mathf.Sin(Time.time * 3.2f + sv.root.GetInstanceID()) * 0.025f;
                    sv.sr.transform.localScale = new Vector3(0.96f, 0.96f * breath, 1f);
                }
            }

            // 2. Phantom Conductor Boss Animation + Hit Flash + Delayed-Trail HP Bar!
            if (_tyrantRoot != null && _tyrantRoot.gameObject.activeSelf)
            {
                Vector3 prevT = _tyrantRoot.position;
                _tyrantRoot.position = Vector3.Lerp(prevT, _tyrantTargetPos, Mathf.Clamp01(dt * 12f));
                _tyrantSr.sortingOrder = GetDepthOrder(_tyrantRoot.position.y);
                Vector3 tVel = _tyrantTargetPos - prevT;
                bool isEvo = _tyrantLevel >= 4;
                string basePrefix = isEvo ? "conductor_evo" : "conductor";

                if (_tyrantTrailPct > _tyrantTargetPct)
                {
                    _tyrantTrailPct = Mathf.MoveTowards(_tyrantTrailPct, _tyrantTargetPct, dt * 0.55f);
                }
                if (_tyrantHpTrail != null)
                {
                    _tyrantHpTrail.localScale = new Vector3(_tyrantTrailPct, 1f, 1f);
                    _tyrantHpTrail.localPosition = new Vector3((_tyrantTrailPct - 1f) * 0.5f, 0f, 0f);
                }

                if (_tyrantAuraSr != null)
                {
                    float auraPulse = 1f + Mathf.Sin(Time.time * (_tyrantBerserk ? 8f : 3.8f)) * 0.12f;
                    _tyrantAuraSr.transform.localScale = new Vector3(2.85f * auraPulse, 2.15f * auraPulse, 1f);
                    _tyrantAuraSr.color = _tyrantBerserk
                        ? new Color(0.92f, 0.12f, 0.14f, 0.44f + 0.10f * Mathf.Sin(Time.time * 9f))
                        : new Color(0.76f, 0.14f, 0.16f, 0.30f + 0.06f * Mathf.Sin(Time.time * 3.8f));
                }

                if (_tyrantHitFlashTimer > 0f)
                {
                    _tyrantHitFlashTimer -= dt;
                    _tyrantSr.color = new Color(1f, 0.92f, 0.78f, 1f);
                }
                else
                {
                    _tyrantSr.color = _tyrantBerserk ? new Color(1f, 0.72f, 0.72f, 1f) : Color.white;
                }

                _tyrantAnimTimer += dt * (_tyrantBerserk ? 8.5f : 5.8f);
                if (_tyrantStrikePulseTimer > 0f) _tyrantStrikePulseTimer -= dt;

                if (_tyrantState == "ATTACKING" || _tyrantStrikePulseTimer > 0f)
                {
                    bool strikeFrame = _tyrantStrikePulseTimer > 0.10f || (Mathf.FloorToInt(_tyrantAnimTimer * 1.3f) % 2 == 1);
                    _tyrantSr.sprite = ResourceBank.GetSprite(strikeFrame ? $"{basePrefix}_atk_1" : $"{basePrefix}_walk_1");
                    if (Mathf.Abs(_tyrantAttackDoorDir.x) > 0.1f) _tyrantSr.flipX = _tyrantAttackDoorDir.x < 0f;

                    float lungeAmt = strikeFrame ? 0.16f : -0.05f;
                    _tyrantSr.transform.localPosition = _tyrantAttackDoorDir * lungeAmt;
                    float tilt = Mathf.Sin(_tyrantAnimTimer * 3.1f) * 5f;
                    _tyrantSr.transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
                    _tyrantSr.transform.localScale = Vector3.one * (isEvo ? 1.54f : 1.42f);
                }
                else
                {
                    int wFrame = (Mathf.FloorToInt(_tyrantAnimTimer) % 2) + 1;
                    _tyrantSr.sprite = ResourceBank.GetSprite($"{basePrefix}_walk_{wFrame}");
                    if (Mathf.Abs(tVel.x) > 0.015f)
                    {
                        _tyrantSr.flipX = tVel.x < 0f;
                    }
                    float stompBob = Mathf.Abs(Mathf.Sin(_tyrantAnimTimer * Mathf.PI)) * 0.07f;
                    float squash = 1f + Mathf.Sin(_tyrantAnimTimer * Mathf.PI * 2f) * 0.03f;
                    float baseScale = isEvo ? 1.54f : 1.42f;
                    _tyrantSr.transform.localPosition = new Vector3(0f, stompBob, 0f);
                    _tyrantSr.transform.localRotation = Quaternion.identity;
                    _tyrantSr.transform.localScale = new Vector3(baseScale / squash, baseScale * squash, 1f);
                }
            }

            // 3. Doors, Beds, and NON-SPINNING 2.5D Upright Weapons (Squash & Stretch Recoil!)
            foreach (var dv in _doors.Values)
            {
                if (dv.upgradeArrow.gameObject.activeSelf)
                    dv.upgradeArrow.transform.localPosition = new Vector3(0.32f, 0.42f + bounceY, 0f);

                if (dv.hpBarRoot.gameObject.activeSelf && dv.hpTrail != null)
                {
                    float curPct = dv.hpFill.localScale.x;
                    if (dv.trailPct > curPct) dv.trailPct = Mathf.MoveTowards(dv.trailPct, curPct, dt * 0.6f);
                    dv.hpTrail.localScale = new Vector3(dv.trailPct, 1f, 1f);
                    dv.hpTrail.localPosition = new Vector3((dv.trailPct - 1f) * 0.5f, 0f, 0f);
                }

                Vector3 baseLocal = Vector3.zero;
                if (dv.hitFlashTimer > 0f)
                {
                    dv.hitFlashTimer -= dt;
                    dv.doorSr.color = new Color(1f, 0.58f, 0.55f, 1f);
                    dv.spritePivot.localPosition = baseLocal + new Vector3(
                        UnityEngine.Random.Range(-0.045f, 0.045f),
                        UnityEngine.Random.Range(-0.045f, 0.045f),
                        0f
                    );
                }
                else
                {
                    dv.doorSr.color = Color.white;
                    dv.spritePivot.localPosition = baseLocal;
                }

                if (dv.shielded && dv.shieldDomeRoot != null)
                {
                    if (dv.shieldRingSr != null)
                    {
                        dv.shieldRingSr.transform.Rotate(0f, 0f, -125f * dt);
                        float rs = 1.22f + Mathf.Sin(Time.time * 7f) * 0.08f;
                        dv.shieldRingSr.transform.localScale = Vector3.one * rs;
                    }
                    if (dv.shieldDomeSr != null)
                    {
                        float ga = 0.42f + Mathf.Sin(Time.time * 6f) * 0.14f;
                        dv.shieldDomeSr.color = new Color(1f, 0.72f, 0.22f, ga);
                    }
                }
            }

            // Animate Visible Corridor Decoy Lantern Entity
            if (_decoyRoot != null && _decoyRoot.gameObject.activeSelf)
            {
                if (_decoyBodyPivot != null)
                {
                    float bob = Mathf.Sin(Time.time * 5.2f) * 0.11f;
                    _decoyBodyPivot.localPosition = new Vector3(0f, 0.10f + bob, 0f);
                }
                if (_decoyRingSr != null)
                {
                    float rs = 1.55f + Mathf.Sin(Time.time * 6.5f) * 0.22f;
                    _decoyRingSr.transform.localScale = new Vector3(rs, rs * 0.54f, 1f);
                    _decoyRingSr.color = new Color(0.28f, 1f, 0.92f, 0.65f + Mathf.Sin(Time.time * 6.5f) * 0.25f);
                }
                if (_decoyGlowSr != null)
                {
                    float gs = 1.75f + Mathf.Sin(Time.time * 4.5f) * 0.18f;
                    _decoyGlowSr.transform.localScale = new Vector3(gs, gs * 0.52f, 1f);
                }
            }

            foreach (var bv in _beds.Values)
            {
                if (bv.upgradeArrow.gameObject.activeSelf)
                    bv.upgradeArrow.transform.localPosition = new Vector3(0.34f, 0.36f + bounceY, 0f);

                if (bv.sleeperSr.gameObject.activeSelf)
                {
                    float slBreath = 1f + Mathf.Sin(Time.time * 2.5f + bv.root.GetInstanceID()) * 0.026f;
                    bv.sleeperSr.transform.localScale = new Vector3(0.78f * slBreath, 0.78f * slBreath, 1f);

                    if (bv.lampLightSr != null && bv.lampLightSr.gameObject.activeSelf)
                    {
                        float flk = Mathf.Sin(Time.time * 3.4f + bv.root.GetInstanceID() * 0.13f) * 0.5f +
                                    Mathf.Sin(Time.time * 7.8f + bv.root.GetInstanceID() * 0.29f) * 0.5f;
                        bv.lampLightSr.color = new Color(1f, 0.73f, 0.30f, 0.34f + flk * 0.055f);
                        float ls = 1f + flk * 0.04f;
                        bv.lampLightSr.transform.localScale = new Vector3(3.45f * ls, 3.05f * ls, 1f);
                    }

                    bv.zzzTimer -= dt;
                    if (bv.zzzTimer <= 0f)
                    {
                        bv.zzzTimer = UnityEngine.Random.Range(3.6f, 5.4f);
                        if (_cam != null && Vector2.Distance(_cam.transform.position, bv.root.position) < 9.5f)
                        {
                            SpawnFloatingText(bv.root.position + new Vector3(0.24f, 0.42f, 0f), "Zzz", new Color(0.78f, 0.92f, 1f, 0.82f), 1.15f);
                        }
                    }
                }
            }

            foreach (var stv in _structures.Values)
            {
                stv.sr.sortingOrder = GetDepthOrder(stv.root.position.y);
                stv.lvlText.GetComponent<MeshRenderer>().sortingOrder = Mathf.Max(835, stv.sr.sortingOrder + 6);

                if (stv.upgradeArrow.gameObject.activeSelf)
                    stv.upgradeArrow.transform.localPosition = new Vector3(0.32f, 0.34f + bounceY, 0f);

                float popScale = 1f;
                if (stv.popTimer > 0f)
                {
                    stv.popTimer -= dt;
                    popScale = 1f + Mathf.Sin(Mathf.Clamp01(stv.popTimer / 0.24f) * Mathf.PI) * 0.26f;
                }

                if (stv.bmAuraSr != null && stv.bmAuraSr.gameObject.activeSelf)
                {
                    float ap = 0.96f + Mathf.Sin(Time.time * 4.2f + stv.col) * 0.08f;
                    stv.bmAuraSr.transform.localScale = new Vector3(1.06f * ap, 0.56f * ap, 1f);
                    stv.bmAuraSr.color = new Color(1f, 0.80f, 0.24f, 0.52f + Mathf.Sin(Time.time * 4.2f + stv.col) * 0.18f);
                }

                if (stv.lastType == "sentry_gun" || stv.lastType == "steam_valve" || stv.lastType == "eye_drone" || stv.lastType == "bm_flare_cannon")
                {
                    // NEVER spin 360° like a flat paper wheel! Stand upright in 2.5D & flip left/right toward monster!
                    bool faceLeft = state.tyrant != null && state.tyrant.state != "DEAD" && state.tyrant.x < (stv.col + 0.5f);
                    stv.sr.flipX = faceLeft;

                    float hoverY = stv.lastType == "eye_drone" ? Mathf.Sin(Time.time * 3.8f + stv.col) * 0.08f : 0f;
                    if (stv.recoilTimer > 0f)
                    {
                        stv.recoilTimer -= dt;
                        float rt = Mathf.Clamp01(stv.recoilTimer / 0.16f);
                        float kickX = (faceLeft ? 1f : -1f) * rt * 0.11f;
                        float tiltDeg = (faceLeft ? -1f : 1f) * rt * 9.5f;
                        float sx = 1f + rt * 0.16f;
                        float sy = 1f - rt * 0.12f;
                        stv.turretHead.localPosition = new Vector3(kickX, hoverY + rt * 0.03f, 0f);
                        stv.turretHead.localRotation = Quaternion.Euler(0f, 0f, tiltDeg);
                        stv.turretHead.localScale = new Vector3(1.02f * popScale * sx, 1.02f * popScale * sy, 1f);
                    }
                    else
                    {
                        float breath = 1f + Mathf.Sin(Time.time * 3.6f + stv.col * 0.7f) * 0.018f;
                        stv.turretHead.localPosition = new Vector3(0f, hoverY, 0f);
                        stv.turretHead.localRotation = Quaternion.identity;
                        stv.turretHead.localScale = new Vector3(1.02f * popScale, 1.02f * popScale * breath, 1f);
                    }
                }
                else
                {
                    stv.sr.flipX = false;
                    stv.turretHead.localRotation = Quaternion.identity;
                    stv.turretHead.localPosition = Vector3.zero;
                    float idlePulse = 1f + Mathf.Sin(Time.time * 4.5f + stv.col) * 0.022f;
                    stv.turretHead.localScale = new Vector3(1.0f * popScale, 1.0f * popScale * idlePulse, 1f);
                }
            }

            // 4. Send movement input for Walking Passenger, Ghost Crane, OR 1v6 Human Conductor!
            bool canControlMove = me != null && (state.phase == "ROAMING" || state.phase == "HUNTING") &&
                                  ((me.alive && !me.inBed && !me.isConductorPlayer) || me.isGhost || (me.isConductorPlayer && state.phase == "HUNTING"));
            if (canControlMove)
            {
                Vector2 kb = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
                Vector2 move = JoystickDir.sqrMagnitude > 0.01f ? JoystickDir : kb;
                if (move.sqrMagnitude > 0.01f)
                {
                    _moveSendTimer -= dt;
                    if (_moveSendTimer <= 0f)
                    {
                        _moveSendTimer = 1f / 15f;
                        mp.SendMoveInput(move.x, move.y);
                    }
                }
            }

            // 5. Camera Control
            UpdateCameraAndWorldInput(dt, me, state);

            // 6. Update FX
            UpdateVisualEffects(dt);
        }

        private void UpdateCameraAndWorldInput(float dt, PlayerStateDto me, StateSyncMsg state)
        {
            if (_cam == null || MultiplayerManager.Instance?.MapData == null) return;

            // If local player actively moves via joystick/keyboard, snap back to following self!
            bool userActivelyMoving = JoystickDir.sqrMagnitude > 0.04f ||
                                      Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f ||
                                      Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f;
            if (userActivelyMoving && !string.IsNullOrEmpty(CameraFollowPlayerId))
            {
                CameraFollowPlayerId = "";
            }

            // Spectating a teammate chosen via top HUD avatar!
            PlayerStateDto followTarget = null;
            if (!string.IsNullOrEmpty(CameraFollowPlayerId) && state?.players != null)
            {
                for (int i = 0; i < state.players.Length; i++)
                {
                    if (state.players[i].id == CameraFollowPlayerId) { followTarget = state.players[i]; break; }
                }
                if (followTarget == null) CameraFollowPlayerId = "";
            }

            bool followMobileEntity = followTarget == null && me != null && _cam.orthographicSize < 14f &&
                                      ((me.alive && !me.inBed && !me.isConductorPlayer) || me.isGhost || me.isConductorPlayer);

            if (followTarget != null)
            {
                // Allow mouse wheel zoom or dragging to break free from teammate spectate
                float scroll = Input.GetAxis("Mouse ScrollWheel");
                if (Mathf.Abs(scroll) > 0.001f)
                {
                    _cam.orthographicSize = Mathf.Clamp(_cam.orthographicSize - scroll * 4f, 4.8f, 25.0f);
                }

                bool pointerOverUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (Input.GetMouseButtonDown(0) && !pointerOverUi)
                {
                    _isDragging = true;
                    _dragMouseStart = Input.mousePosition;
                    _dragCamStart = _cam.transform.position;
                }
                else if (Input.GetMouseButton(0) && _isDragging)
                {
                    if (Vector3.Distance(Input.mousePosition, _dragMouseStart) > 16f)
                    {
                        CameraFollowPlayerId = "";
                    }
                }
                else if (Input.GetMouseButtonUp(0))
                {
                    _isDragging = false;
                }

                if (!string.IsNullOrEmpty(CameraFollowPlayerId) &&
                    TryGetPlayerFocusCamera(followTarget, MultiplayerManager.Instance.MapData, out Vector3 fPos, out float fSize))
                {
                    _cam.transform.position = Vector3.Lerp(_cam.transform.position, fPos, Mathf.Clamp01(dt * 8f));
                    _cam.orthographicSize = Mathf.Lerp(_cam.orthographicSize, fSize, Mathf.Clamp01(dt * 7f));
                }
            }
            else if (followMobileEntity)
            {
                Vector3 targetPos = new Vector3(me.x, me.y, -10f);
                if (me.isConductorPlayer && _tyrantRoot != null)
                {
                    targetPos = new Vector3(_tyrantRoot.position.x, _tyrantRoot.position.y, -10f);
                }
                else if (_survivors.TryGetValue(me.id, out SurvivorVisual myVis))
                {
                    targetPos = new Vector3(myVis.root.position.x, myVis.root.position.y, -10f);
                }
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, targetPos, Mathf.Clamp01(dt * 8f));
            }
            else
            {
                float scroll = Input.GetAxis("Mouse ScrollWheel");
                if (Mathf.Abs(scroll) > 0.001f)
                {
                    _cam.orthographicSize = Mathf.Clamp(_cam.orthographicSize - scroll * 4f, 4.8f, 25.0f);
                }

                bool pointerOverUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (Input.GetMouseButtonDown(0) && !pointerOverUi)
                {
                    _isDragging = true;
                    _dragMouseStart = Input.mousePosition;
                    _dragCamStart = _cam.transform.position;
                }
                else if (Input.GetMouseButton(0) && _isDragging)
                {
                    Vector3 screenDelta = Input.mousePosition - _dragMouseStart;
                    float worldPerPixel = (_cam.orthographicSize * 2f) / Mathf.Max(1f, Screen.height);
                    Vector3 nextPos = _dragCamStart - new Vector3(screenDelta.x * worldPerPixel, screenDelta.y * worldPerPixel, 0f);
                    nextPos.x = Mathf.Clamp(nextPos.x, 2f, 26f);
                    nextPos.y = Mathf.Clamp(nextPos.y, 3f, 35f);
                    nextPos.z = -10f;
                    _cam.transform.position = nextPos;
                }
                else if (Input.GetMouseButtonUp(0) && _isDragging)
                {
                    _isDragging = false;
                    float dragPixels = Vector3.Distance(Input.mousePosition, _dragMouseStart);
                    if (dragPixels < 14f && !pointerOverUi)
                    {
                        Vector3 wp = _cam.ScreenToWorldPoint(Input.mousePosition);
                        int col = Mathf.FloorToInt(wp.x);
                        int row = Mathf.FloorToInt(wp.y);
                        if (OnRoomTileClicked != null) OnRoomTileClicked.Invoke(col, row);
                        else QuarantineTp.UI.HauntedUiController.Instance?.HandleRoomTileTapped(col, row);
                    }
                }
            }

            if (_shakeTimer > 0f)
            {
                _shakeTimer -= dt;
                _cam.transform.position += new Vector3(
                    UnityEngine.Random.Range(-0.08f, 0.08f),
                    UnityEngine.Random.Range(-0.08f, 0.08f),
                    0f
                );
            }
        }

        private void UpdateVisualEffects(float dt)
        {
            for (int i = _tracers.Count - 1; i >= 0; i--)
            {
                var trc = _tracers[i];
                trc.elapsed += dt;
                float t = Mathf.Clamp01(trc.elapsed / trc.duration);
                if (trc.tr != null)
                {
                    trc.tr.position = Vector3.Lerp(trc.start, trc.end, t);
                }
                if (t >= 1f)
                {
                    if (trc.tr != null) Destroy(trc.tr.gameObject);
                    _tracers.RemoveAt(i);
                }
            }

            for (int i = _puffs.Count - 1; i >= 0; i--)
            {
                var pf = _puffs[i];
                pf.elapsed += dt;
                float t = Mathf.Clamp01(pf.elapsed / pf.duration);
                if (pf.tr != null)
                {
                    float ease = 1f - (1f - t) * (1f - t);
                    pf.tr.position = Vector3.Lerp(pf.start, pf.end, ease);
                    pf.tr.localScale = Vector3.one * Mathf.Lerp(pf.startScale, pf.endScale, ease);
                    Color c = pf.sr.color;
                    c.a = (1f - t * t) * 0.92f;
                    pf.sr.color = c;
                }
                if (t >= 1f)
                {
                    if (pf.tr != null) Destroy(pf.tr.gameObject);
                    _puffs.RemoveAt(i);
                }
            }

            for (int i = _pickupFliers.Count - 1; i >= 0; i--)
            {
                var pf = _pickupFliers[i];
                pf.elapsed += dt;
                float t = Mathf.Clamp01(pf.elapsed / pf.duration);
                if (pf.tr != null)
                {
                    Vector3 dst = pf.fallbackEnd;
                    if (!string.IsNullOrEmpty(pf.targetPlayerId) && _survivors.TryGetValue(pf.targetPlayerId, out SurvivorVisual sv))
                    {
                        dst = sv.root.position + new Vector3(0f, 0.15f, 0f);
                    }
                    float eased = t * t * (3f - 2f * t);
                    pf.tr.position = Vector3.Lerp(pf.startPos, dst, eased);
                    pf.tr.localScale = Vector3.one * Mathf.Lerp(0.72f, 0.22f, t);
                }
                if (t >= 1f)
                {
                    if (pf.tr != null) Destroy(pf.tr.gameObject);
                    _pickupFliers.RemoveAt(i);
                }
            }

            for (int i = _floaters.Count - 1; i >= 0; i--)
            {
                var fl = _floaters[i];
                fl.elapsed += dt;
                float t = Mathf.Clamp01(fl.elapsed / fl.duration);
                if (fl.tr != null)
                {
                    fl.vel.y -= fl.gravity * dt;
                    fl.tr.position += new Vector3(fl.vel.x * dt, fl.vel.y * dt, 0f);
                    float pop = t < 0.18f ? Mathf.Lerp(1.38f, 1.0f, t / 0.18f) : 1.0f;
                    fl.tr.localScale = Vector3.one * (fl.baseScale * pop);
                    Color c = fl.tm.color;
                    c.a = t < 0.65f ? 1f : Mathf.Clamp01((1f - t) / 0.35f);
                    fl.tm.color = c;
                }
                if (t >= 1f)
                {
                    if (fl.tr != null) Destroy(fl.tr.gameObject);
                    _floaters.RemoveAt(i);
                }
            }

            // Update Arcing Gold Coins flying cleanly into Top-Left HUD Gold Counter
            Vector3 hudGoldWorld = _cam != null
                ? _cam.ViewportToWorldPoint(new Vector3(0.16f, 0.945f, Mathf.Abs(_cam.transform.position.z)))
                : Vector3.zero;
            hudGoldWorld.z = 0f;
            for (int i = _coinArcs.Count - 1; i >= 0; i--)
            {
                var ca = _coinArcs[i];
                if (ca.delay > 0f)
                {
                    ca.delay -= dt;
                    if (ca.delay <= 0f && ca.tr != null) ca.tr.gameObject.SetActive(true);
                    continue;
                }
                ca.elapsed += dt;
                float t = Mathf.Clamp01(ca.elapsed / ca.duration);
                if (ca.tr != null)
                {
                    float ease = t * t * (2.2f - 1.2f * t);
                    Vector3 p0 = ca.startPos;
                    Vector3 p2 = hudGoldWorld;
                    Vector3 p1 = (p0 + p2) * 0.5f + ca.ctrlOffset;
                    float omt = 1f - ease;
                    ca.tr.position = omt * omt * p0 + 2f * omt * ease * p1 + ease * ease * p2;
                    float sc = Mathf.Lerp(0.36f, 0.24f, t) * (1f + Mathf.Sin(t * Mathf.PI) * 0.25f);
                    ca.tr.localScale = Vector3.one * sc;
                    if (ca.sr != null)
                    {
                        ca.sr.color = new Color(1f, 0.96f, 0.78f, t > 0.85f ? Mathf.Clamp01((1f - t) / 0.15f) : 1f);
                    }
                }
                if (t >= 1f)
                {
                    if (ca.tr != null) Destroy(ca.tr.gameObject);
                    _coinArcs.RemoveAt(i);
                    OnGoldArcHitHud?.Invoke();
                }
            }
        }

        public void SpawnGoldCoinArcStream(Vector3 origin, int count = 3)
        {
            if (_fxRoot == null || _cam == null || _coinArcs.Count > 18) return;
            for (int i = 0; i < count; i++)
            {
                GameObject go = new GameObject("CoinArc");
                go.transform.SetParent(_fxRoot, false);
                go.transform.position = origin;
                go.transform.localScale = Vector3.one * 0.34f;
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = ResourceBank.GetCoinSprite();
                sr.sortingOrder = 955;
                float d = i * 0.055f;
                go.SetActive(d <= 0f);
                _coinArcs.Add(new CoinArcFx
                {
                    tr = go.transform,
                    sr = sr,
                    startPos = origin + new Vector3(UnityEngine.Random.Range(-0.18f, 0.18f), UnityEngine.Random.Range(-0.12f, 0.14f), 0f),
                    ctrlOffset = new Vector3(UnityEngine.Random.Range(-1.4f, 0.4f), UnityEngine.Random.Range(0.9f, 2.1f), 0f),
                    delay = d,
                    elapsed = 0f,
                    duration = 0.56f + i * 0.04f,
                });
            }
        }

        private SurvivorVisual CreateSurvivorVisual(PlayerStateDto p, bool isSelf)
        {
            GameObject root = new GameObject($"Survivor_{p.id}");
            root.transform.SetParent(_dynamicRoot, false);
            root.transform.position = new Vector3(p.x, p.y, 0f);

            var shadowSr = CreateGroundShadow(root.transform, new Vector3(0f, -0.38f, 0f), new Vector2(0.68f, 0.26f), 8);

            GameObject spGo = new GameObject("Sprite");
            spGo.transform.SetParent(root.transform, false);
            spGo.transform.localScale = Vector3.one * 0.96f;
            SpriteRenderer sr = spGo.AddComponent<SpriteRenderer>();
            sr.sprite = ResourceBank.GetSprite(p.avatarIdx == 0 ? "male_idle" : "female_idle");
            sr.sortingOrder = GetDepthOrder(p.y);

            GameObject nmGo = new GameObject("NameTag");
            nmGo.transform.SetParent(root.transform, false);
            nmGo.transform.localPosition = new Vector3(0f, 0.68f, 0f);
            TextMesh tm = nmGo.AddComponent<TextMesh>();
            tm.font = ResourceBank.GetFont();
            tm.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
            tm.GetComponent<MeshRenderer>().sortingOrder = 895;
            tm.text = p.name;
            tm.fontSize = 25;
            tm.characterSize = 0.080f;
            tm.fontStyle = FontStyle.Bold;
            tm.anchor = TextAnchor.MiddleCenter;

            return new SurvivorVisual
            {
                root = root.transform,
                sr = sr,
                shadowSr = shadowSr,
                nameText = tm,
                targetPos = root.transform.position,
                avatarIdx = p.avatarIdx,
                isGhost = p.isGhost,
                walkTimer = 0f,
            };
        }

        private StructureVisual CreateStructureVisual(int col, int row)
        {
            GameObject root = new GameObject($"Struct_{col}_{row}");
            root.transform.SetParent(_dynamicRoot, false);
            root.transform.position = new Vector3(col + 0.5f, row + 0.5f, 0f);

            CreateGroundShadow(root.transform, new Vector3(0f, -0.34f, 0f), new Vector2(0.86f, 0.34f), 7);

            // Golden Floor Aura Ring for Daily Black Market Buildable Wonders (bm_*)
            GameObject auraGo = new GameObject("BmGoldAura");
            auraGo.transform.SetParent(root.transform, false);
            auraGo.transform.localPosition = new Vector3(0f, -0.24f, 0f);
            auraGo.transform.localScale = new Vector3(1.06f, 0.56f, 1f);
            var auraSr = auraGo.AddComponent<SpriteRenderer>();
            auraSr.sprite = ResourceBank.GetHollowRingSprite();
            auraSr.color = new Color(1f, 0.80f, 0.24f, 0.65f);
            auraSr.sortingOrder = 6;
            auraGo.SetActive(false);

            GameObject spGo = new GameObject("TurretHead");
            spGo.transform.SetParent(root.transform, false);
            spGo.transform.localScale = Vector3.one * 1.02f;
            SpriteRenderer sr = spGo.AddComponent<SpriteRenderer>();
            sr.sortingOrder = GetDepthOrder(row + 0.5f);

            GameObject lvlGo = new GameObject("LvlTag");
            lvlGo.transform.SetParent(root.transform, false);
            lvlGo.transform.localPosition = new Vector3(0f, -0.34f, 0f);
            TextMesh tm = lvlGo.AddComponent<TextMesh>();
            tm.font = ResourceBank.GetFont();
            tm.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
            tm.GetComponent<MeshRenderer>().sortingOrder = sr.sortingOrder + 3;
            tm.fontSize = 23;
            tm.characterSize = 0.072f;
            tm.fontStyle = FontStyle.Bold;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.color = new Color(0.88f, 0.92f, 0.95f, 0.90f);

            var upArrow = CreateUpgradeBadge(root.transform, new Vector3(0.32f, 0.34f, 0f));

            return new StructureVisual
            {
                root = root.transform,
                turretHead = spGo.transform,
                sr = sr,
                bmAuraSr = auraSr,
                lvlText = tm,
                upgradeArrow = upArrow,
                lastType = "",
                lastLevel = 0,
                lastAltarCd = -1,
                aimAngleDeg = 0f,
                recoilTimer = 0f,
                popTimer = 0.22f,
                col = col,
                row = row,
            };
        }

        private (Transform barRoot, Transform trail, Transform fill) CreateWorldHpBar(Transform parent, Vector3 localOffset, float width, Color fillCol)
        {
            GameObject root = new GameObject("HpBar");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localOffset;
            root.transform.localScale = new Vector3(width, 0.13f, 1f);

            // Outer dark ink border
            GameObject rimGo = new GameObject("Rim");
            rimGo.transform.SetParent(root.transform, false);
            rimGo.transform.localScale = new Vector3(1.06f, 1.38f, 1f);
            SpriteRenderer rim = rimGo.AddComponent<SpriteRenderer>();
            rim.sprite = ResourceBank.GetWhiteSquare();
            rim.color = new Color(0.03f, 0.04f, 0.05f, 0.95f);
            rim.sortingOrder = 880;

            SpriteRenderer bg = root.AddComponent<SpriteRenderer>();
            bg.sprite = ResourceBank.GetWhiteSquare();
            bg.color = new Color(0.14f, 0.16f, 0.19f, 0.92f);
            bg.sortingOrder = 881;

            // Delayed orange-red catch-up damage trail bar (Lunhui Temple style!)
            GameObject trailGo = new GameObject("Trail");
            trailGo.transform.SetParent(root.transform, false);
            SpriteRenderer trSr = trailGo.AddComponent<SpriteRenderer>();
            trSr.sprite = ResourceBank.GetWhiteSquare();
            trSr.color = new Color(0.95f, 0.36f, 0.22f, 0.95f);
            trSr.sortingOrder = 882;

            GameObject fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(root.transform, false);
            SpriteRenderer fl = fillGo.AddComponent<SpriteRenderer>();
            fl.sprite = ResourceBank.GetWhiteSquare();
            fl.color = fillCol;
            fl.sortingOrder = 883;

            return (root.transform, trailGo.transform, fillGo.transform);
        }

        private SpriteRenderer CreateUpgradeBadge(Transform parent, Vector3 localPos)
        {
            GameObject go = new GameObject("UpgradeArrow");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ResourceBank.GetUpgradeArrowSprite();
            sr.sortingOrder = 905;
            go.SetActive(false);
            return sr;
        }

        private void SpawnMuzzleFlashFx(Vector3 pos, Vector3 aimDir, int level)
        {
            GameObject go = new GameObject("MuzzleFlash");
            go.transform.SetParent(_fxRoot, false);
            go.transform.position = pos;
            float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg - 90f;
            go.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            go.transform.localScale = Vector3.one * (level >= 5 ? 0.50f : 0.36f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ResourceBank.GetSprite("fx_muzzle");
            sr.color = level >= 6 ? new Color(0.45f, 0.95f, 1f, 0.95f) : new Color(1f, 0.88f, 0.55f, 0.95f);
            sr.sortingOrder = 868;
            Destroy(go, 0.08f);
        }

        private void SpawnExpandingRingFx(Vector3 pos, Color color, float startScale, float endScale, float duration)
        {
            GameObject go = new GameObject("ShockRing");
            go.transform.SetParent(_fxRoot, false);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * startScale;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ResourceBank.GetHollowRingSprite();
            sr.color = color;
            sr.sortingOrder = 876;

            _puffs.Add(new PuffFx
            {
                tr = go.transform,
                sr = sr,
                start = pos,
                end = pos,
                startScale = startScale,
                endScale = endScale,
                elapsed = 0f,
                duration = duration,
            });
        }

        private void SpawnBulletTracer(Vector3 from, Vector3 to, int level)
        {
            GameObject go = new GameObject("ComicBolt");
            go.transform.SetParent(_fxRoot, false);
            go.transform.position = from;
            float angle = Mathf.Atan2(to.y - from.y, to.x - from.x) * Mathf.Rad2Deg;
            go.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            go.transform.localScale = Vector3.one * (level >= 5 ? 0.88f : 0.72f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ResourceBank.GetComicBoltSprite();
            sr.color = level >= 6 ? new Color(0.45f, 0.96f, 1f, 1f) : Color.white;
            sr.sortingOrder = 866;

            _tracers.Add(new BulletTracer { tr = go.transform, start = from, end = to, elapsed = 0f, duration = 0.12f });
        }

        private void SpawnSteamSprayFx(Vector3 from, Vector3 to)
        {
            Vector3 dir = (to - from).sqrMagnitude > 0.01f ? (to - from).normalized : Vector3.right;
            float dist = Mathf.Min(3.4f, Vector3.Distance(from, to));
            for (int i = 0; i < 4; i++)
            {
                GameObject go = new GameObject("SteamPuff");
                go.transform.SetParent(_fxRoot, false);
                go.transform.position = from;
                go.transform.rotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f));
                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = ResourceBank.GetPuffCloudSprite();
                sr.sortingOrder = 867;

                Vector3 jitter = new Vector3(UnityEngine.Random.Range(-0.22f, 0.22f), UnityEngine.Random.Range(-0.18f, 0.22f), 0f);
                float reach = dist * (0.45f + i * 0.18f);
                _puffs.Add(new PuffFx
                {
                    tr = go.transform,
                    sr = sr,
                    start = from,
                    end = from + dir * reach + jitter,
                    startScale = 0.28f + i * 0.05f,
                    endScale = 0.78f + i * 0.14f,
                    elapsed = 0f,
                    duration = 0.28f + i * 0.04f,
                });
            }
        }

        private void SpawnImpactSlashFx(Vector3 pos)
        {
            GameObject go = new GameObject("ImpactSlash");
            go.transform.SetParent(_fxRoot, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(-22f, 22f));
            go.transform.localScale = Vector3.one * 0.92f;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ResourceBank.GetImpactSlashSprite();
            sr.sortingOrder = 872;
            Destroy(go, 0.14f);
        }

        private void SpawnClawSlashFx(Vector3 pos)
        {
            GameObject go = new GameObject("ClawSlash");
            go.transform.SetParent(_fxRoot, false);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * 0.95f;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ResourceBank.GetSprite("fx_claw_slash");
            sr.sortingOrder = 875;
            Destroy(go, 0.26f);
        }

        private void SpawnDamagePopup(Vector3 pos, string dmgText)
        {
            GameObject go = new GameObject("DmgPopup");
            go.transform.SetParent(_fxRoot, false);
            go.transform.position = pos;
            TextMesh tm = go.AddComponent<TextMesh>();
            tm.font = ResourceBank.GetFont();
            tm.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
            tm.GetComponent<MeshRenderer>().sortingOrder = 932;
            tm.text = dmgText;
            tm.fontSize = 34;
            tm.characterSize = 0.095f;
            tm.fontStyle = FontStyle.Bold;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.color = new Color(1f, 0.80f, 0.22f, 1f);

            _floaters.Add(new FloatingWorldText
            {
                tr = go.transform,
                tm = tm,
                vel = new Vector2(UnityEngine.Random.Range(-0.75f, 0.75f), 2.35f),
                gravity = 5.2f,
                baseScale = 1.0f,
                elapsed = 0f,
                duration = 0.58f,
            });
        }

        private void SpawnFloatingText(Vector3 pos, string content, Color color, float duration)
        {
            GameObject go = new GameObject("FloatTxt");
            go.transform.SetParent(_fxRoot, false);
            go.transform.position = pos;
            TextMesh tm = go.AddComponent<TextMesh>();
            tm.font = ResourceBank.GetFont();
            tm.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
            tm.GetComponent<MeshRenderer>().sortingOrder = 930;
            tm.text = content;
            tm.fontSize = 28;
            tm.characterSize = 0.088f;
            tm.fontStyle = FontStyle.Bold;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.color = color;

            _floaters.Add(new FloatingWorldText
            {
                tr = go.transform,
                tm = tm,
                vel = new Vector2(0f, 0.92f),
                gravity = 0f,
                baseScale = 1.0f,
                elapsed = 0f,
                duration = duration,
            });
        }

        public void ClearWorld()
        {
            CameraFollowPlayerId = "";
            if (_mapRoot != null)
                foreach (Transform child in _mapRoot) Destroy(child.gameObject);
            if (_dynamicRoot != null)
                foreach (Transform child in _dynamicRoot) Destroy(child.gameObject);
            if (_fxRoot != null)
            {
                foreach (Transform child in _fxRoot)
                {
                    if (_tileSelectionHighlight != null && child == _tileSelectionHighlight.transform)
                        continue;
                    Destroy(child.gameObject);
                }
            }
            _doors.Clear();
            _beds.Clear();
            _structures.Clear();
            _survivors.Clear();
            _turretByCoord.Clear();
            _loots.Clear();
            _groundDrops.Clear();
            _bulkheads.Clear();
            _passingStreaks.Clear();
            _pickupFliers.Clear();
            _tracers.Clear();
            _puffs.Clear();
            _floaters.Clear();
            _coinArcs.Clear();
            _decoyRoot = null;
            _decoyBodyPivot = null;
            _decoyBodySr = null;
            _decoyGlowSr = null;
            _decoyRingSr = null;
            _decoyLabel = null;
            if (_tileSelectionHighlight != null) _tileSelectionHighlight.gameObject.SetActive(false);
        }
    }
}
