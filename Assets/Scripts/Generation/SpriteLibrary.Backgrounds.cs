using UnityEngine;

/// <summary>
/// Fondos en capas para el parallax: cielo, lejos, medio y cerca, con una variante por zona.
/// Las capas se dibujan con WrapX para repetirse sin costuras.
/// </summary>
public static partial class SpriteLibrary
{
    private const int BgW = 1024;

    public static Sprite Sky(int zone) => One("sky" + zone, () => BuildSky(zone));
    public static Sprite Sun => One("sun", BuildSun);
    public static Sprite Moon => One("moon", BuildMoon);
    public static Sprite Clouds => One("clouds", BuildClouds);
    public static Sprite FarLayer(int zone) => One("far" + zone, () => BuildFar(zone));
    public static Sprite MidLayer(int zone) => One("mid" + zone, () => BuildMid(zone));
    public static Sprite NearLayer(int zone) => One("near" + zone, () => BuildNear(zone));
    public static Sprite LightShaft => One("shaft", BuildLightShaft);
    public static Sprite Vignette => One("vignette", BuildVignette);

    private static Sprite BuildSky(int zone)
    {
        Color32[] stops = zone == 0
            ? new[] { K(255, 232, 184), K(214, 240, 222), K(158, 218, 246), K(112, 180, 242), K(82, 140, 224) }
            : zone == 1
                ? new[] { K(214, 134, 164), K(150, 96, 162), K(104, 74, 146), K(68, 52, 118), K(40, 34, 86) }
                : new[] { K(112, 150, 108), K(62, 98, 102), K(40, 62, 92), K(28, 40, 72), K(18, 24, 50) };
        var c = new PixelCanvas(64, 384);
        for (int y = 0; y < 384; y++)
        {
            float t = Mathf.Clamp01((y - 60) / 300f) * (stops.Length - 1);
            int i = Mathf.Min((int)t, stops.Length - 2);
            float f = t - i;
            for (int x = 0; x < 64; x++)
            {
                // bandas con tramado, para un cielo "pixel" sin degradado liso
                float q = Mathf.Floor(f * 4f + PixelCanvas.Dither(x, y)) / 4f;
                c.Set(x, y, Mix(stops[i], stops[i + 1], Mathf.Clamp01(q)));
            }
        }
        return c.ToSprite(32f, Center);
    }

    private static Sprite BuildSun()
    {
        var c = new PixelCanvas(96, 96);
        c.Circle(48, 48, 47f, K(255, 244, 196, 34));
        c.Circle(48, 48, 36f, K(255, 242, 180, 66));
        c.Circle(48, 48, 26f, K(255, 240, 170, 140));
        c.Circle(48, 48, 20f, K(255, 246, 196));
        c.Circle(46, 50, 15f, K(255, 253, 230));
        return c.ToSprite(32f, Center);
    }

    private static Sprite BuildMoon()
    {
        var c = new PixelCanvas(96, 96);
        c.Circle(48, 48, 46f, K(220, 190, 255, 24));
        c.Circle(48, 48, 34f, K(226, 200, 255, 50));
        c.Ball(48, 48, 22f, 22f, new[] { K(168, 142, 200), K(198, 176, 224), K(226, 210, 240), K(244, 234, 252), K(255, 250, 255) }, 0.15f);
        c.Circle(41, 53, 4.5f, K(206, 186, 230));
        c.Circle(56, 43, 6f, K(206, 186, 230));
        c.Circle(47, 36, 2.5f, K(206, 186, 230));
        return c.ToSprite(32f, Center);
    }

