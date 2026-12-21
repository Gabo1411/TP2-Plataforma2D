using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Fuente pixel-art propia (5x7) definida en código, con acentos y signos del español.
/// Convierte un texto en un Sprite con contorno, listo para la interfaz o el mundo.
/// </summary>
public static class PixelFont
{
    private const int GlyphW = 5, GlyphH = 7, AccentRows = 3, Advance = 6, LineHeight = 12;

    // Cada letra: 7 filas de arriba hacia abajo; cada número es una fila de 5 bits.
    private static readonly Dictionary<char, int[]> glyphs = new Dictionary<char, int[]>
    {
        {'A', new[]{14,17,17,31,17,17,17}}, {'B', new[]{30,17,17,30,17,17,30}}, {'C', new[]{14,17,16,16,16,17,14}},
        {'D', new[]{30,17,17,17,17,17,30}}, {'E', new[]{31,16,16,30,16,16,31}}, {'F', new[]{31,16,16,30,16,16,16}},
        {'G', new[]{14,17,16,23,17,17,15}}, {'H', new[]{17,17,17,31,17,17,17}}, {'I', new[]{14,4,4,4,4,4,14}},
        {'J', new[]{7,2,2,2,2,18,12}},      {'K', new[]{17,18,20,24,20,18,17}}, {'L', new[]{16,16,16,16,16,16,31}},
        {'M', new[]{17,27,21,21,17,17,17}}, {'N', new[]{17,25,25,21,19,19,17}}, {'O', new[]{14,17,17,17,17,17,14}},
        {'P', new[]{30,17,17,30,16,16,16}}, {'Q', new[]{14,17,17,17,21,18,13}}, {'R', new[]{30,17,17,30,20,18,17}},
        {'S', new[]{15,16,16,14,1,1,30}},   {'T', new[]{31,4,4,4,4,4,4}},       {'U', new[]{17,17,17,17,17,17,14}},
        {'V', new[]{17,17,17,17,17,10,4}},  {'W', new[]{17,17,17,21,21,27,17}}, {'X', new[]{17,17,10,4,10,17,17}},
        {'Y', new[]{17,17,10,4,4,4,4}},     {'Z', new[]{31,1,2,4,8,16,31}},
        {'0', new[]{14,17,19,21,25,17,14}}, {'1', new[]{4,12,4,4,4,4,14}},      {'2', new[]{14,17,1,2,4,8,31}},
        {'3', new[]{30,1,1,14,1,1,30}},     {'4', new[]{2,6,10,18,31,2,2}},     {'5', new[]{31,16,30,1,1,17,14}},
        {'6', new[]{6,8,16,30,17,17,14}},   {'7', new[]{31,1,2,4,8,8,8}},       {'8', new[]{14,17,17,14,17,17,14}},
        {'9', new[]{14,17,17,15,1,2,12}},
        {'.', new[]{0,0,0,0,0,12,12}},      {',', new[]{0,0,0,0,12,4,8}},       {':', new[]{0,12,12,0,12,12,0}},
        {';', new[]{0,12,12,0,12,4,8}},     {'!', new[]{4,4,4,4,4,0,4}},        {'¡', new[]{4,0,4,4,4,4,4}},
        {'?', new[]{14,17,1,2,4,0,4}},      {'¿', new[]{4,0,4,8,16,17,14}},     {'-', new[]{0,0,0,31,0,0,0}},
        {'+', new[]{0,4,4,31,4,4,0}},       {'/', new[]{1,1,2,4,8,16,16}},      {'(', new[]{2,4,8,8,8,4,2}},
        {')', new[]{8,4,2,2,2,4,8}},        {'"', new[]{10,10,0,0,0,0,0}},      {'\'', new[]{4,4,0,0,0,0,0}},
        {'·', new[]{0,0,0,12,12,0,0}},      {'x', new[]{0,0,17,10,4,10,17}},    {'%', new[]{24,25,2,4,8,19,3}},
        {'<', new[]{2,4,8,16,8,4,2}},       {'>', new[]{8,4,2,1,2,4,8}},        {'^', new[]{4,14,21,4,4,4,4}},
        {'_', new[]{4,4,4,4,21,14,4}},      {'*', new[]{10,31,31,31,14,4,0}},
    };

    private static readonly Dictionary<char, (char letter, char mark)> accented = new Dictionary<char, (char, char)>
    {
        {'Á', ('A', '´')}, {'É', ('E', '´')}, {'Í', ('I', '´')}, {'Ó', ('O', '´')}, {'Ú', ('U', '´')},
        {'Ü', ('U', '¨')}, {'Ñ', ('N', '~')},
    };

    private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static Vector2Int Measure(string text)
    {
        var lines = text.Split('\n');
        int longest = 0;
        foreach (var l in lines) longest = Mathf.Max(longest, l.Length);
        return new Vector2Int(Mathf.Max(1, longest * Advance + 1), lines.Length * LineHeight);
    }

    /// <summary>Devuelve el texto dibujado (blanco con contorno oscuro; se colorea con el tinte del componente).</summary>
    public static Sprite Render(string text, bool centered = true)
    {
        string key = (centered ? "c|" : "l|") + text;
        if (cache.TryGetValue(key, out var cached) && cached != null) return cached;

        var size = Measure(text);
        var canvas = new PixelCanvas(size.x, size.y);
        var lines = text.Split('\n');
        var white = PixelCanvas.Rgb(255, 255, 255);
        var soft = PixelCanvas.Rgb(214, 222, 232);

        for (int l = 0; l < lines.Length; l++)
        {
            string line = lines[l];
            int width = line.Length * Advance - 1;
            int x0 = centered ? Mathf.Max(1, (size.x - width) / 2) : 1;
            int baseY = size.y - (l + 1) * LineHeight + 1;
            for (int i = 0; i < line.Length; i++)
                DrawGlyph(canvas, line[i], x0 + i * Advance, baseY, white, soft);
        }
        canvas.Outline(PixelCanvas.Rgb(22, 18, 38));

        var sprite = canvas.ToSprite(32f, new Vector2(0.5f, 0.5f));
        cache[key] = sprite;
        return sprite;
    }

    private static void DrawGlyph(PixelCanvas c, char ch, int x, int y, Color32 top, Color32 bottom)
    {
        char mark = '\0';
        if (ch != 'x') ch = char.ToUpperInvariant(ch);
        if (accented.TryGetValue(ch, out var a)) { ch = a.letter; mark = a.mark; }
        if (!glyphs.TryGetValue(ch, out var rows)) return;

        for (int r = 0; r < GlyphH; r++)
            for (int b = 0; b < GlyphW; b++)
                if ((rows[r] & (16 >> b)) != 0)
                    c.Set(x + b, y + GlyphH - 1 - r, r < 4 ? top : bottom);

        int ay = y + GlyphH + 1;
        if (mark == '´') { c.Set(x + 2, ay, top); c.Set(x + 3, ay + 1, top); }
        else if (mark == '¨') { c.Set(x + 1, ay, top); c.Set(x + 3, ay, top); }
        else if (mark == '~') { c.Set(x + 1, ay, top); c.Set(x + 2, ay + 1, top); c.Set(x + 3, ay, top); c.Set(x + 4, ay + 1, top); }
    }
}
