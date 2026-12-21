using UnityEngine;

/// <summary>Tipos de tile del Tilemap.</summary>
public enum TileKind { Grass, GrassLeft, GrassRight, GrassBoth, Dirt, DirtLeft, DirtRight, Deep, LogLeft, LogMiddle, LogRight }

/// <summary>Tiles del terreno. Hay una paleta por zona (0 bosque, 1 corrupto, 2 guarida).</summary>
public static partial class SpriteLibrary
{
    private static readonly Color32[][] GrassRamps =
    {
        new[] { K(28, 94, 72), K(50, 138, 70), K(96, 188, 68), K(166, 228, 84) },
        new[] { K(50, 36, 96), K(84, 54, 130), K(128, 80, 160), K(190, 128, 204) },
        new[] { K(18, 54, 64), K(32, 90, 78), K(62, 128, 84), K(130, 176, 92) },
    };

    private static readonly Color32[][] DirtRamps =
    {
        new[] { K(62, 32, 50), K(98, 56, 54), K(134, 82, 60), K(174, 116, 74) },
        new[] { K(30, 24, 52), K(50, 38, 70), K(72, 54, 88), K(104, 80, 112) },
        new[] { K(22, 22, 42), K(36, 36, 58), K(52, 54, 72), K(80, 80, 94) },
    };

    public static Sprite Terrain(int zone, TileKind kind, int variant) =>
        One("tile" + zone + kind + variant, () => BuildTile(zone, kind, variant));

