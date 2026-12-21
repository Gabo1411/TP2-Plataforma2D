using UnityEngine;

/// <summary>
/// Ambiente: cielo, fondos con parallax y partículas. Cambia de forma gradual según la zona
/// (bosque soleado → bosque corrupto al anochecer → guarida nocturna).
/// </summary>
[DefaultExecutionOrder(150)]
public class Ambience : MonoBehaviour
{
    private const int MoteCount = 46;

    private Camera cam;
    private float zone2Start, zone3Start;

    private readonly SpriteRenderer[] skies = new SpriteRenderer[3];
    private readonly ParallaxLayer[][] layers = new ParallaxLayer[3][];
    private ParallaxLayer clouds;
    private SpriteRenderer sun, moon;
    private SpriteRenderer[] shafts;

    private readonly SpriteRenderer[] motes = new SpriteRenderer[MoteCount];
    private readonly Vector2[] moteVelocity = new Vector2[MoteCount];
    private readonly int[] moteZone = new int[MoteCount];

    public static void Create(Camera camera, float secondZoneX, float thirdZoneX)
    {
        var go = new GameObject("Ambiente");
        var a = go.AddComponent<Ambience>();
        a.cam = camera;
        a.zone2Start = secondZoneX;
        a.zone3Start = thirdZoneX;
        a.Build();
    }

    private void Build()
    {
        var t = cam.transform;
        for (int z = 0; z < 3; z++)
        {
            var sky = Child(t, "Cielo" + z, SpriteLibrary.Sky(z), -100 + z, new Vector3(0f, 0f, 20f));
            sky.drawMode = SpriteDrawMode.Tiled;
            sky.size = new Vector2(28f, 12f);
            skies[z] = sky;
        }
        sun = Child(t, "Sol", SpriteLibrary.Sun, -96, new Vector3(6.2f, 3f, 19f));
        moon = Child(t, "Luna", SpriteLibrary.Moon, -96, new Vector3(5.6f, 2.9f, 19f));
        clouds = ParallaxLayer.Create(transform, t, SpriteLibrary.Clouds, 0.1f, 0.9f, 4.2f, -95);

        for (int z = 0; z < 3; z++)
        {
            layers[z] = new[]
            {
                ParallaxLayer.Create(transform, t, SpriteLibrary.FarLayer(z), 0.12f, 0.85f, -2.9f, -90 + z),
                ParallaxLayer.Create(transform, t, SpriteLibrary.MidLayer(z), 0.28f, 0.7f, -2.3f, -80 + z),
                ParallaxLayer.Create(transform, t, SpriteLibrary.NearLayer(z), 0.5f, 0.55f, -2.1f, -70 + z),
            };
        }

        shafts = new SpriteRenderer[3];
        for (int i = 0; i < shafts.Length; i++)
            shafts[i] = Child(t, "RayoDeLuz", SpriteLibrary.LightShaft, -60, new Vector3(-6f + i * 6f, 1.8f, 18f));

        Child(t, "Vineta", SpriteLibrary.Vignette, 60, new Vector3(0f, 0f, 10f));

        for (int i = 0; i < MoteCount; i++)
        {
            var sr = Child(transform, "Mota", SpriteLibrary.Pixel, 25, Vector3.zero);
            motes[i] = sr;
            ResetMote(i, true);
        }
        LateUpdate();
    }

    private static SpriteRenderer Child(Transform parent, string name, Sprite sprite, int order, Vector3 localPos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        return sr;
    }

    private float Weight2(float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(zone2Start - 8f, zone2Start + 8f, x));
    private float Weight3(float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(zone3Start - 10f, zone3Start + 4f, x));

    private void LateUpdate()
    {
        float x = cam.transform.position.x;
        float w2 = Weight2(x), w3 = Weight3(x);

        skies[0].color = Color.white;
        SetAlpha(skies[1], w2);
        SetAlpha(skies[2], w3);

        for (int i = 0; i < 3; i++)
        {
            layers[0][i].SetAlpha(1f - w2);
            layers[1][i].SetAlpha(w2 * (1f - w3));
            layers[2][i].SetAlpha(w3);
        }
        SetAlpha(sun, 1f - w2);
        SetAlpha(moon, w2);
        clouds.SetAlpha((1f - w2) * 0.95f + w2 * (1f - w3) * 0.2f);
        for (int i = 0; i < shafts.Length; i++)
            SetAlpha(shafts[i], (1f - w2) * (0.7f + 0.3f * Mathf.Sin(Time.time * 0.7f + i * 2f)));

        UpdateMotes(w2, w3);
    }

    private static void SetAlpha(SpriteRenderer sr, float a)
    {
        var c = sr.color;
        c.a = a;
        sr.color = c;
        sr.enabled = a > 0.001f;
    }

    // ------------------------------------------------------------------
    //  Hojas (zona 1), esporas (zona 2) y luciérnagas (zona 3)
    // ------------------------------------------------------------------
    private void ResetMote(int i, bool anywhere)
    {
        float x = cam.transform.position.x, camY = cam.transform.position.y;
        float w2 = Weight2(x), w3 = Weight3(x);
        int zone = Random.value < w3 ? 2 : (Random.value < w2 ? 1 : 0);
        moteZone[i] = zone;

        float px = x + Random.Range(-11f, 11f);
        float py = anywhere ? camY + Random.Range(-5f, 6f) : (zone == 0 ? camY + 6f : camY - Random.Range(1f, 6f));
        motes[i].transform.position = new Vector3(px, py, 0f);
        moteVelocity[i] = zone == 0 ? new Vector2(Random.Range(-0.9f, -0.2f), Random.Range(-0.9f, -0.4f))
                        : zone == 1 ? new Vector2(Random.Range(-0.25f, 0.25f), Random.Range(0.3f, 0.9f))
                        : new Vector2(Random.Range(-0.4f, 0.4f), Random.Range(0.05f, 0.4f));
        motes[i].transform.localScale = Vector3.one * (Random.value < 0.3f ? 2f : 1f);
    }

    private void UpdateMotes(float w2, float w3)
    {
        float dt = Time.deltaTime;
        float camX = cam.transform.position.x, camY = cam.transform.position.y;
        for (int i = 0; i < MoteCount; i++)
        {
            var t = motes[i].transform;
            var p = t.position;
            p.x += (moteVelocity[i].x + Mathf.Sin(Time.time * 1.6f + i) * 0.35f) * dt;
            p.y += moteVelocity[i].y * dt;
            t.position = p;

            float blink = 0.5f + 0.5f * Mathf.Sin(Time.time * 3f + i * 1.7f);
            motes[i].color = moteZone[i] == 0
                ? (i % 2 == 0 ? new Color(0.7f, 0.95f, 0.4f, 0.8f) : new Color(1f, 0.95f, 0.6f, 0.7f))
                : moteZone[i] == 1
                    ? new Color(0.9f, 0.6f, 1f, 0.35f + 0.4f * blink)
                    : new Color(0.85f, 1f, 0.45f, 0.15f + 0.8f * blink);

            if (Mathf.Abs(p.x - camX) > 12f || Mathf.Abs(p.y - camY) > 7f) ResetMote(i, Mathf.Abs(p.x - camX) > 12f);
        }
    }
}
