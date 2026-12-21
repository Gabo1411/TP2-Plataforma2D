using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lienzo de pixel-art en memoria. Todos los gráficos del juego se dibujan con esta clase
/// (rectángulos, elipses, polígonos, contorno) y se convierten en Sprites en tiempo de ejecución.
/// El origen (0,0) es la esquina inferior izquierda.
/// </summary>
public sealed class PixelCanvas
{
    public int Width { get; }
    public int Height { get; }
    private readonly Color32[] px;

    public PixelCanvas(int width, int height)
    {
        Width = width;
        Height = height;
        px = new Color32[width * height];
    }

    public static Color32 Rgb(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);

    public void Set(int x, int y, Color32 c)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height) return;
        px[y * Width + x] = c;
    }

    public Color32 Get(int x, int y) =>
        (x < 0 || y < 0 || x >= Width || y >= Height) ? new Color32(0, 0, 0, 0) : px[y * Width + x];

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

    public void Polygon(IList<Vector2> pts, Color32 c)
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (Inside(pts, new Vector2(x + 0.5f, y + 0.5f))) Set(x, y, c);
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

    /// <summary>Dibuja un contorno de 1 pixel alrededor de la silueta.</summary>
    public void Outline(Color32 color)
    {
        var copy = (Color32[])px.Clone();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (copy[y * Width + x].a != 0) continue;
                if (Opaque(copy, x - 1, y) || Opaque(copy, x + 1, y) || Opaque(copy, x, y - 1) || Opaque(copy, x, y + 1))
                    px[y * Width + x] = color;
            }
        }
    }

    private bool Opaque(Color32[] buf, int x, int y) =>
        x >= 0 && y >= 0 && x < Width && y < Height && buf[y * Width + x].a > 0;

    public Sprite ToSprite(float pixelsPerUnit = 16f, Vector2? pivot = null)
    {
        var tex = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.DontUnloadUnusedAsset
        };
        tex.SetPixels32(px);
        tex.Apply(false, false);

        var sprite = Sprite.Create(tex, new Rect(0, 0, Width, Height), pivot ?? new Vector2(0.5f, 0f),
            pixelsPerUnit, 0, SpriteMeshType.FullRect);
        sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return sprite;
    }
}
