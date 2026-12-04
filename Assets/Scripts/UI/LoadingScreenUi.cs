using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using QuarantineTp.Core;

namespace QuarantineTp.UI
{
    /// <summary>
    /// 启动加载页（LoadingScreen）：展示《无限列车守则》专属主视觉、暗铜铁轨进度条、乘车小贴士及《健康游戏忠告》完整全文。
    /// 与微信小游戏首屏 bgImageSrc 复用同一张 9:16 午夜专列海报，实现零黑屏无缝衔接。
    /// </summary>
    public partial class HauntedUiController
    {
        private const string HealthyGameTitle = "健康游戏忠告";
        private const string HealthyGameFullText =
            "抵制不良游戏，拒绝盗版游戏。\n" +
            "注意自我保护，谨防受骗上当。\n" +
            "适度游戏益脑，沉迷游戏伤身。\n" +
            "合理安排时间，享受健康生活。";

        private static readonly string[] LoadingTips =
        {
            "乘车须知：红雾查票期请锁门躺床发育，靠站期点右下绿钮下铺抢宝箱！",
            "乘车须知：3号车补给站淘到的限定神装，进包厢点地板【+】可建造成 Lv.3 奇观！",
            "乘车须知：点击顶部任意队友头像可实时切换视角，查看队友包厢与过道动向。",
            "乘车须知：三大胜法任选其一——击溃乘务长、熬至黎明到站、或破译电箱冲车头拉闸！"
        };

        private GameObject _loadingScreen;
        private CanvasGroup _loadingCanvasGroup;
        private RectTransform _loadingFillRt;
        private RectTransform _loadingPulseHeadRt;
        private Text _loadingPctTxt;
        private Text _loadingStageTxt;
        private Text _loadingTipTxt;
        private Text _loadingTitleTxt;
        private bool _loadingFinished;

        private const float LoadingBarTrackWidth = 760f;

