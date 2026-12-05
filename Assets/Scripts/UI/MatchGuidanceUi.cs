using UnityEngine;
using UnityEngine.UI;
using QuarantineTp.Core;
using QuarantineTp.Gameplay;
using QuarantineTp.Network;

namespace QuarantineTp.UI
{
    /// <summary>
    /// 新手一图秒懂玩法卡、淘汰化作灵能纸鹤说明弹窗、以及提前结算逻辑。
    /// 所有文案严格使用内嵌中文字库原生字符，保证微信小游戏 0 缺字。
    /// </summary>
    public partial class HauntedUiController
    {
        private GameObject _guideModal;
        private GameObject _ghostIntroModal;
        private Text _ghostDeathReasonTxt;
        private bool _shownGhostModalThisMatch;
        private bool _shownFirstMatchGuide;

        public void OpenHowToPlayModal()
        {
            if (_guideModal == null) BuildHowToPlayModal();
            _guideModal.SetActive(true);
            _guideModal.transform.SetAsLastSibling();
        }

        public void CloseHowToPlayModal()
        {
            if (_guideModal != null) _guideModal.SetActive(false);
            PlayerPrefs.SetInt("qtp_seen_guide_v1", 1);
            PlayerPrefs.Save();
        }

        private void BuildHowToPlayModal()
        {
            _guideModal = CreateFullPanel("HowToPlayModal", new Color(0.01f, 0.02f, 0.03f, 0.78f), _canvas.transform);
            var card = new GameObject("GuideParchment", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(_guideModal.transform, false);
            card.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -10f);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(920f, 1140f);
            card.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_panel_cool");

            var ribGo = new GameObject("GuideRibbon", typeof(RectTransform), typeof(Image));
            ribGo.transform.SetParent(card.transform, false);
            ribGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 540f);
            ribGo.GetComponent<RectTransform>().sizeDelta = new Vector2(650f, 150f);
            ribGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_ribbon_indigo");
            var tTit = CreateText(ribGo.transform, "乘车守则 · 30秒上手", new Vector2(0f, 6f), new Vector2(520f, 58f), 38, new Color(0.98f, 0.96f, 0.88f), TextAnchor.MiddleCenter, true);
            AddTextShadow(tTit);

            CreateStyledButton(card.transform, "X", new Vector2(398f, 502f), new Vector2(64f, 58f), new Color(0.22f, 0.16f, 0.16f, 0.94f), Color.white, 28, CloseHowToPlayModal);

            // Step 1: Red-Mist Tunnel -> Sleep & Defend
            BuildGuideStepRow(
                card.transform, 294f,
                "1. 红雾查票期（红雾降临）-> 必须躺床守门！",
                "开局14秒内进空包厢锁门上床。红雾期乘务长在走廊抓人，千万别出门！躺床自动产币，点地板【+】造炮台升门。",
                new Color(1f, 0.94f, 0.90f), new Color(0.76f, 0.22f, 0.20f), "bed_lv3"
            );

            // Step 2: Station Stop -> Scavenge & Return
            BuildGuideStepRow(
                card.transform, 68f,
                "2. 安全靠站期（绿灯亮起）-> 下铺探索抢资源！",
                "靠站18秒内乘务长退回尾车！点右下对讲机【下铺探索】出门靠近宝箱/电箱自动搜刮，最后6秒听汽笛速回包厢！",
                new Color(0.92f, 0.98f, 0.92f), new Color(0.16f, 0.56f, 0.34f), "prop_vending"
            );

            // Step 3: 3 Ways to Win
            BuildGuideStepRow(
                card.transform, -158f,
                "3. 怎么才算赢？（满足任意1条立刻获胜！）",
                "[胜法A] 造炮台把乘务长血量打空击杀；\n[胜法B] 坚持存活熬过 3分30秒 抵达黎明站；\n[胜法C] 靠站破译2座电箱，冲去1号车头拉闸下车！",
                new Color(1f, 0.97f, 0.86f), new Color(0.72f, 0.48f, 0.14f), "prop_brake_console"
            );

