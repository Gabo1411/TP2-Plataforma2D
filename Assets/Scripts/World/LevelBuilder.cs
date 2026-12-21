using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Construye el nivel único, dividido en 3 zonas, tramo por tramo de izquierda a derecha:
///   Zona 1 · Borde del Bosque (Hongos, carteles de ayuda)
///   Zona 2 · Bosque Corrupto (Moscas, espinas, setas saltarinas, tronco móvil)
///   Zona 3 · Guarida del Sapo (jefe y Árbol Madre).
/// cursor avanza en horizontal, así que para alargar o acortar el nivel basta con agregar o quitar tramos.
/// </summary>
public static class LevelBuilder
{
    /// <summary>X donde empiezan las zonas 2 y 3 (se calculan al construir el nivel).</summary>
    public static int Zone2Start { get; private set; }
    public static int ArenaStart { get; private set; }

    private const int LevelStart = -14;
    private const int ArenaLength = 31;

    private static Transform root, enemies, items, props;
    private static int totalDrops, cursor;
    private static readonly Dictionary<int, int> heights = new Dictionary<int, int>();        // columna -> altura del piso
    private static readonly List<Vector3Int> platforms = new List<Vector3Int>();              // x = inicio, y = ancho, z = altura
    private static readonly List<Vector3Int> gaps = new List<Vector3Int>();                   // x = inicio, y = fin, z = nivel del agua
    private static readonly List<Vector2> keepClear = new List<Vector2>();                    // zonas sin árboles (carteles, setas...)

    public static Player Build(Camera cam)
    {
        totalDrops = 0;
        heights.Clear();
        platforms.Clear();
        gaps.Clear();
        keepClear.Clear();
        root = new GameObject("Nivel").transform;
        enemies = Group("Enemigos");
        items = Group("Coleccionables");
        props = Group("Objetos");

        BuildZone1();
        BuildZone2();
        BuildZone3();

        WorldFactory.CreateTerrain(Group("Terreno"), heights, platforms, ZoneAt);
        foreach (var gap in gaps) WorldFactory.CreateWater(props, gap.x, gap.y, gap.z - 0.45f);
        WorldFactory.CreateWall(props, "LimiteIzquierdo", LevelStart + 2.5f, 1f, -8f, 24f, false);
        WorldFactory.CreateWall(props, "ParedFinal", ArenaStart + ArenaLength + 0.5f, 1f, -8f, 24f, false);
        PlaceDecor();

        var player = WorldFactory.CreatePlayer(new Vector2(-3f, 0.05f), 3);
        GameManager.Instance.TotalDrops = totalDrops;

        BuildBossFight();

        WorldFactory.CreateZoneTrigger(props, -3f, "ZONA 1 · BORDE DEL BOSQUE");
        WorldFactory.CreateZoneTrigger(props, Zone2Start + 1f, "ZONA 2 · BOSQUE CORRUPTO");

        var follow = cam.GetComponent<CameraFollow>();
        if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = player.transform;
        follow.minX = LevelStart + 13f;
        follow.maxX = ArenaStart + 17f;
        follow.Snap();

        Ambience.Create(cam, Zone2Start, ArenaStart);
        return player;
    }

    private static Transform Group(string name)
    {
        var t = new GameObject(name).transform;
        t.SetParent(root);
        return t;
    }

    private static int ZoneAt(int x) => x < Zone2Start ? 0 : (x < ArenaStart ? 1 : 2);

