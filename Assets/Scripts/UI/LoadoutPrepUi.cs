using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QuarantineTp.Core;
using QuarantineTp.Network;

namespace QuarantineTp.UI
{
    /// <summary>
    /// 50/50 上下分屏整备抽屉（参考 proto_04_loadout_prep）：
    /// 上半屏：月光暗青卧铺包厢舞台 + 当前角色立绘展示 + 技能/道具详述条；
    /// 下半屏：复古牛皮纸四页签抽屉（职业身份 | 携行道具 | 限定奇观 | 图纸库）+ 4x2 手绘卡牌格 + 碎红布【装配出战】按钮。
    /// </summary>
    public partial class HauntedUiController
    {
        private GameObject _prepModal;
        private int _prepActiveTab; // 0=职业身份, 1=携行道具, 2=限定奇观, 3=图纸库
        private string _prepSelectedId = "";

        private Text _prepTicketTxt;
        private Text _prepOwnedCountTxt;
        private Image _prepHeroImg;
        private RectTransform _prepHeroRt;
        private Text _prepHeroNameTxt;
        private Text _prepHeroSubTxt;

        private Image _prepDetailIcon;
        private Text _prepDetailTitle;
        private Text _prepDetailDesc;

        private Image[] _prepTabImgs = new Image[4];
        private Text[] _prepTabTxts = new Text[4];
        private Transform _prepGridRoot;
        private Button _prepActionBtn;
        private Text _prepActionBtnTxt;
        private Text _prepToastTxt;
        private float _prepToastTimer;
        private Image[] _prepNavHighlights = new Image[5];

        public void OpenLoadoutPrepModal(int tab = 0)
        {
            MetaSave.RefreshShopDay();
            _prepActiveTab = Mathf.Clamp(tab, 0, 3);
            _prepSelectedId = "";
            if (_shopModal != null && _shopModal.activeSelf) _shopModal.SetActive(false);
            if (_friendPopover != null && _friendPopover.activeSelf) _friendPopover.SetActive(false);
            if (_prepModal == null) BuildLoadoutPrepModal();
            _prepModal.SetActive(true);
            _prepModal.transform.SetAsLastSibling();
            RebuildLoadoutPrepContent();
        }

        public void CloseLoadoutPrepModal()
        {
            if (_prepModal != null) _prepModal.SetActive(false);
            RefreshLobbyMetaHud();
        }

        private void ShowPrepToast(string msg)
        {
            if (_prepToastTxt == null) return;
            _prepToastTxt.text = msg;
            _prepToastTxt.transform.parent.gameObject.SetActive(true);
            _prepToastTimer = 2.6f;
        }

        private void TickPrepAnimations()
        {
            if (_prepToastTimer > 0f)
            {
                _prepToastTimer -= Time.unscaledDeltaTime;
                if (_prepToastTimer <= 0f && _prepToastTxt != null)
                {
                    _prepToastTxt.transform.parent.gameObject.SetActive(false);
                }
            }
            if (_prepModal != null && _prepModal.activeSelf && _prepHeroRt != null)
            {
                float b = 1f + Mathf.Sin(Time.unscaledTime * 2.6f) * 0.022f;
                _prepHeroRt.localScale = new Vector3(1f, b, 1f);
            }
        }

        private void BuildLoadoutPrepModal()
        {
            _prepModal = CreateFullPanel("LoadoutPrepModal", new Color(0.04f, 0.06f, 0.08f, 1f), _canvas.transform);

            // ── UPPER HALF: Moonlit Dark-Teal Sleeper Compartment Stage (stretches seamlessly to top of tall phones!) ──
            var stageGo = new GameObject("BerthStageBg", typeof(RectTransform), typeof(Image));
            stageGo.transform.SetParent(_prepModal.transform, false);
            var srt = stageGo.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0f, 0.5f);
            srt.anchorMax = new Vector2(1f, 1f);
            srt.offsetMin = Vector2.zero;
            srt.offsetMax = Vector2.zero;
            var stageImg = stageGo.GetComponent<Image>();
            stageImg.sprite = ResourceBank.GetSprite("ui_prep_berth_stage");
            stageImg.raycastTarget = false;

