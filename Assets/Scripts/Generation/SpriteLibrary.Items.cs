using UnityEngine;

/// <summary>Objetos del juego (coleccionables, obstáculos, meta) e iconos de la interfaz.</summary>
public static partial class SpriteLibrary
{
    public static Sprite[] DewDrop => Frames("drop", 4, BuildDrop);
    public static Sprite Strawberry => One("strawberry", BuildStrawberry);
    public static Sprite LifeBerry => One("lifeBerry", BuildLifeBerry);
    public static Sprite Heart => One("heart", () => BuildHeart(true));
    public static Sprite HeartEmpty => One("heartEmpty", () => BuildHeart(false));
    public static Sprite[] BounceShroom => Frames("bounce", 2, BuildBounceShroom);
    public static Sprite Thorns => One("thorns", BuildThorns);
    public static Sprite[] Water => Frames("water", 8, BuildWater);
    public static Sprite Sign => One("sign", BuildSign);
    public static Sprite Bubble => One("bubble", BuildBubble);
    public static Sprite[] MotherTree => Frames("mtree", 2, f => BuildMotherTree(f == 1));

    public static Sprite Shadow => One("shadow", () =>
    {
        var c = new PixelCanvas(32, 10);
        c.Ellipse(16, 5, 15.6f, 4.6f, K(12, 8, 34, 90));
        c.Ellipse(16, 5, 11f, 3f, K(12, 8, 34, 150));
        return c.ToSprite(32f, Center);
    });

    /// <summary>Cuadradito blanco de 2x2 para partículas.</summary>
    public static Sprite Pixel => One("pixel", () => { var c = new PixelCanvas(2, 2); c.Rect(0, 0, 2, 2, White); return c.ToSprite(32f, Center); });