    // ------------------------------------------------------------------
    //  Zona 1 · Borde del Bosque: enseña a moverse, saltar y pisar
    // ------------------------------------------------------------------
    private static void BuildZone1()
    {
        cursor = LevelStart;
        Zone2Start = int.MaxValue;
        ArenaStart = int.MaxValue;

        int a = Ground(32, 0);                                  // inicio
        SignAt(a + 15, 0, "MUÉVETE CON A / D\nO CON LAS FLECHAS");
        SignAt(a + 23, 0, "SALTA CON ESPACIO, W\nO FLECHA ARRIBA");
        DropArc(a + 17, a + 22, 0.8f, 0.6f, 4);
        DropArc(a + 26, a + 31, 0.8f, 1.6f, 4);

        a = Ground(7, 1);                                       // primer escalón
        DropRow(a + 2, a + 5, 2.0f, 3);
        Ground(5, 0);

        a = Ground(19, 0);                                      // primer hongo
        SignAt(a + 2, 0, "¡SALTA SOBRE EL HONGO\nPARA VENCERLO!");
        Mushroom(a + 8, a + 16, 0);
        DropRow(a + 8, a + 15, 0.8f, 5);

        a = Ground(6, 2);
        DropRow(a + 1, a + 4, 3.0f, 3);
        a = Ground(7, 3);
        DropArc(a + 1, a + 6, 3.9f, 0.8f, 5);
        a = Ground(14, 1);
        Mushroom(a + 4, a + 11, 1);
        DropRow(a + 3, a + 9, 1.8f, 4);
        SignAt(a + 12, 1, "¡CUIDADO! EL AGUA\nQUITA UN CORAZÓN");

        Gap(3, 0);
        a = Ground(12, 0);
        DropArc(a - 3, a, 1.6f, 1.4f, 4);
        DropRow(a + 3, a + 9, 0.8f, 4);

        a = Ground(6, 1);                                       // la colina
        DropRow(a + 1, a + 4, 2.0f, 3);
        a = Ground(6, 2);
        DropRow(a + 1, a + 4, 3.0f, 3);
        a = Ground(12, 3);
        SignAt(a + 2, 3, "MANTÉN EL SALTO\nPARA LLEGAR MÁS ALTO");
        Mushroom(a + 5, a + 11, 3);
        Platform(a + 6, 4, 6);
        DropRow(a + 6.5f, a + 9.5f, 6.9f, 4);
        a = Ground(5, 4);
        DropArc(a + 0.5f, a + 4.5f, 5.0f, 0.6f, 4);
        a = Ground(6, 2);
        DropRow(a + 1, a + 4, 3.0f, 3);
        a = Ground(20, 0);
        Mushroom(a + 4, a + 10, 0);
        Mushroom(a + 12, a + 18, 0);
        DropArc(a + 4, a + 16, 1.2f, 1.2f, 6);

        a = Ground(30, 0);                                      // troncos
        Platform(a + 4, 4, 3);
        Platform(a + 11, 4, 5);
        Platform(a + 18, 4, 3);
        DropRow(a + 4.5f, a + 7.5f, 3.9f, 4);
        DropRow(a + 11.5f, a + 14.5f, 5.9f, 4);
        DropRow(a + 18.5f, a + 21.5f, 3.9f, 4);
        Mushroom(a + 5, a + 13, 0);
        Mushroom(a + 16, a + 25, 0);

        Gap(3, 0);                                              // islas
        a = Ground(5, 1);
        DropRow(a + 1, a + 4, 2.0f, 3);
        Gap(3, 0);

        a = Ground(27, 0);                                      // la Fresa Mágica y su secreto
        SignAt(a + 2, 0, "FRESA MÁGICA:\nSÚPER SALTO 5 SEGUNDOS");
        WorldFactory.CreateStrawberry(items, new Vector2(a + 6f, 0.9f));
        Platform(a + 11, 6, 8);
        DropRow(a + 11.5f, a + 16.5f, 8.8f, 6);
        DropRow(a + 12.5f, a + 15.5f, 9.8f, 4);
        Mushroom(a + 17, a + 25, 0);
        DropRow(a + 19, a + 24, 0.8f, 4);

        a = Ground(10, 0);
        Mushroom(a + 3, a + 8, 0);
        DropRow(a + 2, a + 8, 1.9f, 4);
    }

