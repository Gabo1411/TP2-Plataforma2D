using UnityEngine;

/// <summary>Plantas, árboles, rocas y cristales que adornan el nivel (sin colisión).</summary>
public static partial class SpriteLibrary
{
    private static readonly Color32[][] FoliageRamps =
    {
        new[] { K(22, 82, 84), K(32, 118, 86), K(58, 158, 86), K(108, 198, 90), K(172, 232, 110) },
        new[] { K(36, 30, 78), K(62, 46, 108), K(96, 66, 138), K(142, 92, 164), K(196, 134, 196) },
        new[] { K(16, 46, 60), K(24, 70, 72), K(38, 96, 80), K(66, 128, 86), K(116, 164, 92) },
    };

    private static readonly Color32[][] WoodRamps =
    {
        new[] { K(58, 34, 50), K(92, 56, 52), K(128, 82, 58), K(164, 112, 70), K(198, 148, 88) },
        new[] { K(30, 24, 48), K(50, 38, 66), K(74, 56, 84), K(102, 78, 104), K(134, 104, 126) },
        new[] { K(20, 26, 42), K(34, 42, 56), K(52, 62, 68), K(74, 86, 80), K(102, 114, 92) },
    };

    public static Sprite BigTree(int zone, int variant) => One("tree" + zone + "_" + variant, () => BuildBigTree(zone, variant));
    public static Sprite Bush(int zone) => One("bush" + zone, () => BuildBush(zone));
    public static Sprite Tuft(int zone, int variant) => One("tuft" + zone + "_" + variant, () => BuildTuft(zone, variant));
    public static Sprite Flower(int variant) => One("flower" + variant, () => BuildFlower(variant));
    public static Sprite Rock(int zone) => One("rock" + zone, () => BuildRock(zone));
    public static Sprite GlowShroom(int zone) => One("glowShroom" + zone, () => BuildGlowShroom(zone));
    public static Sprite Crystal => One("crystal", BuildCrystalCluster);
    public static Sprite Reeds => One("reeds", BuildReeds);

    /// <summary>Racimo de hojas de borde irregular.</summary>
    private static void Clump(PixelCanvas c, float cx, float cy, float r, Color32[] ramp, float bias, System.Random rnd)
    {
        c.Ball(cx, cy, r * 0.72f, r * 0.55f, ramp, bias - 0.05f);
        int leaves = Mathf.RoundToInt(r * 3.2f);
        for (int i = 0; i < leaves; i++)
        {
            float a = (float)rnd.NextDouble() * Mathf.PI * 2f, d = Mathf.Sqrt((float)rnd.NextDouble());
            float x = cx + Mathf.Cos(a) * r * d, y = cy + Mathf.Sin(a) * r * 0.75f * d;
            float light = Mathf.Clamp01(0.5f + (y - cy) / r * 0.45f - (x - cx) / r * 0.2f + bias);
            var col = PixelCanvas.Pick(ramp, light, (int)x, (int)y);
            c.Polygon(new[] { new Vector2(x - 3, y), new Vector2(x, y + 2), new Vector2(x + 3, y - 1), new Vector2(x, y - 2) }, col);
        }
    }

    private static void Trunk(PixelCanvas c, Color32[] wood, float cx, float height, float halfBase, float halfTop, float bend)
    {
        for (int y = 0; y < height; y++)
        {
            float t = y / height;
            float half = Mathf.Lerp(halfBase, halfTop, t) + 5f * Mathf.Pow(Mathf.Clamp01(1f - t * 6f), 2f);
            float mid = cx + Mathf.Sin(t * Mathf.PI) * bend;
            for (int x = Mathf.RoundToInt(mid - half); x <= Mathf.RoundToInt(mid + half); x++)
            {
                float nx = Mathf.Clamp((x - mid) / half, -1f, 1f);
                float light = PixelCanvas.Light(nx, 0f, Mathf.Sqrt(1f - nx * nx));
                if (Hash((int)(x - mid) / 2 + 40, y / 7) > 0.78f) light -= 0.2f;
                c.Set(x, y, PixelCanvas.Pick(wood, light, x, y));
            }
        }
    }

