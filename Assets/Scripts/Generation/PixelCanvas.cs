using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lienzo de pixel-art en memoria. Todos los gráficos del juego se dibujan con esta clase
/// (figuras, sombreado por rampas de color, contornos) y se convierten en Sprites en tiempo de ejecución.
/// El origen (0,0) es la esquina inferior izquierda.
/// </summary>
public sealed class PixelCanvas
{
    public int Width { get; }
    public int Height { get; }

    /// <summary>Si está activo, lo que se sale por un costado entra por el otro (fondos que se repiten).</summary>
    public bool WrapX { get; set; }

    private readonly Color32[] px;

    private static readonly float[] Bayer = { 0f, 8f, 2f, 10f, 12f, 4f, 14f, 6f, 3f, 11f, 1f, 9f, 15f, 7f, 13f, 5f };

    public PixelCanvas(int width, int height)
    {
        Width = width;
        Height = height;
        px = new Color32[width * height];
    }

    public static Color32 Rgb(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);

    /// <summary>Umbral de tramado (0..1) para mezclar dos tonos sin degradado liso.</summary>
    public static float Dither(int x, int y) => (Bayer[(y & 3) * 4 + (x & 3)] + 0.5f) / 16f;

    /// <summary>Elige un tono de la rampa (de oscuro a claro) según t (0..1), tramando el paso entre tonos.</summary>
    public static Color32 Pick(Color32[] ramp, float t, int x, int y, float ditherAmount = 0.5f)
    {
        float v = Mathf.Clamp01(t) * (ramp.Length - 1);
        v += (Dither(x, y) - 0.5f) * ditherAmount;
        return ramp[Mathf.Clamp(Mathf.RoundToInt(v), 0, ramp.Length - 1)];
    }

    private bool Index(int x, int y, out int i)
    {
        if (WrapX) x = ((x % Width) + Width) % Width;
        i = y * Width + x;
        return x >= 0 && y >= 0 && x < Width && y < Height;
    }

    public void Set(int x, int y, Color32 c)
    {
        if (Index(x, y, out int i)) px[i] = c;
    }

    public Color32 Get(int x, int y) => Index(x, y, out int i) ? px[i] : new Color32(0, 0, 0, 0);

    /// <summary>Pinta mezclando con lo que ya había (para colores semitransparentes).</summary>
    public void Blend(int x, int y, Color32 c)
    {
        if (!Index(x, y, out int i)) return;
        var d = px[i];
        if (d.a == 0) { px[i] = c; return; }
        float a = c.a / 255f;
        var r = Color32.Lerp(d, c, a);
        r.a = (byte)Mathf.Max(d.a, c.a);
        px[i] = r;
    }

    public void Rect(int x, int y, int w, int h, Color32 c)
    {
        for (int j = y; j < y + h; j++)
            for (int i = x; i < x + w; i++)
                Set(i, j, c);
    }

