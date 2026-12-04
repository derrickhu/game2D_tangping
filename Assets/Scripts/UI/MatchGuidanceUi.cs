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
            _guideModal = CreateFullPanel("HowToPlayModal", new Color(0.02f, 0.03f, 0.05f, 0.86f), _canvas.transform);
            var card = CreatePanel(_guideModal.transform, "GuideCard", Vector2.zero, new Vector2(880f, 1080f), new Color(0.09f, 0.11f, 0.14f, 0.98f));
            AddOutline(card, new Color(0.86f, 0.68f, 0.30f, 0.95f), 3f);

            CreateText(card.transform, "30秒看懂怎么玩 · 无限列车守则", new Vector2(0f, 470f), new Vector2(780f, 58f), 38, new Color(1f, 0.88f, 0.44f), TextAnchor.MiddleCenter, true);
            CreateStyledButton(card.transform, "X", new Vector2(392f, 475f), new Vector2(64f, 56f), new Color(0.28f, 0.12f, 0.14f), Color.white, 28, CloseHowToPlayModal);

            // Step 1: Red-Mist Tunnel -> Sleep & Defend
            BuildGuideStepRow(
                card.transform, 275f,
                "1. 红雾查票期（上方变红）-> 必须躺床守门！",
                "开局14秒内进空包厢锁门上床。红雾期乘务长在走廊抓人，千万别出门！躺床自动产币，点地板【+】造炮台升门。",
                new Color(0.24f, 0.08f, 0.10f), new Color(0.95f, 0.32f, 0.32f), "bed_lv3"
            );

            // Step 2: Station Stop -> Scavenge & Return
            BuildGuideStepRow(
                card.transform, 55f,
                "2. 安全靠站期（上方变绿）-> 下铺搜刮抢资源！",
                "靠站18秒内乘务长退回尾车！点右下绿色【下铺搜刮】出门靠近宝箱/电箱自动搜刮，最后6秒听汽笛速回包厢！",
                new Color(0.08f, 0.22f, 0.17f), new Color(0.32f, 0.92f, 0.58f), "prop_vending"
            );

            // Step 3: 3 Ways to Win
            BuildGuideStepRow(
                card.transform, -165f,
                "3. 怎么才算赢？（满足任意1条立刻获胜！）",
                "[胜法A] 造炮台把乘务长血量打空击杀；\n[胜法B] 坚持存活熬过 3分30秒 抵达黎明站；\n[胜法C] 靠站破译2座电箱，冲去1号车头拉闸下车！",
                new Color(0.18f, 0.15f, 0.09f), new Color(0.96f, 0.78f, 0.30f), "prop_brake_console"
            );

            // Note on Paper Crane
            var noteBox = CreatePanel(card.transform, "CraneNote", new Vector2(0f, -335f), new Vector2(810f, 92f), new Color(0.08f, 0.14f, 0.19f));
            AddOutline(noteBox, new Color(0.36f, 0.78f, 0.96f, 0.85f), 1.8f);
            CreateText(noteBox.transform, "小提示：若门被砸破淘汰，你的魂魄会化作【灵能纸鹤】继续飞去帮队友修门减速（队友赢你也赢，也可随时直接提前结算退出）。",
                Vector2.zero, new Vector2(770f, 78f), 21, new Color(0.76f, 0.94f, 1f), TextAnchor.MiddleCenter);

            var okBtn = CreateStyledButton(card.transform, "我懂了，开始对局！", new Vector2(0f, -455f), new Vector2(500f, 92f),
                new Color(0.16f, 0.54f, 0.34f), Color.white, 34, CloseHowToPlayModal);
            AddOutline(okBtn.gameObject, new Color(0.55f, 1f, 0.75f), 2.5f);
            _guideModal.SetActive(false);
        }

        private void BuildGuideStepRow(Transform parent, float y, string title, string body, Color bg, Color border, string spriteKey)
        {
            var box = CreatePanel(parent, "GuideRow_" + spriteKey, new Vector2(0f, y), new Vector2(810f, 196f), bg);
            AddOutline(box, border, 2.2f);

            var icBox = CreatePanel(box.transform, "IcBox", new Vector2(-316f, 0f), new Vector2(130f, 130f), new Color(0.06f, 0.08f, 0.10f, 0.9f));
            var icGo = new GameObject("Sp", typeof(RectTransform), typeof(Image));
            icGo.transform.SetParent(icBox.transform, false);
            icGo.GetComponent<RectTransform>().sizeDelta = new Vector2(110f, 110f);
            var img = icGo.GetComponent<Image>();
            img.sprite = ResourceBank.GetSprite(spriteKey);
            img.preserveAspect = true;

            CreateText(box.transform, title, new Vector2(74f, 54f), new Vector2(610f, 44f), 25, Color.white, TextAnchor.MiddleLeft, true);
            var bTxt = CreateText(box.transform, body, new Vector2(74f, -24f), new Vector2(610f, 116f), 21, new Color(0.88f, 0.90f, 0.92f), TextAnchor.UpperLeft);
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
            _ghostIntroModal = CreateFullPanel("GhostIntroModal", new Color(0.02f, 0.03f, 0.06f, 0.84f), _canvas.transform);
            var card = CreatePanel(_ghostIntroModal.transform, "GhostCard", Vector2.zero, new Vector2(820f, 840f), new Color(0.08f, 0.11f, 0.16f, 0.98f));
            AddOutline(card, new Color(0.42f, 0.88f, 1f, 0.95f), 3f);

            var craneGo = new GameObject("CraneImg", typeof(RectTransform), typeof(Image));
            craneGo.transform.SetParent(card.transform, false);
            craneGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 290f);
            craneGo.GetComponent<RectTransform>().sizeDelta = new Vector2(180f, 180f);
            var cImg = craneGo.GetComponent<Image>();
            cImg.sprite = ResourceBank.GetSprite("ghost_crane");
            cImg.preserveAspect = true;

            CreateText(card.transform, "你已被淘汰 · 化作【灵能纸鹤】", new Vector2(0f, 165f), new Vector2(760f, 56f), 40, new Color(0.58f, 0.95f, 1f), TextAnchor.MiddleCenter, true);

            var reasonBox = CreatePanel(card.transform, "ReasonBox", new Vector2(0f, 82f), new Vector2(740f, 76f), new Color(0.26f, 0.08f, 0.10f, 0.96f));
            AddOutline(reasonBox, new Color(0.95f, 0.30f, 0.32f), 2f);
            _ghostDeathReasonTxt = CreateText(reasonBox.transform, "淘汰原因：包厢门被乘务长砸破！", Vector2.zero, new Vector2(700f, 64f), 24, new Color(1f, 0.86f, 0.86f), TextAnchor.MiddleCenter, true);

            var explainBox = CreatePanel(card.transform, "ExplainBox", new Vector2(0f, -72f), new Vector2(740f, 186f), new Color(0.06f, 0.09f, 0.13f));
            AddOutline(explainBox, new Color(0.32f, 0.56f, 0.68f), 1.8f);
            var exTxt = CreateText(
                explainBox.transform,
                "为什么变成了纸鹤？\n因为车上还有队友存活，你的魂魄化为纸鹤继续助战：\n1. 摇杆可穿墙自由飞行，飞到存活队友包厢旁；\n2. 点击右下角【灵鹤护门减速】帮队友修门并减速乘务长；\n3. 只要任意队友获胜，你也会一起获得胜利结算！",
                Vector2.zero,
                new Vector2(700f, 168f),
                22,
                new Color(0.86f, 0.94f, 0.98f),
                TextAnchor.MiddleLeft
            );
            exTxt.lineSpacing = 1.18f;

            var stayBtn = CreateStyledButton(
                card.transform,
                "继续纸鹤助战（帮队友赢）",
                new Vector2(0f, -236f),
                new Vector2(620f, 88f),
                new Color(0.14f, 0.46f, 0.62f),
                Color.white,
                30,
                () => _ghostIntroModal.SetActive(false)
            );
            AddOutline(stayBtn.gameObject, new Color(0.55f, 0.95f, 1f), 2.5f);

            var exitBtn = CreateStyledButton(
                card.transform,
                "不观战，立刻领荣誉票结算退出",
                new Vector2(0f, -346f),
                new Vector2(620f, 80f),
                new Color(0.36f, 0.18f, 0.16f),
                new Color(1f, 0.88f, 0.65f),
                26,
                () =>
                {
                    _ghostIntroModal.SetActive(false);
                    TriggerEarlyGhostSettlement();
                }
            );
            AddOutline(exitBtn.gameObject, new Color(0.85f, 0.45f, 0.35f), 2f);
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