    private static Sprite BuildBigTree(int zone, int variant)
    {
        var c = new PixelCanvas(144, 208);
        var wood = WoodRamps[zone];
        var leaves = FoliageRamps[zone];
        var rnd = new System.Random(zone * 10 + variant);

        if (zone == 0)
        {
            Trunk(c, wood, 72, 122, 9f, 6f, variant == 0 ? 4f : -5f);
            c.Stroke(new Vector2(72, 80), new Vector2(40, 124), 8f, 4f, wood[1]);
            c.Stroke(new Vector2(74, 90), new Vector2(106, 130), 8f, 4f, wood[1]);
            var centers = variant == 0
                ? new[] { new Vector3(40, 130, 26), new Vector3(104, 134, 27), new Vector3(72, 148, 36), new Vector3(70, 174, 27), new Vector3(46, 156, 24), new Vector3(100, 160, 24) }
                : new[] { new Vector3(72, 122, 34), new Vector3(46, 134, 24), new Vector3(100, 138, 25), new Vector3(72, 156, 32), new Vector3(72, 182, 21) };
            foreach (var k in centers)
            {
                c.Ball(k.x, k.y, k.z, k.z * 0.78f, leaves, -0.08f);
                for (int i = 0; i < 16; i++)
                {
                    float a = (float)rnd.NextDouble() * Mathf.PI * 2f, r = (float)rnd.NextDouble() * 0.85f;
                    float x = k.x + Mathf.Cos(a) * k.z * r, y = k.y + Mathf.Sin(a) * k.z * 0.78f * r;
                    c.Ball(x, y, 6.5f, 4.5f, leaves, (y - k.y) / k.z * 0.3f);
                }
            }
        }
        else if (zone == 1)
        {
            Trunk(c, wood, 72, 130, 11f, 5f, variant == 0 ? 10f : -10f);
            var tips = new[] { new Vector2(22, 150), new Vector2(124, 160), new Vector2(48, 190), new Vector2(98, 196), new Vector2(72, 176) };
            var roots = new[] { new Vector2(74, 84), new Vector2(74, 100), new Vector2(72, 118), new Vector2(72, 126), new Vector2(72, 126) };
            for (int i = 0; i < tips.Length; i++)
            {
                var mid = Vector2.Lerp(roots[i], tips[i], 0.55f) + new Vector2(0, -6);
                c.Stroke(roots[i], mid, 8f, 5f, wood[1]);
                c.Stroke(mid, tips[i], 5f, 1.5f, wood[1]);
                c.Stroke(mid, mid + new Vector2(i % 2 == 0 ? -14 : 14, 16), 3f, 1f, wood[2]);
                if ((i + variant) % 2 == 0)
                    for (int l = 0; l < 4; l++)
                        Clump(c, tips[i].x + rnd.Next(-12, 13), tips[i].y + rnd.Next(-8, 7), 9f, leaves, -0.05f, rnd);
            }
            // hueco que brilla
            c.Ellipse(72, 46, 5f, 8f, wood[0]);
            c.Ellipse(72, 45, 2.6f, 5f, K(214, 120, 240));
            c.Set(72, 47, K(255, 214, 255));
        }
        else
        {
            Trunk(c, wood, 72, 150, 16f, 8f, variant == 0 ? -6f : 6f);
            c.Stroke(new Vector2(66, 120), new Vector2(22, 158), 10f, 4f, wood[1]);
            c.Stroke(new Vector2(78, 134), new Vector2(126, 168), 10f, 4f, wood[1]);
            foreach (var k in new[] { new Vector3(30, 164, 26), new Vector3(116, 174, 27), new Vector3(72, 170, 36), new Vector3(72, 188, 20) })
                c.Ball(k.x, k.y, k.z, k.z * 0.6f, leaves, -0.12f);
            for (int i = 0; i < 26; i++)
            {
                int x = 8 + rnd.Next(128);
                int y = 150 + rnd.Next(26);
                if (c.Get(x, y).a == 0) continue;
                int len = 14 + rnd.Next(44);
                for (int d = 0; d < len; d++) c.Set(x + (int)(Mathf.Sin(d * 0.22f + i) * 1.4f), y - d, d % 6 < 3 ? leaves[2] : leaves[1]);
                c.Set(x, y - len, leaves[3]);
            }
        }
        c.Outline(zone == 0 ? K(18, 52, 62) : K(18, 16, 36));
        return c.ToSprite(32f, Bottom);
    }

    private static Sprite BuildBush(int zone)
    {
        var c = new PixelCanvas(56, 32);
        var ramp = FoliageRamps[zone];
        c.Ball(15, 11, 13, 11, ramp);
        c.Ball(30, 16, 15, 13, ramp, 0.04f);
        c.Ball(43, 10, 11, 10, ramp);
        for (int i = 0; i < 18; i++)
        {
            float x = 8 + Hash(i, zone + 20) * 40, y = 5 + Hash(i, zone + 30) * 19;
            if (c.Get((int)x, (int)y).a > 0) c.Ball(x, y, 4f, 3f, ramp, (y - 12f) / 30f);
        }
        var berry = zone == 0 ? K(255, 92, 108) : (zone == 1 ? K(240, 140, 255) : K(232, 220, 96));
        foreach (var p in new[] { new Vector2Int(18, 9), new Vector2Int(33, 19), new Vector2Int(44, 8), new Vector2Int(27, 7) })
        {
            c.Rect(p.x, p.y, 2, 2, berry);
            c.Set(p.x, p.y + 1, White);
        }
        c.Outline(zone == 0 ? K(18, 56, 58) : K(18, 18, 40));
        return c.ToSprite(32f, Bottom);
    }

