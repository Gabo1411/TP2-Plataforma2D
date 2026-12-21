using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Biblioteca de sprites generados por código (no se importa ninguna imagen).
/// Cada sprite se dibuja una sola vez con PixelCanvas y se guarda en caché.
/// Está dividida en varios archivos (clase parcial): personajes, objetos, terreno, decorado y fondos.
/// Escala: 32 pixeles = 1 unidad del mundo.
/// </summary>
public static partial class SpriteLibrary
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

    private static Sprite[] Frames(string key, int count, Func<int, Sprite> build) => Get(key, () =>
    {
        var frames = new Sprite[count];
        for (int i = 0; i < count; i++) frames[i] = build(i);
        return frames;
    });

    private static Color32 K(int r, int g, int b, int a = 255) => PixelCanvas.Rgb(r, g, b, a);
    private static Color32 Mix(Color32 a, Color32 b, float t) => Color32.Lerp(a, b, t);

    private static readonly Color32 Ink = K(30, 22, 46);
    private static readonly Color32 White = K(255, 255, 255);
    private static readonly Color32 Clear = new Color32(0, 0, 0, 0);
    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 Bottom = new Vector2(0.5f, 0f);

    /// <summary>Ruido determinista 0..1 por pixel.</summary>
    private static float Hash(int x, int y)
    {
        unchecked
        {
            int h = x * 374761393 + y * 668265263;
            h = (h ^ (h >> 13)) * 1274126177;
            return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
        }
    }
}