    // ------------------------------------------------------------------
    //  Zona 2 · Bosque Corrupto
    // ------------------------------------------------------------------
    private static void BuildZone2()
    {
        Zone2Start = cursor;

        int a = Ground(24, 0);                                  // primeras moscas
        SignAt(a + 3, 0, "LAS MOSCAS VUELAN EN CÍRCULOS:\nPÍSALAS CUANDO BAJEN");
        Fly(a + 13, 2.3f, 1.3f);
        Mushroom(a + 16, a + 22, 0);
        DropArc(a + 7, a + 12, 0.8f, 1.2f, 4);
        DropArc(a + 17, a + 23, 0.8f, 1.8f, 5);

        a = Ground(23, 0);                                      // espinas
        SignAt(a + 2, 0, "¡SALTA LAS ZARZAS!");
        Thorns(a + 7, 0, 2);
        Thorns(a + 15, 0, 2);
        DropArc(a + 5.5f, a + 10.5f, 1.2f, 1.6f, 4);
        DropArc(a + 13.5f, a + 18.5f, 1.2f, 1.6f, 4);
        Mushroom(a + 19, a + 22, 0);

        a = Ground(10, 0);                                      // seta saltarina y pared
        SignAt(a + 3, 0, "LA SETA AZUL\nTE LANZA MUY ALTO");
        Bounce(a + 8f, 0);
        DropColumn(a + 8f, 2.6f, 6.6f, 4);
        a = Ground(16, 5);
        Mushroom(a + 6, a + 13, 5);
        DropRow(a + 3, a + 13, 5.9f, 6);
        WorldFactory.CreateLifeBerry(items, new Vector2(a + 14.5f, 5.9f));

        a = Ground(6, 3);
        DropRow(a + 1, a + 4, 4.0f, 3);
        a = Ground(9, 1);
        DropRow(a + 1, a + 6, 2.0f, 4);

        a = Gap(13, 0);                                         // tronco móvil
        WorldFactory.CreateMovingPlatform(props, a + 2f, a + 11f, 0.45f, 3, 2.6f, 1);
        DropArc(a + 1.5f, a + 11.5f, 2.0f, 0.9f, 7);

        a = Ground(32, 0);
        SignAt(a + 2, 0, "¡BIEN CRUZADO!");
        Fly(a + 9, 2.4f, 1.4f);
        Platform(a + 13, 4, 3);
        Platform(a + 20, 4, 4);
        DropRow(a + 13.5f, a + 16.5f, 3.9f, 4);
        DropRow(a + 20.5f, a + 23.5f, 4.9f, 4);
        Mushroom(a + 12, a + 20, 0);
        Fly(a + 27, 2.8f, 1.5f);
        DropRow(a + 26, a + 30, 0.8f, 4);

        Gap(3, 0);                                              // saltos seguidos
        a = Ground(5, 0);
        DropRow(a + 1, a + 4, 1.0f, 3);
        Gap(3, 0);
        a = Ground(5, 1);
        DropRow(a + 1, a + 4, 2.0f, 3);
        Gap(3, 0);
        a = Ground(8, 0);
        DropRow(a + 2, a + 6, 1.0f, 4);

        a = Ground(14, 0);                                      // pantano
        Fly(a + 7, 2.5f, 1.4f);
        DropRow(a + 3, a + 11, 0.8f, 5);
        a = Gap(10, 0);
        WorldFactory.CreateMovingPlatform(props, a + 2f, a + 8f, 0.45f, 3, 2.4f, 1);
        DropArc(a + 1.5f, a + 8.5f, 2.0f, 0.8f, 5);
        a = Ground(16, 0);
        Mushroom(a + 4, a + 12, 0);
        Fly(a + 11, 3.0f, 1.3f);
        SignAt(a + 14, 0, "OTRA SETA AZUL:\n¡ARRIBA!");

        a = Ground(9, 0);                                       // torre de setas
        Bounce(a + 6f, 0);
        DropColumn(a + 6f, 2.6f, 5.6f, 4);
        a = Ground(16, 4);
        Mushroom(a + 4, a + 12, 4);
        Fly(a + 9, 6.6f, 1.3f);
        DropRow(a + 2, a + 13, 4.9f, 7);
        a = Ground(7, 2);
        DropRow(a + 1, a + 5, 3.0f, 3);
        a = Ground(16, 0);
        Thorns(a + 7, 0, 2);
        DropArc(a + 5.5f, a + 10.5f, 1.2f, 1.6f, 4);
        Fly(a + 12, 2.6f, 1.3f);

        a = Ground(28, -2);                                     // hondonada con secreto
        WorldFactory.CreateStrawberry(items, new Vector2(a + 3f, -1.1f));
        Platform(a + 9, 6, 6);
        DropRow(a + 9.5f, a + 14.5f, 6.9f, 6);
        WorldFactory.CreateLifeBerry(items, new Vector2(a + 12f, 8.0f));
        Mushroom(a + 7, a + 14, -2);
        Mushroom(a + 16, a + 24, -2);
        Fly(a + 20, 1.0f, 1.3f);
        DropRow(a + 7, a + 24, -1.2f, 9);

        a = Ground(26, 0);
        Thorns(a + 6, 0, 2);
        Fly(a + 12, 2.6f, 1.4f);
        Thorns(a + 18, 0, 2);
        Mushroom(a + 9, a + 16, 0);
        Platform(a + 10, 4, 3);
        DropRow(a + 10.5f, a + 13.5f, 3.9f, 4);
        DropArc(a + 16.5f, a + 21.5f, 1.2f, 1.6f, 4);

        a = Ground(20, 0);                                      // descanso antes del jefe
        WorldFactory.CreateLifeBerry(items, new Vector2(a + 5f, 0.9f));
        SignAt(a + 12, 0, "EL SAPO CORRUPTO ESPERA.\n¡PÍSALO 3 VECES!");
        DropRow(a + 14, a + 19, 0.8f, 4);
    }

