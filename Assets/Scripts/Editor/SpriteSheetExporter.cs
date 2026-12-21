using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Menú TP2 ▸ Exportar sprite sheets: guarda en la carpeta SpriteSheets/ (fuera de Assets)
/// los dibujos que el juego genera por código, ordenados por categoría.
/// </summary>
public static class SpriteSheetExporter
{
    private const int Margin = 16, Gap = 8, MaxWidth = 1400;
    private static readonly Color32 Back = new Color32(46, 50, 70, 255);
    private static readonly Color32 Cell = new Color32(62, 68, 92, 255);
    private static readonly Color32 Title = new Color32(255, 240, 200, 255);

    private class Row
    {
        public string label;
        public Sprite[] sprites;
    }

    [MenuItem("TP2/Exportar sprite sheets")]
    public static void Export()
    {
        string folder = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SpriteSheets");
        Directory.CreateDirectory(folder);

        Save(folder, "jugador", 4,
            R("SLIME: QUIETO 1-3, PARPADEO 4, CORRER 5-8, SALTO 9, CAÍDA 10, GOLPE 11, ATERRIZAJE 12", SpriteLibrary.SlimeGreen),
            R("SLIME CON LA FRESA MÁGICA", SpriteLibrary.SlimeRed));

        Save(folder, "enemigos", 3,
            R("HONGO ENOJADO: CAMINAR", SpriteLibrary.Mushroom),
            R("HONGO ENOJADO: APLASTADO", SpriteLibrary.MushroomSquashed),
            R("MOSCA MOLESTA: VOLAR", SpriteLibrary.Fly),
            R("SAPO CORRUPTO: QUIETO 1-2, AGACHADO 3, SUBIENDO 4, CAYENDO 5, GOLPEADO 6", SpriteLibrary.Toad));

        Save(folder, "objetos", 3,
            R("GOTA DE ROCÍO", SpriteLibrary.DewDrop),
            R("FRESA MÁGICA Y BAYA DE VIDA", SpriteLibrary.Strawberry, SpriteLibrary.LifeBerry),
            R("CORAZÓN LLENO Y VACÍO", SpriteLibrary.Heart, SpriteLibrary.HeartEmpty),
            R("SETA SALTARINA", SpriteLibrary.BounceShroom),
            R("ZARZAS, CARTEL Y GLOBO DE TEXTO", SpriteLibrary.Thorns, SpriteLibrary.Sign, SpriteLibrary.Bubble),
            R("AGUA", SpriteLibrary.Water),
            R("ÁRBOL MADRE: CORRUPTO Y REVIVIDO", SpriteLibrary.MotherTree),
            R("BARRERA DE CRISTALES DEL SAPO",
                SpriteLibrary.CrystalSpike(224, 6, 13), SpriteLibrary.CrystalSpike(170, -14, 11),
                SpriteLibrary.CrystalSpike(146, 16, 11), SpriteLibrary.CrystalSpike(92, -4, 9),
                SpriteLibrary.CrystalSpike(74, 18, 8), SpriteLibrary.CrystalRubble));

        var terrain = new List<Row>();
        var decor = new List<Row>();
        var backgrounds = new List<Row>
        {
            R("SOL, LUNA Y RAYO DE LUZ", SpriteLibrary.Sun, SpriteLibrary.Moon, SpriteLibrary.LightShaft),
            R("NUBES", SpriteLibrary.Clouds),
        };
        for (int zone = 0; zone < 3; zone++)
        {
            string name = "ZONA " + (zone + 1);
            var tiles = new List<Sprite>();
            foreach (TileKind kind in Enum.GetValues(typeof(TileKind)))
                tiles.Add(SpriteLibrary.Terrain(zone, kind, 0));
            terrain.Add(R(name + ": PASTO, TIERRA Y TRONCOS", tiles.ToArray()));

            decor.Add(R(name + ": ÁRBOLES Y ARBUSTO",
                SpriteLibrary.BigTree(zone, 0), SpriteLibrary.BigTree(zone, 1), SpriteLibrary.Bush(zone)));
            decor.Add(R(name + ": PASTOS, ROCA Y SETAS LUMINOSAS",
                SpriteLibrary.Tuft(zone, 0), SpriteLibrary.Tuft(zone, 1), SpriteLibrary.Tuft(zone, 2),
                SpriteLibrary.Rock(zone), SpriteLibrary.GlowShroom(zone)));

            backgrounds.Add(R(name + ": CIELO", SpriteLibrary.Sky(zone)));
            backgrounds.Add(R(name + ": FONDO LEJANO", SpriteLibrary.FarLayer(zone)));
            backgrounds.Add(R(name + ": FONDO MEDIO", SpriteLibrary.MidLayer(zone)));
            backgrounds.Add(R(name + ": FONDO CERCANO", SpriteLibrary.NearLayer(zone)));
        }
        decor.Add(R("FLORES, CRISTALES Y JUNCOS",
            SpriteLibrary.Flower(0), SpriteLibrary.Flower(1), SpriteLibrary.Flower(2),
            SpriteLibrary.Crystal, SpriteLibrary.Reeds));

        Save(folder, "terreno", 3, terrain.ToArray());
        Save(folder, "decoracion", 2, decor.ToArray());
        Save(folder, "fondos", 1, backgrounds.ToArray());
        Debug.Log("Sprite sheets guardadas en " + folder);
    }