    private static Sprite BuildTuft(int zone, int variant)
    {
        var c = new PixelCanvas(24, 16);
        var g = GrassRamps[zone];
        for (int i = 0; i < 7; i++)
        {
            float x = 3 + i * 3f;
            float h = 5 + Hash(i + variant * 7, zone) * 9;
            float lean = (i - 3) * 1.2f + (Hash(i, variant + 3) - 0.5f) * 4f;
            c.Stroke(new Vector2(x, 0), new Vector2(x + lean, h), 2f, 1f, g[1 + (i + variant) % 3]);
        }
        return c.ToSprite(32f, Bottom);
    }

    private static Sprite BuildFlower(int variant)
    {
        var c = new PixelCanvas(14, 20);
        Color32 petal = variant == 0 ? K(255, 100, 132) : (variant == 1 ? K(255, 214, 72) : K(176, 142, 255));
        Color32 petalL = Mix(petal, White, 0.45f);
        var stem = K(48, 138, 76);
        c.Stroke(new Vector2(7, 0), new Vector2(7, 12), 2f, 1f, stem);
        c.Polygon(new[] { new Vector2(7, 3), new Vector2(12, 7), new Vector2(11, 3) }, K(92, 186, 82));
        foreach (var o in new[] { new Vector2(0, 3.4f), new Vector2(3.4f, 0.8f), new Vector2(2f, -2.6f), new Vector2(-2f, -2.6f), new Vector2(-3.4f, 0.8f) })
            c.Circle(7 + o.x, 13 + o.y, 2.4f, o.y > 0 ? petalL : petal);
        c.Circle(7, 13, 2f, K(255, 240, 150));
        c.Set(7, 12, K(230, 140, 50));
        c.Outline(Ink);
        return c.ToSprite(32f, Bottom);
    }

    private static Sprite BuildRock(int zone)
    {
        var c = new PixelCanvas(42, 26);
        Color32[] stone = zone == 0
            ? new[] { K(64, 62, 92), K(96, 96, 122), K(134, 138, 156), K(176, 184, 192), K(220, 228, 224) }
            : new[] { K(30, 28, 52), K(48, 44, 72), K(70, 64, 94), K(96, 90, 120), K(130, 124, 152) };
        c.Ball(17, 8, 15, 14, stone, -0.05f);
        c.Ball(31, 5, 9, 9, stone, -0.05f);
        var moss = GrassRamps[zone];
        for (int x = 4; x < 32; x++)
        {
            int y = 25;
            while (y > 0 && c.Get(x, y).a == 0) y--;
            if (y < 10) continue;
            int d = 1 + (int)(Hash(x, zone + 50) * 3);
            for (int i = 0; i < d; i++) c.Set(x, y - i, i == 0 ? moss[3] : moss[2]);
        }
        c.Outline(Ink);
        return c.ToSprite(32f, Bottom);
    }

    private static Sprite BuildGlowShroom(int zone)
    {
        var c = new PixelCanvas(34, 28);
        Color32[] cap = zone == 0
            ? new[] { K(38, 78, 158), K(60, 128, 214), K(96, 182, 246), K(160, 224, 255), K(226, 250, 255) }
            : (zone == 1
                ? new[] { K(82, 28, 128), K(136, 48, 176), K(190, 80, 218), K(232, 140, 244), K(255, 214, 255) }
                : new[] { K(38, 100, 74), K(62, 150, 90), K(114, 200, 104), K(184, 236, 128), K(240, 255, 190) });
        var stalk = K(232, 220, 214);
        foreach (var s in new[] { new Vector3(11, 16, 9), new Vector3(24, 11, 7), new Vector3(29, 6, 4) })
        {
            c.Stroke(new Vector2(s.x, 0), new Vector2(s.x, s.y), 3f, 3f, stalk);
            for (int y = (int)s.y - 1; y < s.y + s.z; y++)
                for (int x = (int)(s.x - s.z); x <= s.x + s.z; x++)
                {
                    float dx = (x + 0.5f - s.x) / s.z, dy = (y + 0.5f - s.y) / (s.z * 0.85f);
                    float d = dx * dx + dy * dy;
                    if (d <= 1f && dy > -0.2f) c.Set(x, y, PixelCanvas.Pick(cap, PixelCanvas.Light(dx, dy, Mathf.Sqrt(1f - d)) + 0.12f, x, y));
                }
            c.Set((int)s.x - 2, (int)(s.y + s.z * 0.45f), White);
        }
        c.Outline(Ink);
        return c.ToSprite(32f, Bottom);
    }

