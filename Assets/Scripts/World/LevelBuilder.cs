using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Construye el nivel único, dividido en 3 zonas:
///   Zona 1 · Borde del Bosque (inicio, Hongos)  →  Zona 2 · Bosque Corrupto (Moscas, desniveles)  →  Zona 3 · Guarida del Sapo (jefe y Árbol Madre).
/// </summary>
public static class LevelBuilder
{
    private const float ArenaStart = 130f, ArenaEnd = 160f;

    private static Transform root;
    private static int totalDrops;
    private static readonly List<Vector3> terrainSegments = new List<Vector3>();

    public static Player Build(Camera cam)
    {
        totalDrops = 0;
        terrainSegments.Clear();
        root = new GameObject("Nivel").transform;

        BuildBackground(cam);
        BuildTerrain();
        PlaceDecor();
        PlaceDrops();
        PlaceStrawberries();
        PlaceEnemies();

        var player = WorldFactory.CreatePlayer(new Vector2(2f, 0.1f), 3);
        GameManager.Instance.TotalDrops = totalDrops;

        BuildBossZone();

        WorldFactory.CreateZoneTrigger(root, -0.5f, "ZONA 1 · BORDE DEL BOSQUE");
        WorldFactory.CreateZoneTrigger(root, 60f, "ZONA 2 · BOSQUE CORRUPTO");

        var follow = cam.GetComponent<CameraFollow>();
        if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = player.transform;
        follow.minX = 0f;
        follow.maxX = 146f;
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
    //  Terreno (Tilemap)
    // ------------------------------------------------------------------
    private static void BuildTerrain()
    {
        var t = new GameObject("Terreno").transform;
        t.SetParent(root);

        // x = inicio, y = fin, z = altura de la superficie
        var segments = new List<Vector3Int>
        {
            new Vector3Int(-12, 38, 0),
            new Vector3Int(38, 46, 2),
            new Vector3Int(46, 72, 0),
            new Vector3Int(72, 80, 2),
            new Vector3Int(80, 88, 4),
            new Vector3Int(88, 100, 2),
            new Vector3Int(100, (int)ArenaEnd, 0)
        };
        foreach (var s in segments) terrainSegments.Add(new Vector3(s.x, s.y, s.z));

        // x = inicio, y = ancho, z = altura de la superficie (plataformas atravesables desde abajo)
        var platforms = new List<Vector3Int>
        {
            new Vector3Int(20, 4, 3),
            new Vector3Int(40, 3, 5),
            new Vector3Int(51, 3, 7),
            new Vector3Int(62, 3, 3),
            new Vector3Int(67, 3, 5),
            new Vector3Int(82, 3, 7),
            new Vector3Int(94, 4, 9),     // solo se alcanza con la Fresa Mágica
            new Vector3Int(108, 4, 3),
            new Vector3Int(116, 3, 5),
            new Vector3Int(123, 3, 3)
        };

        WorldFactory.CreateTerrain(t, segments, platforms);
        WorldFactory.CreateWall(t, "LimiteIzquierdo", -12.5f, 1f, -8f, 24f, false);
        WorldFactory.CreateWall(t, "ParedFinal", ArenaEnd + 0.5f, 1f, -8f, 24f, true);
    }

    // ------------------------------------------------------------------
    //  Gotas de Rocío y Fresas Mágicas
    // ------------------------------------------------------------------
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

    private static void PlaceDrops()
    {
        // Zona 1
        DropRow(5f, 10f, 1f, 6);
        DropArc(12f, 20f, 0.9f, 2.4f, 7);
        DropRow(20.6f, 23.4f, 4.2f, 4);
        DropArc(26f, 34f, 0.9f, 2.6f, 6);
        DropRow(39.5f, 43.5f, 6.2f, 4);
        DropRow(39f, 45f, 3.2f, 5);
        DropRow(52f, 55f, 8.2f, 4);       // secreto: requiere super salto
        DropRow(48f, 58f, 1f, 8);
        // Zona 2
        DropRow(62.5f, 64.5f, 4.2f, 3);
        DropRow(67.5f, 69.5f, 6.2f, 3);
        DropArc(64f, 71f, 0.9f, 2.8f, 6);
        DropRow(73f, 79f, 3.2f, 5);
        DropRow(81f, 87f, 5.2f, 5);
        DropRow(82.5f, 84.5f, 8.2f, 3);
        DropRow(94.5f, 97.5f, 10.2f, 4);  // secreto: requiere super salto
        DropRow(89f, 99f, 3.2f, 6);
        DropArc(101f, 111f, 0.9f, 2.6f, 7);
        DropRow(108.5f, 111.5f, 4.2f, 4);
        DropRow(116.5f, 118.5f, 6.2f, 3);
        DropRow(123.5f, 125.5f, 4.2f, 3);
        DropRow(112f, 128f, 1f, 8);
        // Zona 3
        DropRow(135f, 143f, 1f, 5);
    }

    private static void PlaceStrawberries()
    {
        WorldFactory.CreateStrawberry(root, new Vector2(47f, 0.9f));    // enseña el super salto antes de la plataforma alta
        WorldFactory.CreateStrawberry(root, new Vector2(91f, 3.1f));    // para llegar a la plataforma secreta
        WorldFactory.CreateStrawberry(root, new Vector2(128f, 0.9f));   // antes del jefe
    }

    // ------------------------------------------------------------------
    //  Enemigos
    // ------------------------------------------------------------------
    private static void PlaceEnemies()
    {
        var e = new GameObject("Enemigos").transform;
        e.SetParent(root);

        // Hongos Enojados (patrullan entre dos puntos fijos)
        WorldFactory.CreateMushroom(e, new Vector2(14f, 0f), 8f, 20f);
        WorldFactory.CreateMushroom(e, new Vector2(30f, 0f), 24f, 36f);
        WorldFactory.CreateMushroom(e, new Vector2(52f, 0f), 48f, 58f);
        WorldFactory.CreateMushroom(e, new Vector2(66f, 0f), 62f, 71f);
        WorldFactory.CreateMushroom(e, new Vector2(76f, 2f), 73.5f, 79f);
        WorldFactory.CreateMushroom(e, new Vector2(84f, 4f), 81f, 87f);
        WorldFactory.CreateMushroom(e, new Vector2(94f, 2f), 89f, 99f);
        WorldFactory.CreateMushroom(e, new Vector2(106f, 0f), 101f, 111f);
        WorldFactory.CreateMushroom(e, new Vector2(120f, 0f), 114f, 127f);

        // Moscas Molestas (vuelan en círculos)
        // (la Zona 1 solo tiene Hongos; las Moscas aparecen desde la Zona 2)
        WorldFactory.CreateFly(e, new Vector2(70f, 4.2f), 1.6f);
        WorldFactory.CreateFly(e, new Vector2(78f, 5.4f), 1.4f);
        WorldFactory.CreateFly(e, new Vector2(91f, 5.2f), 1.6f);
        WorldFactory.CreateFly(e, new Vector2(101.5f, 3.4f), 1.4f);
        WorldFactory.CreateFly(e, new Vector2(112f, 3.6f), 1.6f);
        WorldFactory.CreateFly(e, new Vector2(121f, 4.6f), 1.6f);
        WorldFactory.CreateFly(e, new Vector2(126.5f, 6.2f), 1.4f);
    }

    // ------------------------------------------------------------------
    //  Zona 3: Guarida del Sapo
    // ------------------------------------------------------------------
    private static void BuildBossZone()
    {
        var gate = WorldFactory.CreateWall(root, "PuertaGuarida", 132.6f, 1.6f, -8f, 16f, true);
        var boss = WorldFactory.CreateToad(root, new Vector2(147f, 0f), 137f, 150f);
        var tree = WorldFactory.CreateMotherTree(root, 153.5f, 0f);
        WorldFactory.CreateArena(root, boss, tree, gate, 135.5f, 145f, "ZONA 3 · GUARIDA DEL SAPO");
    }

    // ------------------------------------------------------------------
    //  Decoración (determinista)
    // ------------------------------------------------------------------
    private static void PlaceDecor()
    {
        var rnd = new System.Random(12345);
        var d = new GameObject("Decoracion").transform;
        d.SetParent(root);

        foreach (var seg in terrainSegments)
        {
            float x = seg.x + 1f;
            while (x < seg.y - 1f)
            {
                x += 1.6f + (float)rnd.NextDouble() * 3.4f;
                if (x > seg.y - 0.8f) break;
                if (x > ArenaStart && x < ArenaEnd - 8f && rnd.NextDouble() < 0.6) continue;
                if (x > 151f && x < 156f) continue;   // lugar del Árbol Madre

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