    private static Sprite BuildClouds()
    {
        var c = new PixelCanvas(BgW, 128) { WrapX = true };
        var spots = new[] { new Vector3(90, 70, 1.3f), new Vector3(280, 40, 0.8f), new Vector3(430, 86, 1.0f), new Vector3(610, 52, 1.5f), new Vector3(820, 80, 0.9f), new Vector3(940, 40, 1.1f) };
        Color32 shade = K(196, 220, 248, 225), main = K(240, 248, 255, 240), top = K(255, 255, 255, 250);
        foreach (var s in spots)
        {
            float k = s.z;
            void Blob(float ox, float oy, float rx, float ry, Color32 col) => c.Ellipse(s.x + ox * k, s.y + oy * k, rx * k, ry * k, col);
            Blob(0, 0, 34, 10, shade); Blob(-24, 2, 18, 11, shade); Blob(6, 9, 22, 17, shade); Blob(28, 3, 18, 12, shade);
            Blob(-24, 5, 17, 10, main); Blob(6, 12, 21, 16, main); Blob(28, 6, 17, 11, main); Blob(0, 3, 32, 9, main);
            Blob(3, 17, 13, 9, top); Blob(-25, 8, 9, 6, top); Blob(28, 9, 9, 6, top);
        }
        return c.ToSprite(32f, Bottom);
    }

    /// <summary>Onda que se repite exactamente en el ancho del fondo.</summary>
    private static float Wave(int x, int cycles, float phase) => Mathf.Sin(x / (float)BgW * Mathf.PI * 2f * cycles + phase);

    private static Sprite BuildFar(int zone)
    {
        var c = new PixelCanvas(BgW, zone < 2 ? 320 : 480) { WrapX = true };
        if (zone < 2)
        {
            Color32 low = zone == 0 ? K(166, 208, 222) : K(150, 100, 158);
            Color32 high = zone == 0 ? K(126, 164, 214) : K(82, 62, 128);
            Color32 cap = zone == 0 ? K(240, 250, 255) : K(188, 140, 204);
            for (int x = 0; x < BgW; x++)
            {
                float m = 0.6f * (1f - Mathf.Abs(Wave(x, 3, 0.4f))) + 0.4f * (1f - Mathf.Abs(Wave(x, 5, 1.9f)));
                float jag = zone == 1 ? (1f - Mathf.Abs(Wave(x, 23, 0.6f))) * 22f : Wave(x, 37, 1f) * 2f;
                int h = 100 + (int)(m * 140f + jag);
                bool lit = (0.6f * (1f - Mathf.Abs(Wave(x + 6, 3, 0.4f))) + 0.4f * (1f - Mathf.Abs(Wave(x + 6, 5, 1.9f)))) > m;
                for (int y = 0; y < h; y++)
                {
                    var col = PixelCanvas.Dither(x, y) < (y - 90) / 170f ? high : low;
                    if (lit) col = Mix(col, cap, 0.16f);
                    int snowLine = h - 16 - (int)(Wave(x, 41, 2f) * 6f);
                    if (y > snowLine && h > 186) col = lit ? cap : Mix(cap, high, 0.35f);
                    c.Set(x, y, col);
                }
            }
        }
        else
        {
            var far = K(40, 70, 86);
            var lit = K(54, 90, 96);
            var rnd = new System.Random(31);
            for (int i = 0; i < 11; i++)
            {
                float x = i * 94 + rnd.Next(30);
                float w = 26 + rnd.Next(30);
                float lean = rnd.Next(-26, 27);
                c.Stroke(new Vector2(x, 0), new Vector2(x + lean, 490), w, w * 0.6f, far);
                c.Stroke(new Vector2(x - w * 0.3f, 0), new Vector2(x + lean - w * 0.2f, 490), 3f, 2f, lit);
                c.Stroke(new Vector2(x + lean * 0.6f, 190), new Vector2(x + lean * 0.6f + (i % 2 == 0 ? 60 : -60), 270), w * 0.35f, 3f, far);
            }
            for (int x = 0; x < BgW; x++)
            {
                int h = 90 + (int)(Wave(x, 7, 1f) * 14f + Wave(x, 19, 3f) * 6f);
                for (int y = 0; y < h; y++) c.Set(x, y, far);
            }
        }
        return c.ToSprite(32f, Bottom);
    }

