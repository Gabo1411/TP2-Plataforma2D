using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Biblioteca de sprites generados por código (no se importa ninguna imagen).
/// Cada sprite se dibuja una sola vez con PixelCanvas y se guarda en caché.
/// </summary>
public static class SpriteLibrary
{
    private static readonly Dictionary<string, Sprite[]> cache = new Dictionary<string, Sprite[]>();

    private static Sprite[] Get(string key, Func<Sprite[]> build)
    {
        if (cache.TryGetValue(key, out var s) && s != null && s.Length > 0 && s[0] != null) return s;
        s = build();
        cache[key] = s;
        return s;
    }

    private static Sprite One(string key, Func<Sprite> build) => Get(key, () => new[] { build() })[0];

    private static Color32 K(int r, int g, int b, int a = 255) => PixelCanvas.Rgb(r, g, b, a);
    private static Color32 Mix(Color32 a, Color32 b, float t) => Color32.Lerp(a, b, t);
    private static readonly Color32 Ink = K(30, 24, 44);
    private static readonly Color32 White = K(255, 255, 255);
    private static readonly Color32 Clear = new Color32(0, 0, 0, 0);
    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 Bottom = new Vector2(0.5f, 0f);

    private static float Hash(int x, int y)
    {
        unchecked
        {
            int h = x * 374761393 + y * 668265263;
            h = (h ^ (h >> 13)) * 1274126177;
            return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
        }
    }

    // ==================================================================
    //  PERSONAJES
    // ==================================================================
    public static Sprite[] SlimeGreen => Get("slimeG", () => new[] { BuildHero(false, 0), BuildHero(false, 1), BuildHero(false, 2), BuildHero(false, 3) });
    public static Sprite[] SlimeRed => Get("slimeR", () => new[] { BuildHero(true, 0), BuildHero(true, 1), BuildHero(true, 2), BuildHero(true, 3) });
    public static Sprite[] Mushroom => Get("mushroom", () => new[] { BuildMushroom(0), BuildMushroom(1) });
    public static Sprite[] Fly => Get("fly", () => new[] { BuildFly(0), BuildFly(1) });
    public static Sprite[] Toad => Get("toad", () => new[] { BuildToad(0), BuildToad(1) });

    private static Sprite BuildHero(bool red, int f)
    {
        var c = new PixelCanvas(20, 20);
        Color32 body = red ? K(240, 86, 86) : K(104, 214, 100);
        Color32 dark = red ? K(172, 42, 62) : K(52, 150, 82);
        Color32 light = red ? K(255, 176, 150) : K(184, 246, 160);
        Color32 leaf = K(70, 190, 90), leafD = K(40, 130, 70);

        float rx, ry;
        switch (f)
        {
            case 1: rx = 9.3f; ry = 5.5f; break;
            case 2: rx = 8f; ry = 7f; break;
            case 3: rx = 7f; ry = 8f; break;
            default: rx = 8.5f; ry = 6.5f; break;
        }
        c.Ellipse(10, ry, rx, ry, body);
        c.Map((x, y, col) => y < 2 ? dark : (y < 3 ? Mix(col, dark, 0.5f) : col));
        c.Ellipse(6.4f, ry + ry * 0.45f, 2f, 1.1f, light);

        int ey = Mathf.Max(3, Mathf.RoundToInt(ry) - 1);
        c.Rect(9, ey, 3, 4, White); c.Rect(13, ey, 3, 4, White);
        c.Rect(10, ey, 2, 3, Ink); c.Rect(14, ey, 2, 3, Ink);
        c.Set(11, ey + 2, White); c.Set(15, ey + 2, White);
        c.Rect(11, ey - 2, 3, 1, Ink);

        int top = Mathf.RoundToInt(2 * ry);
        c.Rect(9, top - 1, 1, 3, leafD);
        c.Polygon(new[] { new Vector2(10, top + 1), new Vector2(15, top + 3), new Vector2(11, top + 4.5f) }, leaf);
        c.Outline(Ink);
        return c.ToSprite(16f, Bottom);
    }