    private static Sprite BuildCrystalCluster()
    {
        var c = new PixelCanvas(46, 44);
        Color32[] crystal = { K(58, 20, 92), K(104, 36, 142), K(158, 62, 196), K(208, 112, 232), K(246, 188, 255) };
        DrawCrystal(c, crystal, new Vector2(14, -2), new Vector2(6, 27), 6f);
        DrawCrystal(c, crystal, new Vector2(30, -2), new Vector2(40, 30), 6f);
        DrawCrystal(c, crystal, new Vector2(22, -2), new Vector2(22, 41), 7.5f);
        c.Outline(Ink);
        return c.ToSprite(32f, Bottom);
    }

    /// <summary>Púa de cristal del Sapo (barrera de la guarida). El pivote queda al ras del suelo.</summary>
    public static Sprite CrystalSpike(int height, int lean, int width) =>
        One($"spike_{height}_{lean}_{width}", () => BuildCrystalSpike(height, lean, width));

    /// <summary>Tierra rota con puntas asomando, de donde brota la barrera.</summary>
    public static Sprite CrystalRubble => One("rubble", BuildCrystalRubble);

    private static Sprite BuildCrystalSpike(int height, int lean, int width)
    {
        const int w = 68, root = 24;                 // "root" = parte que queda bajo tierra
        var c = new PixelCanvas(w, height + root + 3);
        Color32[] crystal = { K(58, 20, 92), K(104, 36, 142), K(158, 62, 196), K(208, 112, 232), K(246, 188, 255) };
        var from = new Vector2(w / 2f, 0f);
        var tip = new Vector2(w / 2f + lean, root + height);
        DrawCrystal(c, crystal, from, tip, width);

        // facetas y destellos para que no se vea liso
        var dir = tip - from;
        var side = new Vector2(-dir.y, dir.x).normalized * width;
        for (float k = 0.24f; k < 0.8f; k += 0.19f)
        {
            var p = from + dir * k;
            c.Stroke(p, p + side * 0.6f + dir.normalized * 7f, 1f, 1f, crystal[4]);
            c.Stroke(p + dir * 0.07f, p + dir * 0.07f - side * 0.6f + dir.normalized * 6f, 1f, 1f, crystal[2]);
        }
        var glint = from + dir * 0.82f + side * 0.3f;
        c.Rect((int)glint.x, (int)glint.y, 2, 3, White);

        // esquirlas en la base
        DrawCrystal(c, crystal, new Vector2(w / 2f - 7, root - 8), new Vector2(w / 2f - 19, root + height * 0.2f), 5f);
        DrawCrystal(c, crystal, new Vector2(w / 2f + 7, root - 8), new Vector2(w / 2f + 18, root + height * 0.14f), 5f);
        c.Outline(Ink);
        return c.ToSprite(32f, new Vector2(0.5f, root / (float)c.Height));
    }

    private static Sprite BuildCrystalRubble()
    {
        var c = new PixelCanvas(92, 24);
        Color32[] crystal = { K(58, 20, 92), K(104, 36, 142), K(158, 62, 196), K(208, 112, 232), K(246, 188, 255) };
        var rock = K(62, 54, 80); var rockLight = K(98, 86, 120);
        DrawCrystal(c, crystal, new Vector2(34, 2), new Vector2(28, 19), 3.5f);
        DrawCrystal(c, crystal, new Vector2(60, 2), new Vector2(66, 14), 3f);
        for (int i = 0; i < 13; i++)
        {
            float x = 9 + i * 6.1f;
            float r = 3.5f + Hash(i, 71) * 3.5f;
            c.Ellipse(x, 2f + Hash(i, 72) * 2f, r, r * 0.65f, rock);
            c.Ellipse(x - 1f, 3.5f + Hash(i, 72) * 2f, r * 0.45f, r * 0.25f, rockLight);
        }
        for (int i = 0; i < 6; i++) c.Set(14 + i * 13, 4 + (int)(Hash(i, 73) * 4f), crystal[3]);
        c.Outline(Ink);
        return c.ToSprite(32f, Bottom);
    }

    private static Sprite BuildReeds()
    {
        var c = new PixelCanvas(36, 56);
        var stem = K(48, 98, 82); var stemL = K(92, 146, 92);
        for (int i = 0; i < 7; i++)
        {
            float x = 5 + i * 4.3f;
            float h = 24 + Hash(i, 90) * 28;
            float lean = (i - 3) * 1.6f;
            c.Stroke(new Vector2(x, 0), new Vector2(x + lean, h), 2f, 1f, i % 2 == 0 ? stem : stemL);
            if (i % 2 == 1) c.Stroke(new Vector2(x + lean * 0.75f, h * 0.74f), new Vector2(x + lean * 0.96f, h * 0.96f), 4f, 4f, K(122, 80, 62));
        }
        c.Outline(K(16, 24, 40));
        return c.ToSprite(32f, Bottom);
    }
}
