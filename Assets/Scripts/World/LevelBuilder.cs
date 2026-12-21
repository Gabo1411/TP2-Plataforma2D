using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Construye el nivel único, dividido en 3 zonas, a partir de "secciones" reutilizables
/// (pradera, escaleras, cadena de plataformas, valle, torre secreta, vuelo de moscas):
///   Zona 1 · Borde del Bosque (solo Hongos)  →  Zona 2 · Bosque Corrupto (Moscas y Hongos)  →  Zona 3 · Guarida del Sapo (jefe y Árbol Madre).
/// Cada sección avanza un cursor horizontal (cursorX), así el largo del nivel es fácil de ajustar.
/// </summary>
public static class LevelBuilder
{
    /// <summary>X donde empieza la Zona 3 (se calcula al construir el nivel).</summary>
    public static int ArenaStart { get; private set; }
    public static int Zone2Start { get; private set; }

    private const int ArenaLength = 30;

    private static Transform root, enemies;
    private static int totalDrops, cursorX;
    private static readonly List<Vector3Int> segments = new List<Vector3Int>();   // x = inicio, y = fin, z = altura
    private static readonly List<Vector3Int> platforms = new List<Vector3Int>();  // x = inicio, y = ancho, z = altura

    public static Player Build(Camera cam)
    {
        totalDrops = 0;
        segments.Clear();
        platforms.Clear();
        root = new GameObject("Nivel").transform;
        enemies = new GameObject("Enemigos").transform;
        enemies.SetParent(root);

        BuildBackground(cam);
        BuildSections();
        BuildTerrain();
        PlaceDecor();

        var player = WorldFactory.CreatePlayer(new Vector2(2f, 0.1f), 3);
        GameManager.Instance.TotalDrops = totalDrops;

        BuildBossZone();

        WorldFactory.CreateZoneTrigger(root, -0.5f, "ZONA 1 · BORDE DEL BOSQUE");
        WorldFactory.CreateZoneTrigger(root, Zone2Start, "ZONA 2 · BOSQUE CORRUPTO");

        var follow = cam.GetComponent<CameraFollow>();
        if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = player.transform;
        follow.minX = 0f;
        follow.maxX = ArenaStart + 16f;
        follow.minY = 3f;
        follow.maxY = 8f;
        follow.Snap();
        return player;
    }

    // ------------------------------------------------------------------
    //  Fondo
    // ------------------------------------------------------------------
    private static void BuildBackground(Camera cam)
    {
        var bg = new GameObject("Fondo").transform;

        var sky = new GameObject("Cielo");
        sky.transform.SetParent(cam.transform, false);
        sky.transform.localPosition = new Vector3(0f, 0f, 20f);
        sky.transform.localScale = new Vector3(14f, 0.115f, 1f);
        var sr = sky.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteLibrary.Sky;
        sr.sortingOrder = -100;

        var sun = new GameObject("Sol");
        sun.transform.SetParent(cam.transform, false);
        sun.transform.localPosition = new Vector3(6.4f, 3.7f, 19f);
        sun.transform.localScale = Vector3.one * 1.4f;
        var ss = sun.AddComponent<SpriteRenderer>();
        ss.sprite = SpriteLibrary.Sun;
        ss.sortingOrder = -99;

        Layer(cam, bg, SpriteLibrary.Clouds, 0.8f, 0.10f, 0.95f, 3.0f, -95, "Nubes");
        Layer(cam, bg, SpriteLibrary.Mountains, 0.75f, 0.06f, 0.85f, -3.6f, -90, "Montañas");
        Layer(cam, bg, SpriteLibrary.Forest, 1.0f, 0.28f, 0.7f, -3.4f, -80, "Bosque lejano");
        Layer(cam, bg, SpriteLibrary.Hills, 1.0f, 0.5f, 0.5f, -3.6f, -70, "Colinas");
    }

    private static void Layer(Camera cam, Transform parent, Sprite s, float scale, float factor, float yFollow, float bottomAtCam3, int order, string name)
    {
        var layer = ParallaxLayer.Create(cam.transform, s, factor, yFollow, bottomAtCam3 - 3f * yFollow, order, name, scale);
        layer.transform.SetParent(parent);
    }

