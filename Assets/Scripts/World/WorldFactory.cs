using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Fábrica: crea por código todos los GameObjects del juego (sin prefabs ni imágenes externas).
/// El piso y las paredes usan un Tilemap con Tilemap Collider 2D.
/// </summary>
public static class WorldFactory
{
    public const int OrderGround = 0, OrderPickup = 5, OrderEnemy = 8, OrderPlayer = 10;

    private static readonly Dictionary<Sprite, Tile> tiles = new Dictionary<Sprite, Tile>();

    private static Tile MakeTile(Sprite sprite)
    {
        if (tiles.TryGetValue(sprite, out var existing) && existing != null) return existing;
        var t = ScriptableObject.CreateInstance<Tile>();
        t.sprite = sprite;
        t.colliderType = Tile.ColliderType.Grid;
        t.hideFlags = HideFlags.DontUnloadUnusedAsset;
        tiles[sprite] = t;
        return t;
    }

    private static Tilemap CreateTilemap(Transform grid, string name, int order, bool oneWay)
    {
        var go = new GameObject(name);
        go.transform.SetParent(grid, false);
        var map = go.AddComponent<Tilemap>();
        var renderer = go.AddComponent<TilemapRenderer>();
        renderer.sortingOrder = order;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
        var tc = go.AddComponent<TilemapCollider2D>();
        tc.usedByComposite = true;
        var cc = go.AddComponent<CompositeCollider2D>();
        cc.geometryType = oneWay ? CompositeCollider2D.GeometryType.Polygons : CompositeCollider2D.GeometryType.Outlines;
        go.AddComponent<Solid>();

        if (oneWay) MakeOneWay(go, cc);
        return map;
    }

    private static void MakeOneWay(GameObject go, Collider2D collider)
    {
        collider.usedByEffector = true;
        var eff = go.AddComponent<PlatformEffector2D>();
        eff.useOneWay = true;
        eff.surfaceArc = 160f;
    }

    /// <summary>Terreno (piso y plataformas) como Tilemap.</summary>
    /// <param name="heights">Para cada columna, la altura de la superficie (las columnas ausentes son huecos).</param>
    /// <param name="platforms">Plataformas: x = inicio, y = ancho, z = altura de la superficie.</param>
    public static void CreateTerrain(Transform parent, IDictionary<int, int> heights, IList<Vector3Int> platforms, System.Func<int, int> zoneAt)
    {
        const int Bottom = -10;
        var gridGo = new GameObject("Grid");
        gridGo.transform.SetParent(parent, false);
        gridGo.AddComponent<Grid>().cellSize = new Vector3(1f, 1f, 0f);

        var ground = CreateTilemap(gridGo.transform, "Piso", OrderGround, false);
        foreach (var column in heights)
        {
            int x = column.Key, top = column.Value, zone = zoneAt(x);
            int leftTop = heights.TryGetValue(x - 1, out var l) ? l : Bottom;
            int rightTop = heights.TryGetValue(x + 1, out var r) ? r : Bottom;
            int variant = ((x * 7) % 11 + 11) % 11;

            for (int y = Bottom; y < top; y++)
            {
                bool openLeft = leftTop <= y, openRight = rightTop <= y;
                TileKind kind;
                if (y == top - 1)
                    kind = openLeft && openRight ? TileKind.GrassBoth : openLeft ? TileKind.GrassLeft : openRight ? TileKind.GrassRight : TileKind.Grass;
                else if (openLeft) kind = TileKind.DirtLeft;
                else if (openRight) kind = TileKind.DirtRight;
                else kind = y < top - 3 ? TileKind.Deep : TileKind.Dirt;

                int v = kind == TileKind.Grass ? variant % 3 : (kind == TileKind.Dirt ? (variant + y * 3 + 40) % 4 : (kind == TileKind.Deep ? (variant + y + 20) % 3 : 0));
                ground.SetTile(new Vector3Int(x, y, 0), MakeTile(SpriteLibrary.Terrain(zone, kind, v)));
            }
        }

        var plat = CreateTilemap(gridGo.transform, "Plataformas", OrderGround + 1, true);
        foreach (var p in platforms)
        {
            for (int i = 0; i < p.y; i++)
            {
                var kind = i == 0 ? TileKind.LogLeft : (i == p.y - 1 ? TileKind.LogRight : TileKind.LogMiddle);
                plat.SetTile(new Vector3Int(p.x + i, p.z - 1, 0), MakeTile(SpriteLibrary.Terrain(zoneAt(p.x), kind, i % 3)));
            }
        }
    }

