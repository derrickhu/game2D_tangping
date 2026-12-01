using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace QuarantineTp.Core
{
    public static class ResourceBank
    {
        private static readonly Dictionary<string, Sprite> _sprites = new Dictionary<string, Sprite>();
        private static Sprite _whiteSq;
        private static Sprite _circle;
        private static Sprite _upArrowBadge;
        private static Sprite _coinIcon;
        private static Sprite _boltIcon;
        private static Sprite _softShadow;
        private static Sprite _wallShadowTop;
        private static Sprite _radialGlow;
        private static Sprite _inspectBadge;
        private static Sprite _comicBolt;
        private static Sprite _puffCloud;
        private static Sprite _impactSlash;
        private static Sprite _hollowRing;
        private static Sprite _pointerChevron;
        private static readonly Sprite[] _progressArcs = new Sprite[37];
        private static Font _uiFont;
        private static bool _wxFontRequested;

        public static Font GetFont()
        {
            if (_uiFont != null) return _uiFont;

            // Priority 1: Embedded cross-platform Chinese TrueType font (works synchronously on Frame 0 in WeChat Simulator, iOS, Android, and Editor)
            _uiFont = Resources.Load<Font>("Fonts/GameChinese");

            // Priority 2: OS dynamic font fallback
            if (_uiFont == null)
            {
                _uiFont = Font.CreateDynamicFontFromOSFont(
                    new[] { "PingFang SC", "Heiti SC", "STHeiti", "Microsoft YaHei", "Arial Unicode MS", "Arial" },
                    28
                );
            }

            // Priority 3: Unity built-in fallback
            if (_uiFont == null)
            {
                _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }
            return _uiFont;
        }

        public static void InitWeChatSystemFont()
        {
            // Embedded Fonts/GameChinese already provides full Chinese glyphs synchronously on all devices
            Font current = GetFont();
            if (current != null && current.name.Contains("GameChinese"))
            {
                return;
            }
#if (UNITY_WEBGL || WEIXINMINIGAME || PLATFORM_WEIXINMINIGAME || UNITY_WEIXINMINIGAME) && !UNITY_EDITOR
            if (_wxFontRequested) return;
            _wxFontRequested = true;
            try
            {
                WeChatWASM.WX.GetWXFont("", (wxFont) =>
                {
                    if (wxFont != null)
                    {
                        ApplyGlobalFont(wxFont);
                    }
                });
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[ResourceBank] GetWXFont warning: " + ex.Message);
            }
#endif
        }

        public static void ApplyGlobalFont(Font newFont)
        {
            if (newFont == null) return;
            _uiFont = newFont;

            var uiTexts = Resources.FindObjectsOfTypeAll<Text>();
            for (int i = 0; i < uiTexts.Length; i++)
            {
                if (uiTexts[i] != null && uiTexts[i].gameObject.scene.isLoaded)
                {
                    uiTexts[i].font = newFont;
                    uiTexts[i].SetAllDirty();
                }
            }

            var worldTexts = Resources.FindObjectsOfTypeAll<TextMesh>();
            for (int i = 0; i < worldTexts.Length; i++)
            {
                var tm = worldTexts[i];
                if (tm != null && tm.gameObject.scene.isLoaded)
                {
                    tm.font = newFont;
                    var mr = tm.GetComponent<MeshRenderer>();
                    if (mr != null) mr.sharedMaterial = newFont.material;
                }
            }
        }

        public static Sprite GetSprite(string name)
        {
            if (_sprites.TryGetValue(name, out Sprite cached) && cached != null) return cached;
            Sprite sp = Resources.Load<Sprite>("Sprites/" + name);
            if (sp == null)
            {
                Texture2D tex = Resources.Load<Texture2D>("Sprites/" + name);
                if (tex != null)
                {
                    float ppu = (name.StartsWith("tile_") || name.StartsWith("decal_")) ? Mathf.Max(64f, tex.width) : 256f;
                    sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu);
                }
            }
            if (sp == null) sp = GetWhiteSquare();
            _sprites[name] = sp;
            return sp;
        }

        public static Sprite GetWhiteSquare()
        {
            if (_whiteSq != null) return _whiteSq;
            Texture2D tex = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            Color[] cols = new Color[64];
            for (int i = 0; i < 64; i++) cols[i] = Color.white;
            tex.SetPixels(cols);
            tex.Apply();
            _whiteSq = Sprite.Create(tex, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8f);
            return _whiteSq;
        }

        public static Sprite GetCircleSprite()
        {
            if (_circle != null) return _circle;
            int sz = 64;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            float r = sz * 0.5f;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                    float a = Mathf.Clamp01((r - d) * 1.5f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            _circle = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), sz);
            return _circle;
        }

        public static Sprite GetUpgradeArrowSprite()
        {
            if (_upArrowBadge != null) return _upArrowBadge;
            int sz = 48;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(sz * 0.5f, sz * 0.5f);
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                    if (dist > 22f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }
                    if (dist > 19f)
                    {
                        tex.SetPixel(x, y, new Color(0.08f, 0.12f, 0.1f, 0.95f));
                        continue;
                    }
                    int dx = Mathf.Abs(x - 24);
                    bool inHead = (y >= 24 && y <= 35 && dx <= (35 - y));
                    bool inStem = (y >= 13 && y < 25 && dx <= 4);
                    if (inHead || inStem)
                        tex.SetPixel(x, y, new Color(0.95f, 1f, 0.95f, 1f));
                    else
                        tex.SetPixel(x, y, new Color(0.18f, 0.78f, 0.36f, 0.95f));
                }
            }
            tex.Apply();
            _upArrowBadge = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 128f);
            return _upArrowBadge;
        }

        public static Sprite GetCoinSprite()
        {
            if (_coinIcon != null) return _coinIcon;
            int sz = 48;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            Vector2 c = new Vector2(24f, 24f);
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), c);
                    if (d > 21f) tex.SetPixel(x, y, Color.clear);
                    else if (d > 18f) tex.SetPixel(x, y, new Color(0.55f, 0.35f, 0.05f, 1f));
                    else if (Mathf.Abs(x - 24) <= 4 && Mathf.Abs(y - 24) <= 9) tex.SetPixel(x, y, new Color(1f, 0.96f, 0.65f, 1f));
                    else tex.SetPixel(x, y, new Color(1f, 0.8f, 0.16f, 1f));
                }
            }
            tex.Apply();
            _coinIcon = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 64f);
            return _coinIcon;
        }

        public static Sprite GetBoltSprite()
        {
            if (_boltIcon != null) return _boltIcon;
            int sz = 48;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float nx = (x - 24f) / 18f;
                    float ny = (y - 24f) / 20f;
                    bool upper = ny >= -0.05f && ny <= 0.95f && nx >= -0.45f + ny * 0.35f && nx <= 0.25f + ny * 0.25f;
                    bool lower = ny <= 0.15f && ny >= -0.95f && nx <= 0.45f + ny * 0.35f && nx >= -0.25f + ny * 0.25f;
                    tex.SetPixel(x, y, (upper || lower) ? new Color(0.25f, 0.9f, 1f, 1f) : Color.clear);
                }
            }
            tex.Apply();
            _boltIcon = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 64f);
            return _boltIcon;
        }

        public static Sprite GetSoftShadowSprite()
        {
            if (_softShadow != null) return _softShadow;
            int sz = 64;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            float half = sz * 0.5f;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float nx = (x + 0.5f - half) / half;
                    float ny = (y + 0.5f - half) / half;
                    float r2 = nx * nx + ny * ny;
                    float a = r2 >= 1f ? 0f : Mathf.Pow(1f - r2, 1.85f) * 0.62f;
                    tex.SetPixel(x, y, new Color(0.02f, 0.03f, 0.05f, a));
                }
            }
            tex.Apply();
            _softShadow = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), sz);
            return _softShadow;
        }

        public static Sprite GetWallShadowTopSprite()
        {
            if (_wallShadowTop != null) return _wallShadowTop;
            int w = 16, h = 64;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < h; y++)
            {
                float t = (float)y / (h - 1); // 0 = bottom, 1 = top (touching wall)
                float a = Mathf.Pow(t, 1.65f) * 0.46f;
                Color c = new Color(0.02f, 0.03f, 0.05f, a);
                for (int x = 0; x < w; x++) tex.SetPixel(x, y, c);
            }
            tex.Apply();
            _wallShadowTop = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 1f), h);
            return _wallShadowTop;
        }

        public static Sprite GetRadialGlowSprite()
        {
            if (_radialGlow != null) return _radialGlow;
            int sz = 96;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            float half = sz * 0.5f;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float nx = (x + 0.5f - half) / half;
                    float ny = (y + 0.5f - half) / half;
                    float d = Mathf.Sqrt(nx * nx + ny * ny);
                    if (d >= 1f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }
                    float softPool = Mathf.Pow(1f - d, 2.1f) * 0.68f;
                    float ring = Mathf.Exp(-Mathf.Pow((d - 0.68f) / 0.085f, 2f)) * 0.48f;
                    float a = Mathf.Clamp01(softPool + ring);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            _radialGlow = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), sz);
            return _radialGlow;
        }

        public static Sprite GetInspectBadgeSprite()
        {
            if (_inspectBadge != null) return _inspectBadge;
            int sz = 96;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            float half = sz * 0.5f;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dx = Mathf.Abs(x + 0.5f - half) / half;
                    float dy = Mathf.Abs(y + 0.5f - half) / half;
                    // Octagonal norm like Ref Screenshots 4 & 5!
                    float oct = Mathf.Max(Mathf.Max(dx, dy), (dx + dy) * 0.7071f);
                    if (oct > 0.90f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                    else if (oct > 0.80f)
                    {
                        float edgeA = Mathf.Clamp01((0.90f - oct) * 14f);
                        tex.SetPixel(x, y, new Color(0.24f, 0.30f, 0.34f, 0.92f * edgeA));
                    }
                    else
                    {
                        tex.SetPixel(x, y, new Color(0.07f, 0.10f, 0.12f, 0.86f));
                    }
                }
            }
            tex.Apply();
            _inspectBadge = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), sz);
            return _inspectBadge;
        }

        public static Sprite GetProgressArcSprite(int pct)
        {
            int step = Mathf.Clamp(Mathf.RoundToInt(pct / 100f * 36f), 0, 36);
            if (_progressArcs[step] != null) return _progressArcs[step];

            int sz = 96;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            float half = sz * 0.5f;
            float fillFrac = step / 36f;

            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x + 0.5f - half) / half;
                    float dy = (y + 0.5f - half) / half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r < 0.70f || r > 0.92f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }
                    float bandA = Mathf.Clamp01(Mathf.Min((r - 0.70f) * 26f, (0.92f - r) * 26f));
                    // Clockwise from 12 o'clock (0..1)
                    float ang = Mathf.Atan2(dx, dy) / (Mathf.PI * 2f);
                    if (ang < 0f) ang += 1f;

                    if (ang <= fillFrac && step > 0)
                    {
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, bandA));
                    }
                    else
                    {
                        tex.SetPixel(x, y, new Color(0.08f, 0.12f, 0.14f, bandA * 0.55f));
                    }
                }
            }
            tex.Apply();
            _progressArcs[step] = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), sz);
            return _progressArcs[step];
        }

        // Stylized tapered hand-drawn bolt with crisp dark ink outline (matching Lunhui Temple combat!)
        public static Sprite GetComicBoltSprite()
        {
            if (_comicBolt != null) return _comicBolt;
            int w = 96, h = 36;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            float cy = h * 0.5f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = (float)x / (w - 1); // 0 = tail, 1 = sharp tip
                    float profile = u < 0.78f ? Mathf.Pow(u / 0.78f, 0.65f) : (1f - (u - 0.78f) / 0.22f);
                    float halfThick = profile * 10.5f;
                    float dy = Mathf.Abs(y + 0.5f - cy);
                    if (dy > halfThick + 2.5f || u < 0.03f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                    else if (dy > halfThick)
                    {
                        float a = Mathf.Clamp01((halfThick + 2.5f - dy) * 0.8f) * u;
                        tex.SetPixel(x, y, new Color(0.12f, 0.08f, 0.04f, a));
                    }
                    else if (dy < halfThick * 0.45f)
                    {
                        tex.SetPixel(x, y, new Color(1f, 0.98f, 0.86f, Mathf.Clamp01(u * 1.4f)));
                    }
                    else
                    {
                        tex.SetPixel(x, y, new Color(1f, 0.72f, 0.18f, Mathf.Clamp01(u * 1.25f)));
                    }
                }
            }
            tex.Apply();
            _comicBolt = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.7f, 0.5f), 96f);
            return _comicBolt;
        }

        // Stylized cel-shaded frost/steam cloud puff (matching Lunhui Temple Img 6 extinguisher spray!)
        public static Sprite GetPuffCloudSprite()
        {
            if (_puffCloud != null) return _puffCloud;
            int sz = 64;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            Vector2 c0 = new Vector2(30f, 32f);
            Vector2 c1 = new Vector2(20f, 28f);
            Vector2 c2 = new Vector2(41f, 30f);
            Vector2 c3 = new Vector2(33f, 40f);
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                    float f = Mathf.Max(
                        Mathf.Max(1f - Vector2.Distance(p, c0) / 17f, 1f - Vector2.Distance(p, c1) / 13f),
                        Mathf.Max(1f - Vector2.Distance(p, c2) / 13.5f, 1f - Vector2.Distance(p, c3) / 12f)
                    );
                    if (f <= 0f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                    else if (f < 0.14f)
                    {
                        tex.SetPixel(x, y, new Color(0.16f, 0.24f, 0.28f, f / 0.14f * 0.75f));
                    }
                    else if (f > 0.45f)
                    {
                        tex.SetPixel(x, y, new Color(0.94f, 0.99f, 1f, 0.95f));
                    }
                    else
                    {
                        tex.SetPixel(x, y, new Color(0.76f, 0.90f, 0.96f, 0.92f));
                    }
                }
            }
            tex.Apply();
            _puffCloud = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 64f);
            return _puffCloud;
        }

        // Sharp diagonal comic spark slash (matching Lunhui Temple Img 6 orange-gold hit sparks!)
        public static Sprite GetImpactSlashSprite()
        {
            if (_impactSlash != null) return _impactSlash;
            int sz = 80;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float nx = (x + 0.5f - 40f) / 36f;
                    float ny = (y + 0.5f - 40f) / 36f;
                    // Main diagonal slash + secondary offset spark streak
                    float u1 = (nx - ny) * 0.7071f;
                    float v1 = (nx + ny) * 0.7071f;
                    float len1 = 1f - Mathf.Abs(u1);
                    float w1 = len1 > 0f ? len1 * 0.11f : 0f;

                    float u2 = (nx - ny + 0.22f) * 0.7071f;
                    float v2 = (nx + ny - 0.28f) * 0.7071f;
                    float len2 = 0.72f - Mathf.Abs(u2);
                    float w2 = len2 > 0f ? len2 * 0.08f : 0f;

                    bool core = (len1 > 0f && Mathf.Abs(v1) < w1 * 0.5f) || (len2 > 0f && Mathf.Abs(v2) < w2 * 0.5f);
                    bool body = (len1 > 0f && Mathf.Abs(v1) < w1) || (len2 > 0f && Mathf.Abs(v2) < w2);
                    bool rim = (len1 > 0f && Mathf.Abs(v1) < w1 + 0.035f) || (len2 > 0f && Mathf.Abs(v2) < w2 + 0.035f);

                    if (core) tex.SetPixel(x, y, new Color(1f, 0.97f, 0.82f, 1f));
                    else if (body) tex.SetPixel(x, y, new Color(1f, 0.62f, 0.14f, 0.96f));
                    else if (rim) tex.SetPixel(x, y, new Color(0.18f, 0.08f, 0.02f, 0.75f));
                    else tex.SetPixel(x, y, Color.clear);
                }
            }
            tex.Apply();
            _impactSlash = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 80f);
            return _impactSlash;
        }

        public static Sprite GetHollowRingSprite()
        {
            if (_hollowRing != null) return _hollowRing;
            int sz = 64;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(sz * 0.5f, sz * 0.5f);
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                    float a = Mathf.Clamp01(1.3f - Mathf.Abs(d - 25f) * 0.42f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            _hollowRing = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 64f);
            return _hollowRing;
        }

        // Crisp dark-outlined directional arrowhead pointing UP (+Y) for off-screen danger/home indicators
        public static Sprite GetPointerChevronSprite()
        {
            if (_pointerChevron != null) return _pointerChevron;
            int sz = 48;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float nx = (x + 0.5f - 24f) / 20f;
                    float ny = (y + 0.5f - 24f) / 20f;
                    // Sleek tactical arrowhead: tip at ny=+0.85, wings down to ny=-0.65 with V-notch at base
                    float halfW = (0.85f - ny) * 0.52f;
                    float notchY = -0.32f - Mathf.Abs(nx) * 0.45f;
                    bool insideOuter = ny <= 0.88f && ny >= notchY - 0.12f && Mathf.Abs(nx) <= halfW + 0.11f;
                    bool insideInner = ny <= 0.76f && ny >= notchY && Mathf.Abs(nx) <= halfW;

                    if (insideInner) tex.SetPixel(x, y, Color.white);
                    else if (insideOuter) tex.SetPixel(x, y, new Color(0.06f, 0.08f, 0.10f, 0.92f));
                    else tex.SetPixel(x, y, Color.clear);
                }
            }
            tex.Apply();
            _pointerChevron = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 48f);
            return _pointerChevron;
        }
    }
}
