using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QuarantineTp.Core;
using QuarantineTp.Network;

namespace QuarantineTp.UI
{
    /// <summary>
    /// 3号车补给站商店（日抛3件货 + 广告免费领 + 每日9宫格随机补给 + 携行袋留字底牌 + 永久图纸/职业库）。
    /// 统一手绘做旧羊皮纸、深靛蓝标题飘带与碎布按钮美术风格，与大厅/包厢改装/整备页完全一致。
    /// </summary>
    public partial class HauntedUiController
    {
        private static readonly string[] MerchantQuotes =
        {
            "今日货今日用，过了零点可就收摊咯~",
            "客官好眼力，带进车厢保命最划算！",
            "三件好货里最贵那件，看段影像白送你！",
            "打完一局就换新货，常来3号餐车逛逛呀~",
            "给最爱的被动贴张「留」字，明儿还能接着用！"
        };

        private static readonly Vector2Int[] LottoRingCoords =
        {
            new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(2, 1),
            new Vector2Int(2, 2), new Vector2Int(1, 2), new Vector2Int(0, 2), new Vector2Int(0, 1),
        };

        private GameObject _shopModal;
        private int _shopActiveTab = 0; // 0 = 每日货架, 1 = 九宫格补给, 2 = 永久图纸库
        private Text _shopTicketTxt;
        private Text _shopMerchantSayTxt;
        private Transform _shopBodyRoot;
        private Image[] _shopTabBgs = new Image[3];
        private Text[] _shopTabTxts = new Text[3];
        private Image[] _shopNavHighlights = new Image[5];
        private GameObject _shopLottoRedDot;
        private bool _lottoSpinning;
        private GameObject _shopItemDetailPopup;
        private Text _shopToastTxt;
        private float _shopToastTimer;

        public void OpenBlackMarketModal(int tab = 0)
        {
            MetaSave.RefreshShopDay();
            _shopActiveTab = Mathf.Clamp(tab, 0, 2);
            if (_prepModal != null && _prepModal.activeSelf) _prepModal.SetActive(false);
            if (_friendPopover != null && _friendPopover.activeSelf) _friendPopover.SetActive(false);
            if (_shopModal == null) BuildBlackMarketModal();
            _shopModal.SetActive(true);
            _shopModal.transform.SetAsLastSibling();
            RebuildBlackMarketContent(MerchantQuotes[UnityEngine.Random.Range(0, MerchantQuotes.Length)]);

            if (MetaSave.ConsumeCarryNotice(out string kept, out int refund))
            {
                string msg = string.IsNullOrEmpty(kept)
                    ? $"跨零点护航结算：昨日余货已折返 +{refund} 荣誉票！"
                    : $"跨零点护航：已为您保留【{kept}】" + (refund > 0 ? $"，余货折返 +{refund} 荣誉票！" : "！");
                ShowShopToast(msg);
            }
        }

        public void CloseBlackMarketModal()
        {
            if (_shopItemDetailPopup != null) Destroy(_shopItemDetailPopup);
            if (_shopModal != null) _shopModal.SetActive(false);
            RefreshLobbyMetaHud();
        }

        private void ShowShopToast(string text)
        {
            if (_shopToastTxt == null) return;
            _shopToastTxt.text = text;
            _shopToastTxt.transform.parent.gameObject.SetActive(true);
            _shopToastTxt.transform.parent.SetAsLastSibling();
            _shopToastTimer = 2.8f;
        }

        private void TickShopToast()
        {
            if (_shopToastTimer > 0f)
            {
                _shopToastTimer -= Time.unscaledDeltaTime;
                if (_shopToastTimer <= 0f && _shopToastTxt != null)
                {
                    _shopToastTxt.transform.parent.gameObject.SetActive(false);
                }
            }
        }

        private void BuildBlackMarketModal()
        {
            _shopModal = CreateFullPanel("BlackMarketModal", new Color(0.02f, 0.03f, 0.04f, 0.93f), _canvas.transform);

            // 1. Main Aged Cool-Gray Torn Parchment Sheet (100% consistent with BuildModal & PrepDrawer!)
            var frame = new GameObject("ShopFrameParchment", typeof(RectTransform), typeof(Image));
            frame.transform.SetParent(_shopModal.transform, false);
            frame.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 18f);
            frame.GetComponent<RectTransform>().sizeDelta = new Vector2(1024f, 1620f);
            var fImg = frame.GetComponent<Image>();
            fImg.sprite = ResourceBank.GetSprite("ui_paper_panel_cool");
            fImg.color = new Color(0.95f, 0.94f, 0.90f, 1f);

            // 2. Painted Dark Slate-Indigo Header Ribbon overlapping top edge
            var ribGo = new GameObject("ShopHeaderRibbon", typeof(RectTransform), typeof(Image));
            ribGo.transform.SetParent(frame.transform, false);
            ribGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 772f);
            ribGo.GetComponent<RectTransform>().sizeDelta = new Vector2(650f, 148f);
            ribGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_ribbon_indigo");
            var titleTxt = CreateText(ribGo.transform, "3号车 · 补给站", new Vector2(0f, 6f), new Vector2(470f, 60f), 40, new Color(0.98f, 0.96f, 0.88f), TextAnchor.MiddleCenter, true);
            AddTextShadow(titleTxt);

            // Clean Close X seated inside top-right corner
            var closeBtn = CreateStyledButton(frame.transform, "X", new Vector2(414f, 734f), new Vector2(64f, 58f), new Color(0.20f, 0.22f, 0.26f, 0.94f), new Color(0.98f, 0.95f, 0.88f), 30, CloseBlackMarketModal);
            AddOutline(closeBtn.gameObject, new Color(0.10f, 0.10f, 0.12f, 0.9f), 2f);