    private static Sprite BuildMid(int zone)
    {
        var c = new PixelCanvas(BgW, 288) { WrapX = true };
        var rnd = new System.Random(100 + zone);
        if (zone == 0)
        {
            Color32 dark = K(72, 148, 146), light = K(100, 176, 158);
            for (int i = 0; i < 40; i++)
            {
                float x = i * 25.6f + rnd.Next(14);
                float h = 66 + rnd.Next(80);
                float w = 17 + rnd.Next(10);
                for (int t = 0; t < 4; t++)
                {
                    float by = 60 + t * h * 0.2f, half = w * (1f - t * 0.19f);
                    c.Polygon(new[] { new Vector2(x - half, by), new Vector2(x, by + h * 0.45f), new Vector2(x, by - 3) }, light);
                    c.Polygon(new[] { new Vector2(x + half, by), new Vector2(x, by + h * 0.45f), new Vector2(x, by - 3) }, dark);
                }
            }
            for (int x = 0; x < BgW; x++)
            {
                int h = 74 + (int)(Wave(x, 9, 0f) * 8f + Wave(x, 23, 2f) * 4f);
                for (int y = 0; y < h; y++) c.Set(x, y, dark);
            }
        }
        else
        {
            Color32 dark = zone == 1 ? K(70, 46, 108) : K(28, 56, 70);
            Color32 light = zone == 1 ? K(104, 68, 140) : K(44, 80, 82);
            for (int i = 0; i < 15; i++)
            {
                float x = i * 68f + rnd.Next(34);
                float h = 130 + rnd.Next(110);
                float lean = rnd.Next(-22, 23);
                var top = new Vector2(x + lean, h);
                c.Stroke(new Vector2(x, 0), top, 13f, 3f, dark);
                for (int b = 0; b < 3; b++)
                {
                    var from = Vector2.Lerp(new Vector2(x, 0), top, 0.45f + b * 0.17f);
                    var to = from + new Vector2((b % 2 == 0 ? 1 : -1) * (22 + rnd.Next(24)), 20 + rnd.Next(26));
                    c.Stroke(from, to, 6f, 1f, dark);
                    c.Stroke(Vector2.Lerp(from, to, 0.6f), Vector2.Lerp(from, to, 0.6f) + new Vector2(0, 18), 3f, 1f, dark);
                    if (zone == 2) for (int d = 0; d < 26 + rnd.Next(30); d++) c.Set((int)to.x, (int)to.y - d, light);
                }
            }
            for (int x = 0; x < BgW; x++)
            {
                int h = 70 + (int)(Wave(x, 8, 1f) * 10f + Wave(x, 27, 2f) * 4f);
                for (int y = 0; y < h; y++) c.Set(x, y, y > h - 3 ? light : dark);
            }
        }
        return c.ToSprite(32f, Bottom);
    }