    private static Row R(string label, params Sprite[] sprites) => new Row { label = label, sprites = sprites };

    /// <summary>Acomoda las filas (título + cuadros en fila) y escribe el PNG.</summary>
    private static void Save(string folder, string name, int scale, params Row[] rows)
    {
        // primera pasada: dónde va cada cosa, contando desde arriba
        var placed = new List<(Sprite sprite, int x, int top, int scale, bool isLabel, int cellWidth, int cellHeight)>();
        int y = Margin, width = 0;
        foreach (var row in rows)
        {
            var label = PixelFont.Render(row.label, false);
            placed.Add((label, Margin, y, 2, true, 0, 0));
            width = Mathf.Max(width, Margin * 2 + (int)label.rect.width * 2);
            y += (int)label.rect.height * 2 + Gap;

            int cellW = 0, cellH = 0;
            foreach (var s in row.sprites)
            {
                cellW = Mathf.Max(cellW, (int)s.rect.width * scale);
                cellH = Mathf.Max(cellH, (int)s.rect.height * scale);
            }
            int x = Margin;
            foreach (var s in row.sprites)
            {
                if (x > Margin && x + cellW + Margin > MaxWidth) { x = Margin; y += cellH + Gap; }
                placed.Add((s, x, y, scale, false, cellW, cellH));
                width = Mathf.Max(width, x + cellW + Margin);
                x += cellW + Gap;
            }
            y += cellH + Margin;
        }

        int height = y;
        var pixels = new Color32[width * height];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Back;

        foreach (var p in placed)
        {
            var rect = p.sprite.rect;
            var source = p.sprite.texture.GetPixels32();
            int sourceWidth = p.sprite.texture.width;
            int w = (int)rect.width * p.scale, h = (int)rect.height * p.scale;
            int left = p.x, bottom = height - p.top - (p.isLabel ? h : p.cellHeight);
            if (!p.isLabel)
            {
                for (int cy = 0; cy < p.cellHeight; cy++)
                    for (int cx = 0; cx < p.cellWidth; cx++)
                        pixels[(bottom + cy) * width + left + cx] = Cell;
                left += (p.cellWidth - w) / 2;   // centrado y apoyado abajo
            }

            for (int sy = 0; sy < h; sy++)
            {
                for (int sx = 0; sx < w; sx++)
                {
                    Color32 c = source[((int)rect.y + sy / p.scale) * sourceWidth + (int)rect.x + sx / p.scale];
                    if (c.a == 0) continue;
                    if (p.isLabel) c = (Color32)((Color)c * (Color)Title);   // teñir sin perder el borde oscuro
                    int i = (bottom + sy) * width + left + sx;
                    var mixed = Color32.Lerp(pixels[i], c, c.a / 255f);
                    mixed.a = 255;
                    pixels[i] = mixed;
                }
            }
        }

        var sheet = new Texture2D(width, height, TextureFormat.RGBA32, false);
        sheet.SetPixels32(pixels);
        File.WriteAllBytes(Path.Combine(folder, name + ".png"), sheet.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(sheet);
    }
}