    // ------------------------------------------------------------------
    //  Plano del nivel: una lista de secciones
    // ------------------------------------------------------------------
    private static void BuildSections()
    {
        cursorX = -12;

        // ===== ZONA 1 · Borde del Bosque (solo Hongos) =====
        Meadow(46, mushrooms: 2, firstDropX: 5);                    // enseña a moverse y saltar
        Stairs(6, new[] { 2, 4, 2 }, mushroomOnSteps: true);
        Meadow(20, mushrooms: 2);
        PlatformChain(34, mushrooms: 1, flies: 0, new[] { P(4, 4, 3), P(11, 3, 5), P(18, 4, 3), P(25, 3, 5) });
        Valley(16, mushrooms: 2, flies: 0);
        Meadow(14, mushrooms: 1);
        Stairs(6, new[] { 2, 4, 2 }, mushroomOnSteps: true);
        Meadow(16, mushrooms: 2);
        Tower(22);                                                  // primera Fresa Mágica + gotas secretas
        Meadow(8, mushrooms: 0);

        // ===== ZONA 2 · Bosque Corrupto (Moscas y Hongos) =====
        Zone2Start = cursorX;
        Meadow(24, mushrooms: 1, flies: 2);
        Stairs(6, new[] { 3, 6, 3 }, mushroomOnSteps: false, fliesOnSteps: true);
        Meadow(10, mushrooms: 0, flies: 1);
        FlyGauntlet(28);
        Valley(20, mushrooms: 1, flies: 1);
        PlatformChain(40, mushrooms: 0, flies: 3, new[] { P(4, 4, 3), P(11, 3, 5), P(17, 3, 7), P(23, 3, 5), P(29, 4, 3) });
        Tower(24);
        Meadow(24, mushrooms: 1, flies: 2);
        Valley(16, mushrooms: 2, flies: 1);
        Meadow(30, mushrooms: 2, flies: 2);
        WorldFactory.CreateStrawberry(root, new Vector2(cursorX - 6f, 0.9f));   // antes del jefe

        // ===== ZONA 3 · Guarida del Sapo =====
        ArenaStart = cursorX;
        Seg(ArenaStart, ArenaStart + ArenaLength, 0);
        DropRow(ArenaStart + 4f, ArenaStart + 12f, 1f, 5);
    }

    private static Vector3Int P(int dx, int width, int height) => new Vector3Int(dx, width, height);

    private static void Seg(int x0, int x1, int top) => segments.Add(new Vector3Int(x0, x1, top));

    // ---------- Secciones ----------
    private static void Meadow(int length, int mushrooms, int flies = 0, int firstDropX = int.MinValue)
    {
        int x0 = cursorX, x1 = cursorX + length;
        Seg(x0, x1, 0);
        int d0 = firstDropX == int.MinValue ? x0 + 3 : firstDropX;
        DropArc(d0, x1 - 3f, 0.9f, 2.4f, Mathf.Max(3, (int)((x1 - 3 - d0) / 1.3f)));
        SpreadMushrooms(x0, x1, 0, mushrooms);
        SpreadFlies(x0, x1, 3.6f, flies);
        cursorX = x1;
    }

    private static void Stairs(int stepWidth, int[] tops, bool mushroomOnSteps, bool fliesOnSteps = false)
    {
        for (int i = 0; i < tops.Length; i++)
        {
            int x0 = cursorX + i * stepWidth, x1 = x0 + stepWidth, top = tops[i];
            Seg(x0, x1, top);
            DropRow(x0 + 1f, x1 - 1f, top + 1.2f, stepWidth - 1);
            if (mushroomOnSteps && i % 2 == 1) SpreadMushrooms(x0, x1, top, 1);
            if (fliesOnSteps && i == 1) WorldFactory.CreateFly(enemies, new Vector2((x0 + x1) / 2f, top + 3.8f), 1.4f);
        }
        cursorX += stepWidth * tops.Length;
    }

    private static void PlatformChain(int length, int mushrooms, int flies, Vector3Int[] chain)
    {
        int x0 = cursorX, x1 = cursorX + length;
        Seg(x0, x1, 0);
        int highest = 0;
        foreach (var c in chain)
        {
            platforms.Add(new Vector3Int(x0 + c.x, c.y, c.z));
            DropRow(x0 + c.x + 0.5f, x0 + c.x + c.y - 0.5f, c.z + 1.2f, c.y);
            highest = Mathf.Max(highest, c.z);
        }
        DropRow(x0 + 2f, x1 - 2f, 1f, Mathf.Max(4, length / 4));
        SpreadMushrooms(x0, x1, 0, mushrooms);
        SpreadFlies(x0, x1, highest + 2.4f, flies);
        cursorX = x1;
    }

    private static void Valley(int length, int mushrooms, int flies)
    {
        int x0 = cursorX, x1 = cursorX + length;
        Seg(x0, x1, -2);
        DropRow(x0 + 3f, x1 - 3f, -0.8f, length / 3);
        SpreadMushrooms(x0, x1, -2, mushrooms);
        SpreadFlies(x0, x1, 1.6f, flies);
        cursorX = x1;
    }

    /// <summary>Fresa Mágica al inicio y una plataforma alta (8 de altura) que solo se alcanza con el super salto.</summary>
    private static void Tower(int length)
    {
        int x0 = cursorX, x1 = cursorX + length;
        Seg(x0, x1, 0);
        WorldFactory.CreateStrawberry(root, new Vector2(x0 + 2.5f, 0.9f));
        platforms.Add(new Vector3Int(x0 + 9, 4, 8));
        DropRow(x0 + 9.5f, x0 + 12.5f, 9.2f, 4);
        DropRow(x0 + 9.5f, x0 + 12.5f, 10.4f, 4);
        DropArc(x0 + 14f, x1 - 2f, 0.9f, 2.2f, 5);
        if (length >= 20) SpreadMushrooms(x0 + 14, x1, 0, 1);
        cursorX = x1;
    }

