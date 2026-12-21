using UnityEngine;

/// <summary>Personajes: el Slime, el Hongo Enojado, la Mosca Molesta y el Sapo Corrupto.</summary>
public static partial class SpriteLibrary
{
    // Índices de animación del Slime
    public const int SlimeIdle = 0, SlimeBlink = 3, SlimeRun = 4, SlimeJump = 8, SlimeFall = 9, SlimeHurt = 10, SlimeLand = 11;
    // Índices de animación del Sapo
    public const int ToadIdle = 0, ToadCrouch = 2, ToadRise = 3, ToadFall = 4, ToadHurt = 5;

    public static Sprite[] SlimeGreen => Frames("slimeG", 12, f => BuildSlime(false, f));
    public static Sprite[] SlimeRed => Frames("slimeR", 12, f => BuildSlime(true, f));
    public static Sprite[] Mushroom => Frames("mushroom", 4, BuildMushroom);
    public static Sprite MushroomSquashed => One("mushSquash", BuildSquashedMushroom);
    public static Sprite[] Fly => Frames("fly", 4, BuildFly);
    public static Sprite[] Toad => Frames("toad", 6, BuildToad);

    // ------------------------------------------------------------------
    //  SLIME
    // ------------------------------------------------------------------
    private static Sprite BuildSlime(bool red, int f)
    {
        const int size = 40;
        const float cx = 20f;
        var c = new PixelCanvas(size, size);
        Color32[] jelly = red
            ? new[] { K(128, 28, 62), K(176, 40, 66), K(222, 62, 72), K(246, 108, 92), K(255, 166, 128) }
            : new[] { K(28, 100, 82), K(44, 140, 88), K(78, 188, 92), K(124, 220, 100), K(184, 244, 130) };
        Color32 rim = red ? K(255, 160, 132) : K(172, 242, 146);
        Color32 shine = red ? K(255, 232, 214) : K(238, 255, 222);
        Color32 line = red ? K(78, 14, 48) : K(16, 58, 58);
        Color32 eye = K(10, 14, 20);

        // rx/h = cuerpo; tip = hacia dónde se dobla la punta de gelatina
        float rx = 13f, h = 20f, lean = 0f;
        var tip = new Vector2(-4.5f, 4f);
        int lift = 0;
        switch (f)
        {
            case 1: rx = 13.5f; h = 19f; tip = new Vector2(-5f, 3.5f); break;
            case 2: rx = 14f; h = 18.5f; tip = new Vector2(-5.5f, 3f); break;
            case 4: rx = 14.5f; h = 17f; tip = new Vector2(-6f, 2.5f); break;
            case 5: rx = 12f; h = 21f; lean = 2f; lift = 2; tip = new Vector2(-7f, 2f); break;
            case 6: rx = 13f; h = 20f; lean = 1f; lift = 1; tip = new Vector2(-6f, 4f); break;
            case 7: rx = 15f; h = 16.5f; tip = new Vector2(-5f, 4f); break;
            case SlimeJump: rx = 10.5f; h = 25f; tip = new Vector2(-4f, 1.5f); break;
            case SlimeFall: rx = 11.5f; h = 23f; tip = new Vector2(-1f, 7f); break;
            case SlimeHurt: rx = 14f; h = 18f; tip = new Vector2(3f, 4f); break;
            case SlimeLand: rx = 16f; h = 13f; tip = new Vector2(-4f, 1.5f); break;
        }

        // 1) Silueta: falda ancha que se derrama por abajo, cúpula blanda y punta curva.
        var mask = new bool[size, size];
        void Disc(float x, float y, float r)
        {
            for (int py = 0; py < size; py++)
                for (int px = 0; px < size; px++)
                    if ((px + 0.5f - x) * (px + 0.5f - x) + (py + 0.5f - y) * (py + 0.5f - y) <= r * r) mask[px, py] = true;
        }

        for (int y = 0; y < Mathf.RoundToInt(h); y++)
        {
            float t = (y + 0.5f) / h;
            float half;
            if (t < 0.34f)
            {
                half = rx * Mathf.Lerp(1.15f, 0.97f, Mathf.Sqrt(t / 0.34f));
                if (y == 0) half -= 1.5f;                     // borde inferior redondeado
            }
            else
            {
                float u = (t - 0.34f) / 0.66f;
                half = rx * 0.97f * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(u, 1.9f)), 0.56f);
            }
            half = Mathf.Min(half, 18.5f);
            float mid = cx + lean * t;
            for (int x = 1; x < size - 1; x++)
                if (Mathf.Abs(x + 0.5f - mid) <= half) mask[x, y + lift + 1] = true;
        }

        var from = new Vector2(cx + lean, lift + h - 2f);
        var bend = from + new Vector2(0.5f, tip.y + 1.5f);
        var end = from + new Vector2(tip.x, tip.y + 1f);
        for (int i = 0; i <= 14; i++)
        {
            float k = i / 14f;
            var p = Vector2.Lerp(Vector2.Lerp(from, bend, k), Vector2.Lerp(bend, end, k), k);
            Disc(p.x, p.y, Mathf.Lerp(4.2f, 0.9f, k));
        }

        // borde de abajo ondulado y gotitas que se desprenden
        if (lift == 0 && f != SlimeJump && f != SlimeFall)
        {
            foreach (int nx0 in new[] { -7, -6, 6 }) mask[(int)cx + nx0, 1] = false;
            if (f == SlimeLand) { Disc(2.5f, 3.5f, 1.6f); Disc(37.5f, 2.5f, 1.6f); }
        }
        if (f >= SlimeRun && f < SlimeRun + 4)
        {
            Disc(cx - rx - (f % 2 == 0 ? 3f : 4.5f), 3f + lift, 2f);
        }
        if (f == SlimeFall) Disc(cx + 8f, h + 4f, 1.4f);

        // 2) Relleno: gelatina translúcida con núcleo más oscuro y bordes luminosos.
        bool Inside(int x, int y) => x >= 0 && y >= 0 && x < size && y < size && mask[x, y];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                if (!mask[x, y]) continue;
                int depth = 1;
                while (depth < 4 && Inside(x - depth, y) && Inside(x + depth, y) && Inside(x, y - depth) && Inside(x, y + depth)) depth++;

                float t = (y - lift - 1) / h;
                float nx = (x + 0.5f - cx - lean * t) / rx;
                float light = 0.34f + 0.34f * t - 0.16f * nx;
                var core = new Vector2(nx / 0.66f, (t - 0.34f) / 0.27f);
                light -= 0.3f * Mathf.Clamp01((1.25f - core.magnitude) / 0.7f);

                Color32 col = PixelCanvas.Pick(jelly, Mathf.Clamp01(light), x, y);
                if (depth == 1) col = Mix(col, rim, t > 0.6f && nx > 0f ? 0.2f : 0.45f);
                else if (depth <= 3 && t < 0.3f) col = Mix(col, rim, depth == 2 ? 0.6f : 0.3f);     // la luz la atraviesa
                col.a = (byte)(depth >= 3 ? 232 : 255);
                c.Set(x, y, col);
            }
        }

        // 3) Brillo húmedo y burbujas
        for (int i = 0; i <= 10; i++)
        {
            float a = Mathf.Lerp(112f, 160f, i / 10f) * Mathf.Deg2Rad;
            var p = new Vector2(cx + lean * 0.6f + Mathf.Cos(a) * rx * 0.68f, lift + 1 + h * 0.46f + Mathf.Sin(a) * h * 0.37f);
            c.Rect((int)p.x, (int)p.y, i > 2 && i < 8 ? 2 : 1, 1, shine);
        }
        c.Rect((int)(cx - rx * 0.74f), lift + 1 + (int)(h * 0.43f), 1, 2, shine);

        int bx = (int)(cx - rx * 0.56f), by = lift + 1 + (int)(h * 0.2f);
        c.Set(bx, by + 1, rim); c.Set(bx - 1, by, rim); c.Set(bx + 1, by, rim); c.Set(bx, by - 1, rim);
        c.Set(bx, by, shine);
        c.Set((int)(cx + rx * 0.58f), lift + 1 + (int)(h * 0.2f), rim);
        c.Set((int)(cx + rx * 0.3f), lift + 1 + (int)(h * 0.74f), rim);

        c.Outline(line);

        // 4) Ojos negros (mira hacia la derecha). Sin boca.
        int ey = lift + 1 + Mathf.RoundToInt(h * 0.44f);
        int ex = (int)(cx + 2f + lean * 0.5f);
        foreach (int off in new[] { -3, rx < 12f ? 3 : 5 })   // estirado = ojos más juntos
        {
            if (f == SlimeHurt)
            {
                int dir = off < 0 ? 1 : -1;          // ojos apretados: > <
                for (int i = -2; i <= 2; i++)
                {
                    int x = ex + off + dir * (1 - Mathf.Abs(i));
                    c.Set(x, ey + i, eye); c.Set(x + 1, ey + i, eye);
                }
            }
            else if (f == SlimeBlink)
            {
                c.Rect(ex + off - 1, ey, 4, 1, eye);
            }
            else
            {
                int eh = f == SlimeFall || f == SlimeJump ? 7 : f == SlimeLand ? 4 : 6;
                c.Rect(ex + off - 1, ey - eh / 2 + 1, 4, eh - 2, eye);   // óvalo: esquinas recortadas
                c.Rect(ex + off, ey - eh / 2, 2, eh, eye);
            }
        }
        return c.ToSprite(32f, new Vector2(0.5f, 0f));
    }

    // ------------------------------------------------------------------
    //  HONGO ENOJADO
    // ------------------------------------------------------------------
    private static readonly Color32[] Cap = { K(112, 24, 62), K(168, 34, 66), K(218, 56, 66), K(244, 100, 76), K(255, 154, 106) };
    private static readonly Color32[] Stem = { K(148, 112, 112), K(196, 164, 140), K(232, 208, 172), K(252, 236, 202), K(255, 248, 226) };

    private static Sprite BuildMushroom(int f)
    {
        var c = new PixelCanvas(36, 36);
        int bob = f % 2;
        int step = f == 0 ? 2 : (f == 2 ? -2 : 0);

        // pies
        c.Ball(12.5f + step, 3f, 4.5f, 2.8f, Stem, -0.25f);
        c.Ball(23.5f - step, 3f, 4.5f, 2.8f, Stem, -0.25f);
        // tallo / cuerpo
        c.Ball(18f, 10f + bob, 9.5f, 9f, Stem, 0.08f);
        // sombrero: media elipse
        float capY = 16f + bob;
        for (int y = (int)capY - 2; y < 36; y++)
        {
            for (int x = 0; x < 36; x++)
            {
                float dx = (x + 0.5f - 18f) / 16.5f;
                float dy = (y + 0.5f - capY) / 14.5f;
                float d = dx * dx + dy * dy;
                if (d > 1f || y + 0.5f < capY - 2f + dx * dx * 2.5f) continue;
                c.Set(x, y, PixelCanvas.Pick(Cap, PixelCanvas.Light(dx, dy, Mathf.Sqrt(1f - d)), x, y));
            }
        }
        // borde inferior del sombrero
        for (int x = 4; x < 32; x++)
            if (c.Get(x, (int)capY - 1).a > 0) c.Set(x, (int)capY - 1, K(96, 26, 60));
        // manchas
        var spot = K(255, 240, 220); var spotD = K(240, 200, 184);
        c.Ellipse(11f, capY + 8f, 3.4f, 3f, spot);
        c.Ellipse(23f, capY + 10f, 2.8f, 2.3f, spot);
        c.Ellipse(29f, capY + 4f, 1.8f, 2.2f, spotD);
        c.Ellipse(5.5f, capY + 3f, 1.6f, 1.8f, spot);
        c.Ellipse(18f, capY + 3f, 1.4f, 1.2f, spotD);
        // cara enojada (mira hacia la derecha)
        int ey = 10 + bob;
        c.Ellipse(17f, ey, 2.6f, 2.8f, White); c.Ellipse(25f, ey, 2.4f, 2.8f, White);
        c.Rect(17, ey - 2, 2, 3, Ink); c.Rect(25, ey - 2, 2, 3, Ink);
        c.Set(18, ey, White); c.Set(26, ey, White);
        c.Stroke(new Vector2(13.5f, ey + 4.5f), new Vector2(20f, ey + 2f), 1.6f, 1.6f, Ink);
        c.Stroke(new Vector2(28f, ey + 4.5f), new Vector2(22.5f, ey + 2f), 1.6f, 1.6f, Ink);
        c.Rect(19, ey - 5, 5, 1, Ink); c.Set(18, ey - 6, Ink); c.Set(24, ey - 6, Ink);
        c.Set(20, ey - 6, White); // colmillo
        c.Outline(Ink);
        return c.ToSprite(32f, Bottom);
    }

    private static Sprite BuildSquashedMushroom()
    {
        var c = new PixelCanvas(40, 16);
        c.Ball(20f, 2f, 13f, 3f, Stem, 0f);
        c.Ball(20f, 5f, 19f, 6f, Cap, 0f);
        c.Rect(0, 0, 40, 1, Clear);
        c.Ellipse(12f, 7f, 3f, 1.4f, K(255, 240, 220));
        c.Ellipse(27f, 8f, 2.6f, 1.2f, K(255, 240, 220));
        c.Stroke(new Vector2(14, 4), new Vector2(18, 4), 1f, 1f, Ink);
        c.Stroke(new Vector2(23, 4), new Vector2(27, 4), 1f, 1f, Ink);
        c.Outline(Ink);
        return c.ToSprite(32f, Bottom);
    }

    // ------------------------------------------------------------------
    //  MOSCA MOLESTA
    // ------------------------------------------------------------------
    private static Sprite BuildFly(int f)
    {
        var c = new PixelCanvas(40, 34);
        Color32[] body = { K(34, 24, 54), K(58, 42, 86), K(90, 68, 122), K(130, 102, 160), K(176, 148, 200) };
        Color32[] eye = { K(116, 20, 44), K(186, 34, 54), K(240, 66, 62), K(255, 130, 90), K(255, 198, 150) };

        float wing = f == 0 ? 1f : (f == 2 ? -0.35f : 0.35f);
        DrawWing(c, new Vector2(18, 19), new Vector2(7, 20 + wing * 12f), 5.5f);

        // abdomen con rayas
        c.Ball(13f, 13f, 9.5f, 7.5f, body);
        for (int y = 6; y < 21; y++)
            foreach (int x in new[] { 9, 10, 14, 15 })
                if (c.Get(x + (y - 13) / 5, y).a > 0) c.Set(x + (y - 13) / 5, y, body[1]);
        c.Polygon(new[] { new Vector2(4, 11), new Vector2(0.5f, 13), new Vector2(4, 15) }, body[0]);
        // cabeza y ojo
        c.Ball(25f, 15f, 8f, 8f, body, 0.05f);
        c.Ball(28.5f, 17f, 5.2f, 5.8f, eye);
        c.Set(27, 20, White); c.Set(28, 20, White); c.Set(27, 19, White);
        c.Stroke(new Vector2(23, 25), new Vector2(31, 22.5f), 1.6f, 1.6f, Ink); // ceja
        // trompa y patas
        c.Stroke(new Vector2(30, 10), new Vector2(35, 6), 2f, 1f, body[2]);
        int dangle = f % 2;
        c.Stroke(new Vector2(14, 7), new Vector2(12 + dangle, 1), 1f, 1f, body[0]);
        c.Stroke(new Vector2(19, 8), new Vector2(19 - dangle, 2), 1f, 1f, body[0]);
        c.Stroke(new Vector2(24, 8), new Vector2(25 + dangle, 2), 1f, 1f, body[0]);
        c.Outline(Ink);

        DrawWing(c, new Vector2(20, 20), new Vector2(15, 21 + wing * 13f), 6f);
        return c.ToSprite(32f, Center);
    }

    private static void DrawWing(PixelCanvas c, Vector2 root, Vector2 tip, float width)
    {
        Color32 fill = K(214, 236, 255, 170), edge = K(132, 170, 226, 220);
        var dir = tip - root;
        var n = new Vector2(-dir.y, dir.x).normalized * width;
        var mid = root + dir * 0.6f;
        c.Polygon(new[] { root, mid + n, tip + n * 0.4f, tip - n * 0.3f, mid - n * 0.7f }, edge);
        c.Polygon(new[] { root + dir * 0.08f, mid + n * 0.7f, tip + n * 0.15f, mid - n * 0.45f }, fill);
        c.Stroke(root, tip, 1f, 1f, edge);
    }

    // ------------------------------------------------------------------
    //  SAPO CORRUPTO (jefe)
    // ------------------------------------------------------------------
    private static Sprite BuildToad(int f)
    {
        var c = new PixelCanvas(120, 108);
        Color32[] skin = { K(22, 54, 66), K(36, 86, 84), K(54, 120, 96), K(88, 158, 108), K(140, 192, 122) };
        Color32[] belly = { K(104, 116, 96), K(150, 164, 112), K(194, 206, 132), K(226, 232, 164), K(246, 246, 200) };
        Color32[] crystal = { K(58, 20, 92), K(104, 36, 142), K(158, 62, 196), K(208, 112, 232), K(246, 188, 255) };
        Color32 wart = K(132, 56, 168), wartL = K(200, 118, 228);

        float rx = 41f, ry = 27f, baseY = 6f, lift = 0f;
        if (f == 1) { rx = 40f; ry = 28.5f; }
        if (f == ToadCrouch) { rx = 46f; ry = 22f; baseY = 2f; }
        if (f == ToadRise) { rx = 34f; ry = 32f; lift = 14f; }
        if (f == ToadFall) { rx = 37f; ry = 29f; lift = 10f; }
        if (f == ToadHurt) { rx = 44f; ry = 24f; baseY = 3f; }
        float cx = 60f, cy = baseY + ry + lift;

        // cristales de corrupción en la espalda
        DrawCrystal(c, crystal, new Vector2(cx - 26, cy + ry * 0.45f), new Vector2(cx - 40, cy + ry + 13), 8f);
        DrawCrystal(c, crystal, new Vector2(cx - 8, cy + ry * 0.75f), new Vector2(cx - 12, cy + ry + 22), 9f);
        DrawCrystal(c, crystal, new Vector2(cx + 14, cy + ry * 0.7f), new Vector2(cx + 20, cy + ry + 15), 7f);

        // patas traseras
        if (f == ToadRise)
        {
            c.Stroke(new Vector2(cx - 24, cy - 10), new Vector2(cx - 38, 4), 16f, 8f, skin[1]);
            c.Stroke(new Vector2(cx + 24, cy - 10), new Vector2(cx + 38, 4), 16f, 8f, skin[1]);
            c.Ball(cx - 41, 4, 12, 4.5f, skin, -0.1f); c.Ball(cx + 41, 4, 12, 4.5f, skin, -0.1f);
        }
        else
        {
            c.Ball(cx - rx + 6, baseY + 12 + lift * 0.4f, 17f, 14f, skin, -0.12f);
            c.Ball(cx + rx - 6, baseY + 12 + lift * 0.4f, 17f, 14f, skin, -0.12f);
        }

        // cuerpo, panza y ojos
        c.Ball(cx, cy, rx, ry, skin);
        c.Ball(cx + 2, cy - ry * 0.34f, rx * 0.66f, ry * 0.6f, belly);
        float eyeY = cy + ry * 0.82f;
        c.Ball(cx - 20, eyeY, 14, 13, skin, 0.05f);
        c.Ball(cx + 22, eyeY, 14, 13, skin, 0.05f);
        foreach (float ox in new[] { -19f, 23f })
        {
            if (f == ToadHurt)
            {
                c.Stroke(new Vector2(cx + ox - 6, eyeY + 4), new Vector2(cx + ox + 5, eyeY - 2), 2.4f, 2.4f, Ink);
                c.Stroke(new Vector2(cx + ox - 6, eyeY - 4), new Vector2(cx + ox + 5, eyeY + 2), 2.4f, 2.4f, Ink);
                continue;
            }
            c.Ellipse(cx + ox, eyeY, 9f, 9f, K(120, 70, 24));
            c.Ellipse(cx + ox, eyeY, 8f, 8f, K(255, 206, 46));
            c.Ellipse(cx + ox - 1, eyeY + 1, 6f, 6f, K(255, 240, 110));
            c.Ellipse(cx + ox + 1.5f, eyeY - 0.5f, 2f, 6f, Ink);
            c.Rect((int)(cx + ox - 4), (int)eyeY + 2, 3, 3, White);
        }
        // párpados enojados
        c.Stroke(new Vector2(cx - 33, eyeY + 14), new Vector2(cx - 9, eyeY + 5), 6f, 5f, skin[1]);
        c.Stroke(new Vector2(cx + 37, eyeY + 14), new Vector2(cx + 13, eyeY + 5), 6f, 5f, skin[1]);

        // boca con colmillos
        float my = cy + ry * 0.16f;
        float open = f == ToadRise || f == ToadFall || f == ToadHurt ? 8f : 2.6f;
        for (int x = (int)(cx - rx * 0.7f); x <= (int)(cx + rx * 0.72f); x++)
        {
            float u = (x - cx) / (rx * 0.72f);
            int yy = (int)(my - 4f * (1f - u * u));
            int hh = Mathf.Max(2, (int)(open * (1f - u * u)) + 1);
            for (int y = yy - hh / 2; y <= yy + hh / 2; y++)
                c.Set(x, y, open > 4f && y < yy - hh / 6 ? K(158, 52, 90) : Ink);
            c.Set(x, yy + hh / 2 + 1, skin[0]);
        }
        foreach (float ox in new[] { -20f, -8f, 14f, 24f })
        {
            float u = ox / (rx * 0.72f);
            float yy = my - 4f * (1f - u * u) + open * 0.45f * (1f - u * u) + 1f;
            c.Polygon(new[] { new Vector2(cx + ox - 2.5f, yy), new Vector2(cx + ox + 2.5f, yy), new Vector2(cx + ox, yy - 6) }, K(250, 246, 226));
        }
        // fosas nasales
        c.Rect((int)cx - 4, (int)(cy + ry * 0.42f), 3, 2, skin[0]);
        c.Rect((int)cx + 5, (int)(cy + ry * 0.42f), 3, 2, skin[0]);
        // verrugas corruptas
        foreach (var w in new[] { new Vector3(-31, 6, 4.5f), new Vector3(-24, -8, 2.6f), new Vector3(33, 2, 4f), new Vector3(29, 14, 2.4f), new Vector3(-12, 17, 2.8f) })
        {
            float wx = cx + w.x * rx / 41f, wy = cy + w.y * ry / 27f;
            c.Circle(wx, wy, w.z, wart);
            c.Circle(wx - w.z * 0.3f, wy + w.z * 0.3f, w.z * 0.45f, wartL);
        }
        // patas delanteras
        float handY = f == ToadRise ? cy - ry - 2 : (f == ToadFall ? cy - ry + 2 : 3f);
        foreach (float s in new[] { -1f, 1f })
        {
            c.Stroke(new Vector2(cx + s * 22, cy - ry * 0.45f), new Vector2(cx + s * 27, handY + 2), 11f, 8f, skin[2]);
            c.Ball(cx + s * 28, handY + 1, 10f, 3.8f, skin, 0.08f);
            c.Circle(cx + s * 22, handY, 2.4f, skin[3]);
            c.Circle(cx + s * 35, handY, 2.4f, skin[3]);
        }
        c.Outline(Ink);
        return c.ToSprite(32f, Bottom);
    }

    private static void DrawCrystal(PixelCanvas c, Color32[] ramp, Vector2 root, Vector2 tip, float width)
    {
        var dir = tip - root;
        var n = new Vector2(-dir.y, dir.x).normalized * width;
        var shoulder = root + dir * 0.65f;
        c.Polygon(new[] { root + n, shoulder + n * 0.75f, tip, root }, ramp[3]);
        c.Polygon(new[] { root, tip, shoulder - n * 0.75f, root - n }, ramp[1]);
        c.Stroke(root, tip, 1.4f, 1f, ramp[4]);
    }
}
