using UnityEngine;

namespace MonoPath
{
    public static class ProceduralSprites
    {
        private static Sprite _square;
        private static Sprite _circle;
        private static Sprite _triangle;
        private static Sprite _crate;
        private static Sprite _spikeBall;
        private static Sprite _glow;
        private static Sprite _glassPanel;
        private static Sprite _glassButton;
        private static Sprite _glassShadow;
        private static Sprite _gradientSky;
        private static Sprite _redToGreenGradient;
        private static Texture2D _rainbowStripTex;

        public static void ClearCache()
        {
            _square = null;
            _circle = null;
            _triangle = null;
            _crate = null;
            _spikeBall = null;
            _glow = null;
            _gradientSky = null;
            _redToGreenGradient = null;
        }

        public static Sprite Square
        {
            get
            {
                if (_square == null) _square = Resources.Load<Sprite>("Sprites/Square");
                if (_square == null)
                {
                    var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
                    var cols = new Color[16 * 16];
                    for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
                    tex.SetPixels(cols);
                    tex.Apply();
                    _square = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
                }
                return _square;
            }
        }

        public static Sprite Circle
        {
            get
            {
                if (_circle == null) _circle = Resources.Load<Sprite>("Sprites/Circle");
                if (_circle == null)
                {
                    int size = 64;
                    var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                    float r = size * 0.5f;
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                        {
                            float dx = x - r + 0.5f;
                            float dy = y - r + 0.5f;
                            float d = Mathf.Sqrt(dx * dx + dy * dy);
                            float alpha = Mathf.Clamp01(r - d);
                            tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                        }
                    }
                    tex.Apply();
                    _circle = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
                }
                return _circle;
            }
        }

        public static Sprite Triangle
        {
            get
            {
                if (_triangle == null) _triangle = Resources.Load<Sprite>("Sprites/Triangle");
                if (_triangle == null)
                {
                    int size = 32;
                    var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                    for (int y = 0; y < size; y++)
                    {
                        float t = (float)y / (size - 1);
                        float halfW = (1f - t) * (size * 0.5f);
                        for (int x = 0; x < size; x++)
                        {
                            float dist = Mathf.Abs(x - (size * 0.5f - 0.5f));
                            float alpha = dist <= halfW ? 1f : 0f;
                            tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                        }
                    }
                    tex.Apply();
                    _triangle = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
                }
                return _triangle;
            }
        }