    private static Sprite BuildMushroom(int f)
    {
        var c = new PixelCanvas(16, 16);
        Color32 red = K(226, 62, 70), redD = K(168, 36, 58), cream = K(250, 236, 208), creamD = K(216, 192, 160);

        int df = f == 0 ? 0 : 1;
        c.Rect(4, 1, 8, 8, cream);
        c.Rect(4, 1, 2, 8, creamD);
        c.Rect(3 + df, 0, 3, 2, creamD); c.Rect(10 - df, 0, 3, 2, creamD);

        c.Ellipse(8, 9.5f, 7.6f, 5.6f, red);
        c.Rect(0, 0, 16, 8, Clear);
        c.Rect(4, 1, 8, 8, cream);
        c.Rect(4, 1, 2, 8, creamD);
        c.Rect(3 + df, 0, 3, 2, creamD); c.Rect(10 - df, 0, 3, 2, creamD);
        c.Rect(0, 8, 16, 1, redD);
        c.Rect(1, 8, 14, 1, redD);
        c.Circle(4.5f, 11.5f, 1.4f, White); c.Circle(10.5f, 12.5f, 1.8f, White); c.Circle(13f, 10f, 1f, White);

        c.Rect(5, 3, 2, 3, White); c.Rect(9, 3, 2, 3, White);
        c.Rect(6, 3, 1, 2, Ink); c.Rect(10, 3, 1, 2, Ink);
        c.Polygon(new[] { new Vector2(4.5f, 7), new Vector2(7.5f, 6), new Vector2(7.5f, 7), new Vector2(4.5f, 8) }, Ink);
        c.Polygon(new[] { new Vector2(11.5f, 7), new Vector2(8.5f, 6), new Vector2(8.5f, 7), new Vector2(11.5f, 8) }, Ink);
        c.Outline(Ink);
        return c.ToSprite(16f, Bottom);
    }

    private static Sprite BuildFly(int f)
    {
        var c = new PixelCanvas(18, 14);
        Color32 wing = K(200, 230, 255, 170), wingE = K(120, 160, 210, 200);
        Color32 body = K(70, 66, 90), bodyL = K(104, 98, 130);

        if (f == 0)
        {
            c.Polygon(new[] { new Vector2(7, 8), new Vector2(2, 13), new Vector2(9, 9) }, wing);
            c.Polygon(new[] { new Vector2(9, 8), new Vector2(13, 13), new Vector2(11, 8.5f) }, wing);
        }
        else
        {
            c.Polygon(new[] { new Vector2(7, 7), new Vector2(1, 8), new Vector2(8, 9) }, wing);
            c.Polygon(new[] { new Vector2(9, 7), new Vector2(15, 8), new Vector2(10, 9) }, wing);
        }
        c.Ellipse(9, 6, 5.5f, 3.6f, body);
        c.Ellipse(8, 7.4f, 2.2f, 1f, bodyL);
        c.Rect(5, 5, 1, 3, K(40, 36, 56)); c.Rect(8, 4, 1, 4, K(40, 36, 56));
        c.Ellipse(13, 7, 2.2f, 2.4f, K(240, 70, 70));
        c.Set(13, 8, White);
        c.Polygon(new[] { new Vector2(2, 6), new Vector2(4.5f, 7), new Vector2(4.5f, 5) }, K(40, 36, 56));
        c.Rect(7, 1, 1, 2, Ink); c.Rect(10, 1, 1, 2, Ink);
        c.Outline(Ink);
        return c.ToSprite(16f, Center);
    }

