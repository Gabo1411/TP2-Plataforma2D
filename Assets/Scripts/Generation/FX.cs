using UnityEngine;

/// <summary>Efectos visuales ligeros hechos por código: partículas, polvo y textos flotantes.</summary>
public static class FX
{
    private static Font font;

    public static Font UiFont
    {
        get
        {
            if (font == null)
            {
                try { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
                catch { font = null; }
                if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 32);
            }
            return font;
        }
    }

    public static void Burst(Vector2 position, Color color, int count = 12, float speed = 5f, float life = 0.55f, float size = 0.2f)
    {
        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("fx");
            go.transform.position = position;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteLibrary.Pixel;
            sr.color = color;
            sr.sortingOrder = 20;
            float a = Random.value * Mathf.PI * 2f;
            Vector2 v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * speed * Random.Range(0.4f, 1f);
            go.AddComponent<Particle>().Init(v, life * Random.Range(0.7f, 1.2f), size * Random.Range(0.6f, 1.2f), 12f);
        }
    }

    public static void Dust(Vector2 position, int count = 6)
    {
        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("dust");
            go.transform.position = position + new Vector2(Random.Range(-0.3f, 0.3f), 0.05f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteLibrary.Pixel;
            sr.color = new Color(0.92f, 0.88f, 0.8f, 0.8f);
            sr.sortingOrder = 9;
            Vector2 v = new Vector2(Random.Range(-2.5f, 2.5f), Random.Range(0.3f, 1.8f));
            go.AddComponent<Particle>().Init(v, 0.4f, 0.22f, 1f);
        }
    }

    public static void Popup(Vector2 position, string text, Color color)
    {
        var go = new GameObject("popup");
        go.transform.position = position;
        var tm = go.AddComponent<TextMesh>();
        tm.text = text;
        tm.font = UiFont;
        tm.fontSize = 64;
        tm.characterSize = 0.08f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.fontStyle = FontStyle.Bold;
        tm.color = color;
        var mr = go.GetComponent<MeshRenderer>();
        mr.sharedMaterial = UiFont.material;
        mr.sortingOrder = 30;
        go.AddComponent<FloatingText>().Init(tm);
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
        size = startSize;
        gravity = grav;
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
        transform.localScale = Vector3.one * size * 4f;
    }

    private void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0f) { Destroy(gameObject); return; }
        velocity.y -= gravity * Time.deltaTime;
        transform.position += (Vector3)(velocity * Time.deltaTime);
        float t = life / maxLife;
        transform.localScale = Vector3.one * size * 4f * Mathf.Lerp(0.2f, 1f, t);
        var c = baseColor;
        c.a = baseColor.a * Mathf.Clamp01(t * 2f);
        sr.color = c;
    }
}

/// <summary>Texto que sube y se desvanece (+100, CHECKPOINT...).</summary>
public class FloatingText : MonoBehaviour
{
    private TextMesh tm;
    private float life = 1.1f;

    public void Init(TextMesh mesh) => tm = mesh;

    private void Update()
    {
        life -= Time.deltaTime;
        transform.position += Vector3.up * 1.4f * Time.deltaTime;
        var c = tm.color;
        c.a = Mathf.Clamp01(life * 2f);
        tm.color = c;
        if (life <= 0f) Destroy(gameObject);
    }
}