            // Smooth velvety gradient blending stage seamlessly into parchment drawer
            var blendBand = CreatePanel(_prepModal.transform, "StageVignette", new Vector2(0f, 175f), new Vector2(1080f, 280f), new Color(0.04f, 0.06f, 0.08f, 0.95f));
            var blImg = blendBand.GetComponent<Image>();
            blImg.sprite = ResourceBank.GetWallShadowTopSprite();
            blImg.raycastTarget = false;
            blendBand.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);

            // Top Frameless Back & Currency Bar (safe-area anchored, clears notch & WeChat top-right capsule!)
            _prepTopAnchor = CreateTopAnchor(_prepModal.transform, "PrepTopAnchor");
            var prepBackBtn = CreateStyledButton(_prepTopAnchor, "← 返回", new Vector2(-436f, -68f), new Vector2(138f, 52f), new Color(0.10f, 0.14f, 0.17f, 0.92f), new Color(0.96f, 0.92f, 0.80f), 24, CloseLoadoutPrepModal);
            AddOutline(prepBackBtn.gameObject, new Color(0.66f, 0.54f, 0.32f, 0.88f), 1.8f);
            prepBackBtn.gameObject.AddComponent<UiPressBounce>();

            var tktIcon = new GameObject("TktIc", typeof(RectTransform), typeof(Image));
            tktIcon.transform.SetParent(_prepTopAnchor, false);
            tktIcon.GetComponent<RectTransform>().anchoredPosition = new Vector2(-320f, -68f);
            tktIcon.GetComponent<RectTransform>().sizeDelta = new Vector2(42f, 42f);
            var tktImg = tktIcon.GetComponent<Image>();
            tktImg.sprite = ResourceBank.GetSprite("drop_pass_gold");
            tktImg.preserveAspect = true;
            tktImg.raycastTarget = false;

            _prepTicketTxt = CreateText(_prepTopAnchor, "荣誉票 80", new Vector2(-194f, -68f), new Vector2(198f, 44f), 25, new Color(1f, 0.90f, 0.48f), TextAnchor.MiddleLeft, true);
            AddTextShadow(_prepTicketTxt);

            _prepOwnedCountTxt = CreateText(_prepTopAnchor, "携行 0/6", new Vector2(16f, -68f), new Vector2(210f, 44f), 23, new Color(0.76f, 0.94f, 0.88f), TextAnchor.MiddleLeft, true);
            AddTextShadow(_prepOwnedCountTxt);

