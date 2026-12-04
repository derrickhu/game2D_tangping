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
    /// 3号车补给站商店（日抛3件货 + 广告免费领 + 每日9宫格随机补给 + 携行袋留字底牌 + 蜜罐式永久图纸/职业解锁）。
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
        private int _shopActiveTab = 0; // 0 = 每日货架, 1 = 九宫格补给, 2 = 图纸库(蜜罐)
        private Text _shopTicketTxt;
        private Text _shopMerchantSayTxt;
        private Transform _shopBodyRoot;
        private Image[] _shopTabBgs = new Image[3];
        private GameObject _shopLottoRedDot;
        private bool _lottoSpinning;
        private GameObject _shopItemDetailPopup;
        private Text _shopToastTxt;
        private float _shopToastTimer;

        // Public test/QA helper
        public void OpenBlackMarketModal(int tab = 0)
        {
            MetaSave.RefreshShopDay();
            _shopActiveTab = Mathf.Clamp(tab, 0, 2);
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
            _shopModal = CreateFullPanel("BlackMarketModal", new Color(0.03f, 0.04f, 0.06f, 0.90f), _canvas.transform);
            var frame = CreatePanel(_shopModal.transform, "ShopFrame", new Vector2(0f, -20f), new Vector2(980f, 1660f), new Color(0.09f, 0.11f, 0.14f, 0.98f));
            AddOutline(frame, new Color(0.76f, 0.58f, 0.28f, 0.92f), 3.5f);

            // Top Merchant Header
            var hdr = CreatePanel(frame.transform, "MerchantHeader", new Vector2(0f, 705f), new Vector2(944f, 210f), new Color(0.06f, 0.08f, 0.10f, 0.96f));
            AddOutline(hdr, new Color(0.34f, 0.44f, 0.48f, 0.85f), 2f);

            var bustGo = new GameObject("MerchantBust", typeof(RectTransform), typeof(Image));
            bustGo.transform.SetParent(hdr.transform, false);
            var brt = bustGo.GetComponent<RectTransform>();
            brt.anchoredPosition = new Vector2(-362f, 0f);
            brt.sizeDelta = new Vector2(188f, 188f);
            var bImg = bustGo.GetComponent<Image>();
            bImg.sprite = ResourceBank.GetSprite("npc_merchant_bust");
            bImg.preserveAspect = true;

            CreateText(hdr.transform, "3号车 · 列车补给站", new Vector2(-80f, 60f), new Vector2(380f, 52f), 38, new Color(1f, 0.86f, 0.42f), TextAnchor.MiddleLeft, true);

            // Ticket Currency Pill
            var tPill = CreatePanel(hdr.transform, "TicketPill", new Vector2(230f, 60f), new Vector2(236f, 50f), new Color(0.16f, 0.12f, 0.08f, 0.96f));
            AddOutline(tPill, new Color(0.86f, 0.66f, 0.28f, 0.92f), 1.8f);
            _shopTicketTxt = CreateText(tPill.transform, "荣誉票: 80", Vector2.zero, new Vector2(224f, 44f), 24, new Color(1f, 0.90f, 0.48f), TextAnchor.MiddleCenter, true);

            // Close Button
            CreateStyledButton(hdr.transform, "X", new Vector2(422f, 62f), new Vector2(68f, 58f), new Color(0.28f, 0.12f, 0.14f), Color.white, 30, CloseBlackMarketModal);

            // Merchant Speech Bubble
            var speech = CreatePanel(hdr.transform, "SpeechBubble", new Vector2(88f, -34f), new Vector2(675f, 92f), new Color(0.14f, 0.16f, 0.19f, 0.95f));
            AddOutline(speech, new Color(0.45f, 0.56f, 0.58f, 0.72f), 1.6f);
            _shopMerchantSayTxt = CreateText(speech.transform, MerchantQuotes[0], Vector2.zero, new Vector2(640f, 80f), 24, new Color(0.92f, 0.90f, 0.82f), TextAnchor.MiddleLeft);

            // 3 Navigation Tabs
            string[] tabLabels = { "每日货架 (日抛)", "九宫格随机补给", "黑科技图纸库 (永久)" };
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                var tb = CreateStyledButton(
                    frame.transform,
                    tabLabels[i],
                    new Vector2(-310f + i * 310f, 552f),
                    new Vector2(294f, 66f),
                    new Color(0.15f, 0.18f, 0.22f),
                    Color.white,
                    24,
                    () =>
                    {
                        if (_lottoSpinning) return;
                        _shopActiveTab = idx;
                        AudioController.Instance?.PlaySfx("sfx_upgrade", 0.35f);
                        string say = idx == 0 ? "今日三件好货刚出炉，最贵那件看影像白拿！"
                                   : idx == 1 ? "手气旺不旺，转一把九宫格就知道！"
                                   : "攒够荣誉票把图纸买断，以后局局都能造！";
                        RebuildBlackMarketContent(say);
                    }
                );
                AddOutline(tb.gameObject, new Color(0.45f, 0.52f, 0.58f, 0.7f), 1.8f);
                _shopTabBgs[i] = tb.GetComponent<Image>();

                if (i == 1)
                {
                    _shopLottoRedDot = CreatePanel(tb.transform, "RedDot", new Vector2(128f, 24f), new Vector2(22f, 22f), new Color(0.95f, 0.20f, 0.22f));
                    _shopLottoRedDot.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
                }
            }

            // Dynamic Body Container
            var bodyGo = new GameObject("ShopBodyRoot", typeof(RectTransform));
            bodyGo.transform.SetParent(frame.transform, false);
            var bodyRt = bodyGo.GetComponent<RectTransform>();
            bodyRt.anchoredPosition = new Vector2(0f, -65f);
            bodyRt.sizeDelta = new Vector2(944f, 1140f);
            _shopBodyRoot = bodyGo.transform;

            // Footer rule hint
            CreateText(frame.transform, "打完一局换新货 · 当日全天局内生效 · 跨零点保留「留」字底牌与1件主动，余货折荣誉票",
                new Vector2(0f, -792f), new Vector2(930f, 44f), 20, new Color(0.76f, 0.82f, 0.85f, 0.88f), TextAnchor.MiddleCenter);

            // Overlay Toast Banner inside Shop
            var toastBox = CreatePanel(_shopModal.transform, "ShopToast", new Vector2(0f, -700f), new Vector2(840f, 74f), new Color(0.14f, 0.08f, 0.10f, 0.96f));
            AddOutline(toastBox, new Color(0.96f, 0.72f, 0.30f), 2.2f);
            _shopToastTxt = CreateText(toastBox.transform, "", Vector2.zero, new Vector2(800f, 64f), 24, new Color(1f, 0.94f, 0.72f), TextAnchor.MiddleCenter, true);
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
                _shopTicketTxt.text = $"荣誉票: {MetaSave.D.tickets}";

            for (int i = 0; i < 3; i++)
            {
                _shopTabBgs[i].color = i == _shopActiveTab
                    ? new Color(0.56f, 0.38f, 0.14f, 0.98f)
                    : new Color(0.15f, 0.18f, 0.22f, 0.95f);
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

        // ───────────────────────── TAB 0: DAILY 3-ITEM OFFERS ─────────────────────────
        private void BuildDailyOffersTab(Transform root)
        {
            string freeId = MetaSave.GetFreeOfferId();
            for (int i = 0; i < MetaSave.D.shopOffer.Count; i++)
            {
                var it = MetaSave.GetItem(MetaSave.D.shopOffer[i]);
                if (it == null) continue;

                float y = 465f - i * 198f;
                var card = CreatePanel(root, $"Offer_{it.id}", new Vector2(0f, y), new Vector2(900f, 180f), new Color(0.14f, 0.16f, 0.20f, 0.96f));
                AddOutline(card, Color.Lerp(it.rarityColor, Color.white, 0.15f), 2.4f);

                // Rarity Disc + Icon
                var disc = CreatePanel(card.transform, "Disc", new Vector2(-362f, 0f), new Vector2(138f, 138f), it.discColor);
                disc.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
                AddOutline(disc, it.rarityColor, 2.5f);

                var icGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                icGo.transform.SetParent(disc.transform, false);
                icGo.GetComponent<RectTransform>().sizeDelta = new Vector2(106f, 106f);
                var icImg = icGo.GetComponent<Image>();
                icImg.sprite = ResourceBank.GetSprite(it.iconKey);
                icImg.preserveAspect = true;

                // Rarity Tag
                var rTag = CreatePanel(card.transform, "RarityTag", new Vector2(-362f, 62f), new Vector2(82f, 30f), new Color(0.08f, 0.09f, 0.11f, 0.94f));
                AddOutline(rTag, it.rarityColor, 1.4f);
                CreateText(rTag.transform, it.rarity, Vector2.zero, new Vector2(78f, 28f), 19, it.rarityColor, TextAnchor.MiddleCenter, true);

                // Name + Active/Buildable/Passive Kind + Desc
                string kindStr = it.active
                    ? "[主动·局内施放]"
                    : (!string.IsNullOrEmpty(it.buildsTypeId) ? "[限定可造·升Lv.3]" : "[随身神装·局内显效]");
                Color titleCol = !string.IsNullOrEmpty(it.buildsTypeId)
                    ? new Color(1f, 0.88f, 0.42f)
                    : new Color(0.98f, 0.94f, 0.84f);
                CreateText(card.transform, $"{it.name}  {kindStr}", new Vector2(-42f, 48f), new Vector2(465f, 44f), 25, titleCol, TextAnchor.MiddleLeft, true);
                var descTxt = CreateText(card.transform, it.desc, new Vector2(-42f, -20f), new Vector2(455f, 94f), 21, new Color(0.76f, 0.84f, 0.88f), TextAnchor.UpperLeft);
                descTxt.lineSpacing = 1.15f;

                bool sold = MetaSave.D.shopSold.Contains(it.id) || MetaSave.D.shopFree.Contains(it.id);
                if (sold)
                {
                    var gone = CreatePanel(card.transform, "SoldOut", new Vector2(322f, 0f), new Vector2(204f, 98f), new Color(0.22f, 0.23f, 0.26f));
                    AddOutline(gone, new Color(0.45f, 0.48f, 0.52f), 2f);
                    CreateText(gone.transform, "已 售 完", Vector2.zero, new Vector2(190f, 80f), 30, new Color(0.72f, 0.75f, 0.78f), TextAnchor.MiddleCenter, true);
                    continue;
                }

                if (it.id == freeId)
                {
                    var adBtn = CreateStyledButton(
                        card.transform,
                        "免费领取\n(看激励视频)",
                        new Vector2(322f, 0f),
                        new Vector2(210f, 106f),
                        new Color(0.72f, 0.34f, 0.08f, 0.98f),
                        new Color(1f, 0.96f, 0.78f),
                        24,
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
                    AddOutline(adBtn.gameObject, new Color(1f, 0.82f, 0.32f), 2.6f);
                    continue;
                }

                bool canAfford = MetaSave.D.tickets >= it.price;
                var buyBtn = CreateStyledButton(
                    card.transform,
                    $"{it.price} 荣誉票\n立 即 购 买",
                    new Vector2(322f, 0f),
                    new Vector2(210f, 102f),
                    canAfford ? new Color(0.16f, 0.46f, 0.30f, 0.98f) : new Color(0.28f, 0.16f, 0.16f, 0.94f),
                    canAfford ? new Color(1f, 0.94f, 0.56f) : new Color(0.95f, 0.52f, 0.52f),
                    24,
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
                AddOutline(buyBtn.gameObject, canAfford ? new Color(0.45f, 0.95f, 0.62f) : new Color(0.65f, 0.30f, 0.30f), 2.2f);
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

        // ───────────────────────── TAB 1: DAILY 9-GRID LOTTO ─────────────────────────
        private void BuildLottoTab(Transform root)
        {
            var pool = MetaSave.GetDailyLottoPool();
            var board = CreatePanel(root, "LottoBoard", new Vector2(0f, 272f), new Vector2(590f, 590f), new Color(0.08f, 0.06f, 0.08f, 0.98f));
            AddOutline(board, new Color(0.88f, 0.68f, 0.28f), 3f);

            RectTransform[] cells = new RectTransform[8];
            for (int k = 0; k < 8 && k < pool.Count; k++)
            {
                var it = MetaSave.GetItem(pool[k]);
                if (it == null) continue;
                Vector2 g = LottoRingCoords[k];
                Vector2 pos = new Vector2(-188f + g.x * 188f, 188f - g.y * 188f);

                var cellGo = CreatePanel(board.transform, $"LottoCell_{k}", pos, new Vector2(172f, 172f), Color.Lerp(it.discColor, new Color(0.12f, 0.14f, 0.16f), 0.35f));
                AddOutline(cellGo, it.rarityColor, 2.4f);

                var icGo = new GameObject("Ic", typeof(RectTransform), typeof(Image));
                icGo.transform.SetParent(cellGo.transform, false);
                icGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 20f);
                icGo.GetComponent<RectTransform>().sizeDelta = new Vector2(96f, 96f);
                var icImg = icGo.GetComponent<Image>();
                icImg.sprite = ResourceBank.GetSprite(it.iconKey);
                icImg.preserveAspect = true;

                CreateText(cellGo.transform, it.name, new Vector2(0f, -52f), new Vector2(162f, 40f), 20, Color.white, TextAnchor.MiddleCenter, true);
                CreateText(cellGo.transform, it.rarity, new Vector2(-50f, 64f), new Vector2(62f, 26f), 16, it.rarityColor, TextAnchor.MiddleCenter, true);

                var cellBtn = cellGo.AddComponent<Button>();
                var capIt = it;
                cellBtn.onClick.AddListener(() => ShowShopToast($"{capIt.name}（{capIt.rarity}）：{capIt.desc}"));
                cells[k] = cellGo.GetComponent<RectTransform>();
            }

            // Highlight selection box
            var hlGo = CreatePanel(board.transform, "LottoHighlight", cells[0].anchoredPosition, new Vector2(182f, 182f), new Color(1f, 0.92f, 0.32f, 0.25f));
            AddOutline(hlGo, new Color(1f, 0.94f, 0.38f, 1f), 4.5f);
            hlGo.GetComponent<Image>().raycastTarget = false;
            hlGo.SetActive(false);

            // Center Spin Button
            int left = MetaSave.LottoLeft;
            var spinBtn = CreateStyledButton(
                board.transform,
                left > 0 ? $"九宫格补给\n(看广告)\n今日剩{left}次" : "今日次数\n已 用 完\n明日再来",
                Vector2.zero,
                new Vector2(172f, 172f),
                left > 0 ? new Color(0.68f, 0.14f, 0.16f, 0.98f) : new Color(0.24f, 0.25f, 0.28f),
                new Color(1f, 0.94f, 0.72f),
                24,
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
            AddOutline(spinBtn.gameObject, left > 0 ? new Color(1f, 0.78f, 0.28f) : new Color(0.45f, 0.45f, 0.48f), 3f);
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

        // ───────────────────────── DAILY BAG SECTION (Shared by Tab 0 & 1) ─────────────────────────
        private void BuildDailyBagSection(Transform root)
        {
            CreateText(root, "我的当日携行袋（点图标看说明/上下场 · 红减号今日退货）",
                new Vector2(-135f, -120f), new Vector2(630f, 40f), 22, new Color(0.92f, 0.88f, 0.78f), TextAnchor.MiddleLeft, true);
            CreateText(root, $"主动 {MetaSave.D.activeOn.Count}/{MetaSave.MaxActiveField}   被动 {MetaSave.D.passiveOn.Count}/{MetaSave.MaxPassiveField}",
                new Vector2(315f, -120f), new Vector2(270f, 40f), 22, new Color(0.56f, 0.94f, 0.74f), TextAnchor.MiddleRight, true);

            var bagBox = CreatePanel(root, "BagPanel", new Vector2(0f, -276f), new Vector2(900f, 266f), new Color(0.06f, 0.08f, 0.11f, 0.96f));
            AddOutline(bagBox, new Color(0.32f, 0.44f, 0.50f, 0.85f), 2f);

            CreateText(bagBox.transform, "主\n动", new Vector2(-416f, 62f), new Vector2(46f, 100f), 24, new Color(1f, 0.74f, 0.44f), TextAnchor.MiddleCenter, true);
            CreateText(bagBox.transform, "被\n动", new Vector2(-416f, -64f), new Vector2(46f, 100f), 24, new Color(0.52f, 0.90f, 1f), TextAnchor.MiddleCenter, true);

            for (int row = 0; row < 2; row++)
            {
                bool isActiveRow = row == 0;
                int cols = isActiveRow ? 4 : 7;
                var owned = new List<MarketItemSpec>();
                foreach (var it in MetaSave.MarketItems)
                    if (it.active == isActiveRow && MetaSave.GetItemCount(it.id) > 0) owned.Add(it);

                for (int c = 0; c < cols; c++)
                {
                    Vector2 pos = new Vector2(-334f + c * 116f, isActiveRow ? 62f : -64f);
                    var slotBg = CreatePanel(bagBox.transform, $"Slot_{row}_{c}", pos, new Vector2(104f, 104f), new Color(0.11f, 0.14f, 0.18f));
                    AddOutline(slotBg, new Color(0.24f, 0.30f, 0.36f), 1.4f);

                    if (c >= owned.Count) continue;
                    var it = owned[c];
                    bool fielded = it.active ? MetaSave.IsActiveFielded(it.id) : MetaSave.IsPassiveFielded(it.id);

                    var itemBg = CreatePanel(slotBg.transform, "ItemFace", Vector2.zero, new Vector2(96f, 96f),
                        fielded ? it.discColor : new Color(it.discColor.r, it.discColor.g, it.discColor.b, 0.35f));
                    AddOutline(itemBg, fielded ? it.rarityColor : new Color(0.35f, 0.38f, 0.42f), fielded ? 2f : 1f);

                    var icGo = new GameObject("Ic", typeof(RectTransform), typeof(Image));
                    icGo.transform.SetParent(itemBg.transform, false);
                    icGo.GetComponent<RectTransform>().sizeDelta = new Vector2(76f, 76f);
                    var icImg = icGo.GetComponent<Image>();
                    icImg.sprite = ResourceBank.GetSprite(it.iconKey);
                    icImg.preserveAspect = true;
                    if (!fielded) icImg.color = new Color(1f, 1f, 1f, 0.45f);

                    int cnt = MetaSave.GetItemCount(it.id);
                    if (cnt > 1)
                        CreateText(itemBg.transform, $"×{cnt}", new Vector2(24f, -32f), new Vector2(46f, 28f), 20, Color.white, TextAnchor.MiddleRight, true);

                    if (fielded)
                    {
                        var onBadge = CreatePanel(itemBg.transform, "OnTag", new Vector2(-30f, 34f), new Vector2(34f, 24f), new Color(0.16f, 0.62f, 0.34f));
                        CreateText(onBadge.transform, "上", Vector2.zero, new Vector2(34f, 24f), 17, Color.white, TextAnchor.MiddleCenter, true);
                    }
                    if (!string.IsNullOrEmpty(it.buildsTypeId))
                    {
                        var buildBadge = CreatePanel(itemBg.transform, "BuildTag", new Vector2(-30f, -34f), new Vector2(34f, 24f), new Color(0.76f, 0.48f, 0.10f, 0.96f));
                        CreateText(buildBadge.transform, "造", Vector2.zero, new Vector2(34f, 24f), 16, new Color(1f, 0.96f, 0.78f), TextAnchor.MiddleCenter, true);
                    }

                    // Click icon to inspect & toggle equip
                    var tapBtn = itemBg.AddComponent<Button>();
                    var capIt = it;
                    tapBtn.onClick.AddListener(() => ShowMarketItemDetailPopup(capIt));

                    // Passive heirloom "留" badge!
                    if (!it.active)
                    {
                        bool kept = MetaSave.D.heirloomId == it.id;
                        var keepBtn = CreateStyledButton(
                            itemBg.transform,
                            "留",
                            new Vector2(30f, -34f),
                            new Vector2(36f, 26f),
                            kept ? new Color(0.92f, 0.72f, 0.22f) : new Color(0.16f, 0.18f, 0.22f, 0.85f),
                            kept ? new Color(0.10f, 0.08f, 0.06f) : new Color(0.75f, 0.80f, 0.85f),
                            17,
                            () =>
                            {
                                MetaSave.SetHeirloom(capIt.id);
                                AudioController.Instance?.PlaySfx("sfx_upgrade", 0.45f);
                                ShowShopToast($"已设【{capIt.name}】为「留」字底牌，过零点免费保留！");
                                RebuildBlackMarketContent($"【{capIt.name}】明儿继续替客官压阵！");
                            }
                        );
                        AddOutline(keepBtn.gameObject, kept ? Color.white : new Color(0.45f, 0.50f, 0.55f), 1.2f);
                    }

                    // Refund "-" badge for items bought today with tickets
                    if (MetaSave.D.shopSold.Contains(it.id))
                    {
                        var refBtn = CreateStyledButton(
                            slotBg.transform,
                            "-",
                            new Vector2(42f, 42f),
                            new Vector2(34f, 34f),
                            new Color(0.84f, 0.18f, 0.20f),
                            Color.white,
                            24,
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

            // Right note next to 4 active slots
            CreateText(bagBox.transform, "主动每局带 2 件\n被动每局带 4 件\n点「留」保底牌",
                new Vector2(288f, 62f), new Vector2(250f, 96f), 20, new Color(0.68f, 0.78f, 0.84f, 0.85f), TextAnchor.MiddleCenter);
        }

        private void ShowMarketItemDetailPopup(MarketItemSpec it)
        {
            if (_shopItemDetailPopup != null) Destroy(_shopItemDetailPopup);
            bool fielded = it.active ? MetaSave.IsActiveFielded(it.id) : MetaSave.IsPassiveFielded(it.id);

            _shopItemDetailPopup = CreateFullPanel("ItemDetailPopup", new Color(0f, 0f, 0f, 0.72f), _shopModal.transform);
            var card = CreatePanel(_shopItemDetailPopup.transform, "DetailCard", Vector2.zero, new Vector2(760f, 660f), new Color(0.11f, 0.13f, 0.17f, 0.99f));
            AddOutline(card, it.rarityColor, 3f);

            CreateStyledButton(card.transform, "X", new Vector2(325f, 275f), new Vector2(64f, 56f), new Color(0.26f, 0.14f, 0.16f), Color.white, 28, () => Destroy(_shopItemDetailPopup));

            var disc = CreatePanel(card.transform, "Disc", new Vector2(-220f, 175f), new Vector2(142f, 142f), it.discColor);
            disc.GetComponent<Image>().sprite = ResourceBank.GetCircleSprite();
            AddOutline(disc, it.rarityColor, 2.5f);
            var ic = new GameObject("Ic", typeof(RectTransform), typeof(Image));
            ic.transform.SetParent(disc.transform, false);
            ic.GetComponent<RectTransform>().sizeDelta = new Vector2(110f, 110f);
            ic.GetComponent<Image>().sprite = ResourceBank.GetSprite(it.iconKey);
            ic.GetComponent<Image>().preserveAspect = true;

            CreateText(card.transform, it.name, new Vector2(85f, 205f), new Vector2(400f, 52f), 38, Color.white, TextAnchor.MiddleLeft, true);
            string kindBase = it.active
                ? "主动道具（局内左侧快捷键施放）"
                : (!string.IsNullOrEmpty(it.buildsTypeId) ? "今日限定建筑（包厢内建造并升至Lv.3）" : "随身神装（局内常驻显效）");
            string kind = kindBase + $"  ·  {it.rarity}";
            CreateText(card.transform, kind, new Vector2(85f, 148f), new Vector2(430f, 38f), 20, it.rarityColor, TextAnchor.MiddleLeft, true);

            var descBox = CreatePanel(card.transform, "DescBox", new Vector2(0f, 8f), new Vector2(660f, 155f), new Color(0.07f, 0.09f, 0.12f));
            AddOutline(descBox, new Color(0.32f, 0.40f, 0.46f), 1.5f);
            CreateText(descBox.transform, it.desc, Vector2.zero, new Vector2(610f, 130f), 26, new Color(0.94f, 0.92f, 0.85f), TextAnchor.MiddleCenter);

            string stTxt = fielded ? "当前状态：本场已上阵携带" : "当前状态：留在背包，本场暂不生效";
            CreateText(card.transform, stTxt, new Vector2(0f, -112f), new Vector2(660f, 40f), 24,
                fielded ? new Color(0.45f, 0.98f, 0.65f) : new Color(0.95f, 0.68f, 0.42f), TextAnchor.MiddleCenter, true);

            if (!it.active)
            {
                bool kept = MetaSave.D.heirloomId == it.id;
                CreateText(card.transform, kept ? "★ 已标记为「留」字底牌，过零点免费保留" : "提示：在背包右下角点「留」可设它为过零点保留底牌",
                    new Vector2(0f, -158f), new Vector2(660f, 36f), 21, new Color(0.95f, 0.84f, 0.45f), TextAnchor.MiddleCenter);
            }

            var toggleBtn = CreateStyledButton(
                card.transform,
                fielded ? "卸下（本场不带）" : "上阵（本场带上）",
                new Vector2(0f, -242f),
                new Vector2(380f, 88f),
                fielded ? new Color(0.38f, 0.20f, 0.22f) : new Color(0.14f, 0.54f, 0.34f),
                Color.white,
                30,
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
            AddOutline(toggleBtn.gameObject, Color.white, 2f);
        }

        // ───────────────────────── TAB 2: HONEY-JAR PERMANENT BLUEPRINT VAULT ─────────────────────────
        private void BuildBlueprintVaultTab(Transform root)
        {
            int bUnlocked = MetaSave.D.unlockedBuildings.Count;
            int rUnlocked = MetaSave.D.unlockedRoles.Count;
            CreateText(root, $"永久黑科技图纸与职业库（类似蜜罐商店 · 解锁后永久生效）   建筑 {bUnlocked}/10 · 职业 {rUnlocked}/4",
                new Vector2(0f, 542f), new Vector2(900f, 40f), 22, new Color(0.65f, 0.92f, 0.96f), TextAnchor.MiddleCenter, true);

            // 2 columns x 5 rows = 10 permanent unlocks (7 buildings + 3 roles) cleanly visible without clipping!
            var catalog = MetaSave.BlueprintCatalog;
            for (int i = 0; i < catalog.Length; i++)
            {
                var bp = catalog[i];
                int col = i % 2;
                int row = i / 2;
                Vector2 pos = new Vector2(col == 0 ? -228f : 228f, 424f - row * 194f);
                bool owned = bp.isRole ? MetaSave.IsRoleUnlocked(bp.id) : MetaSave.IsBuildingUnlocked(bp.id);

                var card = CreatePanel(root, $"BP_{bp.id}", pos, new Vector2(440f, 178f),
                    owned ? new Color(0.10f, 0.18f, 0.16f, 0.96f) : new Color(0.14f, 0.15f, 0.20f, 0.96f));
                AddOutline(card, owned ? new Color(0.32f, 0.84f, 0.55f) : (bp.isRole ? new Color(0.76f, 0.46f, 0.92f) : new Color(0.42f, 0.52f, 0.62f)), 2f);

                var iconBox = CreatePanel(card.transform, "IconBox", new Vector2(-156f, 10f), new Vector2(102f, 102f), new Color(0.08f, 0.10f, 0.13f));
                var ic = new GameObject("Sp", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(iconBox.transform, false);
                ic.GetComponent<RectTransform>().sizeDelta = new Vector2(88f, 88f);
                var spImg = ic.GetComponent<Image>();
                spImg.sprite = ResourceBank.GetSprite(bp.spriteKey);
                spImg.preserveAspect = true;

                CreateText(card.transform, bp.categoryLabel, new Vector2(-156f, -62f), new Vector2(114f, 28f), 17,
                    bp.isRole ? new Color(0.92f, 0.68f, 1f) : new Color(0.60f, 0.88f, 0.96f), TextAnchor.MiddleCenter, true);

                CreateText(card.transform, bp.name, new Vector2(54f, 56f), new Vector2(288f, 36f), 25,
                    owned ? new Color(0.55f, 1f, 0.72f) : Color.white, TextAnchor.MiddleLeft, true);

                var dTxt = CreateText(card.transform, bp.desc, new Vector2(54f, 6f), new Vector2(288f, 64f), 17,
                    new Color(0.76f, 0.82f, 0.88f), TextAnchor.UpperLeft);
                dTxt.lineSpacing = 1.08f;

                if (owned)
                {
                    var badge = CreatePanel(card.transform, "OwnedTag", new Vector2(54f, -56f), new Vector2(240f, 42f), new Color(0.14f, 0.36f, 0.24f));
                    CreateText(badge.transform, "已永久解锁", Vector2.zero, new Vector2(230f, 36f), 21, new Color(0.58f, 1f, 0.74f), TextAnchor.MiddleCenter, true);
                }
                else
                {
                    bool canAfford = MetaSave.D.tickets >= bp.price;
                    string capId = bp.id;
                    var uBtn = CreateStyledButton(
                        card.transform,
                        $"永久解锁 ({bp.price} 荣誉票)",
                        new Vector2(54f, -56f),
                        new Vector2(260f, 46f),
                        canAfford ? new Color(0.62f, 0.42f, 0.12f) : new Color(0.24f, 0.22f, 0.24f),
                        canAfford ? new Color(1f, 0.95f, 0.65f) : new Color(0.75f, 0.56f, 0.56f),
                        20,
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
                    AddOutline(uBtn.gameObject, canAfford ? new Color(1f, 0.84f, 0.36f) : new Color(0.45f, 0.35f, 0.35f), 1.6f);
                }
            }
        }
    }
}