    private static Sprite BuildToad(int f)
    {
        var c = new PixelCanvas(48, 44);
        Color32 body = K(74, 152, 112), dark = K(46, 104, 90), belly = K(196, 224, 150);
        Color32 purple = K(132, 72, 168), purpleL = K(176, 112, 214);

        float ry = f == 0 ? 14f : 12.5f, rx = f == 0 ? 21f : 22.5f;
        c.Ellipse(24, ry, rx, ry, body);
        c.Map((x, y, col) => y < 4 ? dark : col);
        c.Ellipse(24, ry - 4f, rx * 0.6f, ry * 0.55f, belly);
        c.Circle(8f, ry + 1, 2.5f, purple); c.Circle(14, ry + 6, 2f, purple); c.Circle(38, ry + 4, 2.6f, purple); c.Circle(41, ry - 2, 1.6f, purple);
        c.Set(7, (int)ry + 2, purpleL); c.Set(37, (int)ry + 5, purpleL);

        int ey = (int)(2 * ry) - 1;
        c.Ellipse(12, ey, 6.5f, 6f, body); c.Ellipse(36, ey, 6.5f, 6f, body);
        c.Ellipse(12, ey, 4.6f, 4.6f, K(255, 226, 80)); c.Ellipse(36, ey, 4.6f, 4.6f, K(255, 226, 80));
        c.Rect(12, ey - 3, 2, 6, Ink); c.Rect(35, ey - 3, 2, 6, Ink);
        c.Polygon(new[] { new Vector2(5, ey + 4), new Vector2(18, ey), new Vector2(18, ey + 3), new Vector2(5, ey + 7) }, dark);
        c.Polygon(new[] { new Vector2(43, ey + 4), new Vector2(30, ey), new Vector2(30, ey + 3), new Vector2(43, ey + 7) }, dark);

        c.Rect(7, (int)ry - 1, 34, 2, Ink);
        c.Set(6, (int)ry, Ink); c.Set(41, (int)ry, Ink);
        for (int i = 0; i < 6; i++) c.Rect(11 + i * 5, (int)ry - 3, 2, 2, White);

        c.Ellipse(8, 2.2f, 5.5f, 2.6f, dark); c.Ellipse(40, 2.2f, 5.5f, 2.6f, dark);
        c.Outline(Ink);
        return c.ToSprite(16f, Bottom);
    }

    // ==================================================================
    //  OBJETOS
    // ==================================================================
    public static Sprite DewDrop => One("drop", BuildDrop);
    public static Sprite Strawberry => One("strawberry", BuildStrawberry);
    public static Sprite Heart => One("heart", () => BuildHeart(K(240, 60, 90), K(176, 30, 66), true));
    public static Sprite HeartEmpty => One("heartEmpty", () => BuildHeart(K(70, 60, 90), K(50, 42, 70), false));
    public static Sprite Shadow => One("shadow", () => { var c = new PixelCanvas(16, 6); c.Ellipse(8, 3, 7.8f, 2.8f, K(10, 10, 30, 130)); return c.ToSprite(16f, Center); });
    public static Sprite Pixel => One("pixel", () => { var c = new PixelCanvas(4, 4); c.Rect(0, 0, 4, 4, White); return c.ToSprite(16f, Center); });

    private static Sprite BuildDrop()
    {
        var c = new PixelCanvas(12, 16);
        Color32 main = K(96, 204, 255), dark = K(46, 136, 232);
        c.Circle(6, 5.6f, 4.8f, main);
        c.Polygon(new[] { new Vector2(1.4f, 7f), new Vector2(10.6f, 7f), new Vector2(6, 15.5f) }, main);
        c.Map((x, y, col) => (y < 4 || x > 8) ? dark : col);
        c.Set(4, 6, White); c.Set(4, 7, White); c.Set(5, 8, White); c.Set(3, 5, White);
        c.Outline(K(20, 70, 150));
        return c.ToSprite(16f, Center);
    }