    private static void FlyGauntlet(int length)
    {
        int x0 = cursorX, x1 = cursorX + length;
        Seg(x0, x1, 0);
        for (int i = 0; i < 3; i++)
        {
            float cx = x0 + 5f + i * ((length - 10f) / 2f);
            WorldFactory.CreateFly(enemies, new Vector2(cx, 3.6f), 1.6f);
            DropArc(cx - 4f, cx - 1f, 0.9f, 2.0f, 3);
        }
        DropRow(x1 - 5f, x1 - 2f, 1f, 3);
        cursorX = x1;
    }

    // ---------- Enemigos y gotas ----------
    private static void SpreadMushrooms(int x0, int x1, int top, int count)
    {
        for (int i = 0; i < count; i++)
        {
            float center = x0 + (i + 0.5f) * (x1 - x0) / count;
            float left = Mathf.Max(x0 + 1.5f, center - 3f), right = Mathf.Min(x1 - 1.5f, center + 3f);
            WorldFactory.CreateMushroom(enemies, new Vector2((left + right) / 2f, top), left, right);
        }
    }

    private static void SpreadFlies(int x0, int x1, float y, int count)
    {
        for (int i = 0; i < count; i++)
        {
            float center = x0 + (i + 0.5f) * (x1 - x0) / count;
            WorldFactory.CreateFly(enemies, new Vector2(center, y), 1.5f);
        }
    }

    private static void Drop(float x, float y)
    {
        WorldFactory.CreateDewDrop(root, new Vector2(x, y));
        totalDrops++;
    }

    private static void DropRow(float x0, float x1, float y, int count)
    {
        for (int i = 0; i < count; i++) Drop(Mathf.Lerp(x0, x1, count == 1 ? 0f : i / (float)(count - 1)), y);
    }

    private static void DropArc(float x0, float x1, float baseY, float apex, int count)
    {
        for (int i = 0; i < count; i++)
        {
            float t = count == 1 ? 0f : i / (float)(count - 1);
            Drop(Mathf.Lerp(x0, x1, t), baseY + 4f * apex * t * (1f - t));
        }
    }

    // ------------------------------------------------------------------
    //  Terreno (Tilemap) y zona del jefe
    // ------------------------------------------------------------------
    private static void BuildTerrain()
    {
        var t = new GameObject("Terreno").transform;
        t.SetParent(root);
        WorldFactory.CreateTerrain(t, segments, platforms);
        WorldFactory.CreateWall(t, "LimiteIzquierdo", -12.5f, 1f, -8f, 24f, false);
        WorldFactory.CreateWall(t, "ParedFinal", ArenaStart + ArenaLength + 0.5f, 1f, -8f, 24f, true);
    }

    private static void BuildBossZone()
    {
        float a = ArenaStart;
        var gate = WorldFactory.CreateWall(root, "PuertaGuarida", a + 2.6f, 1.6f, -8f, 16f, true);
        var boss = WorldFactory.CreateToad(root, new Vector2(a + 17f, 0f), a + 7f, a + 20f);
        var tree = WorldFactory.CreateMotherTree(root, a + 23.5f, 0f);
        WorldFactory.CreateArena(root, boss, tree, gate, a + 5.5f, a + 15f, "ZONA 3 · GUARIDA DEL SAPO");
    }

    // ------------------------------------------------------------------
    //  Decoración (determinista)
    // ------------------------------------------------------------------
    private static void PlaceDecor()
    {
        var rnd = new System.Random(12345);
        var d = new GameObject("Decoracion").transform;
        d.SetParent(root);

        foreach (var seg in segments)
        {
            float x = seg.x + 1f;
            while (x < seg.y - 1f)
            {
                x += 1.6f + (float)rnd.NextDouble() * 3.4f;
                if (x > seg.y - 0.8f) break;
                if (x > ArenaStart && x < ArenaStart + ArenaLength - 8f && rnd.NextDouble() < 0.6) continue;
                if (x > ArenaStart + 21f && x < ArenaStart + 26f) continue;   // lugar del Árbol Madre

                double r = rnd.NextDouble();
                var pos = new Vector2(x, seg.z - 0.02f);
                if (r < 0.28)
                    WorldFactory.CreateDecor(d, SpriteLibrary.Trees[rnd.Next(2)], pos, -6, rnd.NextDouble() < 0.5);
                else if (r < 0.55)
                    WorldFactory.CreateDecor(d, SpriteLibrary.Bush, pos, -4, rnd.NextDouble() < 0.5);
                else if (r < 0.85)
                {
                    int n = 2 + rnd.Next(3);
                    for (int i = 0; i < n; i++)
                        WorldFactory.CreateDecor(d, SpriteLibrary.Flowers[rnd.Next(3)], pos + new Vector2(i * 0.35f, 0f), -3);
                }
                else
                    WorldFactory.CreateDecor(d, SpriteLibrary.DecorMushroom, pos, -3);
            }
        }
    }
}