            // Chibi Character Showcase standing on the moonlit cabin floor
            var heroShadow = new GameObject("HeroShadow", typeof(RectTransform), typeof(Image));
            heroShadow.transform.SetParent(_prepModal.transform, false);
            heroShadow.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 344f);
            heroShadow.GetComponent<RectTransform>().sizeDelta = new Vector2(190f, 52f);
            var shImg = heroShadow.GetComponent<Image>();
            shImg.sprite = ResourceBank.GetSoftShadowSprite();
            shImg.color = new Color(0f, 0f, 0f, 0.72f);
            shImg.raycastTarget = false;

            var heroGo = new GameObject("PrepHero", typeof(RectTransform), typeof(Image));
            heroGo.transform.SetParent(_prepModal.transform, false);
            _prepHeroRt = heroGo.GetComponent<RectTransform>();
            _prepHeroRt.anchoredPosition = new Vector2(0f, 476f);
            _prepHeroRt.sizeDelta = new Vector2(276f, 276f);
            _prepHeroImg = heroGo.GetComponent<Image>();
            _prepHeroImg.sprite = ResourceBank.GetSprite("male_idle");
            _prepHeroImg.preserveAspect = true;
            _prepHeroImg.raycastTarget = false;

            // Left-aligned Role Title & Passive Stat Subtitle
            _prepHeroNameTxt = CreateText(_prepModal.transform, "铁道机械师", new Vector2(-248f, 326f), new Vector2(480f, 58f), 42, new Color(1f, 0.88f, 0.56f), TextAnchor.MiddleLeft, true);
            AddTextShadow(_prepHeroNameTxt);
            _prepHeroSubTxt = CreateText(_prepModal.transform, "门血 +25% · 封门冷却 -30%", new Vector2(-248f, 274f), new Vector2(520f, 38f), 22, new Color(0.90f, 0.94f, 0.92f), TextAnchor.MiddleLeft, true);
            AddTextShadow(_prepHeroSubTxt);

            // Right-margin quick shortcut to 3号补给站
            var goShopBtn = CreateObjectIconButton(
                _prepModal.transform,
                "ui_obj_suitcase",
                "补给站淘货",
                new Vector2(442f, 405f),
                new Vector2(110f, 110f),
                20,
                () => OpenBlackMarketModal(0)
            );
            goShopBtn.name = "PrepShortcutShop";

            // Dark Translucent Selected Skill / Item Detail Strip
            var detailStrip = CreatePanel(_prepModal.transform, "PrepDetailStrip", new Vector2(0f, 168f), new Vector2(990f, 134f), new Color(0.05f, 0.08f, 0.10f, 0.88f));
            AddOutline(detailStrip, new Color(0.42f, 0.50f, 0.52f, 0.72f), 1.8f);

            var detIconBox = CreatePanel(detailStrip.transform, "DetailIconBox", new Vector2(-418f, 0f), new Vector2(96f, 96f), new Color(0.11f, 0.14f, 0.17f, 0.96f));
            AddOutline(detIconBox, new Color(0.76f, 0.62f, 0.34f, 0.85f), 1.8f);
            var detIcGo = new GameObject("Ic", typeof(RectTransform), typeof(Image));
            detIcGo.transform.SetParent(detIconBox.transform, false);
            detIcGo.GetComponent<RectTransform>().sizeDelta = new Vector2(82f, 82f);
            _prepDetailIcon = detIcGo.GetComponent<Image>();
            _prepDetailIcon.preserveAspect = true;
            _prepDetailIcon.raycastTarget = false;

            _prepDetailTitle = CreateText(detailStrip.transform, "精工焊门 · 已上阵", new Vector2(58f, 34f), new Vector2(800f, 40f), 27, new Color(1f, 0.88f, 0.44f), TextAnchor.MiddleLeft, true);
            _prepDetailDesc = CreateText(detailStrip.transform, "开局强化舱门耐久与金属护板，维修与封门冷却大幅缩短。", new Vector2(58f, -20f), new Vector2(800f, 68f), 21, new Color(0.88f, 0.92f, 0.94f), TextAnchor.UpperLeft);
            _prepDetailDesc.lineSpacing = 1.16f;

            // ── LOWER HALF: Aged Torn-Parchment 4-Tab Folder Drawer ──
            string[] tabLabels = { "职业身份", "携行道具", "限定奇观", "图纸库" };
            for (int i = 0; i < 4; i++)
            {
                int tabIdx = i;
                var tabGo = new GameObject($"PrepTab_{i}", typeof(RectTransform), typeof(Image), typeof(Button));
                tabGo.transform.SetParent(_prepModal.transform, false);
                var trt = tabGo.GetComponent<RectTransform>();
                trt.anchoredPosition = new Vector2(-366f + i * 244f, 52f);
                trt.sizeDelta = new Vector2(236f, 76f);
                var tImg = tabGo.GetComponent<Image>();
                tImg.sprite = ResourceBank.GetSprite("ui_paper_card_warm");
                _prepTabImgs[i] = tImg;

                var tBtn = tabGo.GetComponent<Button>();
                tBtn.targetGraphic = tImg;
                tBtn.onClick.AddListener(() =>
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.3f);
                    _prepActiveTab = tabIdx;
                    _prepSelectedId = "";
                    RebuildLoadoutPrepContent();
                });

                _prepTabTxts[i] = CreateText(tabGo.transform, tabLabels[i], new Vector2(0f, 4f), new Vector2(220f, 54f), 27, new Color(0.16f, 0.14f, 0.12f), TextAnchor.MiddleCenter, true);
            }

            // Torn Parchment Drawer Body (ui_paper_panel_cool) — spacious without bottom 5-tab dock!
            var drawerBg = new GameObject("PrepParchmentDrawer", typeof(RectTransform), typeof(Image));
            drawerBg.transform.SetParent(_prepModal.transform, false);
            var drt = drawerBg.GetComponent<RectTransform>();
            drt.anchoredPosition = new Vector2(0f, -430f);
            drt.sizeDelta = new Vector2(1056f, 920f);
            var dImg = drawerBg.GetComponent<Image>();
            dImg.sprite = ResourceBank.GetSprite("ui_paper_panel_cool");
            dImg.color = new Color(0.95f, 0.93f, 0.88f, 1f);

            // 4x2 Hand-Drawn Item Grid inside Drawer
            var gridGo = new GameObject("PrepGridRoot", typeof(RectTransform));
            gridGo.transform.SetParent(drawerBg.transform, false);
            var grt = gridGo.GetComponent<RectTransform>();
            grt.anchoredPosition = new Vector2(0f, 78f);
            grt.sizeDelta = new Vector2(960f, 560f);
            _prepGridRoot = gridGo.transform;

            // Primary Action Button ("装配出战" / "解锁图纸")
            _prepActionBtn = CreateImageButton(
                drawerBg.transform,
                "ui_btn_crimson_cloth",
                "装 配 出 战",
                new Vector2(0f, -310f),
                new Vector2(440f, 112f),
                34,
                new Color(1f, 0.95f, 0.84f),
                OnPrepPrimaryActionClicked
            );
            _prepActionBtnTxt = _prepActionBtn.GetComponentInChildren<Text>();
            var prepColors = _prepActionBtn.colors;
            prepColors.disabledColor = new Color(0.92f, 0.92f, 0.92f, 1f);
            _prepActionBtn.colors = prepColors;

            // Overlay Toast inside Prep Modal
            var toastGo = new GameObject("PrepToast", typeof(RectTransform), typeof(Image));
            toastGo.transform.SetParent(_prepModal.transform, false);
            toastGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 756f);
            toastGo.GetComponent<RectTransform>().sizeDelta = new Vector2(780f, 76f);
            toastGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_card_warm");
            _prepToastTxt = CreateText(toastGo.transform, "", Vector2.zero, new Vector2(730f, 64f), 24, new Color(0.18f, 0.12f, 0.10f), TextAnchor.MiddleCenter, true);
            toastGo.SetActive(false);

            ApplySafeAreaInsets(true);

            _prepModal.SetActive(false);
        }

        private void RebuildLoadoutPrepContent()
        {
            if (_prepGridRoot == null) return;
            MetaSave.RefreshShopDay();

            if (_prepTicketTxt != null) _prepTicketTxt.text = $"荣誉票 {MetaSave.D.tickets}";
            if (_prepOwnedCountTxt != null)
            {
                int carryCnt = MetaSave.D.activeOn.Count + MetaSave.D.passiveOn.Count;
                _prepOwnedCountTxt.text = $"今日携行 {carryCnt}/{MetaSave.MaxActiveField + MetaSave.MaxPassiveField}";
            }

            // Update bottom nav highlight (tab 3 -> 图纸 index 2, others -> 职业 index 1)
            int activeNav = _prepActiveTab == 3 ? 2 : 1;
            UpdateBottomNavHighlight(_prepNavHighlights, activeNav);

            // Update current equipped role showcase on upper stage
            var curRole = GameCatalogClient.GetRole(MetaSave.D.preferredRole);
            if (_prepHeroImg != null)
            {
                _prepHeroImg.sprite = ResourceBank.GetSprite(GetRoleSpriteKey(curRole.roleId));
            }
            if (_prepHeroNameTxt != null) _prepHeroNameTxt.text = curRole.name;
            if (_prepHeroSubTxt != null) _prepHeroSubTxt.text = curRole.desc;

            // Update 4 tab folder visuals
            for (int i = 0; i < 4; i++)
            {
                bool active = i == _prepActiveTab;
                _prepTabImgs[i].color = active
                    ? new Color(1f, 0.98f, 0.92f, 1f)
                    : new Color(0.54f, 0.56f, 0.58f, 0.95f);
                _prepTabTxts[i].color = active
                    ? new Color(0.14f, 0.10f, 0.08f, 1f)
                    : new Color(0.92f, 0.92f, 0.90f, 0.85f);
                var trt = _prepTabImgs[i].rectTransform;
                trt.anchoredPosition = new Vector2(-366f + i * 244f, active ? 58f : 46f);
            }

            foreach (Transform ch in _prepGridRoot) Destroy(ch.gameObject);

            if (_prepActiveTab == 0) RenderPrepRolesGrid();
            else if (_prepActiveTab == 1) RenderPrepCarryItemsGrid();
            else if (_prepActiveTab == 2) RenderPrepWondersGrid();
            else RenderPrepBlueprintsGrid();
        }

        private string GetRoleSpriteKey(string roleId)
        {
            if (roleId == "guard") return "male_idle";
            if (roleId == "medium") return "female_idle";
            if (roleId == "scavenger") return "male_walk_1";
            return "female_idle";
        }

        private void RenderPrepRolesGrid()
        {
            if (string.IsNullOrEmpty(_prepSelectedId)) _prepSelectedId = MetaSave.D.preferredRole;
            for (int i = 0; i < GameCatalogClient.Roles.Length; i++)
            {
                var r = GameCatalogClient.Roles[i];
                bool unlocked = MetaSave.IsRoleUnlocked(r.roleId);
                bool equipped = MetaSave.D.preferredRole == r.roleId;
                bool selected = _prepSelectedId == r.roleId;
                string badge = equipped ? "已上阵" : (unlocked ? "已解锁" : "未解锁");
                Color badgeCol = equipped
                    ? new Color(0.12f, 0.58f, 0.34f)
                    : (unlocked ? new Color(0.24f, 0.44f, 0.58f) : new Color(0.55f, 0.24f, 0.20f));

                CreatePrepCard(i, r.roleId, r.name, GetRoleSpriteKey(r.roleId), selected, equipped, unlocked, badge, badgeCol);

                if (selected)
                {
                    if (_prepHeroImg != null) _prepHeroImg.sprite = ResourceBank.GetSprite(GetRoleSpriteKey(r.roleId));
                    if (_prepHeroNameTxt != null) _prepHeroNameTxt.text = r.name;
                    if (_prepHeroSubTxt != null) _prepHeroSubTxt.text = r.desc;
                    SetPrepDetailStrip(GetRoleSpriteKey(r.roleId), $"{r.name} · {(equipped ? "当前出战身份" : (unlocked ? "已解锁可切换" : "需荣誉票解锁"))}", r.desc);

                    var bp = MetaSave.GetBlueprint(r.roleId);
                    int price = bp != null ? bp.price : 100;
                    bool canBuy = MetaSave.D.tickets >= price;
                    _prepActionBtnTxt.text = equipped ? "当前已出战" : (unlocked ? "装 配 出 战" : (canBuy ? $"解锁职业 ({price}票)" : $"荣誉票不足 ({price}票)"));
                    _prepActionBtn.interactable = !equipped && (unlocked || canBuy);
                    _prepActionBtn.GetComponent<Image>().sprite = ResourceBank.GetSprite(
                        equipped ? "ui_btn_gray_cloth" : ((unlocked || canBuy) ? "ui_btn_green_cloth" : "ui_btn_gray_cloth")
                    );
                }
            }
        }

        private void RenderPrepCarryItemsGrid()
        {
            var items = new List<MarketItemSpec>();
            foreach (var it in MetaSave.MarketItems)
            {
                if (it.active || string.IsNullOrEmpty(it.buildsTypeId)) items.Add(it);
            }
            if (string.IsNullOrEmpty(_prepSelectedId) && items.Count > 0) _prepSelectedId = items[0].id;

            for (int i = 0; i < items.Count && i < 8; i++)
            {
                var it = items[i];
                int cnt = MetaSave.GetItemCount(it.id);
                bool owned = cnt > 0;
                bool carried = it.active ? MetaSave.D.activeOn.Contains(it.id) : MetaSave.D.passiveOn.Contains(it.id);
                bool selected = _prepSelectedId == it.id;
                string badge = carried ? "已携行" : (owned ? $"库存×{cnt}" : $"{it.price}票");
                Color badgeCol = carried
                    ? new Color(0.12f, 0.62f, 0.36f)
                    : (owned ? new Color(0.24f, 0.48f, 0.64f) : new Color(0.36f, 0.30f, 0.24f));

                CreatePrepCard(i, it.id, it.name, it.iconKey, selected, carried, owned, badge, badgeCol, it.rarity);

                if (selected)
                {
                    string kind = it.active ? "主动道具" : "随身神装";
                    string stateStr = carried ? "已携行入局" : (owned ? "在行囊待携行" : "前往3号补给站获取");
                    SetPrepDetailStrip(it.iconKey, $"{it.name} · [{kind}] {stateStr}", it.desc);
                    _prepActionBtnTxt.text = carried ? "卸下携行" : (owned ? "装 配 携 行" : "去补给站淘货");
                    _prepActionBtn.interactable = true;
                    _prepActionBtn.GetComponent<Image>().sprite = ResourceBank.GetSprite(
                        carried ? "ui_btn_crimson_cloth" : (owned ? "ui_btn_green_cloth" : "ui_btn_crimson_cloth")
                    );
                }
            }
        }

        private void RenderPrepWondersGrid()
        {
            var list = new List<MarketItemSpec>();
            foreach (var it in MetaSave.MarketItems)
            {
                if (!string.IsNullOrEmpty(it.buildsTypeId)) list.Add(it);
            }
            // Pad remaining 3 slots of 4x2 grid with top iconic active tools for visual richness (matches proto_04!)
            foreach (var it in MetaSave.MarketItems)
            {
                if (list.Count >= 8) break;
                if (it.active && !list.Contains(it)) list.Add(it);
            }
            if (string.IsNullOrEmpty(_prepSelectedId) && list.Count > 0) _prepSelectedId = list[0].id;

            for (int i = 0; i < list.Count && i < 8; i++)
            {
                var it = list[i];
                int cnt = MetaSave.GetItemCount(it.id);
                bool owned = cnt > 0;
                bool carried = it.active ? MetaSave.D.activeOn.Contains(it.id) : MetaSave.D.passiveOn.Contains(it.id);
                bool selected = _prepSelectedId == it.id;
                string badge = carried ? "已携行" : (owned ? "可携行" : (!string.IsNullOrEmpty(it.buildsTypeId) ? "限定奇观" : "补给道具"));
                Color badgeCol = carried
                    ? new Color(0.12f, 0.62f, 0.36f)
                    : (owned ? new Color(0.74f, 0.48f, 0.12f) : new Color(0.42f, 0.30f, 0.22f));

                CreatePrepCard(i, it.id, it.name, it.iconKey, selected, carried, owned, badge, badgeCol, it.rarity);

                if (selected)
                {
                    string tag = !string.IsNullOrEmpty(it.buildsTypeId) ? "今日限定可造Lv.3" : "主动神装";
                    SetPrepDetailStrip(it.iconKey, $"{it.name} · [{tag}] {(carried ? "已携行" : (owned ? "待携行" : "未获得"))}", it.desc);
                    _prepActionBtnTxt.text = carried ? "卸下携行" : (owned ? "装 配 携 行" : "去3号补给站淘货");
                    _prepActionBtn.interactable = true;
                    _prepActionBtn.GetComponent<Image>().sprite = ResourceBank.GetSprite(
                        carried ? "ui_btn_crimson_cloth" : (owned ? "ui_btn_green_cloth" : "ui_btn_crimson_cloth")
                    );
                }
            }
        }

        private void RenderPrepBlueprintsGrid()
        {
            var bps = new List<BlueprintUnlockSpec>();
            foreach (var bp in MetaSave.BlueprintCatalog)
            {
                if (!bp.isRole) bps.Add(bp);
            }
            if (string.IsNullOrEmpty(_prepSelectedId) && bps.Count > 0) _prepSelectedId = bps[0].id;

            for (int i = 0; i < bps.Count && i < 8; i++)
            {
                var bp = bps[i];
                bool unlocked = MetaSave.IsBuildingUnlocked(bp.id);
                bool selected = _prepSelectedId == bp.id;
                string badge = unlocked ? "已解锁" : $"{bp.price}票";
                Color badgeCol = unlocked ? new Color(0.12f, 0.58f, 0.34f) : new Color(0.68f, 0.42f, 0.12f);

                CreatePrepCard(i, bp.id, bp.name, bp.spriteKey, selected, unlocked, unlocked, badge, badgeCol, GetBlueprintRarityTier(bp));

                if (selected)
                {
                    SetPrepDetailStrip(bp.spriteKey, $"{bp.name} · [{bp.categoryLabel}] {(unlocked ? "已永久解锁" : $"需 {bp.price} 荣誉票")}", bp.desc);
                    bool canBuy = MetaSave.D.tickets >= bp.price;
                    _prepActionBtnTxt.text = unlocked ? "已永久解锁" : (canBuy ? $"永久解锁 ({bp.price}票)" : $"荣誉票不足 ({bp.price}票)");
                    _prepActionBtn.interactable = !unlocked && canBuy;
                    _prepActionBtn.GetComponent<Image>().sprite = ResourceBank.GetSprite(
                        (!unlocked && canBuy) ? "ui_btn_green_cloth" : "ui_btn_gray_cloth"
                    );
                }
            }
        }

        private void SetPrepDetailStrip(string spriteKey, string title, string desc)
        {
            if (_prepDetailIcon != null) _prepDetailIcon.sprite = ResourceBank.GetSprite(spriteKey);
            if (_prepDetailTitle != null) _prepDetailTitle.text = title;
            if (_prepDetailDesc != null) _prepDetailDesc.text = desc;
        }

        private void CreatePrepCard(int idx, string id, string label, string spriteKey, bool selected, bool highlightGreen, bool ownedOrUnlocked, string badgeText, Color badgeCol, string rarity = null)
        {
            int col = idx % 4;
            int row = idx / 4;
            Vector2 pos = new Vector2(-348f + col * 232f, 128f - row * 268f);

            var cardGo = new GameObject($"PrepCard_{id}", typeof(RectTransform), typeof(Image), typeof(Button));
            cardGo.transform.SetParent(_prepGridRoot, false);
            var crt = cardGo.GetComponent<RectTransform>();
            crt.anchoredPosition = pos;
            crt.sizeDelta = new Vector2(216f, 246f);

            var cImg = cardGo.GetComponent<Image>();
            cImg.sprite = ResourceBank.GetSprite(string.IsNullOrEmpty(rarity) ? "ui_paper_card_warm" : GetRaritySquareTileSpriteKey(rarity));
            cImg.color = selected
                ? Color.white
                : (ownedOrUnlocked ? Color.white : new Color(0.76f, 0.76f, 0.76f, 0.94f));

            if (selected)
            {
                AddOutline(cardGo, new Color(0.28f, 0.92f, 0.56f, 1f), 4.5f);
            }
            else if (highlightGreen)
            {
                AddOutline(cardGo, new Color(0.20f, 0.74f, 0.44f, 0.85f), 2.5f);
            }

            var btn = cardGo.GetComponent<Button>();
            btn.targetGraphic = cImg;
            btn.onClick.AddListener(() =>
            {
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.25f);
                _prepSelectedId = id;
                RebuildLoadoutPrepContent();
            });
            cardGo.AddComponent<UiPressBounce>();

            var icGo = new GameObject("ItemImg", typeof(RectTransform), typeof(Image));
            icGo.transform.SetParent(cardGo.transform, false);
            icGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 26f);
            icGo.GetComponent<RectTransform>().sizeDelta = new Vector2(126f, 126f);
            var icImg = icGo.GetComponent<Image>();
            icImg.sprite = ResourceBank.GetSprite(spriteKey);
            icImg.preserveAspect = true;
            icImg.raycastTarget = false;
            icImg.color = ownedOrUnlocked ? Color.white : new Color(0.55f, 0.52f, 0.48f, 0.78f);

            var nameTxt = CreateText(cardGo.transform, label, new Vector2(0f, -72f), new Vector2(194f, 40f), 22, new Color(0.14f, 0.10f, 0.08f), TextAnchor.MiddleCenter, true);
            nameTxt.raycastTarget = false;

            if (!string.IsNullOrEmpty(badgeText))
            {
                var bBg = CreatePanel(cardGo.transform, "TagBadge", new Vector2(46f, 92f), new Vector2(108f, 34f), badgeCol);
                bBg.GetComponent<Image>().raycastTarget = false;
                AddOutline(bBg, new Color(0.98f, 0.94f, 0.82f, 0.78f), 1.2f);
                var bTxt = CreateText(bBg.transform, badgeText, Vector2.zero, new Vector2(104f, 30f), 18, Color.white, TextAnchor.MiddleCenter, true);
                bTxt.raycastTarget = false;
            }
        }

        private void OnPrepPrimaryActionClicked()
        {
            if (string.IsNullOrEmpty(_prepSelectedId)) return;

            if (_prepActiveTab == 0)
            {
                if (MetaSave.IsRoleUnlocked(_prepSelectedId))
                {
                    MetaSave.D.preferredRole = _prepSelectedId;
                    MetaSave.Write();
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.6f);
                    var r = GameCatalogClient.GetRole(_prepSelectedId);
                    ShowPrepToast($"已切换出战身份为【{r.name}】！");
                    RebuildLoadoutPrepContent();
                }
                else
                {
                    if (MetaSave.TryUnlockBlueprint(_prepSelectedId, out string msg))
                    {
                        MetaSave.D.preferredRole = _prepSelectedId;
                        MetaSave.Write();
                        AudioController.Instance?.PlaySfx("sfx_upgrade", 0.75f);
                        ShowPrepToast(string.IsNullOrEmpty(msg) ? "永久解锁职业并已直接装配出战！" : msg);
                        RebuildLoadoutPrepContent();
                    }
                    else
                    {
                        ShowPrepToast(string.IsNullOrEmpty(msg) ? "荣誉票不足，多打两局再来解锁！" : msg);
                    }
                }
                return;
            }

            if (_prepActiveTab == 1 || _prepActiveTab == 2)
            {
                var it = MetaSave.GetItem(_prepSelectedId);
                if (it == null) return;
                if (MetaSave.GetItemCount(it.id) <= 0)
                {
                    OpenBlackMarketModal(0);
                    return;
                }
                if (MetaSave.ToggleFieldItem(it.id, out string err))
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.55f);
                    bool nowIn = it.active ? MetaSave.D.activeOn.Contains(it.id) : MetaSave.D.passiveOn.Contains(it.id);
                    ShowPrepToast(nowIn ? $"已装配携行【{it.name}】！" : $"已卸下【{it.name}】！");
                    RebuildLoadoutPrepContent();
                }
                else
                {
                    ShowPrepToast(string.IsNullOrEmpty(err) ? "携行栏已满！" : err);
                }
                return;
            }

            if (_prepActiveTab == 3)
            {
                if (MetaSave.TryUnlockBlueprint(_prepSelectedId, out string msg))
                {
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.75f);
                    ShowPrepToast(string.IsNullOrEmpty(msg) ? "图纸永久解锁成功，下局包厢内即可建造！" : msg);
                    RebuildLoadoutPrepContent();
                }
                else
                {
                    ShowPrepToast(string.IsNullOrEmpty(msg) ? "荣誉票不足，打几局再来解锁吧！" : msg);
                }
            }
        }
    }
}