    /// <summary>Resplandor suave circular (se tiñe con el color que haga falta).</summary>
    public static Sprite Glow => One("glow", () =>
    {
        var c = new PixelCanvas(48, 48);
        for (int y = 0; y < 48; y++)
        {
            for (int x = 0; x < 48; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(24, 24)) / 24f;
                if (d >= 1f) continue;
                float a = (1f - d) * (1f - d);
                c.Set(x, y, K(255, 255, 255, Mathf.RoundToInt(a * 200f)));
            }
        }
        var glow = c.ToSprite(32f, Center);
        glow.texture.filterMode = FilterMode.Bilinear;
        return glow;
    });

    private static Sprite BuildDrop(int f)
    {
        var c = new PixelCanvas(18, 24);
        Color32[] water = { K(26, 70, 170), K(38, 122, 222), K(70, 178, 250), K(138, 220, 255), K(222, 250, 255) };
        c.Ball(9f, 8.5f, 7.2f, 7.2f, water);
        c.Polygon(new[] { new Vector2(2.3f, 11), new Vector2(15.7f, 11), new Vector2(9, 23) },
            (x, y) => PixelCanvas.Pick(water, x < 8 ? 0.72f : (x < 11 ? 0.52f : 0.3f), x, y));
        // destello que recorre la gota
        int gy = 5 + f * 3;
        c.Rect(5, 9, 2, 3, White);
        c.Set(6, 13, White);
        if (f < 3) { c.Set(11, gy, K(222, 250, 255)); c.Set(12, gy + 1, K(222, 250, 255)); }
        c.Outline(K(20, 40, 110));
        return c.ToSprite(32f, Center);
    }

    private static Sprite BuildStrawberry()
    {
        var c = new PixelCanvas(30, 34);
        Color32[] red = { K(110, 14, 62), K(170, 22, 66), K(230, 46, 72), K(255, 94, 86), K(255, 170, 130) };
        c.Ball(15f, 17f, 12.5f, 10.5f, red);
        c.Polygon(new[] { new Vector2(2.6f, 16), new Vector2(27.4f, 16), new Vector2(17, 2), new Vector2(13, 2) },
            (x, y) => PixelCanvas.Pick(red, PixelCanvas.Light((x - 15f) / 13f, (y - 16f) / 16f, 0.6f), x, y));
        foreach (var p in new[] { new Vector2Int(9, 17), new Vector2Int(16, 19), new Vector2Int(22, 16), new Vector2Int(12, 11), new Vector2Int(19, 10), new Vector2Int(15, 5), new Vector2Int(7, 21), new Vector2Int(23, 22) })
        {
            c.Rect(p.x, p.y, 1, 2, K(255, 232, 130));
            c.Set(p.x + 1, p.y, K(150, 30, 60));
        }
        c.Rect(7, 23, 3, 2, K(255, 214, 190));
        Color32 leaf = K(92, 206, 86), leafD = K(38, 134, 76);
        c.Polygon(new[] { new Vector2(15, 27), new Vector2(3, 29), new Vector2(9, 23), new Vector2(13, 25) }, leaf);
        c.Polygon(new[] { new Vector2(15, 27), new Vector2(27, 29), new Vector2(21, 23), new Vector2(17, 25) }, leafD);
        c.Polygon(new[] { new Vector2(12, 25), new Vector2(15, 21), new Vector2(18, 25), new Vector2(15, 29) }, leaf);
        c.Stroke(new Vector2(15, 27), new Vector2(17, 32), 2f, 2f, leafD);
        c.Outline(K(66, 10, 48));
        return c.ToSprite(32f, Center);
    }

    private static Sprite BuildLifeBerry()
    {
        var c = new PixelCanvas(28, 30);
        Color32[] pink = { K(118, 22, 98), K(184, 40, 122), K(236, 76, 146), K(255, 132, 176), K(255, 206, 222) };
        c.Ball(9f, 17f, 7.8f, 7.8f, pink);
        c.Ball(19f, 17f, 7.8f, 7.8f, pink);
        c.Polygon(new[] { new Vector2(1.6f, 15), new Vector2(26.4f, 15), new Vector2(14, 2) },
            (x, y) => PixelCanvas.Pick(pink, x < 13 ? 0.6f : 0.4f, x, y));
        c.Rect(5, 19, 3, 3, White);
        c.Rect(12, 11, 4, 2, White); c.Rect(13, 10, 2, 4, White); // cruz de curación
        Color32 leaf = K(110, 220, 96);
        c.Stroke(new Vector2(14, 22), new Vector2(14, 28), 2f, 2f, K(46, 130, 70));
        c.Polygon(new[] { new Vector2(15, 25), new Vector2(23, 29), new Vector2(20, 23) }, leaf);
        c.Outline(K(72, 12, 66));
        return c.ToSprite(32f, Center);
    }

    private static Sprite BuildHeart(bool full)
    {
        var c = new PixelCanvas(19, 18);
        Color32[] ramp = full
            ? new[] { K(120, 16, 66), K(178, 28, 72), K(236, 56, 86), K(255, 116, 116), K(255, 196, 176) }
            : new[] { K(34, 28, 52), K(46, 38, 68), K(62, 52, 88), K(78, 66, 108), K(98, 86, 130) };
        c.Ball(5.8f, 11.5f, 5f, 5f, ramp);
        c.Ball(13.2f, 11.5f, 5f, 5f, ramp);
        c.Polygon(new[] { new Vector2(1f, 10.4f), new Vector2(18f, 10.4f), new Vector2(9.5f, 1f) },
            (x, y) => PixelCanvas.Pick(ramp, x < 9 ? 0.55f : 0.35f, x, y));
        if (full) { c.Rect(4, 13, 2, 2, White); c.Set(3, 12, White); }
        c.Outline(Ink);
        return c.ToSprite(32f, Center);
    }

    private static Sprite BuildBounceShroom(int f)
    {
        var c = new PixelCanvas(44, 30);
        Color32[] cap = { K(20, 74, 122), K(26, 126, 160), K(44, 182, 182), K(108, 228, 196), K(196, 255, 222) };
        int capY = f == 0 ? 15 : 9;
        int capH = f == 0 ? 13 : 10;
        c.Ball(22f, capY * 0.5f, 7.5f, capY * 0.75f, Stem, 0f);
        for (int y = capY - 3; y < 30; y++)
        {
            for (int x = 0; x < 44; x++)
            {
                float dx = (x + 0.5f - 22f) / (f == 0 ? 19f : 21f), dy = (y + 0.5f - capY) / capH;
                float d = dx * dx + dy * dy;
                if (d > 1f || dy < -0.22f) continue;
                c.Set(x, y, PixelCanvas.Pick(cap, PixelCanvas.Light(dx, dy, Mathf.Sqrt(1f - d)), x, y));
            }
        }
        // flecha que invita a saltar
        var mark = K(236, 255, 244);
        c.Polygon(new[] { new Vector2(16, capY + 4), new Vector2(22, capY + 9), new Vector2(28, capY + 4), new Vector2(25, capY + 4), new Vector2(22, capY + 6), new Vector2(19, capY + 4) }, mark);
        c.Ellipse(9f, capY + 2f, 2.4f, 1.8f, mark);
        c.Ellipse(35f, capY + 2f, 2.4f, 1.8f, mark);
        c.Outline(Ink);
        return c.ToSprite(32f, Bottom);
    }

    private static Sprite BuildThorns()
    {
        var c = new PixelCanvas(32, 22);
        Color32 vine = K(74, 34, 90), vineL = K(128, 62, 140), tip = K(244, 150, 236);
        c.Stroke(new Vector2(-2, 4), new Vector2(10, 9), 6f, 6f, vine);
        c.Stroke(new Vector2(10, 9), new Vector2(22, 3), 6f, 6f, vine);
        c.Stroke(new Vector2(22, 3), new Vector2(34, 6), 6f, 6f, vine);
        c.Stroke(new Vector2(0, 2), new Vector2(32, 2), 4f, 4f, K(54, 24, 70));
        foreach (var s in new[] { new Vector3(4, 4, 15), new Vector3(10, 9, 21), new Vector3(16, 5, 14), new Vector3(23, 3, 20), new Vector3(28, 5, 16) })
        {
            c.Polygon(new[] { new Vector2(s.x - 3.2f, s.y), new Vector2(s.x + 3.2f, s.y), new Vector2(s.x + 0.6f, s.z) }, vineL);
            c.Polygon(new[] { new Vector2(s.x, s.y), new Vector2(s.x + 3.2f, s.y), new Vector2(s.x + 0.6f, s.z) }, vine);
            c.Set((int)s.x, (int)s.z - 1, tip);
            c.Set((int)s.x, (int)s.z - 2, tip);
        }
        c.Outline(Ink);
        return c.ToSprite(32f, Bottom);
    }

    private static Sprite BuildWater(int f)
    {
        var c = new PixelCanvas(64, 96);
        for (int x = 0; x < 64; x++)
        {
            float a = (x / 64f + f / 8f) * Mathf.PI * 2f;
            int surface = 90 + Mathf.RoundToInt(Mathf.Sin(a) * 2f + Mathf.Sin(a * 2f + 1f));
            for (int y = 0; y <= surface; y++)
            {
                float depth = (surface - y) / 70f;
                var col = Mix(K(66, 196, 214, 215), K(22, 46, 104, 250), Mathf.Clamp01(depth + (PixelCanvas.Dither(x, y) - 0.5f) * 0.12f));
                if (surface - y < 2) col = K(212, 252, 255, 235);
                else if (surface - y < 4) col = K(120, 224, 232, 225);
                c.Set(x, y, col);
            }
        }
        // reflejos
        for (int i = 0; i < 7; i++)
        {
            int x = (int)(Hash(i, 41) * 64), y = 40 + (int)(Hash(i, 43) * 42);
            int len = 3 + (int)(Hash(i, 47) * 6);
            for (int k = 0; k < len; k++) c.Set((x + k + f * 2) % 64, y, K(150, 230, 240, 200));
        }
        return c.ToSprite(32f, new Vector2(0.5f, 1f));
    }

    private static Sprite BuildSign()
    {
        var c = new PixelCanvas(30, 32);
        Color32 wood = K(186, 128, 76), woodL = K(224, 170, 104), woodD = K(124, 80, 54);
        c.Rect(13, 0, 4, 16, woodD);
        c.Rect(13, 0, 2, 16, wood);
        c.Rect(2, 13, 26, 16, wood);
        c.Rect(2, 27, 26, 2, woodL);
        c.Rect(2, 13, 26, 2, woodD);
        c.Rect(2, 20, 26, 1, woodD);
        var ink = K(84, 50, 40);
        c.Rect(13, 19, 4, 6, ink); c.Rect(13, 16, 4, 2, ink); // signo de exclamación
        c.Set(4, 25, woodD); c.Set(25, 25, woodD); c.Set(4, 16, woodD); c.Set(25, 16, woodD);
        c.Outline(Ink);
        return c.ToSprite(32f, Bottom);
    }

    /// <summary>Marco del globo de diálogo (con bordes para estirarlo sin deformar).</summary>
    private static Sprite BuildBubble()
    {
        var c = new PixelCanvas(12, 12);
        var line = K(250, 232, 190);
        c.Rect(1, 0, 10, 12, line);
        c.Rect(0, 1, 12, 10, line);
        c.Rect(1, 1, 10, 10, K(34, 28, 58, 238));
        c.Rect(1, 1, 10, 1, K(22, 18, 40, 238));
        var tex = c.ToTexture();
        var s = Sprite.Create(tex, new Rect(0, 0, 12, 12), Center, 32f, 0, SpriteMeshType.FullRect, new Vector4(4, 4, 4, 4));
        s.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return s;
    }

    /// <summary>Enredadera ondulada que trepa de un punto a otro.</summary>
    private static void Vine(PixelCanvas c, Vector2 from, Vector2 to, float width, float wave, Color32 color)
    {
        var side = new Vector2(-(to.y - from.y), to.x - from.x).normalized;
        Vector2 prev = from;
        for (int i = 1; i <= 16; i++)
        {
            float t = i / 16f;
            var p = Vector2.Lerp(from, to, t) + side * Mathf.Sin(t * Mathf.PI * 4f) * wave;
            c.Stroke(prev, p, Mathf.Lerp(width, 1f, t), Mathf.Lerp(width, 1f, t), color);
            if (i % 3 == 0) c.Circle(p.x + side.x * 3f, p.y + side.y * 3f, 1.8f, K(214, 130, 240));
            prev = p;
        }
    }

    private static Sprite BuildMotherTree(bool alive)
    {
        const int W = 224, H = 240;
        var c = new PixelCanvas(W, H);
        Color32[] bark = alive
            ? new[] { K(54, 30, 44), K(90, 52, 50), K(130, 82, 58), K(170, 116, 72), K(208, 156, 92) }
            : new[] { K(38, 34, 48), K(58, 52, 62), K(82, 74, 80), K(106, 98, 100), K(132, 124, 122) };
        Color32[] leaf = alive
            ? new[] { K(22, 86, 82), K(34, 128, 88), K(64, 174, 92), K(122, 214, 98), K(196, 244, 124) }
            : new[] { K(38, 38, 58), K(56, 56, 72), K(78, 78, 86), K(100, 98, 96), K(126, 120, 108) };

        // ramas
        foreach (var b in new[] { new Vector4(112, 90, 40, 168), new Vector4(112, 100, 188, 162), new Vector4(112, 110, 76, 200), new Vector4(112, 110, 150, 204), new Vector4(112, 90, 22, 130), new Vector4(112, 90, 204, 126) })
            c.Stroke(new Vector2(b.x, b.y), new Vector2(b.z, b.w), 20f, 6f, bark[1]);

        // copa: muchos racimos de hojas
        var rnd = new System.Random(alive ? 5 : 9);
        int clusters = alive ? 95 : 46;
        for (int i = 0; i < clusters; i++)
        {
            float a = (float)rnd.NextDouble() * Mathf.PI * 2f, r = Mathf.Sqrt((float)rnd.NextDouble());
            float x = 112 + Mathf.Cos(a) * r * 88f, y = 170 + Mathf.Sin(a) * r * 48f;
            float size = alive ? 14f + (float)rnd.NextDouble() * 9f : 6f + (float)rnd.NextDouble() * 6f;
            float bias = (y - 170f) / 200f - 0.04f;
            if (alive) c.Ball(x, y, size, size * 0.82f, leaf, bias);
            else Clump(c, x, y, size, leaf, bias, rnd);
        }

        // tronco con raíces
        for (int y = 0; y < 130; y++)
        {
            float t = y / 130f;
            float half = 27f + 34f * Mathf.Pow(Mathf.Clamp01(1f - t * 3f), 2f) + 8f * Mathf.Clamp01((t - 0.75f) * 4f);
            for (int x = (int)(112 - half); x <= (int)(112 + half); x++)
            {
                float nx = (x - 112) / half;
                float light = PixelCanvas.Light(nx, 0f, Mathf.Sqrt(Mathf.Max(0f, 1f - nx * nx)));
                float grain = Mathf.Sin(x * 0.55f + Mathf.Sin(y * 0.09f) * 3f);
                if (grain > 0.75f) light -= 0.22f;
                c.Set(x, y, PixelCanvas.Pick(bark, light, x, y));
            }
        }
        foreach (var root in new[] { new Vector2(30, 0), new Vector2(62, 0), new Vector2(170, 0), new Vector2(196, 0) })
            c.Stroke(new Vector2(root.x < 112 ? 92 : 132, 34), root + new Vector2(0, 3), 18f, 5f, bark[2]);

        // cara del árbol
        var face = K(46, 24, 40);
        if (alive)
        {
            foreach (int ex in new[] { 97, 127 })
            {
                c.Stroke(new Vector2(ex - 7, 86), new Vector2(ex, 91), 3f, 3f, face);
                c.Stroke(new Vector2(ex, 91), new Vector2(ex + 7, 86), 3f, 3f, face);
                c.Ellipse(ex, 76, 5f, 3f, K(255, 150, 130));
            }
            c.Stroke(new Vector2(102, 72), new Vector2(112, 67), 3f, 3f, face);
            c.Stroke(new Vector2(112, 67), new Vector2(122, 72), 3f, 3f, face);
        }
        else
        {
            foreach (int ex in new[] { 97, 127 })
                c.Stroke(new Vector2(ex - 7, 84), new Vector2(ex + 7, 84), 3f, 3f, face);
            c.Stroke(new Vector2(105, 68), new Vector2(119, 68), 3f, 3f, face);
        }

        // puerta del hogar
        c.Ellipse(112, 36, 19f, 22f, bark[0]);
        c.Rect(93, 0, 39, 36, bark[0]);
        Color32[] door = alive
            ? new[] { K(214, 116, 52), K(246, 166, 62), K(255, 208, 90), K(255, 236, 140), K(255, 250, 206) }
            : new[] { K(20, 14, 30), K(26, 18, 38), K(32, 22, 46), K(40, 28, 54), K(48, 34, 62) };
        for (int y = 0; y < 55; y++)
        {
            for (int x = 97; x < 128; x++)
            {
                float dx = (x - 112) / 15f, dy = Mathf.Max(0f, (y - 34f) / 18f);
                if (dx * dx + dy * dy > 1f) continue;
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(112, 14)) / 40f;
                c.Set(x, y, PixelCanvas.Pick(door, 1f - d, x, y));
            }
        }

        // flores o corrupción
        for (int i = 0; i < (alive ? 46 : 18); i++)
        {
            float a = (float)rnd.NextDouble() * Mathf.PI * 2f, r = Mathf.Sqrt((float)rnd.NextDouble());
            int x = (int)(112 + Mathf.Cos(a) * r * 92f), y = (int)(170 + Mathf.Sin(a) * r * 50f);
            if (c.Get(x, y).a == 0) continue;
            if (alive)
            {
                var petal = i % 3 == 0 ? K(255, 140, 190) : (i % 3 == 1 ? K(255, 232, 120) : K(255, 250, 240));
                c.Circle(x, y, 2.6f, petal);
                c.Set(x, y, K(255, 180, 60));
            }
            else
            {
                c.Circle(x, y, 2.4f, K(126, 58, 160));
                c.Set(x, y, K(214, 130, 240));
            }
        }
        if (!alive)
        {
            Vine(c, new Vector2(70, 2), new Vector2(98, 116), 6f, 5f, K(92, 42, 118));
            Vine(c, new Vector2(154, 2), new Vector2(128, 96), 5f, -6f, K(116, 52, 146));
            Vine(c, new Vector2(96, 110), new Vector2(150, 146), 3f, 4f, K(116, 52, 146));
        }
        c.Outline(alive ? K(20, 46, 52) : K(24, 20, 38));
        return c.ToSprite(32f, Bottom);
    }
}