    public void Ellipse(float cx, float cy, float rx, float ry, Color32 c)
    {
        int x0 = Mathf.FloorToInt(cx - rx), x1 = Mathf.CeilToInt(cx + rx);
        int y0 = Mathf.FloorToInt(cy - ry), y1 = Mathf.CeilToInt(cy + ry);
        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                float dx = (x + 0.5f - cx) / rx, dy = (y + 0.5f - cy) / ry;
                if (dx * dx + dy * dy <= 1f) Set(x, y, c);
            }
        }
    }

    public void Circle(float cx, float cy, float r, Color32 c) => Ellipse(cx, cy, r, r, c);

    /// <summary>Elipse sombreada como si fuera una esfera iluminada desde arriba a la izquierda.</summary>
    public void Ball(float cx, float cy, float rx, float ry, Color32[] ramp, float bias = 0f)
    {
        int x0 = Mathf.FloorToInt(cx - rx), x1 = Mathf.CeilToInt(cx + rx);
        int y0 = Mathf.FloorToInt(cy - ry), y1 = Mathf.CeilToInt(cy + ry);
        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                float dx = (x + 0.5f - cx) / rx, dy = (y + 0.5f - cy) / ry;
                float d = dx * dx + dy * dy;
                if (d > 1f) continue;
                Set(x, y, Pick(ramp, Light(dx, dy, Mathf.Sqrt(1f - d)) + bias, x, y));
            }
        }
    }

    /// <summary>Cuánta luz (0..1) recibe un punto con esa normal.</summary>
    public static float Light(float nx, float ny, float nz) =>
        Mathf.Clamp01((-0.45f * nx + 0.6f * ny + 0.66f * nz) * 0.62f + 0.38f);

    public void Polygon(IList<Vector2> pts, Color32 c) => Polygon(pts, (x, y) => c);

    /// <summary>Polígono relleno; el color de cada pixel lo decide la función.</summary>
    public void Polygon(IList<Vector2> pts, Func<int, int, Color32> color)
    {
        float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
        foreach (var p in pts)
        {
            minX = Mathf.Min(minX, p.x); maxX = Mathf.Max(maxX, p.x);
            minY = Mathf.Min(minY, p.y); maxY = Mathf.Max(maxY, p.y);
        }
        for (int y = Mathf.FloorToInt(minY); y <= Mathf.CeilToInt(maxY); y++)
        {
            for (int x = Mathf.FloorToInt(minX); x <= Mathf.CeilToInt(maxX); x++)
            {
                if (Inside(pts, new Vector2(x + 0.5f, y + 0.5f))) Set(x, y, color(x, y));
            }
        }
    }

    private static bool Inside(IList<Vector2> poly, Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
        {
            Vector2 a = poly[i], b = poly[j];
            if ((a.y > p.y) != (b.y > p.y) && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x)
                inside = !inside;
        }
        return inside;
    }

    /// <summary>Línea que va del grosor w0 al grosor w1 (ramas, raíces, tallos).</summary>
    public void Stroke(Vector2 a, Vector2 b, float w0, float w1, Color32 c)
    {
        int steps = Mathf.CeilToInt(Vector2.Distance(a, b) * 2f) + 1;
        for (int i = 0; i <= steps; i++)
        {
            float t = i / (float)steps;
            var p = Vector2.Lerp(a, b, t);
            float r = Mathf.Lerp(w0, w1, t) * 0.5f;
            if (r <= 0.6f) Set((int)p.x, (int)p.y, c);
            else Circle(p.x, p.y, r, c);
        }
    }

    /// <summary>Aplica una función a cada pixel no transparente (sombras, brillos, degradados).</summary>
    public void Map(Func<int, int, Color32, Color32> f)
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                var c = px[y * Width + x];
                if (c.a > 0) px[y * Width + x] = f(x, y, c);
            }
        }
    }

    /// <summary>Contorno de 1 pixel alrededor de la silueta.</summary>
    public void Outline(Color32 color)
    {
        var copy = (Color32[])px.Clone();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (copy[y * Width + x].a > 40) continue;
                if (Opaque(copy, x - 1, y) || Opaque(copy, x + 1, y) || Opaque(copy, x, y - 1) || Opaque(copy, x, y + 1))
                    px[y * Width + x] = color;
            }
        }
    }

    private bool Opaque(Color32[] buf, int x, int y)
    {
        if (WrapX) x = ((x % Width) + Width) % Width;
        return x >= 0 && y >= 0 && x < Width && y < Height && buf[y * Width + x].a > 40;
    }

    /// <summary>Copia otro lienzo encima de este (solo los pixeles visibles).</summary>
    public void Stamp(PixelCanvas src, int x, int y, bool flip = false)
    {
        for (int j = 0; j < src.Height; j++)
        {
            for (int i = 0; i < src.Width; i++)
            {
                var c = src.px[j * src.Width + (flip ? src.Width - 1 - i : i)];
                if (c.a > 0) Blend(x + i, y + j, c);
            }
        }
    }

    public Texture2D ToTexture()
    {
        var tex = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.DontUnloadUnusedAsset
        };
        tex.SetPixels32(px);
        tex.Apply(false, false);
        return tex;
    }

    public Sprite ToSprite(float pixelsPerUnit = 32f, Vector2? pivot = null)
    {
        var sprite = Sprite.Create(ToTexture(), new Rect(0, 0, Width, Height), pivot ?? new Vector2(0.5f, 0f),
            pixelsPerUnit, 0, SpriteMeshType.FullRect);
        sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return sprite;
    }
}