    /// <summary>Pared invisible (límites del nivel) o de piedra (puerta de la guarida).</summary>
    public static GameObject CreateWall(Transform parent, string name, float centerX, float width, float yMin, float yMax, bool visible)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = new Vector3(centerX, (yMin + yMax) / 2f, 0f);
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(width, yMax - yMin);
        if (visible)
        {
            var sr = AddVisual(go.transform, SpriteLibrary.Terrain(2, TileKind.DirtLeft, 0), OrderGround + 3, Vector2.zero, "Piedra");
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(width, yMax - yMin);
            // cristales encima para que se note que es una barrera
            for (float y = -yMin; y < yMax - yMin - 1f; y += 1.3f)
                AddVisual(go.transform, SpriteLibrary.Crystal, OrderGround + 4, new Vector2(0f, yMin - (yMin + yMax) / 2f + y), "Cristal");
        }
        return go;
    }

    public static SpriteRenderer AddVisual(Transform parent, Sprite sprite, int order, Vector2 localPos = default, string name = "Visual")
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        return sr;
    }

    private static void AddGlow(Transform parent, Color color, float size, Vector2 localPos, int order)
    {
        var glow = AddVisual(parent, SpriteLibrary.Glow, order, localPos, "Brillo");
        glow.color = color;
        glow.transform.localScale = Vector3.one * (size / 1.5f);
    }

    private static void AddKinematicBody(GameObject go)
    {
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private static GameObject Trigger(Transform parent, string name, Vector2 position, Vector2 size, Vector2 offset = default)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = position;
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = size;
        col.offset = offset;
        return go;
    }

    // ------------------------------------------------------------------
    //  Obstáculos y ayudas (IInteractable)
    // ------------------------------------------------------------------
    public static void CreateThorns(Transform parent, float x, float groundY, int width)
    {
        var go = Trigger(parent, "Espinas", new Vector2(x + width / 2f, groundY), new Vector2(width - 0.35f, 0.45f), new Vector2(0f, 0.22f));
        for (int i = 0; i < width; i++)
            AddVisual(go.transform, SpriteLibrary.Thorns, OrderPickup - 1, new Vector2(-width / 2f + 0.5f + i, -0.03f)).flipX = i % 2 == 1;
        go.AddComponent<Thorns>();
    }

    public static void CreateWater(Transform parent, float x0, float x1, float surfaceY)
    {
        float width = x1 - x0;
        var go = Trigger(parent, "Agua", new Vector2(x0 + width / 2f, surfaceY), new Vector2(width, 3f), new Vector2(0f, -1.75f));
        var sr = AddVisual(go.transform, SpriteLibrary.Water[0], OrderPlayer + 2);
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(width, 3f);
        var bed = AddVisual(go.transform, SpriteLibrary.Pixel, OrderGround - 1, new Vector2(0f, -5f), "Fondo");
        bed.color = new Color(0.07f, 0.12f, 0.24f);
        bed.transform.localScale = new Vector3(width * 16f, 5f * 16f, 1f);
        go.AddComponent<Water>().Init(sr, SpriteLibrary.Water);
    }

    public static void CreateBounceMushroom(Transform parent, float x, float groundY)
    {
        var go = Trigger(parent, "SetaSaltarina", new Vector2(x, groundY), new Vector2(1.1f, 0.5f), new Vector2(0f, 0.6f));
        var sr = AddVisual(go.transform, SpriteLibrary.BounceShroom[0], OrderPickup);
        AddGlow(go.transform, new Color(0.4f, 1f, 0.85f, 0.45f), 2.6f, new Vector2(0f, 0.6f), OrderPickup - 1);
        go.AddComponent<BounceMushroom>().Init(sr, SpriteLibrary.BounceShroom);
    }

    public static void CreateSign(Transform parent, float x, float groundY, string text)
    {
        var go = Trigger(parent, "Cartel", new Vector2(x, groundY), new Vector2(3.4f, 3f), new Vector2(0f, 1.5f));
        AddVisual(go.transform, SpriteLibrary.Sign, -2);

        var bubble = new GameObject("Globo");
        bubble.transform.SetParent(go.transform, false);
        var words = PixelFont.Render(text);
        float w = words.rect.width / 32f + 0.4f, h = words.rect.height / 32f + 0.3f;
        bubble.transform.localPosition = new Vector3(0f, 1.35f + h / 2f, 0f);
        var frame = AddVisual(bubble.transform, SpriteLibrary.Bubble, 28, default, "Marco");
        frame.drawMode = SpriteDrawMode.Sliced;
        frame.size = new Vector2(w, h);
        AddVisual(bubble.transform, words, 29, new Vector2(0f, -0.02f), "Texto");

        go.AddComponent<Sign>().Init(bubble);
    }

    public static void CreateMovingPlatform(Transform parent, float leftX, float rightX, float surfaceY, int width, float speed, int zone)
    {
        var go = new GameObject("TroncoMovil");
        go.transform.SetParent(parent);
        go.transform.position = new Vector3(leftX, surfaceY - 0.5f, 0f);
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(width, 0.6f);
        col.offset = new Vector2(0f, 0.2f);
        MakeOneWay(go, col);
        go.AddComponent<Solid>();
        for (int i = 0; i < width; i++)
        {
            var kind = i == 0 ? TileKind.LogLeft : (i == width - 1 ? TileKind.LogRight : TileKind.LogMiddle);
            AddVisual(go.transform, SpriteLibrary.Terrain(zone, kind, i % 3), OrderGround + 2, new Vector2(-width / 2f + 0.5f + i, 0f));
        }
        go.AddComponent<MovingPlatform>().Init(leftX, rightX, speed);
    }

    // ------------------------------------------------------------------
    //  Disparadores y meta
    // ------------------------------------------------------------------
    public static void CreateZoneTrigger(Transform parent, float x, string zoneName)
    {
        var go = Trigger(parent, "Zona", new Vector2(x, 5f), new Vector2(1f, 30f));
        go.AddComponent<ZoneTrigger>().Init(zoneName);
    }

    public static MotherTree CreateMotherTree(Transform parent, float x, float groundY)
    {
        var go = Trigger(parent, "ArbolMadre", new Vector2(x, groundY), new Vector2(2.4f, 4f), new Vector2(0f, 2f));
        var sr = AddVisual(go.transform, SpriteLibrary.MotherTree[0], -1);
        var tree = go.AddComponent<MotherTree>();
        tree.Init(sr, SpriteLibrary.MotherTree[1]);
        return tree;
    }

    public static BossArena CreateArena(Transform parent, ToadBoss boss, MotherTree tree, GameObject gate, float triggerX, float cameraLockX, string zoneName)
    {
        var go = new GameObject("GuaridaDelSapo");
        go.transform.SetParent(parent);
        var arena = go.AddComponent<BossArena>();
        arena.Init(boss, tree, gate, cameraLockX, zoneName);

        var trig = Trigger(go.transform, "DisparadorGuarida", new Vector2(triggerX, 5f), new Vector2(1f, 30f));
        trig.AddComponent<BossArenaTrigger>().Init(arena);
        return arena;
    }

    // ------------------------------------------------------------------
    //  Coleccionables (triggers que implementan ICollectible)
    // ------------------------------------------------------------------
    private static GameObject CreatePickup<T>(Transform parent, string name, Vector2 pos, float radius, Sprite sprite, Sprite[] animation = null) where T : Collectible
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = radius;
        var sr = AddVisual(go.transform, sprite, OrderPickup);
        go.AddComponent<T>().SetVisual(sr, animation);
        return go;
    }

    public static void CreateDewDrop(Transform parent, Vector2 pos)
    {
        var go = CreatePickup<DewDrop>(parent, "GotaDeRocio", pos, 0.42f, SpriteLibrary.DewDrop[0], SpriteLibrary.DewDrop);
        AddGlow(go.transform, new Color(0.55f, 0.85f, 1f, 0.4f), 1.1f, Vector2.zero, OrderPickup - 1);
    }

    public static void CreateStrawberry(Transform parent, Vector2 pos)
    {
        var go = CreatePickup<MagicStrawberry>(parent, "FresaMagica", pos, 0.55f, SpriteLibrary.Strawberry);
        AddGlow(go.transform, new Color(1f, 0.4f, 0.45f, 0.8f), 2.2f, Vector2.zero, OrderPickup - 1);
    }

    public static void CreateLifeBerry(Transform parent, Vector2 pos)
    {
        var go = CreatePickup<LifeBerry>(parent, "BayaCurativa", pos, 0.55f, SpriteLibrary.LifeBerry);
        AddGlow(go.transform, new Color(1f, 0.55f, 0.85f, 0.8f), 2.2f, Vector2.zero, OrderPickup - 1);
    }

    // ------------------------------------------------------------------
    //  Personajes
    // ------------------------------------------------------------------
    public static Player CreatePlayer(Vector2 pos, int health)
    {
        var go = new GameObject("Slime");
        go.transform.position = pos;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3.4f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;

        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.72f, 0.7f);
        col.offset = new Vector2(0f, 0.35f);
        col.sharedMaterial = new PhysicsMaterial2D("SinFriccion") { friction = 0f, bounciness = 0f };

        var sr = AddVisual(go.transform, SpriteLibrary.SlimeGreen[0], OrderPlayer, new Vector2(0f, -0.03f));
        var player = go.AddComponent<Player>();
        player.Setup(SpriteLibrary.SlimeGreen, SpriteLibrary.SlimeRed, health, sr);
        return player;
    }

    public static AngryMushroom CreateMushroom(Transform parent, Vector2 pos, float leftPoint, float rightPoint)
    {
        var go = new GameObject("HongoEnojado");
        go.transform.SetParent(parent);
        go.transform.position = pos;
        AddKinematicBody(go);
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(0.8f, 0.8f);
        col.offset = new Vector2(0f, 0.43f);
        var sr = AddVisual(go.transform, SpriteLibrary.Mushroom[0], OrderEnemy, new Vector2(0f, -0.02f));
        var e = go.AddComponent<AngryMushroom>();
        e.Setup(1, 1, "Hongo Enojado", sr);
        e.Init(SpriteLibrary.Mushroom, leftPoint, rightPoint);
        return e;
    }

    public static AnnoyingFly CreateFly(Transform parent, Vector2 center, float radius)
    {
        var go = new GameObject("MoscaMolesta");
        go.transform.SetParent(parent);
        go.transform.position = center + Vector2.right * radius;
        AddKinematicBody(go);
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.38f;
        var sr = AddVisual(go.transform, SpriteLibrary.Fly[0], OrderEnemy);
        var e = go.AddComponent<AnnoyingFly>();
        e.Setup(1, 1, "Mosca Molesta", sr);
        e.Init(SpriteLibrary.Fly, center, radius);
        return e;
    }

    public static ToadBoss CreateToad(Transform parent, Vector2 pos, float minX, float maxX)
    {
        var go = new GameObject("SapoCorrupto");
        go.transform.SetParent(parent);
        go.transform.position = pos;
        AddKinematicBody(go);
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(2.4f, 1.8f);
        col.offset = new Vector2(0f, 0.95f);
        var sr = AddVisual(go.transform, SpriteLibrary.Toad[0], OrderEnemy + 1, new Vector2(0f, -0.1f));

        var shadowGo = new GameObject("SombraDelSapo");
        shadowGo.transform.SetParent(parent);
        var ss = shadowGo.AddComponent<SpriteRenderer>();
        ss.sprite = SpriteLibrary.Shadow;
        ss.sortingOrder = OrderGround + 4;

        var boss = go.AddComponent<ToadBoss>();
        boss.Setup(3, 1, "Sapo Corrupto", sr);   // 3 golpes para derrotarlo
        boss.Init(SpriteLibrary.Toad, minX, maxX, shadowGo.transform);
        return boss;
    }

    // ------------------------------------------------------------------
    //  Decorado
    // ------------------------------------------------------------------
    public static SpriteRenderer CreateDecor(Transform parent, Sprite sprite, Vector2 pos, int order = -4, bool flip = false)
    {
        var go = new GameObject("Deco");
        go.transform.SetParent(parent);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        sr.flipX = flip;
        return sr;
    }

    public static void CreateGlowDecor(Transform parent, Sprite sprite, Vector2 pos, Color glow, int order = -4)
    {
        var sr = CreateDecor(parent, sprite, pos, order);
        AddGlow(sr.transform, glow, 2.8f, new Vector2(0f, 0.5f), order - 1);
    }
}