    private static Sprite BuildStrawberry()
    {
        var c = new PixelCanvas(16, 18);
        Color32 red = K(238, 56, 78), dark = K(176, 30, 62), leaf = K(72, 190, 92), leafD = K(40, 130, 70);
        c.Circle(8, 9.5f, 6.2f, red);
        c.Polygon(new[] { new Vector2(2.2f, 8), new Vector2(13.8f, 8), new Vector2(8, 0.8f) }, red);
        c.Map((x, y, col) => (x > 10 || y < 3) ? dark : col);
        c.Set(5, 11, White); c.Set(5, 12, White);
        foreach (var p in new[] { new Vector2Int(6, 6), new Vector2Int(10, 7), new Vector2Int(8, 3), new Vector2Int(5, 9), new Vector2Int(11, 10), new Vector2Int(8, 8) })
            c.Set(p.x, p.y, K(255, 226, 120));
        c.Polygon(new[] { new Vector2(8, 14), new Vector2(2, 16), new Vector2(5, 13) }, leaf);
        c.Polygon(new[] { new Vector2(8, 14), new Vector2(14, 16), new Vector2(11, 13) }, leaf);
        c.Polygon(new[] { new Vector2(8, 14), new Vector2(6, 17.5f), new Vector2(10, 17.5f) }, leafD);
        c.Outline(K(90, 20, 50));
        return c.ToSprite(16f, Center);
    }

    private static Sprite BuildHeart(Color32 main, Color32 dark, bool shine)
    {
        var c = new PixelCanvas(14, 13);
        c.Circle(4.4f, 8.4f, 3.8f, main); c.Circle(9.6f, 8.4f, 3.8f, main);
        c.Polygon(new[] { new Vector2(0.6f, 7.2f), new Vector2(13.4f, 7.2f), new Vector2(7, 0.8f) }, main);
        c.Map((x, y, col) => (x + y < 8 && y < 6) || y < 2 ? dark : col);
        if (shine) { c.Set(3, 10, White); c.Set(4, 10, White); c.Set(3, 9, White); }
        c.Outline(Ink);
        return c.ToSprite(16f, Center);
    }

    // ==================================================================
    //  ESTRUCTURAS
    // ==================================================================
    public static Sprite[] MotherTree => Get("mtree", () => new[] { BuildMotherTree(false), BuildMotherTree(true) });
    public static Sprite Grass => One("grass", BuildGrass);
    public static Sprite Dirt => One("dirt", BuildDirt);
    public static Sprite Wood => One("wood", BuildWood);
    public static Sprite GateTile => One("gate", BuildGateTile);

    private static Sprite BuildMotherTree(bool alive)
    {
        var c = new PixelCanvas(64, 96);
        Color32 bark = alive ? K(132, 86, 52) : K(104, 88, 80), barkD = alive ? K(96, 60, 38) : K(76, 64, 60);
        Color32 leaf = alive ? K(78, 200, 104) : K(112, 128, 100), leafL = alive ? K(140, 236, 130) : K(140, 154, 120), leafD = alive ? K(44, 140, 82) : K(84, 98, 80);

        c.Polygon(new[] { new Vector2(8, 0), new Vector2(24, 24), new Vector2(40, 24), new Vector2(56, 0) }, bark);
        c.Rect(23, 20, 18, 40, bark);
        c.Rect(23, 20, 5, 40, barkD);
        c.Ellipse(32, 66, 26f, 18f, leaf);
        c.Ellipse(14, 56, 14f, 12f, leaf); c.Ellipse(50, 56, 14f, 12f, leaf);
        c.Ellipse(32, 82, 17f, 11f, leaf);
        c.Map((x, y, col) => (col.g == leaf.g && col.r == leaf.r) ? (((x * 7 + y * 3) % 11 < 3) ? leafL : (y < 54 ? leafD : col)) : col);

        // Puerta de "hogar" en el tronco
        Color32 door = alive ? K(255, 214, 110) : K(40, 32, 40);
        c.Ellipse(32, 12, 5f, 6f, door);
        c.Rect(27, 0, 10, 12, door);
        if (alive)
        {
            for (int i = 0; i < 14; i++) c.Set(8 + (int)(Hash(i, 3) * 48), 50 + (int)(Hash(i, 9) * 40), i % 2 == 0 ? K(255, 150, 190) : K(255, 244, 150));
        }
        c.Outline(alive ? K(24, 70, 56) : K(50, 52, 50));
        return c.ToSprite(16f, Bottom);
    }