    private static Sprite BuildTile(int zone, TileKind kind, int variant)
    {
        var c = new PixelCanvas(32, 32);
        if (kind == TileKind.LogLeft || kind == TileKind.LogMiddle || kind == TileKind.LogRight)
        {
            DrawLog(c, zone, kind, variant);
            return c.ToSprite(32f, Center);
        }

        var dirt = DirtRamps[zone];
        var grass = GrassRamps[zone];
        bool deep = kind == TileKind.Deep;

        // tierra con manchas
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float n = Hash(x / 3 + variant * 17, y / 3 + variant * 5) * 0.65f + Hash(x + variant * 31, y + zone * 7) * 0.35f;
                var col = n < 0.22f ? dirt[deep ? 0 : 1] : dirt[deep ? 1 : 2];
                if (n > 0.86f && !deep) col = Mix(dirt[2], dirt[3], 0.5f);
                c.Set(x, y, col);
            }
        }
        // piedras
        int stones = deep ? 1 : 2;
        for (int i = 0; i < stones; i++)
        {
            float sx = 6 + Hash(variant + i * 11, zone + 3) * 20, sy = 5 + Hash(variant + i * 7, zone + 9) * 18;
            float r = 2.2f + Hash(i + variant, 61) * 2.2f;
            c.Ball(sx, sy, r + 0.6f, r * 0.75f, dirt, deep ? -0.12f : 0.12f);
        }

        bool top = kind == TileKind.Grass || kind == TileKind.GrassLeft || kind == TileKind.GrassRight || kind == TileKind.GrassBoth;
        bool left = kind == TileKind.GrassLeft || kind == TileKind.DirtLeft || kind == TileKind.GrassBoth;
        bool right = kind == TileKind.GrassRight || kind == TileKind.DirtRight || kind == TileKind.GrassBoth;

        // borde sombreado en los costados expuestos
        for (int y = 0; y < 32; y++)
        {
            if (left) { c.Set(0, y, Ink); c.Set(1, y, dirt[0]); c.Set(2, y, dirt[0]); c.Set(3, y, dirt[3]); }
            if (right) { c.Set(31, y, Ink); c.Set(30, y, dirt[0]); c.Set(29, y, dirt[0]); c.Set(28, y, dirt[1]); }
        }

        if (top)
        {
            for (int x = 0; x < 32; x++)
            {
                // flecos de pasto: la onda se repite cada 32 px, así los tiles encajan
                int depth = 9 + Mathf.RoundToInt(Mathf.Sin(x / 32f * Mathf.PI * 8f) * 2f + (Hash(x, variant + 5) - 0.5f) * 3f);
                for (int d = 0; d < depth; d++)
                {
                    int y = 31 - d;
                    Color32 col = d == 0 ? grass[3] : (d < 4 ? grass[2] : (d < depth - 2 ? grass[1] : grass[0]));
                    if (d > 0 && d < 5 && Hash(x * 3 + variant, d * 5) > 0.82f) col = grass[3];
                    c.Set(x, y, col);
                }
                c.Set(x, 31 - depth, dirt[0]);
                c.Set(x, 30 - depth, dirt[0]);
            }
            if (left)
            {
                for (int y = 14; y < 32; y++)
                {
                    int w = 3 + (Hash(y / 2, 3 + variant) > 0.5f ? 2 : 0);
                    for (int x = 0; x < w; x++) c.Set(x, y, x == 0 ? grass[0] : grass[1]);
                }
                c.Set(0, 31, Clear); c.Set(1, 31, Clear); c.Set(0, 30, Clear); c.Set(2, 31, grass[2]);
            }
            if (right)
            {
                for (int y = 14; y < 32; y++)
                {
                    int w = 3 + (Hash(y / 2, 9 + variant) > 0.5f ? 2 : 0);
                    for (int x = 0; x < w; x++) c.Set(31 - x, y, x == 0 ? grass[0] : grass[1]);
                }
                c.Set(31, 31, Clear); c.Set(30, 31, Clear); c.Set(31, 30, Clear);
            }
        }
        return c.ToSprite(32f, Center);
    }

    /// <summary>Plataforma flotante: un tronco tumbado con musgo.</summary>
    private static void DrawLog(PixelCanvas c, int zone, TileKind kind, int variant)
    {
        Color32[] bark = zone == 0
            ? new[] { K(70, 36, 44), K(116, 68, 48), K(160, 102, 58), K(204, 142, 74) }
            : new[] { K(46, 30, 58), K(78, 52, 82), K(112, 80, 104), K(152, 116, 132) };
        var grass = GrassRamps[zone];

        for (int y = 12; y < 30; y++)
        {
            float t = (y - 12) / 17f;
            var col = t > 0.72f ? bark[3] : (t > 0.4f ? bark[2] : (t > 0.15f ? bark[1] : bark[0]));
            for (int x = 0; x < 32; x++)
            {
                var px = col;
                if (Hash((x + variant * 13) / 5, y) > 0.8f && y < 27) px = bark[0];
                c.Set(x, y, px);
            }
        }
        for (int x = 0; x < 32; x++)
        {
            c.Set(x, 11, Ink);
            int moss = 2 + Mathf.RoundToInt(Mathf.Sin(x / 32f * Mathf.PI * 6f) + Hash(x, 12 + variant) * 1.5f);
            c.Set(x, 31, grass[3]);
            c.Set(x, 30, grass[2]);
            for (int d = 0; d < moss; d++) c.Set(x, 29 - d, d < moss - 1 ? grass[2] : grass[1]);
        }
        // musgo colgante
        for (int i = 0; i < 2; i++)
        {
            int x = 5 + (int)(Hash(i + variant * 3, 71) * 22);
            int len = 3 + (int)(Hash(i + variant, 73) * 6);
            for (int y = 10; y > 10 - len; y--) c.Set(x, y, grass[1]);
            c.Set(x, 10 - len, grass[2]);
        }

        if (kind == TileKind.LogLeft || kind == TileKind.LogRight)
        {
            float ex = kind == TileKind.LogLeft ? 7f : 25f;
            if (kind == TileKind.LogLeft) c.Rect(0, 0, 7, 30, Clear);
            else c.Rect(25, 0, 7, 30, Clear);
            c.Ellipse(ex, 21f, 6.5f, 9.6f, Ink);
            c.Ellipse(ex, 21f, 5.5f, 8.6f, K(226, 178, 112));
            c.Ellipse(ex, 21f, 3.5f, 5.8f, K(178, 122, 74));
            c.Ellipse(ex, 21f, 2.2f, 3.8f, K(232, 188, 122));
            c.Ellipse(ex, 21f, 0.9f, 1.6f, K(150, 98, 62));
        }
    }
}
