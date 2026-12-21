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

    private static Tile MakeTile(Sprite sprite)
    {
        var t = ScriptableObject.CreateInstance<Tile>();
        t.sprite = sprite;
        t.colliderType = Tile.ColliderType.Grid;
        t.hideFlags = HideFlags.DontUnloadUnusedAsset;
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
        cc.geometryType = CompositeCollider2D.GeometryType.Outlines;
        go.AddComponent<Solid>();

        if (oneWay)
        {
            cc.usedByEffector = true;
            var eff = go.AddComponent<PlatformEffector2D>();
            eff.useOneWay = true;
            eff.surfaceArc = 160f;
        }
        return map;
    }

    /// <summary>Terreno (piso y paredes) como Tilemap. Cada tramo: [x0, x1) con la altura de su superficie.</summary>
    public static GameObject CreateTerrain(Transform parent, IList<Vector3Int> segments, IList<Vector3Int> platforms)
    {
        var gridGo = new GameObject("Grid");
        gridGo.transform.SetParent(parent, false);
        gridGo.AddComponent<Grid>().cellSize = new Vector3(1f, 1f, 0f);

        var grass = MakeTile(SpriteLibrary.Grass);
        var dirt = MakeTile(SpriteLibrary.Dirt);
        var wood = MakeTile(SpriteLibrary.Wood);

        var ground = CreateTilemap(gridGo.transform, "Piso", OrderGround, false);
        foreach (var seg in segments)               // x = inicio, y = fin, z = altura de la superficie
        {
            for (int x = seg.x; x < seg.y; x++)
                for (int y = -6; y < seg.z; y++)
                    ground.SetTile(new Vector3Int(x, y, 0), y == seg.z - 1 ? grass : dirt);
        }

        var plat = CreateTilemap(gridGo.transform, "Plataformas", OrderGround + 1, true);
        foreach (var p in platforms)                // x = inicio, y = ancho, z = altura de la superficie
        {
            for (int i = 0; i < p.y; i++)
                plat.SetTile(new Vector3Int(p.x + i, p.z - 1, 0), wood);
        }
        return gridGo;
    }

    public static GameObject CreateWall(Transform parent, string name, float centerX, float width, float yMin, float yMax, bool visible)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = new Vector3(centerX, (yMin + yMax) / 2f, 0f);
        go.AddComponent<Solid>();
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(width, yMax - yMin);
        if (visible)
        {
            var sr = AddVisual(go.transform, SpriteLibrary.GateTile, OrderGround + 3, Vector2.zero, "Piedra");
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = new Vector2(width, yMax - yMin);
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

    private static void AddKinematicBody(GameObject go)
    {
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    // ------------------------------------------------------------------
    //  Disparadores y meta
    // ------------------------------------------------------------------
    public static void CreateZoneTrigger(Transform parent, float x, string zoneName)
    {
        var go = new GameObject("Zona");
        go.transform.SetParent(parent);
        go.transform.position = new Vector3(x, 5f, 0f);
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1f, 30f);
        go.AddComponent<ZoneTrigger>().Init(zoneName);
    }

    public static MotherTree CreateMotherTree(Transform parent, float x, float groundY)
    {
        var go = new GameObject("ArbolMadre");
        go.transform.SetParent(parent);
        go.transform.position = new Vector3(x, groundY, 0f);
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(2.4f, 4f);
        col.offset = new Vector2(0f, 2f);
        var sr = AddVisual(go.transform, SpriteLibrary.MotherTree[0], OrderPickup - 1);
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

        var trig = new GameObject("DisparadorGuarida");
        trig.transform.SetParent(go.transform);
        trig.transform.position = new Vector3(triggerX, 5f, 0f);
        var col = trig.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1f, 30f);
        trig.AddComponent<BossArenaTrigger>().Init(arena);
        return arena;
    }

    // ------------------------------------------------------------------
    //  Coleccionables (triggers que implementan ICollectible)
    // ------------------------------------------------------------------
    private static void CreatePickup<T>(Transform parent, string name, Vector2 pos, Sprite sprite, float radius, float visualScale = 1f) where T : Collectible
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = radius;
        var sr = AddVisual(go.transform, sprite, OrderPickup);
        sr.transform.localScale = Vector3.one * visualScale;
        go.AddComponent<T>().SetVisual(sr.transform);
    }

    public static void CreateDewDrop(Transform parent, Vector2 pos) => CreatePickup<DewDrop>(parent, "GotaDeRocio", pos, SpriteLibrary.DewDrop, 0.4f, 0.8f);
    public static void CreateStrawberry(Transform parent, Vector2 pos) => CreatePickup<MagicStrawberry>(parent, "FresaMagica", pos, SpriteLibrary.Strawberry, 0.55f);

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

        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.8f, 0.78f);
        col.offset = new Vector2(0f, 0.39f);
        col.sharedMaterial = new PhysicsMaterial2D("SinFriccion") { friction = 0f, bounciness = 0f };

        var sr = AddVisual(go.transform, SpriteLibrary.SlimeGreen[0], OrderPlayer);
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
        col.size = new Vector2(0.85f, 0.85f);
        col.offset = new Vector2(0f, 0.43f);
        var sr = AddVisual(go.transform, SpriteLibrary.Mushroom[0], OrderEnemy);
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
        col.radius = 0.4f;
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
        col.size = new Vector2(2.5f, 1.9f);
        col.offset = new Vector2(0f, 0.95f);
        var sr = AddVisual(go.transform, SpriteLibrary.Toad[0], OrderEnemy + 1);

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
    public static void CreateDecor(Transform parent, Sprite sprite, Vector2 pos, int order = -4, bool flip = false)
    {
        var go = new GameObject(sprite.name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        sr.flipX = flip;
    }
}