    private static Sprite BuildGrass()
    {
        var c = new PixelCanvas(16, 16);
        Color32 dirtA = K(138, 92, 58), dirtB = K(112, 72, 46);
        Color32 gA = K(104, 196, 84), gB = K(72, 160, 70), gTop = K(150, 226, 110);
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                float n = Hash(x, y);
                Color32 col = Mix(dirtA, dirtB, n);
                if (n > 0.93f) col = K(96, 62, 40);
                if (y >= 12) col = y == 15 ? gTop : Mix(gA, gB, n * 0.8f);
                else if (y == 11) col = Hash(x, 99) > 0.4f ? gB : col;
                else if (y == 10 && Hash(x, 77) > 0.82f) col = gB;
                c.Set(x, y, col);
            }
        }
        return c.ToSprite(16f, Center);
    }

    private static Sprite BuildDirt()
    {
        var c = new PixelCanvas(16, 16);
        Color32 dirtA = K(138, 92, 58), dirtB = K(112, 72, 46);
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                float n = Hash(x + 31, y + 7);
                Color32 col = Mix(dirtA, dirtB, n);
                if (n > 0.92f) col = K(92, 60, 40);
                else if (n < 0.04f) col = K(166, 120, 80);
                c.Set(x, y, col);
            }
        }
        return c.ToSprite(16f, Center);
    }

    private static Sprite BuildWood()
    {
        var c = new PixelCanvas(16, 16);
        Color32 wood = K(196, 138, 80), woodD = K(150, 98, 56), woodL = K(226, 170, 104);
        c.Rect(0, 0, 16, 16, wood);
        c.Rect(0, 14, 16, 2, woodL);
        c.Rect(0, 0, 16, 3, woodD);
        c.Rect(0, 8, 16, 1, woodD);
        c.Rect(0, 0, 1, 16, K(110, 70, 40));
        for (int x = 2; x < 16; x++) { if (Hash(x, 3) > 0.7f) c.Set(x, 11, woodD); if (Hash(x, 8) > 0.72f) c.Set(x, 5, woodD); }
        c.Set(2, 12, K(70, 50, 40)); c.Set(13, 12, K(70, 50, 40));
        return c.ToSprite(16f, Center);
    }

    private static Sprite BuildGateTile()
    {
        var c = new PixelCanvas(16, 16);
        Color32 stone = K(70, 64, 96), stoneD = K(46, 42, 70), stoneL = K(98, 90, 130);
        c.Rect(0, 0, 16, 16, stone);
        c.Rect(0, 0, 16, 1, stoneD); c.Rect(0, 8, 16, 1, stoneD);
        c.Rect(0, 7, 16, 1, stoneL); c.Rect(0, 15, 16, 1, stoneL);
        c.Rect(0, 0, 1, 8, stoneD); c.Rect(8, 8, 1, 8, stoneD);
        c.Rect(5, 3, 6, 2, K(170, 90, 220)); c.Rect(7, 2, 2, 4, K(170, 90, 220));
        return c.ToSprite(16f, Center);
    }

    // ==================================================================
    //  DECORACIÓN Y FONDOS
    // ==================================================================
    public static Sprite[] Trees => Get("trees", () => new[] { BuildTree(K(46, 138, 84), 0), BuildTree(K(60, 156, 74), 1) });
    public static Sprite Bush => One("bush", BuildBush);
    public static Sprite[] Flowers => Get("flowers", () => new[] { BuildFlower(K(255, 90, 120)), BuildFlower(K(255, 220, 80)), BuildFlower(K(180, 140, 255)) });
    public static Sprite DecorMushroom => One("decorMush", BuildDecorMushroom);
    public static Sprite Sky => One("sky", BuildSky);
    public static Sprite Sun => One("sun", BuildSun);
    public static Sprite Mountains => One("mountains", BuildMountains);
    public static Sprite Forest => One("forest", BuildForest);
    public static Sprite Hills => One("hills", BuildHills);
    public static Sprite Clouds => One("clouds", BuildClouds);

    private static Sprite BuildTree(Color32 green, int variant)
    {
        var c = new PixelCanvas(26, 44);
        Color32 trunk = K(122, 78, 48);
        c.Rect(11, 0, 4, 10, trunk);
        c.Rect(11, 0, 1, 10, K(90, 56, 36));
        int[] bases = variant == 0 ? new[] { 7, 17, 27 } : new[] { 6, 15, 24, 32 };
        int[] halves = variant == 0 ? new[] { 12, 10, 7 } : new[] { 12, 10, 8, 5 };
        for (int i = 0; i < bases.Length; i++)
        {
            int by = bases[i], w = halves[i];
            c.Polygon(new[] { new Vector2(13 - w, by), new Vector2(13 + w, by), new Vector2(13, by + 14) }, green);
        }
        c.Map((x, y, col) => col.g > 100 && x >= 14 ? Mix(col, K(20, 70, 60), 0.35f) : col);
        c.Outline(K(24, 54, 52));
        return c.ToSprite(16f, Bottom);
    }

    private static Sprite BuildBush()
    {
        var c = new PixelCanvas(20, 12);
        Color32 g = K(70, 170, 80), gL = K(110, 210, 100), gD = K(44, 120, 66);
        c.Circle(5.5f, 5, 5f, g); c.Circle(10.5f, 6.5f, 5.8f, g); c.Circle(15, 5, 4.6f, g);
        c.Rect(0, 0, 20, 2, gD);
        c.Circle(8.5f, 8.5f, 1.8f, gL); c.Circle(13, 7.5f, 1.2f, gL); c.Circle(4, 6.5f, 1.2f, gL);
        c.Set(12, 5, K(255, 90, 100)); c.Set(6, 4, K(255, 90, 100)); c.Set(16, 4, K(255, 90, 100));
        c.Outline(K(28, 80, 56));
        return c.ToSprite(16f, Bottom);
    }

    private static Sprite BuildFlower(Color32 petal)
    {
        var c = new PixelCanvas(7, 9);
        c.Rect(3, 0, 1, 5, K(60, 150, 70));
        c.Set(2, 2, K(60, 150, 70)); c.Set(4, 3, K(60, 150, 70));
        c.Rect(2, 5, 3, 3, petal); c.Set(3, 8, petal); c.Set(3, 4, petal); c.Set(1, 6, petal); c.Set(5, 6, petal);
        c.Set(3, 6, K(255, 236, 130));
        return c.ToSprite(16f, Bottom);
    }

    private static Sprite BuildDecorMushroom()
    {
        var c = new PixelCanvas(10, 9);
        c.Ellipse(5, 4.5f, 4.6f, 3.6f, K(120, 190, 255));
        c.Rect(0, 0, 10, 4, Clear);
        c.Rect(4, 0, 2, 4, K(246, 232, 210));
        c.Set(3, 6, White); c.Set(6, 7, White); c.Set(7, 5, White);
        c.Outline(Ink);
        return c.ToSprite(16f, Bottom);
    }

    private static Sprite BuildSky()
    {
        var c = new PixelCanvas(2, 128);
        Color32 top = K(78, 132, 226), mid = K(142, 200, 246), bottom = K(255, 226, 190);
        for (int y = 0; y < 128; y++)
        {
            float t = y / 127f;
            Color32 col = t > 0.5f ? Mix(mid, top, (t - 0.5f) * 2f) : Mix(bottom, mid, t * 2f);
            c.Rect(0, y, 2, 1, col);
        }
        var s = c.ToSprite(1f, Center);
        s.texture.filterMode = FilterMode.Bilinear;
        return s;
    }

    private static Sprite BuildSun()
    {
        var c = new PixelCanvas(48, 48);
        c.Circle(24, 24, 23f, K(255, 240, 190, 40));
        c.Circle(24, 24, 18f, K(255, 240, 170, 90));
        c.Circle(24, 24, 11f, K(255, 246, 190));
        c.Circle(24, 24, 8.5f, K(255, 252, 225));
        return c.ToSprite(16f, Center);
    }

    private const int BgW = 512;

    private static Sprite BuildMountains()
    {
        var c = new PixelCanvas(BgW, 192);
        Color32 far = K(140, 160, 214), farTop = K(190, 206, 240), snow = K(246, 250, 255);
        for (int x = 0; x < BgW; x++)
        {
            float u = x / (float)BgW;
            float m = 0.55f * (1f - Mathf.Abs(Mathf.Sin(Mathf.PI * 2f * u + 0.4f)))
                    + 0.45f * (1f - Mathf.Abs(Mathf.Sin(Mathf.PI * 3f * u + 1.3f)));
            int h = 50 + (int)(m * 120f);
            for (int y = 0; y < h; y++)
            {
                Color32 col = Mix(far, farTop, y / (float)h);
                if (y > h - 14 && h > 130) col = (y > h - 5 || Hash(x, y) > 0.55f) ? snow : Mix(col, snow, 0.5f);
                c.Set(x, y, col);
            }
        }
        return c.ToSprite(16f, Bottom);
    }

    private static Sprite BuildForest()
    {
        var c = new PixelCanvas(BgW, 128);
        Color32 dark = K(60, 128, 120), light = K(84, 156, 134);
        for (int x = 0; x < BgW; x++)
        {
            float u = x / (float)BgW;
            float tri = 1f - Mathf.Abs(Mathf.Repeat(u * 24f, 1f) * 2f - 1f);
            float bump = 0.5f + 0.5f * Mathf.Sin(Mathf.PI * 2f * 3f * u + 0.7f);
            int h = 26 + (int)(tri * (22f + bump * 22f));
            for (int y = 0; y < h; y++) c.Set(x, y, Mix(dark, light, y / (float)h * 0.7f));
        }
        return c.ToSprite(16f, Bottom);
    }

    private static Sprite BuildHills()
    {
        var c = new PixelCanvas(BgW, 96);
        Color32 low = K(76, 160, 104), high = K(124, 200, 120);
        for (int x = 0; x < BgW; x++)
        {
            float u = x / (float)BgW * Mathf.PI * 2f;
            int h = 34 + (int)(14f * Mathf.Sin(u * 2f) + 8f * Mathf.Sin(u * 5f + 1f) + 4f * Mathf.Sin(u * 9f + 2f));
            for (int y = 0; y < h; y++)
            {
                Color32 col = Mix(low, high, y / (float)h);
                if (y >= h - 2) col = K(150, 220, 130);
                c.Set(x, y, col);
            }
        }
        return c.ToSprite(16f, Bottom);
    }

    private static Sprite BuildClouds()
    {
        var c = new PixelCanvas(BgW, 96);
        float[,] spots = { { 60, 60, 1.2f }, { 170, 40, 0.8f }, { 270, 68, 1.4f }, { 380, 46, 0.9f }, { 460, 62, 1.1f } };
        for (int i = 0; i < spots.GetLength(0); i++)
            DrawCloud(c, spots[i, 0], spots[i, 1], spots[i, 2]);
        return c.ToSprite(16f, Bottom);
    }

    private static void DrawCloud(PixelCanvas c, float cx, float cy, float s)
    {
        Color32 shade = K(214, 228, 248, 235), main = K(255, 255, 255, 240);
        void Blob(float ox, float oy, Color32 col)
        {
            c.Ellipse(cx + ox, cy + oy, 14 * s, 6 * s, col);
            c.Ellipse(cx - 14 * s + ox, cy - 2 * s + oy, 9 * s, 5 * s, col);
            c.Ellipse(cx + 15 * s + ox, cy - 2 * s + oy, 10 * s, 5.5f * s, col);
            c.Ellipse(cx + 2 * s + ox, cy + 5 * s + oy, 10 * s, 7 * s, col);
        }
        Blob(0, -2.5f, shade);
        Blob(0, 0, main);
    }
}