        public static Sprite Crate
        {
            get
            {
                if (_crate == null) _crate = Resources.Load<Sprite>("Sprites/Crate");
                if (_crate == null)
                {
                    int size = 64;
                    var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                    Color baseCol = new Color(0.85f, 0.85f, 0.85f, 1f);
                    Color darkCol = new Color(0.35f, 0.35f, 0.35f, 1f);
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                        {
                            bool border = x < 5 || x >= size - 5 || y < 5 || y >= size - 5;
                            bool diag1 = Mathf.Abs(x - y) < 4;
                            bool diag2 = Mathf.Abs((size - 1 - x) - y) < 4;
                            tex.SetPixel(x, y, (border || diag1 || diag2) ? darkCol : baseCol);
                        }
                    }
                    tex.Apply();
                    _crate = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
                }
                return _crate;
            }
        }

        public static Sprite SpikeBall
        {
            get
            {
                if (_spikeBall == null) _spikeBall = Resources.Load<Sprite>("Sprites/SpikeBall");
                if (_spikeBall == null)
                {
                    int size = 64;
                    var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                    float c = size * 0.5f;
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                        {
                            float dx = x - c + 0.5f;
                            float dy = y - c + 0.5f;
                            float d = Mathf.Sqrt(dx * dx + dy * dy);
                            float angle = Mathf.Atan2(dy, dx);
                            float spike = Mathf.Abs(Mathf.Sin(angle * 6f)) * 8f;
                            float r = (size * 0.36f) + spike;
                            float alpha = Mathf.Clamp01(r - d);
                            tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                        }
                    }
                    tex.Apply();
                    _spikeBall = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
                }
                return _spikeBall;
            }
        }

        public static Sprite Glow
        {
            get
            {
                if (_glow == null) _glow = Resources.Load<Sprite>("Sprites/Glow");
                if (_glow == null)
                {
                    int size = 64;
                    var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                    float r = size * 0.5f;
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                        {
                            float dx = x - r + 0.5f;
                            float dy = y - r + 0.5f;
                            float t = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy) / r);
                            tex.SetPixel(x, y, new Color(1f, 1f, 1f, t * t));
                        }
                    }
                    tex.Apply();
                    _glow = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
                }
                return _glow;
            }
        }

        public static Sprite GlassPanel
        {
            get
            {
                if (_glassPanel == null)
                    _glassPanel = CreateRoundedGlassSprite(128, 128, 22, 0.62f, 0.38f, 0.25f);
                return _glassPanel;
            }
        }

        public static Sprite GlassButton
        {
            get
            {
                if (_glassButton == null)
                    _glassButton = CreateRoundedGlassSprite(96, 64, 16, 0.78f, 0.45f, 0.32f);
                return _glassButton;
            }
        }

        public static Sprite GlassShadow
        {
            get
            {
                if (_glassShadow == null)
                {
                    int w = 96, h = 96, r = 24;
                    var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                    for (int y = 0; y < h; y++)
                    {
                        for (int x = 0; x < w; x++)
                        {
                            float d = RoundedBoxSDF(x + 0.5f - w * 0.5f, y + 0.5f - h * 0.5f, w * 0.5f - 14f, h * 0.5f - 14f, r);
                            float a = Mathf.Clamp01(1f - Mathf.Clamp01(d / 14f));
                            tex.SetPixel(x, y, new Color(0f, 0f, 0f, a * a * 0.55f));
                        }
                    }
                    tex.Apply();
                    _glassShadow = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(28, 28, 28, 28));
                }
                return _glassShadow;
            }
        }

        public static Sprite GradientSky
        {
            get
            {
                if (_gradientSky == null) _gradientSky = Resources.Load<Sprite>("Sprites/GradientSky");
                if (_gradientSky == null)
                {
                    int h = 128;
                    var tex = new Texture2D(4, h, TextureFormat.RGBA32, false);
                    tex.wrapMode = TextureWrapMode.Clamp;
                    Color bot = new Color(0.10f, 0.19f, 0.27f, 1f); // misty teal-slate horizon
                    Color mid = new Color(0.06f, 0.11f, 0.19f, 1f); // deep twilight blue
                    Color top = new Color(0.03f, 0.05f, 0.11f, 1f); // deep indigo zenith
                    for (int y = 0; y < h; y++)
                    {
                        float t = (float)y / (h - 1);
                        Color c = t < 0.45f
                            ? Color.Lerp(bot, mid, t / 0.45f)
                            : Color.Lerp(mid, top, (t - 0.45f) / 0.55f);
                        for (int x = 0; x < 4; x++) tex.SetPixel(x, y, c);
                    }
                    tex.Apply();
                    _gradientSky = Sprite.Create(tex, new Rect(0, 0, 4, h), new Vector2(0.5f, 0.5f), 16f);
                }
                return _gradientSky;
            }
        }

        public static Sprite RedToGreenGradient
        {
            get
            {
                if (_redToGreenGradient == null) _redToGreenGradient = Resources.Load<Sprite>("Sprites/RedToGreenGradient");
                if (_redToGreenGradient == null)
                {
                    int w = 128, h = 8;
                    var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                    tex.wrapMode = TextureWrapMode.Clamp;
                    Color red = new Color(0.898f, 0.224f, 0.208f, 1f);    // #E53935
                    Color yellow = new Color(0.992f, 0.847f, 0.208f, 1f); // #FDD835
                    Color green = new Color(0.263f, 0.627f, 0.278f, 1f);  // #43A047
                    for (int x = 0; x < w; x++)
                    {
                        float t = (float)x / (w - 1);
                        Color c = t < 0.5f
                            ? Color.Lerp(red, yellow, t * 2f)
                            : Color.Lerp(yellow, green, (t - 0.5f) * 2f);
                        for (int y = 0; y < h; y++) tex.SetPixel(x, y, c);
                    }
                    tex.Apply();
                    _redToGreenGradient = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
                }
                return _redToGreenGradient;
            }
        }

        public static Texture2D RainbowStripTex
        {
            get
            {
                if (_rainbowStripTex == null)
                {
                    int w = 256, h = 2;
                    _rainbowStripTex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                    _rainbowStripTex.wrapMode = TextureWrapMode.Repeat;
                    for (int x = 0; x < w; x++)
                    {
                        Color c = Color.HSVToRGB((float)x / w, 0.85f, 1f);
                        for (int y = 0; y < h; y++) _rainbowStripTex.SetPixel(x, y, c);
                    }
                    _rainbowStripTex.Apply();
                }
                return _rainbowStripTex;
            }
        }

        private static Sprite CreateRoundedGlassSprite(int w, int h, int radius, float topAlpha, float botAlpha, float borderAlpha)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float hw = w * 0.5f - 1f;
            float hh = h * 0.5f - 1f;
            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / (h - 1);
                for (int x = 0; x < w; x++)
                {
                    float d = RoundedBoxSDF(x + 0.5f - w * 0.5f, y + 0.5f - h * 0.5f, hw, hh, radius);
                    float mask = Mathf.Clamp01(0.5f - d);
                    if (mask <= 0.001f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    // Aero vertical sheen + specular top half
                    float bodyA = Mathf.Lerp(botAlpha, topAlpha, ny);
                    float gloss = ny > 0.52f ? Mathf.Lerp(0.06f, 0.24f, (ny - 0.52f) / 0.48f) : 0f;
                    float border = (d > -2.2f && d <= 0.5f) ? 1f : 0f;
                    float topRim = (border > 0f && ny > 0.65f) ? 0.55f : border * borderAlpha;

                    float rgb = Mathf.Clamp01(0.75f + gloss + topRim * 0.4f);
                    float finalA = Mathf.Clamp01(Mathf.Max(bodyA + gloss * 0.35f, topRim)) * mask;
                    tex.SetPixel(x, y, new Color(rgb, rgb, Mathf.Min(1f, rgb + 0.04f), finalA));
                }
            }
            tex.Apply();
            int b = radius + 2;
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
        }

        private static float RoundedBoxSDF(float px, float py, float bx, float by, float r)
        {
            float qx = Mathf.Abs(px) - bx + r;
            float qy = Mathf.Abs(py) - by + r;
            float outD = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
            float inD = Mathf.Min(Mathf.Max(qx, qy), 0f);
            return outD + inD - r;
        }
    }
}