    private static Sprite BuildNear(int zone)
    {
        var c = new PixelCanvas(BgW, 240) { WrapX = true };
        var rnd = new System.Random(200 + zone);
        if (zone == 0)
        {
            Color32[] leaf = { K(40, 108, 108), K(50, 128, 108), K(66, 148, 110), K(88, 170, 112) };
            var trunk = K(64, 92, 100);
            for (int i = 0; i < 11; i++)
            {
                float x = i * 93f + rnd.Next(40);
                float h = 96 + rnd.Next(56);
                c.Stroke(new Vector2(x, 0), new Vector2(x + rnd.Next(-8, 9), h), 11f, 7f, trunk);
                c.Ball(x, h + 6, 34, 27, leaf);
                c.Ball(x - 25, h - 8, 23, 19, leaf, -0.05f);
                c.Ball(x + 26, h - 6, 24, 20, leaf, -0.05f);
                c.Ball(x + 4, h + 26, 21, 17, leaf, 0.08f);
            }
            for (int i = 0; i < 46; i++) c.Ball(i * 22.3f, 44 + rnd.Next(10), 18 + rnd.Next(10), 15 + rnd.Next(8), leaf, -0.08f);
            for (int x = 0; x < BgW; x++)
                for (int y = 0; y < 46; y++) c.Set(x, y, leaf[1]);
        }
        else
        {
            Color32 dark = zone == 1 ? K(48, 32, 80) : K(18, 38, 52);
            Color32 mid = zone == 1 ? K(72, 46, 104) : K(28, 56, 64);
            Color32 glow = zone == 1 ? K(226, 140, 250) : K(176, 236, 120);
            for (int i = 0; i < 9; i++)
            {
                float x = i * 114f + rnd.Next(50);
                if (zone == 1)
                {
                    float h = 90 + rnd.Next(90);
                    c.Stroke(new Vector2(x, 0), new Vector2(x + rnd.Next(-14, 15), h), 18f, 8f, dark);
                    c.Stroke(new Vector2(x, h * 0.6f), new Vector2(x + 30, h * 0.6f + 34), 7f, 2f, dark);
                    c.Stroke(new Vector2(x, h * 0.75f), new Vector2(x - 26, h * 0.75f + 26), 6f, 2f, dark);
                }
                else
                {
                    // raíces gigantes en arco
                    Vector2 prev = new Vector2(x - 55, 0);
                    for (int s = 1; s <= 10; s++)
                    {
                        float t = s / 10f;
                        var p = new Vector2(x - 55 + t * 120f, Mathf.Sin(t * Mathf.PI) * (70 + i % 3 * 24));
                        c.Stroke(prev, p, 17f, 15f, dark);
                        c.Stroke(prev + new Vector2(0, 5), p + new Vector2(0, 5), 2f, 2f, mid);
                        prev = p;
                    }
                }
            }
            for (int x = 0; x < BgW; x++)
            {
                int h = 46 + (int)(Wave(x, 11, 0.5f) * 8f + Wave(x, 31, 2f) * 4f);
                for (int y = 0; y < h; y++) c.Set(x, y, y > h - 3 ? mid : dark);
            }
            for (int i = 0; i < 70; i++)
            {
                int x = rnd.Next(BgW), y = 36 + rnd.Next(34);
                c.Stroke(new Vector2(x, y - 8), new Vector2(x, y), 1f, 1f, mid);
                c.Rect(x - 2, y, 5, 2, Mix(mid, glow, 0.7f));
                c.Rect(x - 1, y + 2, 3, 1, glow);
            }
        }
        return c.ToSprite(32f, Bottom);
    }

    private static Sprite BuildLightShaft()
    {
        var c = new PixelCanvas(96, 256);
        for (int y = 0; y < 256; y++)
        {
            float t = y / 255f;
            for (int x = 0; x < 96; x++)
            {
                float u = (x - (8 + t * 48)) / 32f;
                if (u < 0f || u > 1f) continue;
                float a = Mathf.Sin(u * Mathf.PI) * t * 4f;
                int step = Mathf.FloorToInt(a + PixelCanvas.Dither(x, y));
                if (step > 0) c.Set(x, y, K(255, 250, 210, step * 9));
            }
        }
        return c.ToSprite(32f, Center);
    }

    private static Sprite BuildVignette()
    {
        var c = new PixelCanvas(160, 90);
        for (int y = 0; y < 90; y++)
        {
            for (int x = 0; x < 160; x++)
            {
                float dx = (x - 79.5f) / 80f, dy = (y - 44.5f) / 45f;
                float d = Mathf.Clamp01((dx * dx + dy * dy - 0.55f) / 1.1f);
                if (d > 0f) c.Set(x, y, K(14, 10, 34, (int)(d * 150f)));
            }
        }
        var tex = c.ToTexture();
        tex.filterMode = FilterMode.Bilinear;
        var s = Sprite.Create(tex, new Rect(0, 0, 160, 90), Center, 8f, 0, SpriteMeshType.FullRect);
        s.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return s;
    }
}
