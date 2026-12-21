using UnityEngine;

/// <summary>Efectos visuales hechos por código: partículas, polvo, anillos, estelas, restos y textos flotantes.</summary>
public static class FX
{
    private static SpriteRenderer Spawn(string name, Sprite sprite, Vector3 position, Color color, int order)
    {
        var go = new GameObject(name);
        go.transform.position = position;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = order;
        return sr;
    }

    public static void Burst(Vector2 position, Color color, int count = 12, float speed = 5f, float life = 0.55f, float size = 0.16f)
    {
        for (int i = 0; i < count; i++)
        {
            var sr = Spawn("fx", SpriteLibrary.Pixel, position, color, 20);
            float a = Random.value * Mathf.PI * 2f;
            Vector2 v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * speed * Random.Range(0.4f, 1f);
            sr.gameObject.AddComponent<Particle>().Init(v, life * Random.Range(0.7f, 1.2f), size * Random.Range(0.7f, 1.2f), 12f);
        }
    }

    public static void Dust(Vector2 position, int count = 6)
    {
        for (int i = 0; i < count; i++)
        {
            var sr = Spawn("dust", SpriteLibrary.Pixel, position + new Vector2(Random.Range(-0.3f, 0.3f), 0.05f),
                new Color(0.94f, 0.9f, 0.82f, 0.85f), 11);
            Vector2 v = new Vector2(Random.Range(-2.5f, 2.5f), Random.Range(0.3f, 1.8f));
            sr.gameObject.AddComponent<Particle>().Init(v, 0.4f, 0.14f, 1f);
        }
    }

    /// <summary>Anillo de chispas que se abre (recoger algo, pisar un enemigo).</summary>
    public static void Ring(Vector2 position, Color color)
    {
        for (int i = 0; i < 8; i++)
        {
            float a = i / 8f * Mathf.PI * 2f;
            var sr = Spawn("ring", SpriteLibrary.Pixel, position, color, 21);
            sr.gameObject.AddComponent<Particle>().Init(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 3.2f, 0.25f, 0.12f, 0f);
        }
    }

    /// <summary>Imagen residual que se desvanece (estela del super salto).</summary>
    public static void Ghost(SpriteRenderer source, Color color)
    {
        var sr = Spawn("ghost", source.sprite, source.transform.position, color, source.sortingOrder - 1);
        sr.flipX = source.flipX;
        sr.transform.localScale = source.transform.localScale;
        sr.gameObject.AddComponent<Fader>().Init(0.25f, Vector3.zero, 0f);
    }

    /// <summary>Restos de un enemigo: aplastado en el piso, o cayendo y girando.</summary>
    public static void Remains(Sprite sprite, Vector3 position, bool flip, bool falls)
    {
        var sr = Spawn("restos", sprite, position, Color.white, 7);
        sr.flipX = flip;
        sr.gameObject.AddComponent<Fader>().Init(falls ? 0.9f : 0.8f, falls ? new Vector3(0f, 4f, 0f) : Vector3.zero, falls ? 18f : 0f);
    }

    public static void Popup(Vector2 position, string text, Color color)
    {
        var sr = Spawn("popup", PixelFont.Render(text), position, color, 30);
        sr.gameObject.AddComponent<Fader>().Init(1.4f, new Vector3(0f, 1.2f, 0f), 0f);
    }
}

/// <summary>Partícula cuadrada con gravedad que se encoge y desaparece.</summary>
public class Particle : MonoBehaviour
{
    private Vector2 velocity;
    private float life, maxLife, size, gravity;
    private SpriteRenderer sr;
    private Color baseColor;

    public void Init(Vector2 v, float lifetime, float startSize, float grav)
    {
        velocity = v;
        life = maxLife = lifetime;
        size = startSize * 16f;     // el sprite base mide 1/16 de unidad
        gravity = grav;
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
        transform.localScale = Vector3.one * size;
    }

    private void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0f) { Destroy(gameObject); return; }
        velocity.y -= gravity * Time.deltaTime;
        transform.position += (Vector3)(velocity * Time.deltaTime);
        float t = life / maxLife;
        transform.localScale = Vector3.one * size * Mathf.Lerp(0.3f, 1f, t);
        var c = baseColor;
        c.a = baseColor.a * Mathf.Clamp01(t * 2f);
        sr.color = c;
    }
}

/// <summary>Sprite que se mueve un poco, se desvanece y se destruye.</summary>
public class Fader : MonoBehaviour
{
    private SpriteRenderer sr;
    private float life, maxLife, gravity;
    private Vector3 velocity;
    private float baseAlpha;

    public void Init(float lifetime, Vector3 startVelocity, float grav)
    {
        sr = GetComponent<SpriteRenderer>();
        life = maxLife = lifetime;
        velocity = startVelocity;
        gravity = grav;
        baseAlpha = sr.color.a;
    }

    private void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0f) { Destroy(gameObject); return; }
        velocity.y -= gravity * Time.deltaTime;
        transform.position += velocity * Time.deltaTime;
        if (gravity > 0f) transform.Rotate(0f, 0f, 500f * Time.deltaTime);
        var c = sr.color;
        c.a = baseAlpha * Mathf.Clamp01(life / maxLife * 2.5f);
        sr.color = c;
    }
}