    // ------------------------------------------------------------------
    //  Zona 3 · Guarida del Sapo
    // ------------------------------------------------------------------
    private static void BuildZone3()
    {
        ArenaStart = cursor;
        Ground(ArenaLength, 0);
        DropRow(ArenaStart + 1f, ArenaStart + 5f, 0.8f, 4);
    }

    private static void BuildBossFight()
    {
        float a = ArenaStart;
        var gate = WorldFactory.CreateWall(props, "PuertaGuarida", a + 7.4f, 1f, -1f, 14f, true);
        var boss = WorldFactory.CreateToad(props, new Vector2(a + 19f, 0f), a + 10f, a + 24f);
        var tree = WorldFactory.CreateMotherTree(props, a + 23.5f, 0f);
        WorldFactory.CreateArena(props, boss, tree, gate, a + 10.5f, a + 17f, "ZONA 3 · GUARIDA DEL SAPO");
    }

    // ------------------------------------------------------------------
    //  Piezas para armar tramos
    // ------------------------------------------------------------------
    private static int Ground(int length, int top)
    {
        int x0 = cursor;
        for (int x = x0; x < x0 + length; x++) heights[x] = top;
        cursor += length;
        return x0;
    }

    private static int Gap(int length, int level)
    {
        int x0 = cursor;
        cursor += length;
        gaps.Add(new Vector3Int(x0, cursor, level));
        return x0;
    }

    private static void Platform(int x, int width, int height) => platforms.Add(new Vector3Int(x, width, height));

    private static void SignAt(float x, float groundY, string text)
    {
        WorldFactory.CreateSign(props, x, groundY, text);
        keepClear.Add(new Vector2(x - 1.5f, x + 1.5f));
    }

    private static void Thorns(int x, int groundY, int width)
    {
        WorldFactory.CreateThorns(props, x, groundY, width);
        keepClear.Add(new Vector2(x - 0.5f, x + width + 0.5f));
    }

    private static void Bounce(float x, float groundY)
    {
        WorldFactory.CreateBounceMushroom(props, x, groundY);
        keepClear.Add(new Vector2(x - 2f, x + 2f));
    }

    private static void Mushroom(float left, float right, int top) =>
        WorldFactory.CreateMushroom(enemies, new Vector2(right, top), left, right);

    private static void Fly(float x, float y, float radius) => WorldFactory.CreateFly(enemies, new Vector2(x, y), radius);

    private static void Drop(float x, float y)
    {
        WorldFactory.CreateDewDrop(items, new Vector2(x, y));
        totalDrops++;
    }

    private static void DropRow(float x0, float x1, float y, int count)
    {
        for (int i = 0; i < count; i++) Drop(Mathf.Lerp(x0, x1, count == 1 ? 0f : i / (float)(count - 1)), y);
    }