            // 3. Vintage Warm Parchment Merchant Welcome Header (zero neon navy rectangles!)
            var hdr = new GameObject("MerchantHeader", typeof(RectTransform), typeof(Image));
            hdr.transform.SetParent(frame.transform, false);
            hdr.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 616f);
            hdr.GetComponent<RectTransform>().sizeDelta = new Vector2(936f, 180f);
            var hdrImg = hdr.GetComponent<Image>();
            hdrImg.sprite = ResourceBank.GetSprite("ui_paper_card_warm");
            hdrImg.color = new Color(0.99f, 0.96f, 0.88f, 1f);

            // Merchant bust strictly inside left inner border (-334)
            var bustGo = new GameObject("MerchantBust", typeof(RectTransform), typeof(Image));
            bustGo.transform.SetParent(hdr.transform, false);
            var brt = bustGo.GetComponent<RectTransform>();
            brt.anchoredPosition = new Vector2(-264f, 0f);
            brt.sizeDelta = new Vector2(126f, 126f);
            var bImg = bustGo.GetComponent<Image>();
            bImg.sprite = ResourceBank.GetSprite("npc_merchant_bust");
            bImg.preserveAspect = true;
            bImg.raycastTarget = false;

            CreateText(hdr.transform, "3号餐车补给官", new Vector2(-58f, 36f), new Vector2(260f, 38f), 26, new Color(0.15f, 0.10f, 0.08f), TextAnchor.MiddleLeft, true);

            // Warm Dark-Ink Ticket Balance Pill with Icon
            var tPill = CreatePanel(hdr.transform, "TicketPill", new Vector2(224f, 36f), new Vector2(226f, 44f), new Color(0.16f, 0.12f, 0.09f, 0.94f));
            AddOutline(tPill, new Color(0.76f, 0.58f, 0.26f, 0.92f), 1.8f);
            var tIcGo = new GameObject("TktIc", typeof(RectTransform), typeof(Image));
            tIcGo.transform.SetParent(tPill.transform, false);
            tIcGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(-80f, 0f);
            tIcGo.GetComponent<RectTransform>().sizeDelta = new Vector2(32f, 32f);
            var tIcImg = tIcGo.GetComponent<Image>();
            tIcImg.sprite = ResourceBank.GetSprite("drop_pass_gold");
            tIcImg.preserveAspect = true;
            tIcImg.raycastTarget = false;
            _shopTicketTxt = CreateText(tPill.transform, "荣誉票 80", new Vector2(18f, 0f), new Vector2(168f, 38f), 22, new Color(1f, 0.90f, 0.48f), TextAnchor.MiddleCenter, true);

            // Subtle sepia quote line right under name
            _shopMerchantSayTxt = CreateText(hdr.transform, MerchantQuotes[0], new Vector2(74f, -24f), new Vector2(524f, 58f), 21, new Color(0.32f, 0.24f, 0.18f), TextAnchor.MiddleLeft);

            // 4. Hand-Drawn Aged Parchment Folder Tabs (consistent with LoadoutPrepUi!)
            string[] tabLabels = { "每日货架", "九宫格补给", "永久图纸库" };
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                var tabGo = new GameObject($"ShopTab_{i}", typeof(RectTransform), typeof(Image), typeof(Button));
                tabGo.transform.SetParent(frame.transform, false);
                var trt = tabGo.GetComponent<RectTransform>();
                trt.anchoredPosition = new Vector2(-296f + i * 296f, 494f);
                trt.sizeDelta = new Vector2(284f, 68f);
                var tImg = tabGo.GetComponent<Image>();
                tImg.sprite = ResourceBank.GetSprite("ui_paper_card_warm");
                _shopTabBgs[i] = tImg;

                var tb = tabGo.GetComponent<Button>();
                tb.targetGraphic = tImg;
                tb.onClick.AddListener(() =>
                {
                    if (_lottoSpinning) return;
                    _shopActiveTab = idx;
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.35f);
                    string say = idx == 0 ? "今日三件好货刚出炉，最贵那件看影像白拿！"
                               : idx == 1 ? "手气旺不旺，转一把九宫格就知道！"
                               : "攒够荣誉票把图纸买断，以后局局都能造！";
                    RebuildBlackMarketContent(say);
                });
                tabGo.AddComponent<UiPressBounce>();

                _shopTabTxts[i] = CreateText(tabGo.transform, tabLabels[i], new Vector2(0f, 2f), new Vector2(240f, 44f), 25, new Color(0.16f, 0.12f, 0.09f), TextAnchor.MiddleCenter, true);

                if (i == 1)
                {
                    _shopLottoRedDot = CreatePanel(tabGo.transform, "RedDot", new Vector2(104f, 18f), new Vector2(22f, 22f), new Color(0.92f, 0.18f, 0.18f));
                    _shopLottoRedDot.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
                    _shopLottoRedDot.GetComponent<Image>().raycastTarget = false;
                }
            }

            // 5. Dynamic Body Container
            var bodyGo = new GameObject("ShopBodyRoot", typeof(RectTransform));
            bodyGo.transform.SetParent(frame.transform, false);
            var bodyRt = bodyGo.GetComponent<RectTransform>();
            bodyRt.anchoredPosition = new Vector2(0f, -86f);
            bodyRt.sizeDelta = new Vector2(944f, 1100f);
            _shopBodyRoot = bodyGo.transform;

            // Footer rule hint placed cleanly on flat parchment above the bottom torn notch
            CreateText(frame.transform, "打完一局换新货 · 跨零点保留「留」字底牌与1件主动，余货折返荣誉票",
                new Vector2(0f, -572f), new Vector2(820f, 34f), 18, new Color(0.24f, 0.19f, 0.15f, 0.96f), TextAnchor.MiddleCenter, true);

            // 6. Clean Bottom Return & Prep Torn-Cloth Buttons
            var shopBotAnchor = CreateBottomAnchor(_shopModal.transform, "ShopBottomBar");
            shopBotAnchor.anchoredPosition = new Vector2(0f, 42f);
            CreateImageButton(shopBotAnchor, "ui_btn_gray_cloth", "返回大厅", new Vector2(-190f, 56f), new Vector2(320f, 84f), 28, new Color(0.96f, 0.95f, 0.90f), CloseBlackMarketModal);
            CreateImageButton(shopBotAnchor, "ui_btn_green_cloth", "职业与图纸", new Vector2(190f, 56f), new Vector2(320f, 84f), 28, new Color(1f, 0.98f, 0.88f), () => OpenLoadoutPrepModal(0));
            ApplySafeAreaInsets(true);

            // Overlay Toast Banner inside Shop (warm parchment card!)
            var toastBox = new GameObject("ShopToast", typeof(RectTransform), typeof(Image));
            toastBox.transform.SetParent(_shopModal.transform, false);
            toastBox.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 740f);
            toastBox.GetComponent<RectTransform>().sizeDelta = new Vector2(820f, 74f);
            toastBox.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_card_warm");
            _shopToastTxt = CreateText(toastBox.transform, "", Vector2.zero, new Vector2(730f, 60f), 23, new Color(0.18f, 0.12f, 0.09f), TextAnchor.MiddleCenter, true);
            toastBox.SetActive(false);

            _shopModal.SetActive(false);
        }

        private void RebuildBlackMarketContent(string merchantLine = null)
        {
            if (_shopBodyRoot == null) return;
            MetaSave.RefreshShopDay();
            if (!string.IsNullOrEmpty(merchantLine) && _shopMerchantSayTxt != null)
                _shopMerchantSayTxt.text = merchantLine;
            if (_shopTicketTxt != null)
                _shopTicketTxt.text = $"荣誉票 {MetaSave.D.tickets}";

            for (int i = 0; i < 3; i++)
            {
                bool active = i == _shopActiveTab;
                _shopTabBgs[i].color = active
                    ? new Color(1f, 0.98f, 0.90f, 1f)
                    : new Color(0.62f, 0.64f, 0.66f, 0.95f);
                if (_shopTabTxts[i] != null)
                {
                    _shopTabTxts[i].color = active
                        ? new Color(0.15f, 0.10f, 0.08f, 1f)
                        : new Color(0.94f, 0.94f, 0.92f, 0.90f);
                }
                var rt = _shopTabBgs[i].rectTransform;
                rt.anchoredPosition = new Vector2(-296f + i * 296f, active ? 498f : 490f);
            }
            if (_shopLottoRedDot != null)
                _shopLottoRedDot.SetActive(MetaSave.LottoLeft > 0 && _shopActiveTab != 1);

            foreach (Transform ch in _shopBodyRoot) Destroy(ch.gameObject);

            if (_shopActiveTab == 0)
            {
                BuildDailyOffersTab(_shopBodyRoot);
                BuildDailyBagSection(_shopBodyRoot);
            }
            else if (_shopActiveTab == 1)
            {
                BuildLottoTab(_shopBodyRoot);
                BuildDailyBagSection(_shopBodyRoot);
            }
            else
            {
                BuildBlueprintVaultTab(_shopBodyRoot);
            }
            RefreshLobbyMetaHud();
        }

        private static string GetRarityWideCardSpriteKey(string rarity)
        {
            if (rarity == "传说" || rarity == "gold") return "ui_card_rarity_gold";
            if (rarity == "史诗" || rarity == "purple") return "ui_card_rarity_purple";
            if (rarity == "稀有" || rarity == "blue") return "ui_card_rarity_blue";
            if (rarity == "精良" || rarity == "green") return "ui_card_rarity_green";
            return "ui_paper_card_warm";
        }

        private static string GetRaritySquareTileSpriteKey(string rarity)
        {
            if (rarity == "传说" || rarity == "gold") return "ui_slot_rarity_gold";
            if (rarity == "史诗" || rarity == "purple") return "ui_slot_rarity_purple";
            if (rarity == "稀有" || rarity == "blue") return "ui_slot_rarity_blue";
            if (rarity == "精良" || rarity == "green") return "ui_slot_rarity_green";
            return "ui_paper_card_warm";
        }

        private static string GetBlueprintRarityTier(BlueprintUnlockSpec bp)
        {
            if (bp.price >= 220) return "传说";
            if (bp.price >= 160) return "史诗";
            if (bp.price >= 95) return "稀有";
            return "精良";
        }

        private static Color GetVintageRarityPillColor(string rarity)
        {
            if (rarity == "传说" || rarity == "gold") return new Color(0.76f, 0.50f, 0.08f, 0.96f);
            if (rarity == "史诗" || rarity == "purple") return new Color(0.46f, 0.24f, 0.62f, 0.96f);
            if (rarity == "稀有" || rarity == "blue") return new Color(0.18f, 0.42f, 0.66f, 0.96f);
            return new Color(0.18f, 0.48f, 0.34f, 0.96f);
        }

        private static Color GetVintageRarityInkColor(string rarity)
        {
            if (rarity == "传说" || rarity == "gold") return new Color(0.48f, 0.26f, 0.04f, 1f);
            if (rarity == "史诗" || rarity == "purple") return new Color(0.32f, 0.14f, 0.48f, 1f);
            if (rarity == "稀有" || rarity == "blue") return new Color(0.10f, 0.28f, 0.50f, 1f);
            return new Color(0.10f, 0.36f, 0.20f, 1f);
        }

        private void AttachTicketCostRow(Button btn, int ticketPrice, bool affordable, bool compact = false)
        {
            var lbl = btn.GetComponentInChildren<Text>();
            if (lbl != null) lbl.gameObject.SetActive(false);

            var row = new GameObject("TicketCostRow", typeof(RectTransform));
            row.transform.SetParent(btn.transform, false);
            row.GetComponent<RectTransform>().sizeDelta = compact ? new Vector2(146f, 36f) : new Vector2(172f, 46f);

            string ps = ticketPrice.ToString();
            float icSz = compact ? 24f : 32f;
            float gap = compact ? 6f : 7f;
            int fontSz = compact ? 23 : 30;
            float pw = Mathf.Max(compact ? 32f : 40f, ps.Length * (compact ? 15f : 19f));
            float totalW = icSz + gap + pw;
            float x = -totalW * 0.5f;

            var icGo = new GameObject("TktIc", typeof(RectTransform), typeof(Image));
            icGo.transform.SetParent(row.transform, false);
            var irt = icGo.GetComponent<RectTransform>();
            irt.sizeDelta = new Vector2(icSz, icSz);
            irt.anchoredPosition = new Vector2(x + icSz * 0.5f, 0f);
            var icImg = icGo.GetComponent<Image>();
            icImg.sprite = ResourceBank.GetSprite("drop_pass_gold");
            icImg.preserveAspect = true;
            icImg.color = affordable ? Color.white : new Color(0.74f, 0.76f, 0.78f, 0.92f);
            icImg.raycastTarget = false;
            x += icSz + gap;

            var numTxt = CreateText(row.transform, ps, new Vector2(x + (pw + 10f) * 0.5f, 0f), new Vector2(pw + 10f, compact ? 34f : 42f), fontSz,
                affordable ? new Color(1f, 0.99f, 0.88f) : new Color(0.84f, 0.86f, 0.88f), TextAnchor.MiddleLeft, true);
            AddTextShadow(numTxt);
        }

        // ───────────────────────── TAB 0: DAILY 3-ITEM OFFERS (Vintage Parchment Cards) ─────────────────────────
        private void BuildDailyOffersTab(Transform root)
        {
            string freeId = MetaSave.GetFreeOfferId();
            for (int i = 0; i < MetaSave.D.shopOffer.Count; i++)
            {
                var it = MetaSave.GetItem(MetaSave.D.shopOffer[i]);
                if (it == null) continue;

                float y = 440f - i * 202f;
                var card = new GameObject($"Offer_{it.id}", typeof(RectTransform), typeof(Image));
                card.transform.SetParent(root, false);
                var crt = card.GetComponent<RectTransform>();
                crt.anchoredPosition = new Vector2(0f, y);
                crt.sizeDelta = new Vector2(932f, 192f);
                var cardImg = card.GetComponent<Image>();
                cardImg.sprite = ResourceBank.GetSprite(GetRarityWideCardSpriteKey(it.rarity));
                cardImg.color = Color.white;

                // Left Item Icon strictly inside inner parchment border (clears ornate purple/gold corner scrolls!)
                var icGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                icGo.transform.SetParent(card.transform, false);
                icGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(-264f, 12f);
                icGo.GetComponent<RectTransform>().sizeDelta = new Vector2(92f, 92f);
                var icImg = icGo.GetComponent<Image>();
                icImg.sprite = ResourceBank.GetSprite(it.iconKey);
                icImg.preserveAspect = true;
                icImg.raycastTarget = false;

                // Subtle vintage ink tier caption under icon (sits cleanly above ornate bottom scrollwork)
                CreateText(card.transform, $"· {it.rarity} ·", new Vector2(-264f, -49f), new Vector2(104f, 24f), 16, GetVintageRarityInkColor(it.rarity), TextAnchor.MiddleCenter, true);

                // Middle Column: Prominent Bold Ink Name + Colored Category Pill + Warm Sepia Desc (strictly inside inner borders!)
                CreateText(card.transform, it.name, new Vector2(-32f, 48f), new Vector2(340f, 40f), 29, new Color(0.14f, 0.10f, 0.08f), TextAnchor.MiddleLeft, true);

                string kindStr = it.active
                    ? "主动道具 · 局内施放"
                    : (!string.IsNullOrEmpty(it.buildsTypeId) ? "限定奇观 · 可造升Lv.3" : "随身神装 · 常驻显效");
                Color kindPillCol = !string.IsNullOrEmpty(it.buildsTypeId)
                    ? new Color(0.68f, 0.40f, 0.14f, 0.94f)
                    : (it.active ? new Color(0.18f, 0.44f, 0.56f, 0.94f) : new Color(0.18f, 0.46f, 0.34f, 0.94f));
                var kindPill = CreatePanel(card.transform, "KindPill", new Vector2(-76f, 6f), new Vector2(252f, 30f), kindPillCol);
                kindPill.GetComponent<Image>().raycastTarget = false;
                CreateText(kindPill.transform, kindStr, Vector2.zero, new Vector2(244f, 26f), 17, new Color(1f, 0.96f, 0.88f), TextAnchor.MiddleCenter, true);

                var descTxt = CreateText(card.transform, it.desc, new Vector2(-32f, -44f), new Vector2(342f, 54f), 16, new Color(0.26f, 0.20f, 0.16f), TextAnchor.MiddleLeft);
                descTxt.lineSpacing = 1.12f;

                bool sold = MetaSave.D.shopSold.Contains(it.id) || MetaSave.D.shopFree.Contains(it.id);
                if (sold)
                {
                    var soldBtn = CreateImageButton(card.transform, "ui_btn_gray_cloth", "已 售 完", new Vector2(240f, 0f), new Vector2(188f, 84f), 24, new Color(0.84f, 0.86f, 0.88f), () => { });
                    soldBtn.interactable = false;
                    var sc = soldBtn.colors; sc.disabledColor = new Color(0.92f, 0.92f, 0.92f, 1f); soldBtn.colors = sc;
                    continue;
                }

                if (it.id == freeId)
                {
                    CreateImageButton(
                        card.transform,
                        "ui_btn_crimson_cloth",
                        "免费领取\n(看视频)",
                        new Vector2(240f, 0f),
                        new Vector2(188f, 86f),
                        22,
                        new Color(1f, 0.96f, 0.82f),
                        () =>
                        {
                            if (!CheckCanTakeMarketItem(it)) return;
                            WxAdStub.ShowRewardedAd("补给站免费领取_" + it.name, () =>
                            {
                                MetaSave.GiveMarketItem(it.id, 1);
                                MetaSave.D.shopFree.Add(it.id);
                                MetaSave.Write();
                                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.7f);
                                ShowShopToast($"免费白拿【{it.name}】成功！今日全天对局生效！");
                                RebuildBlackMarketContent("白送的镇店之宝，客官拿稳咯！");
                            });
                        }
                    );
                    continue;
                }

                bool canAfford = MetaSave.D.tickets >= it.price;
                var buyBtn = CreateImageButton(
                    card.transform,
                    canAfford ? "ui_btn_green_cloth" : "ui_btn_gray_cloth",
                    "",
                    new Vector2(240f, 0f),
                    new Vector2(188f, 86f),
                    25,
                    Color.white,
                    () =>
                    {
                        if (MetaSave.D.tickets < it.price)
                        {
                            ShowShopToast("荣誉票不够，打一局再来淘货吧！");
                            return;
                        }
                        if (!CheckCanTakeMarketItem(it)) return;
                        MetaSave.D.tickets -= it.price;
                        MetaSave.GiveMarketItem(it.id, 1);
                        MetaSave.D.shopSold.Add(it.id);
                        MetaSave.Write();
                        AudioController.Instance?.PlaySfx("sfx_upgrade", 0.65f);
                        ShowShopToast($"购得【{it.name}】！今日全天对局生效！");
                        RebuildBlackMarketContent("客官好眼力，买错还能点红减号退货哦！");
                    }
                );
                AttachTicketCostRow(buyBtn, it.price, canAfford);
            }
        }

        private bool CheckCanTakeMarketItem(MarketItemSpec it)
        {
            if (!it.active && MetaSave.GetItemCount(it.id) > 0)
            {
                ShowShopToast("这件被动道具今日已经拥有了！");
                return false;
            }
            if (it.active && MetaSave.GetItemCount(it.id) == 0 && MetaSave.ActiveKindsOwned() >= MetaSave.MaxActiveBagKinds)
            {
                ShowShopToast($"当日背包主动道具最多存 {MetaSave.MaxActiveBagKinds} 种！");
                return false;
            }
            if (!it.active && MetaSave.PassiveKindsOwned() >= MetaSave.MaxPassiveBagKinds)
            {
                ShowShopToast($"当日背包被动道具最多存 {MetaSave.MaxPassiveBagKinds} 种！");
                return false;
            }
            return true;
        }

        // ───────────────────────── TAB 1: DAILY 9-GRID LOTTO (Vintage Parchment Board) ─────────────────────────
        private void BuildLottoTab(Transform root)
        {
            var pool = MetaSave.GetDailyLottoPool();
            var board = CreatePanel(root, "LottoBoard", new Vector2(0f, 250f), new Vector2(584f, 584f), new Color(0.24f, 0.19f, 0.15f, 0.94f));
            AddOutline(board, new Color(0.54f, 0.42f, 0.24f, 0.96f), 3.2f);

            RectTransform[] cells = new RectTransform[8];
            for (int k = 0; k < 8 && k < pool.Count; k++)
            {
                var it = MetaSave.GetItem(pool[k]);
                if (it == null) continue;
                Vector2 g = LottoRingCoords[k];
                Vector2 pos = new Vector2(-186f + g.x * 186f, 186f - g.y * 186f);

                var cellGo = new GameObject($"LottoCell_{k}", typeof(RectTransform), typeof(Image), typeof(Button));
                cellGo.transform.SetParent(board.transform, false);
                var crt = cellGo.GetComponent<RectTransform>();
                crt.anchoredPosition = pos;
                crt.sizeDelta = new Vector2(174f, 174f);
                var cImg = cellGo.GetComponent<Image>();
                cImg.sprite = ResourceBank.GetSprite(GetRaritySquareTileSpriteKey(it.rarity));
                cImg.color = Color.white;

                var icGo = new GameObject("Ic", typeof(RectTransform), typeof(Image));
                icGo.transform.SetParent(cellGo.transform, false);
                icGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 18f);
                icGo.GetComponent<RectTransform>().sizeDelta = new Vector2(82f, 82f);
                var icImg = icGo.GetComponent<Image>();
                icImg.sprite = ResourceBank.GetSprite(it.iconKey);
                icImg.preserveAspect = true;
                icImg.raycastTarget = false;

                CreateText(cellGo.transform, it.name, new Vector2(0f, -42f), new Vector2(132f, 28f), 17, new Color(0.14f, 0.10f, 0.08f), TextAnchor.MiddleCenter, true);

                var cellBtn = cellGo.GetComponent<Button>();
                cellBtn.targetGraphic = cImg;
                var capIt = it;
                cellBtn.onClick.AddListener(() => ShowShopToast($"{capIt.name}（{capIt.rarity}）：{capIt.desc}"));
                cells[k] = crt;
            }

            // Highlight selection frame
            var hlGo = CreatePanel(board.transform, "LottoHighlight", cells[0].anchoredPosition, new Vector2(180f, 180f), new Color(1f, 0.86f, 0.24f, 0.30f));
            AddOutline(hlGo, new Color(0.98f, 0.72f, 0.16f, 1f), 4.5f);
            hlGo.GetComponent<Image>().raycastTarget = false;
            hlGo.SetActive(false);

            // Center Hand-Drawn Torn-Cloth Spin Button
            int left = MetaSave.LottoLeft;
            var spinBtn = CreateImageButton(
                board.transform,
                left > 0 ? "ui_btn_crimson_cloth" : "ui_btn_gray_cloth",
                left > 0 ? $"抽取补给\n今日剩{left}次" : "今日已抽完\n明日再来",
                Vector2.zero,
                new Vector2(174f, 152f),
                23,
                new Color(1f, 0.96f, 0.82f),
                () =>
                {
                    if (_lottoSpinning) return;
                    if (MetaSave.LottoLeft <= 0)
                    {
                        ShowShopToast("今天的九宫格补给次数已用完，过零点再来！");
                        return;
                    }
                    WxAdStub.ShowRewardedAd("九宫格随机补给", () =>
                    {
                        StartCoroutine(RunLottoSpinCoroutine(pool, cells, hlGo));
                    });
                }
            );
            if (left <= 0)
            {
                spinBtn.interactable = false;
                var sc = spinBtn.colors; sc.disabledColor = new Color(0.92f, 0.92f, 0.92f, 1f); spinBtn.colors = sc;
            }
        }

        private IEnumerator RunLottoSpinCoroutine(List<string> pool, RectTransform[] cells, GameObject hlGo)
        {
            _lottoSpinning = true;
            int totalW = 0;
            for (int i = 0; i < 8 && i < pool.Count; i++)
            {
                var it = MetaSave.GetItem(pool[i]);
                if (it != null) totalW += it.weight;
            }
            int roll = UnityEngine.Random.Range(0, Mathf.Max(1, totalW));
            int target = 0;
            for (int i = 0; i < 8 && i < pool.Count; i++)
            {
                var it = MetaSave.GetItem(pool[i]);
                if (it == null) continue;
                roll -= it.weight;
                if (roll < 0) { target = i; break; }
            }

            MetaSave.D.lottoUsed++;
            MetaSave.Write();
            if (_shopMerchantSayTxt != null) _shopMerchantSayTxt.text = "转起来咯！看看今夜是什么好货！";

            hlGo.SetActive(true);
            int totalSteps = 8 * 3 + target;
            float dur = 2.4f;
            float elapsed = 0f;
            int lastStep = -1;
            while (elapsed < dur)
            {
                elapsed += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(elapsed / dur);
                float ease = 1f - Mathf.Pow(1f - u, 3f);
                int step = Mathf.Min(totalSteps, Mathf.FloorToInt(ease * (totalSteps + 0.99f)));
                if (step != lastStep)
                {
                    lastStep = step;
                    hlGo.GetComponent<RectTransform>().anchoredPosition = cells[step % 8].anchoredPosition;
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.25f);
                }
                yield return null;
            }

            var won = MetaSave.GetItem(pool[target]);
            if (won != null)
            {
                string msg = MetaSave.GiveLottoReward(won);
                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.75f);
                ShowShopToast(msg);
            }
            yield return new WaitForSecondsRealtime(0.75f);
            _lottoSpinning = false;
            RebuildBlackMarketContent(won != null ? $"恭喜抽中【{won.name}】，手气真旺！" : "恭喜客官！");
        }

        // ───────────────────────── DAILY BAG SECTION (Vintage Parchment Satchel) ─────────────────────────
        private void BuildDailyBagSection(Transform root)
        {
            CreateText(root, "我的当日携行袋（点图标上下场 · 红减号退货）",
                new Vector2(-120f, -124f), new Vector2(600f, 38f), 22, new Color(0.16f, 0.11f, 0.08f), TextAnchor.MiddleLeft, true);
            CreateText(root, $"主动 {MetaSave.D.activeOn.Count}/{MetaSave.MaxActiveField}   被动 {MetaSave.D.passiveOn.Count}/{MetaSave.MaxPassiveField}",
                new Vector2(290f, -124f), new Vector2(280f, 38f), 21, new Color(0.12f, 0.44f, 0.26f), TextAnchor.MiddleRight, true);

            var bagBox = new GameObject("BagPanel", typeof(RectTransform), typeof(Image));
            bagBox.transform.SetParent(root, false);
            bagBox.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -278f);
            bagBox.GetComponent<RectTransform>().sizeDelta = new Vector2(932f, 266f);
            var bagImg = bagBox.GetComponent<Image>();
            bagImg.sprite = ResourceBank.GetSprite("ui_paper_card_warm");
            bagImg.color = new Color(0.92f, 0.88f, 0.79f, 1f);

            // Row Labels strictly inside left inner border (-332)
            CreateText(bagBox.transform, "主\n动", new Vector2(-304f, 52f), new Vector2(40f, 84f), 22, new Color(0.56f, 0.26f, 0.10f), TextAnchor.MiddleCenter, true);
            CreateText(bagBox.transform, "被\n动", new Vector2(-304f, -52f), new Vector2(40f, 84f), 22, new Color(0.14f, 0.38f, 0.48f), TextAnchor.MiddleCenter, true);

            for (int row = 0; row < 2; row++)
            {
                bool isActiveRow = row == 0;
                int cols = isActiveRow ? 4 : 7;
                var owned = new List<MarketItemSpec>();
                foreach (var it in MetaSave.MarketItems)
                    if (it.active == isActiveRow && MetaSave.GetItemCount(it.id) > 0) owned.Add(it);

                for (int c = 0; c < cols; c++)
                {
                    Vector2 pos = new Vector2(-236f + c * 88f, isActiveRow ? 52f : -52f);
                    var slotBg = CreatePanel(bagBox.transform, $"Slot_{row}_{c}", pos, new Vector2(82f, 82f), new Color(0.76f, 0.70f, 0.60f, 0.68f));
                    AddOutline(slotBg, new Color(0.46f, 0.38f, 0.28f, 0.82f), 1.6f);

                    if (c >= owned.Count) continue;
                    var it = owned[c];
                    bool fielded = it.active ? MetaSave.IsActiveFielded(it.id) : MetaSave.IsPassiveFielded(it.id);

                    // Hide empty slot flat frame behind filled hand-drawn rarity square tile
                    slotBg.GetComponent<Image>().color = Color.clear;
                    var slotOl = slotBg.GetComponent<Outline>();
                    if (slotOl != null) slotOl.enabled = false;

                    var itemBg = new GameObject("ItemFace", typeof(RectTransform), typeof(Image));
                    itemBg.transform.SetParent(slotBg.transform, false);
                    var irt = itemBg.GetComponent<RectTransform>();
                    irt.anchoredPosition = Vector2.zero;
                    irt.sizeDelta = new Vector2(84f, 84f);
                    var itemBgImg = itemBg.GetComponent<Image>();
                    itemBgImg.sprite = ResourceBank.GetSprite(GetRaritySquareTileSpriteKey(it.rarity));
                    itemBgImg.color = fielded ? Color.white : new Color(0.68f, 0.68f, 0.68f, 0.86f);

                    var icGo = new GameObject("Ic", typeof(RectTransform), typeof(Image));
                    icGo.transform.SetParent(itemBg.transform, false);
                    icGo.GetComponent<RectTransform>().sizeDelta = new Vector2(56f, 56f);
                    var icImg = icGo.GetComponent<Image>();
                    icImg.sprite = ResourceBank.GetSprite(it.iconKey);
                    icImg.preserveAspect = true;
                    icImg.raycastTarget = false;
                    if (!fielded) icImg.color = new Color(0.70f, 0.68f, 0.65f, 0.65f);

                    int cnt = MetaSave.GetItemCount(it.id);
                    if (cnt > 1)
                    {
                        var cntPill = CreatePanel(itemBg.transform, "Cnt", new Vector2(22f, -26f), new Vector2(34f, 20f), new Color(0.10f, 0.12f, 0.14f, 0.94f));
                        cntPill.GetComponent<Image>().raycastTarget = false;
                        CreateText(cntPill.transform, $"×{cnt}", Vector2.zero, new Vector2(32f, 20f), 14, new Color(1f, 0.94f, 0.72f), TextAnchor.MiddleCenter, true);
                    }

                    if (fielded)
                    {
                        var onBadge = CreatePanel(itemBg.transform, "OnTag", new Vector2(-24f, 26f), new Vector2(26f, 20f), new Color(0.14f, 0.56f, 0.32f));
                        onBadge.GetComponent<Image>().raycastTarget = false;
                        CreateText(onBadge.transform, "上", Vector2.zero, new Vector2(24f, 20f), 14, Color.white, TextAnchor.MiddleCenter, true);
                    }
                    if (!string.IsNullOrEmpty(it.buildsTypeId))
                    {
                        var buildBadge = CreatePanel(itemBg.transform, "BuildTag", new Vector2(-24f, -26f), new Vector2(26f, 20f), new Color(0.72f, 0.44f, 0.10f, 0.96f));
                        buildBadge.GetComponent<Image>().raycastTarget = false;
                        CreateText(buildBadge.transform, "造", Vector2.zero, new Vector2(24f, 20f), 13, new Color(1f, 0.96f, 0.80f), TextAnchor.MiddleCenter, true);
                    }

                    var tapBtn = itemBg.AddComponent<Button>();
                    var capIt = it;
                    tapBtn.onClick.AddListener(() => ShowMarketItemDetailPopup(capIt));

                    // Passive heirloom "留" badge
                    if (!it.active)
                    {
                        bool kept = MetaSave.D.heirloomId == it.id;
                        var keepBtn = CreateStyledButton(
                            itemBg.transform,
                            "留",
                            new Vector2(24f, -26f),
                            new Vector2(28f, 22f),
                            kept ? new Color(0.86f, 0.62f, 0.16f) : new Color(0.24f, 0.22f, 0.20f, 0.88f),
                            kept ? new Color(1f, 0.98f, 0.88f) : new Color(0.84f, 0.82f, 0.78f),
                            14,
                            () =>
                            {
                                MetaSave.SetHeirloom(capIt.id);
                                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.45f);
                                ShowShopToast($"已设【{capIt.name}】为「留」字底牌，过零点免费保留！");
                                RebuildBlackMarketContent($"【{capIt.name}】明儿继续替客官压阵！");
                            }
                        );
                        AddOutline(keepBtn.gameObject, kept ? new Color(1f, 0.92f, 0.56f) : new Color(0.45f, 0.40f, 0.35f), 1.1f);
                    }

                    // Refund "-" badge for items bought today with tickets
                    if (MetaSave.D.shopSold.Contains(it.id))
                    {
                        var refBtn = CreateStyledButton(
                            slotBg.transform,
                            "-",
                            new Vector2(34f, 34f),
                            new Vector2(28f, 28f),
                            new Color(0.82f, 0.18f, 0.18f),
                            Color.white,
                            20,
                            () =>
                            {
                                MetaSave.TakeOneMarketItem(capIt.id);
                                MetaSave.D.shopSold.Remove(capIt.id);
                                MetaSave.D.tickets += capIt.price;
                                MetaSave.Write();
                                ShowShopToast($"已原价退货【{capIt.name}】，返还 +{capIt.price} 荣誉票！");
                                RebuildBlackMarketContent("退货痛快，下回再来光顾呀~");
                            }
                        );
                        refBtn.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
                    }
                }
            }

            // Right note next to 4 active slots (clean sepia ink inside right inner border!)
            CreateText(bagBox.transform, "主动每局带 2 件\n被动每局带 4 件\n点「留」保底牌",
                new Vector2(204f, 52f), new Vector2(240f, 84f), 19, new Color(0.32f, 0.24f, 0.18f), TextAnchor.MiddleCenter, true);
        }

        private void ShowMarketItemDetailPopup(MarketItemSpec it)
        {
            if (_shopItemDetailPopup != null) Destroy(_shopItemDetailPopup);
            bool fielded = it.active ? MetaSave.IsActiveFielded(it.id) : MetaSave.IsPassiveFielded(it.id);

            _shopItemDetailPopup = CreateFullPanel("ItemDetailPopup", new Color(0.01f, 0.02f, 0.03f, 0.72f), _shopModal.transform);
            _shopItemDetailPopup.AddComponent<Button>().onClick.AddListener(() => Destroy(_shopItemDetailPopup));

            var card = new GameObject("DetailParchment", typeof(RectTransform), typeof(Image), typeof(Button));
            card.transform.SetParent(_shopItemDetailPopup.transform, false);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(820f, 700f);
            card.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_panel_cool");

            var ribGo = new GameObject("DetailRib", typeof(RectTransform), typeof(Image));
            ribGo.transform.SetParent(card.transform, false);
            ribGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 326f);
            ribGo.GetComponent<RectTransform>().sizeDelta = new Vector2(540f, 134f);
            ribGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_ribbon_indigo");
            var rTit = CreateText(ribGo.transform, it.name, new Vector2(0f, 6f), new Vector2(400f, 54f), 36, new Color(0.98f, 0.96f, 0.88f), TextAnchor.MiddleCenter, true);
            AddTextShadow(rTit);

            CreateStyledButton(card.transform, "X", new Vector2(332f, 286f), new Vector2(62f, 56f), new Color(0.20f, 0.22f, 0.26f, 0.94f), Color.white, 28, () => Destroy(_shopItemDetailPopup));

            // Rarity-matched wide parchment top info strip
            var topCard = new GameObject("TopInfo", typeof(RectTransform), typeof(Image));
            topCard.transform.SetParent(card.transform, false);
            topCard.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 152f);
            topCard.GetComponent<RectTransform>().sizeDelta = new Vector2(730f, 162f);
            topCard.GetComponent<Image>().sprite = ResourceBank.GetSprite(GetRarityWideCardSpriteKey(it.rarity));

            var ic = new GameObject("Ic", typeof(RectTransform), typeof(Image));
            ic.transform.SetParent(topCard.transform, false);
            ic.GetComponent<RectTransform>().anchoredPosition = new Vector2(-194f, 0f);
            ic.GetComponent<RectTransform>().sizeDelta = new Vector2(96f, 96f);
            ic.GetComponent<Image>().sprite = ResourceBank.GetSprite(it.iconKey);
            ic.GetComponent<Image>().preserveAspect = true;
            ic.GetComponent<Image>().raycastTarget = false;

            string kindBase = it.active
                ? "主动道具 · 局内快捷施放"
                : (!string.IsNullOrEmpty(it.buildsTypeId) ? "今日限定建筑 · 包厢内建造升Lv.3" : "随身神装 · 局内常驻显效");
            CreateText(topCard.transform, $"【{it.rarity}品质】", new Vector2(58f, 30f), new Vector2(356f, 36f), 24, GetVintageRarityInkColor(it.rarity), TextAnchor.MiddleLeft, true);
            CreateText(topCard.transform, kindBase, new Vector2(58f, -18f), new Vector2(356f, 54f), 22, new Color(0.18f, 0.13f, 0.10f), TextAnchor.MiddleLeft, true);

            // Rarity-matched description card (strictly inside 730w inner safe width 528px!)
            var descBox = new GameObject("DescCard", typeof(RectTransform), typeof(Image));
            descBox.transform.SetParent(card.transform, false);
            descBox.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -14f);
            descBox.GetComponent<RectTransform>().sizeDelta = new Vector2(730f, 152f);
            descBox.GetComponent<Image>().sprite = ResourceBank.GetSprite(GetRarityWideCardSpriteKey(it.rarity));
            var detailDescTxt = CreateText(descBox.transform, it.desc, Vector2.zero, new Vector2(468f, 114f), 22, new Color(0.16f, 0.12f, 0.09f), TextAnchor.MiddleCenter, true);
            detailDescTxt.lineSpacing = 1.18f;

            string stTxt = fielded ? "当前状态：本场已上阵携带" : "当前状态：留在背包，本场暂不生效";
            CreateText(card.transform, stTxt, new Vector2(0f, -124f), new Vector2(660f, 36f), 23,
                fielded ? new Color(0.12f, 0.48f, 0.26f) : new Color(0.58f, 0.26f, 0.12f), TextAnchor.MiddleCenter, true);

            if (!it.active)
            {
                bool kept = MetaSave.D.heirloomId == it.id;
                CreateText(card.transform, kept ? "★ 已标记为「留」字底牌，过零点免费保留" : "提示：在背包点「留」可设它为过零点保留底牌",
                    new Vector2(0f, -166f), new Vector2(660f, 32f), 19, new Color(0.46f, 0.30f, 0.10f), TextAnchor.MiddleCenter, true);
            }

            CreateImageButton(
                card.transform,
                fielded ? "ui_btn_crimson_cloth" : "ui_btn_green_cloth",
                fielded ? "卸下（本场不带）" : "上阵（本场带上）",
                new Vector2(0f, -246f),
                new Vector2(420f, 96f),
                29,
                Color.white,
                () =>
                {
                    if (!MetaSave.ToggleFieldItem(it.id, out string err))
                    {
                        ShowShopToast(err);
                        return;
                    }
                    AudioController.Instance?.PlaySfx("sfx_upgrade", 0.5f);
                    Destroy(_shopItemDetailPopup);
                    RebuildBlackMarketContent(fielded ? $"已将【{it.name}】收回背包" : $"已将【{it.name}】装入本场携行位！");
                }
            );
        }

        // ───────────────────────── TAB 2: PERMANENT BLUEPRINT VAULT (Vintage Parchment Grid) ─────────────────────────
        private void BuildBlueprintVaultTab(Transform root)
        {
            int bUnlocked = MetaSave.D.unlockedBuildings.Count;
            int rUnlocked = MetaSave.D.unlockedRoles.Count;
            CreateText(root, $"永久黑科技图纸与职业库（解锁后局局可用）   建筑 {bUnlocked}/10 · 职业 {rUnlocked}/4",
                new Vector2(0f, 524f), new Vector2(880f, 36f), 21, new Color(0.16f, 0.12f, 0.09f), TextAnchor.MiddleCenter, true);

            var catalog = MetaSave.BlueprintCatalog;
            for (int i = 0; i < catalog.Length; i++)
            {
                var bp = catalog[i];
                int col = i % 2;
                int row = i / 2;
                Vector2 pos = new Vector2(col == 0 ? -232f : 232f, 408f - row * 188f);
                bool owned = bp.isRole ? MetaSave.IsRoleUnlocked(bp.id) : MetaSave.IsBuildingUnlocked(bp.id);

                var card = new GameObject($"BP_{bp.id}", typeof(RectTransform), typeof(Image));
                card.transform.SetParent(root, false);
                var crt = card.GetComponent<RectTransform>();
                crt.anchoredPosition = pos;
                crt.sizeDelta = new Vector2(456f, 180f);
                var cImg = card.GetComponent<Image>();
                cImg.sprite = ResourceBank.GetSprite(GetRarityWideCardSpriteKey(GetBlueprintRarityTier(bp)));
                cImg.color = Color.white;

                // Left Icon strictly inside inner border of 456w card (inner left = -163, inner right = +166, inner bottom = -65)
                var ic = new GameObject("Sp", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(card.transform, false);
                ic.GetComponent<RectTransform>().anchoredPosition = new Vector2(-115f, 16f);
                ic.GetComponent<RectTransform>().sizeDelta = new Vector2(72f, 72f);
                var spImg = ic.GetComponent<Image>();
                spImg.sprite = ResourceBank.GetSprite(bp.spriteKey);
                spImg.preserveAspect = true;
                spImg.raycastTarget = false;

                var catPill = CreatePanel(card.transform, "CatPill", new Vector2(-115f, -38f), new Vector2(80f, 22f),
                    bp.isRole ? new Color(0.46f, 0.24f, 0.60f, 0.94f) : new Color(0.18f, 0.44f, 0.56f, 0.94f));
                catPill.GetComponent<Image>().raycastTarget = false;
                CreateText(catPill.transform, bp.categoryLabel, Vector2.zero, new Vector2(76f, 20f), 13, Color.white, TextAnchor.MiddleCenter, true);

                CreateText(card.transform, bp.name, new Vector2(38f, 43f), new Vector2(226f, 30f), 22,
                    owned ? new Color(0.10f, 0.44f, 0.24f) : new Color(0.15f, 0.10f, 0.08f), TextAnchor.MiddleLeft, true);

                var dTxt = CreateText(card.transform, bp.desc, new Vector2(38f, 7f), new Vector2(226f, 42f), 14,
                    new Color(0.30f, 0.24f, 0.19f), TextAnchor.UpperLeft);
                dTxt.lineSpacing = 1.08f;

                if (owned)
                {
                    var ownedPill = CreatePanel(card.transform, "OwnedTag", new Vector2(32f, -35f), new Vector2(158f, 34f), new Color(0.14f, 0.48f, 0.30f, 0.94f));
                    ownedPill.GetComponent<Image>().raycastTarget = false;
                    CreateText(ownedPill.transform, "已永久解锁", Vector2.zero, new Vector2(150f, 30f), 17, new Color(0.96f, 1f, 0.90f), TextAnchor.MiddleCenter, true);
                }
                else
                {
                    bool canAfford = MetaSave.D.tickets >= bp.price;
                    string capId = bp.id;
                    var uBtn = CreateImageButton(
                        card.transform,
                        canAfford ? "ui_btn_green_cloth" : "ui_btn_gray_cloth",
                        "",
                        new Vector2(32f, -35f),
                        new Vector2(162f, 44f),
                        19,
                        Color.white,
                        () =>
                        {
                            if (MetaSave.TryUnlockBlueprint(capId, out string msg))
                            {
                                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.75f);
                                ShowShopToast(msg);
                                RebuildBlackMarketContent($"图纸已录入车票档案，下局就能造【{bp.name}】！");
                            }
                            else
                            {
                                ShowShopToast(msg);
                            }
                        }
                    );
                    AttachTicketCostRow(uBtn, bp.price, canAfford, true);
                }
            }
        }
    }
}