        private void BuildLoadingScreen()
        {
            _loadingScreen = CreateFullPanel("LoadingScreen", new Color(0.03f, 0.03f, 0.05f, 1f));
            _loadingCanvasGroup = _loadingScreen.AddComponent<CanvasGroup>();
            _loadingCanvasGroup.alpha = 1f;
            _loadingCanvasGroup.blocksRaycasts = true;

            // 1. Full-bleed 9:16 Midnight Train Key Art Poster
            var bgGo = new GameObject("LoadingKeyArt", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(_loadingScreen.transform, false);
            StretchFull(bgGo.GetComponent<RectTransform>());
            var bgImg = bgGo.GetComponent<Image>();
            var bgSp = ResourceBank.GetSprite("ui_loading_bg");
            if (bgSp != null)
            {
                bgImg.sprite = bgSp;
                bgImg.preserveAspect = false;
                bgImg.color = Color.white;
            }
            else
            {
                bgImg.color = new Color(0.05f, 0.04f, 0.08f, 1f);
            }
            bgImg.raycastTarget = false;

            // Smooth vertical gradient scrims (zero hard seams!) so Title, Progress Bar, and Health Notice read crisply
            CreateVerticalGradientScrim(_loadingScreen.transform, "TopGradientScrim", new Vector2(0f, 670f), new Vector2(1080f, 580f), 0.62f, 0f);
            CreateVerticalGradientScrim(_loadingScreen.transform, "BottomGradientScrim", new Vector2(0f, -630f), new Vector2(1080f, 680f), 0f, 0.86f);

            // 2. Top Safe-Area Title Block (below WeChat capsule at y ~ 1760)
            var plaque = CreatePanel(_loadingScreen.transform, "TrainPlaque", new Vector2(0f, 742f), new Vector2(396f, 50f), new Color(0.11f, 0.07f, 0.09f, 0.94f));
            AddOutline(plaque, new Color(0.86f, 0.66f, 0.28f, 0.95f), 2.2f);
            CreateText(plaque.transform, "404次 · 午夜红雾专列", Vector2.zero, new Vector2(380f, 44f), 24, new Color(1f, 0.88f, 0.44f), TextAnchor.MiddleCenter, true);

            // Bold stylized Title with layered dark ink shadow + warm gold rim + crimson face
            var titleShadowTxt = CreateText(_loadingScreen.transform, GameCatalogClient.GameTitle, new Vector2(0f, 642f), new Vector2(960f, 126f), 88, new Color(0.04f, 0.02f, 0.03f, 0.95f), TextAnchor.MiddleCenter, true);
            titleShadowTxt.raycastTarget = false;
            AddOutline(titleShadowTxt.gameObject, new Color(0.02f, 0.01f, 0.02f, 1f), 5.5f);

            _loadingTitleTxt = CreateText(_loadingScreen.transform, GameCatalogClient.GameTitle, new Vector2(0f, 650f), new Vector2(960f, 126f), 88, new Color(0.99f, 0.26f, 0.22f), TextAnchor.MiddleCenter, true);
            _loadingTitleTxt.raycastTarget = false;
            AddOutline(_loadingTitleTxt.gameObject, new Color(1f, 0.84f, 0.36f, 0.95f), 3.2f);

            var subTag = CreateText(_loadingScreen.transform, "1v6 怪谈列车联机塔防 · 守则求生 · 攻占车头", new Vector2(0f, 566f), new Vector2(920f, 44f), 24, new Color(0.95f, 0.89f, 0.76f, 0.95f), TextAnchor.MiddleCenter, true);
            AddOutline(subTag.gameObject, new Color(0.02f, 0.02f, 0.04f, 0.95f), 1.6f);

            // 3. Lower-Middle Vintage Bronze Railway Progress Bar + Stage Status + Tip
            var barFrame = CreatePanel(_loadingScreen.transform, "ProgressFrame", new Vector2(0f, -458f), new Vector2(LoadingBarTrackWidth + 16f, 40f), new Color(0.08f, 0.09f, 0.12f, 0.96f));
            AddOutline(barFrame, new Color(0.84f, 0.66f, 0.30f, 0.95f), 2.6f);

            // Inner track groove
            var trackBg = CreatePanel(barFrame.transform, "TrackGroove", Vector2.zero, new Vector2(LoadingBarTrackWidth, 24f), new Color(0.14f, 0.15f, 0.19f, 0.98f));
            trackBg.GetComponent<Image>().raycastTarget = false;

            // Left-anchored golden-cyan luminous progress fill
            var fillGo = new GameObject("FillBar", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(trackBg.transform, false);
            _loadingFillRt = fillGo.GetComponent<RectTransform>();
            _loadingFillRt.anchorMin = new Vector2(0f, 0f);
            _loadingFillRt.anchorMax = new Vector2(0f, 1f);
            _loadingFillRt.pivot = new Vector2(0f, 0.5f);
            _loadingFillRt.anchoredPosition = Vector2.zero;
            _loadingFillRt.sizeDelta = new Vector2(24f, 0f);
            var fillImg = fillGo.GetComponent<Image>();
            fillImg.color = new Color(0.98f, 0.74f, 0.22f, 1f);
            fillImg.raycastTarget = false;

            // Glowing leading spark on the right tip of the progress bar
            var headGo = new GameObject("PulseHead", typeof(RectTransform), typeof(Image));
            headGo.transform.SetParent(trackBg.transform, false);
            _loadingPulseHeadRt = headGo.GetComponent<RectTransform>();
            _loadingPulseHeadRt.anchorMin = new Vector2(0f, 0.5f);
            _loadingPulseHeadRt.anchorMax = new Vector2(0f, 0.5f);
            _loadingPulseHeadRt.pivot = new Vector2(0.5f, 0.5f);
            _loadingPulseHeadRt.anchoredPosition = new Vector2(24f, 0f);
            _loadingPulseHeadRt.sizeDelta = new Vector2(36f, 36f);
            var headImg = headGo.GetComponent<Image>();
            headImg.sprite = ResourceBank.GetRadialGlowSprite();
            headImg.color = new Color(0.32f, 0.98f, 0.92f, 0.95f);
            headImg.raycastTarget = false;

            // Status text & Percentage above/beside bar
            _loadingStageTxt = CreateText(_loadingScreen.transform, "正在检票登车 · 预热列车资源...", new Vector2(-80f, -412f), new Vector2(600f, 38f), 23, new Color(0.95f, 0.92f, 0.84f), TextAnchor.MiddleLeft, true);
            AddOutline(_loadingStageTxt.gameObject, new Color(0.02f, 0.02f, 0.04f, 0.95f), 1.4f);

            _loadingPctTxt = CreateText(_loadingScreen.transform, "0%", new Vector2(310f, -412f), new Vector2(160f, 38f), 25, new Color(1f, 0.88f, 0.40f), TextAnchor.MiddleRight, true);
            AddOutline(_loadingPctTxt.gameObject, new Color(0.02f, 0.02f, 0.04f, 0.95f), 1.4f);

            string chosenTip = LoadingTips[Random.Range(0, LoadingTips.Length)];
            _loadingTipTxt = CreateText(_loadingScreen.transform, chosenTip, new Vector2(0f, -514f), new Vector2(920f, 44f), 21, new Color(0.68f, 0.88f, 0.92f, 0.94f), TextAnchor.MiddleCenter);
            AddOutline(_loadingTipTxt.gameObject, new Color(0.02f, 0.02f, 0.04f, 0.90f), 1.2f);

            // 4. Bottom Compliant Full Healthy Gaming Advisory Card (clears bottom home indicator by > 76px)
            var healthCard = CreatePanel(_loadingScreen.transform, "HealthAdvisoryCard", new Vector2(0f, -736f), new Vector2(920f, 224f), new Color(0.05f, 0.06f, 0.09f, 0.82f));
            AddOutline(healthCard, new Color(0.45f, 0.42f, 0.36f, 0.62f), 1.6f);

            CreateText(healthCard.transform, HealthyGameTitle, new Vector2(0f, 76f), new Vector2(860f, 36f), 24, new Color(0.96f, 0.86f, 0.58f, 0.96f), TextAnchor.MiddleCenter, true);
            var healthBody = CreateText(healthCard.transform, HealthyGameFullText, new Vector2(0f, -22f), new Vector2(860f, 148f), 21, new Color(0.86f, 0.88f, 0.91f, 0.94f), TextAnchor.MiddleCenter);
            healthBody.lineSpacing = 1.28f;

            // Keep LoadingScreen on top of all other screens during boot
            _loadingScreen.transform.SetAsLastSibling();
        }

        private void CreateVerticalGradientScrim(Transform parent, string name, Vector2 pos, Vector2 size, float topAlpha, float bottomAlpha)
        {
            const int h = 64;
            Texture2D tex = new Texture2D(1, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < h; y++)
            {
                float t = (float)y / (h - 1); // 0 = bottom, 1 = top
                float eased = t * t * (3f - 2f * t);
                float a = Mathf.Lerp(bottomAlpha, topAlpha, eased);
                tex.SetPixel(0, y, new Color(0.02f, 0.02f, 0.04f, a));
            }
            tex.Apply();

            var go = new GameObject(name, typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var raw = go.GetComponent<RawImage>();
            raw.texture = tex;
            raw.color = Color.white;
            raw.raycastTarget = false;
        }

        private void StartInitialLoadingSequence()
        {
            if (_loadingScreen == null)
            {
                ShowScreen("LOBBY");
                return;
            }
            _loadingFinished = false;
            _loadingScreen.SetActive(true);
            _loadingScreen.transform.SetAsLastSibling();
            if (_loadingCanvasGroup != null) _loadingCanvasGroup.alpha = 1f;
            StartCoroutine(RunLoadingSequenceCoroutine());
        }

        /// <summary>
        /// QA / 预览辅助接口：可将 Loading 页停在指定进度以检查视觉排版。
        /// </summary>
        public void ShowLoadingPreview(float progress = 0.68f, string stageText = "正在装载列车图集与限定奇观...")
        {
            StopAllCoroutines();
            if (_loadingScreen == null) BuildLoadingScreen();
            _loadingScreen.SetActive(true);
            _loadingScreen.transform.SetAsLastSibling();
            if (_loadingCanvasGroup != null) _loadingCanvasGroup.alpha = 1f;
            SetLoadingProgressVisual(progress, stageText);
        }

        private void SetLoadingProgressVisual(float progress, string stageText)
        {
            float p = Mathf.Clamp01(progress);
            float w = Mathf.Max(18f, LoadingBarTrackWidth * p);
            if (_loadingFillRt != null) _loadingFillRt.sizeDelta = new Vector2(w, 0f);
            if (_loadingPulseHeadRt != null) _loadingPulseHeadRt.anchoredPosition = new Vector2(w, 0f);
            if (_loadingPctTxt != null) _loadingPctTxt.text = $"{Mathf.RoundToInt(p * 100f)}%";
            if (!string.IsNullOrEmpty(stageText) && _loadingStageTxt != null) _loadingStageTxt.text = stageText;
        }

        private IEnumerator RunLoadingSequenceCoroutine()
        {
            // Warm up core sprites in small batches so first frame in Lobby / Match has zero hitch
            string[] warmupKeys =
            {
                "male_idle", "female_idle", "conductor_boss", "ghost_crane",
                "door_lv1", "bed_lv1", "gun_lv1", "gen_lv1",
                "bm_gold_clock", "bm_spirit_bell", "bm_flare_cannon", "bm_rivet_wall", "bm_paper_altar", "fx_decoy_lamp_world"
            };

            const float minTotalDuration = 1.65f;
            float elapsed = 0f;
            int warmIdx = 0;

            while (elapsed < minTotalDuration || warmIdx < warmupKeys.Length)
            {
                elapsed += Time.unscaledDeltaTime;

                if (warmIdx < warmupKeys.Length)
                {
                    ResourceBank.GetSprite(warmupKeys[warmIdx]);
                    warmIdx++;
                }

                float timePct = Mathf.Clamp01(elapsed / minTotalDuration);
                float assetPct = warmupKeys.Length > 0 ? (float)warmIdx / warmupKeys.Length : 1f;
                float pct = Mathf.Min(timePct, Mathf.Lerp(timePct, assetPct, 0.35f));

                string stage;
                if (pct < 0.30f) stage = "正在预热列车字库与守则档案...";
                else if (pct < 0.65f) stage = "正在装载车厢图集与限定奇观...";
                else if (pct < 0.92f) stage = "正在校对 404 次专列发车时刻...";
                else stage = "检票通过，欢迎登车！";

                SetLoadingProgressVisual(pct, stage);
                yield return null;
            }

            SetLoadingProgressVisual(1f, "检票通过，欢迎登车！");
            yield return new WaitForSecondsRealtime(0.18f);

            // Smooth fade-out into Lobby
            float fadeDur = 0.32f;
            float f = 0f;
            while (f < fadeDur)
            {
                f += Time.unscaledDeltaTime;
                if (_loadingCanvasGroup != null)
                    _loadingCanvasGroup.alpha = Mathf.Clamp01(1f - f / fadeDur);
                yield return null;
            }

            _loadingFinished = true;
            if (_loadingScreen != null) _loadingScreen.SetActive(false);
        }
    }
}