    private static void DropColumn(float x, float y0, float y1, int count)
    {
        for (int i = 0; i < count; i++) Drop(x, Mathf.Lerp(y0, y1, i / (float)(count - 1)));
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
    //  Decoración (determinista)
    // ------------------------------------------------------------------
    private static void PlaceDecor()
    {
        var rnd = new System.Random(12345);
        var d = Group("Decoracion");
        float nextTree = LevelStart + 3f, nextProp = LevelStart + 4f, nextTuft = LevelStart + 2f;

        for (int x = LevelStart; x < cursor; x++)
        {
            if (!heights.TryGetValue(x, out int top)) continue;
            int zone = ZoneAt(x);
            float ground = top - 0.03f;
            bool arena = x >= ArenaStart;
            bool flatAround = Same(x - 2, top) && Same(x - 1, top) && Same(x + 1, top) && Same(x + 2, top);
            bool nearWater = !heights.ContainsKey(x - 1) || !heights.ContainsKey(x + 1);

            if (x >= nextTree && flatAround && !Blocked(x) && !(arena && x > ArenaStart + 7))
            {
                var tree = WorldFactory.CreateDecor(d, SpriteLibrary.BigTree(zone, rnd.Next(2)), new Vector2(x, ground), -20, rnd.Next(2) == 0);
                if (rnd.Next(3) == 0) tree.color = new Color(0.85f, 0.9f, 0.95f);
                nextTree = x + 6f + (float)rnd.NextDouble() * 7f;
            }

            if (x >= nextProp && Same(x - 1, top) && Same(x + 1, top) && !Blocked(x) && !(arena && x > ArenaStart + 17))
            {
                var pos = new Vector2(x + 0.5f, ground);
                int pick = rnd.Next(10);
                if (pick < 3) WorldFactory.CreateDecor(d, SpriteLibrary.Bush(zone), pos, -6, rnd.Next(2) == 0);
                else if (pick < 4) WorldFactory.CreateDecor(d, SpriteLibrary.Rock(zone), pos, -5, rnd.Next(2) == 0);
                else if (zone == 0 && pick < 8)
                {
                    int colour = rnd.Next(3);
                    for (int i = 0; i < 2 + rnd.Next(2); i++)
                        WorldFactory.CreateDecor(d, SpriteLibrary.Flower((colour + i / 2) % 3), pos + new Vector2(i * 0.34f - 0.4f, 0f), -3, i % 2 == 0);
                }
                else if (zone == 1 && pick < 6) WorldFactory.CreateDecor(d, SpriteLibrary.Crystal, pos, -5, rnd.Next(2) == 0);
                else if (zone == 2 && pick < 6) WorldFactory.CreateDecor(d, SpriteLibrary.Reeds, pos, -5, rnd.Next(2) == 0);
                else
                {
                    var glow = zone == 0 ? new Color(0.5f, 0.8f, 1f, 0.35f) : zone == 1 ? new Color(0.9f, 0.5f, 1f, 0.55f) : new Color(0.7f, 1f, 0.45f, 0.5f);
                    WorldFactory.CreateGlowDecor(d, SpriteLibrary.GlowShroom(zone), pos, glow);
                }
                nextProp = x + 3f + (float)rnd.NextDouble() * 4f;
            }

            if (nearWater && zone == 0 && rnd.Next(2) == 0 && !Blocked(x))
                WorldFactory.CreateDecor(d, SpriteLibrary.Reeds, new Vector2(x + 0.5f, ground), -3);

            if (x >= nextTuft)
            {
                WorldFactory.CreateDecor(d, SpriteLibrary.Tuft(zone, rnd.Next(3)), new Vector2(x + 0.5f, ground), rnd.Next(3) == 0 ? 12 : -2, rnd.Next(2) == 0);
                nextTuft = x + 1f + (float)rnd.NextDouble() * 2.2f;
            }
        }

        // cristales que rodean la entrada a la guarida
        WorldFactory.CreateDecor(d, SpriteLibrary.Crystal, new Vector2(ArenaStart + 1f, -0.05f), -5);
    }

    private static bool Same(int x, int top) => heights.TryGetValue(x, out int h) && h == top;

    private static bool Blocked(float x)
    {
        foreach (var range in keepClear)
            if (x + 0.5f > range.x && x + 0.5f < range.y) return true;
        return false;
    }
}