            // Note on Paper Crane
            var noteBox = new GameObject("CraneNote", typeof(RectTransform), typeof(Image));
            noteBox.transform.SetParent(card.transform, false);
            noteBox.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -334f);
            noteBox.GetComponent<RectTransform>().sizeDelta = new Vector2(820f, 102f);
            noteBox.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_card_warm");
            noteBox.GetComponent<Image>().color = new Color(0.90f, 0.96f, 0.98f, 1f);
            CreateText(noteBox.transform, "小提示：若门被砸破淘汰，你的魂魄会化作【灵能纸鹤】继续飞去帮队友修门减速（队友赢你也赢，也可随时直接提前结算退出）。",
                Vector2.zero, new Vector2(768f, 84f), 21, new Color(0.14f, 0.24f, 0.30f), TextAnchor.MiddleCenter, true);

            var okBtn = CreateImageButton(card.transform, "ui_btn_crimson_cloth", "我懂了，登车出发！", new Vector2(0f, -468f), new Vector2(520f, 118f), 34, new Color(1f, 0.96f, 0.84f), CloseHowToPlayModal);
            okBtn.name = "Btn_GuideConfirm";
            _guideModal.SetActive(false);
        }

        private void BuildGuideStepRow(Transform parent, float y, string title, string body, Color bg, Color border, string spriteKey)
        {
            var box = new GameObject("GuideRow_" + spriteKey, typeof(RectTransform), typeof(Image));
            box.transform.SetParent(parent, false);
            box.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, y);
            box.GetComponent<RectTransform>().sizeDelta = new Vector2(826f, 206f);
            var bImg = box.GetComponent<Image>();
            bImg.sprite = ResourceBank.GetSprite("ui_paper_card_warm");
            bImg.color = bg;

            var icGo = new GameObject("Sp", typeof(RectTransform), typeof(Image));
            icGo.transform.SetParent(box.transform, false);
            icGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(-316f, 0f);
            icGo.GetComponent<RectTransform>().sizeDelta = new Vector2(118f, 118f);
            var img = icGo.GetComponent<Image>();
            img.sprite = ResourceBank.GetSprite(spriteKey);
            img.preserveAspect = true;

            CreateText(box.transform, title, new Vector2(74f, 54f), new Vector2(616f, 44f), 25, border, TextAnchor.MiddleLeft, true);
            var bTxt = CreateText(box.transform, body, new Vector2(74f, -24f), new Vector2(616f, 116f), 21, new Color(0.22f, 0.17f, 0.14f), TextAnchor.UpperLeft);
            bTxt.lineSpacing = 1.18f;
        }

        // ====================================================================
        // DEATH -> SPIRIT PAPER CRANE EXPLANATION MODAL
        // ====================================================================
        public void OpenGhostTransformModal(string deathReason)
        {
            if (_ghostIntroModal == null) BuildGhostTransformModal();
            if (_ghostDeathReasonTxt != null)
            {
                string r = string.IsNullOrEmpty(deathReason) ? "防线被无面乘务长攻破！" : deathReason;
                _ghostDeathReasonTxt.text = $"淘汰原因：{r}";
            }
            _ghostIntroModal.SetActive(true);
            _ghostIntroModal.transform.SetAsLastSibling();
        }

        private void BuildGhostTransformModal()
        {
            _ghostIntroModal = CreateFullPanel("GhostIntroModal", new Color(0.01f, 0.02f, 0.04f, 0.78f), _canvas.transform);
            var card = new GameObject("GhostParchment", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(_ghostIntroModal.transform, false);
            card.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(860f, 890f);
            card.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_panel_cool");

            var ribGo = new GameObject("GhostRib", typeof(RectTransform), typeof(Image));
            ribGo.transform.SetParent(card.transform, false);
            ribGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 422f);
            ribGo.GetComponent<RectTransform>().sizeDelta = new Vector2(610f, 144f);
            ribGo.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_ribbon_indigo");
            var gTit = CreateText(ribGo.transform, "化 作 灵 能 纸 鹤", new Vector2(0f, 6f), new Vector2(460f, 56f), 38, new Color(0.76f, 0.96f, 1f), TextAnchor.MiddleCenter, true);
            AddTextShadow(gTit);

            var craneGo = new GameObject("CraneImg", typeof(RectTransform), typeof(Image));
            craneGo.transform.SetParent(card.transform, false);
            craneGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 258f);
            craneGo.GetComponent<RectTransform>().sizeDelta = new Vector2(168f, 168f);
            var cImg = craneGo.GetComponent<Image>();
            cImg.sprite = ResourceBank.GetSprite("ghost_crane");
            cImg.preserveAspect = true;

            var reasonBox = new GameObject("ReasonBox", typeof(RectTransform), typeof(Image));
            reasonBox.transform.SetParent(card.transform, false);
            reasonBox.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 108f);
            reasonBox.GetComponent<RectTransform>().sizeDelta = new Vector2(760f, 86f);
            reasonBox.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_card_warm");
            reasonBox.GetComponent<Image>().color = new Color(1f, 0.90f, 0.88f, 1f);
            _ghostDeathReasonTxt = CreateText(reasonBox.transform, "淘汰原因：包厢门被乘务长砸破！", Vector2.zero, new Vector2(630f, 64f), 19, new Color(0.62f, 0.14f, 0.12f), TextAnchor.MiddleCenter, true);

            var explainBox = new GameObject("ExplainBox", typeof(RectTransform), typeof(Image));
            explainBox.transform.SetParent(card.transform, false);
            explainBox.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -54f);
            explainBox.GetComponent<RectTransform>().sizeDelta = new Vector2(760f, 224f);
            explainBox.GetComponent<Image>().sprite = ResourceBank.GetSprite("ui_paper_card_warm");
            var exTxt = CreateText(
                explainBox.transform,
                "为什么变成了纸鹤？\n因为车上还有队友存活，你的魂魄化为纸鹤继续助战：\n1. 摇杆可穿墙自由飞行，飞到存活队友包厢旁；\n2. 点击右下角【灵鹤护门减速】帮队友修门并减速乘务长；\n3. 只要任意队友获胜，你也会一起获得胜利结算！",
                Vector2.zero,
                new Vector2(540f, 174f),
                18,
                new Color(0.18f, 0.14f, 0.11f),
                TextAnchor.MiddleLeft,
                true
            );
            exTxt.lineSpacing = 1.18f;

            CreateImageButton(
                card.transform,
                "ui_btn_green_cloth",
                "继续纸鹤助战（帮队友赢）",
                new Vector2(0f, -228f),
                new Vector2(610f, 108f),
                30,
                Color.white,
                () => _ghostIntroModal.SetActive(false)
            );

            CreateImageButton(
                card.transform,
                "ui_btn_crimson_cloth",
                "不观战，立刻领荣誉票结算退出",
                new Vector2(0f, -346f),
                new Vector2(610f, 102f),
                26,
                new Color(1f, 0.94f, 0.78f),
                () =>
                {
                    _ghostIntroModal.SetActive(false);
                    TriggerEarlyGhostSettlement();
                }
            );
            _ghostIntroModal.SetActive(false);
        }

        private void TriggerEarlyGhostSettlement()
        {
            var mp = MultiplayerManager.Instance;
            var st = mp?.LatestState;
            var me = mp?.GetSelfPlayer();
            int elapsed = st != null ? st.elapsedSec : 30;
            int dmg = me != null ? me.damageDealt : 0;
            string reason = (me != null && !string.IsNullOrEmpty(me.deathReason)) ? me.deathReason : "你在对局中被无面乘务长淘汰";

            ShowScreen("RESULT");
            _resultTitleTxt.text = "本局已提前结算";
            _resultTitleTxt.color = new Color(0.95f, 0.56f, 0.38f);
            _resultSubTxt.text = $"{reason}\n已为你提前结算存活荣誉票奖励，可去3号车补给站淘装备再战！";

            if (_resultStatsTxt != null)
            {
                _resultStatsTxt.text = $"本局战报：存活 {FormatMinSec(elapsed)}   |   对怪伤害 {dmg}   |   提前结算离开";
            }

            if (!_settledThisMatch)
            {
                _settledThisMatch = true;
                MetaSave.RecordMatchSettlement(false, elapsed, false, out int earned, out bool firstWin, out bool promoted);
                if (_resultRewardTxt != null)
                {
                    _resultRewardTxt.text = $"本局结算：+{earned} 荣誉票\n当前段位：{MetaSave.RankName} {FormatRankStars(MetaSave.D.rankStars)}   |   余额：{MetaSave.D.tickets} 荣誉票";
                }
            }

            mp?.LeaveRoom();
            QuarantineWorldController.Instance?.ClearWorld();
        }

        private string FormatMinSec(int sec)
        {
            sec = Mathf.Max(0, sec);
            int m = sec / 60;
            int s = sec % 60;
            return $"{m}:{s:D2}";
        }
    }
}
