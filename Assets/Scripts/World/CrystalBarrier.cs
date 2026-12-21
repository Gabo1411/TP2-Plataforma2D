using UnityEngine;

/// <summary>
/// Barrera de la guarida: los cristales del Sapo brotan del suelo cuando el Slime entra
/// (primero tiembla la tierra, después salen uno tras otro) y se hunden al vencerlo.
/// </summary>
public class CrystalBarrier : MonoBehaviour
{
    private enum State { Hidden, Rising, Up, Sinking }

    private class Spike
    {
        public SpriteRenderer renderer;
        public float x, height, delay;
        public bool moved;
    }

    private const float Warning = 0.45f;   // temblor antes de que salgan
    private const float RiseTime = 0.22f;
    private const float SinkTime = 0.5f;
    private static readonly Color Shard = new Color(0.82f, 0.45f, 0.95f);

    // posición respecto de la barrera, alto e inclinación en pixeles, medio ancho y orden de salida
    private static readonly float[,] Layout =
    {
        //   x     alto  inclin.  ancho  demora
        {  0.00f,  224,    6,      13,   0.00f },
        { -0.45f,  170,  -14,      11,   0.10f },
        {  0.55f,  146,   16,      11,   0.17f },
        {  0.20f,   92,   -4,       9,   0.26f },
        {  1.05f,   74,   18,       8,   0.32f },
    };

    private BoxCollider2D wall;
    private SpriteRenderer glow;
    private Spike[] spikes;
    private State state = State.Hidden;
    private float clock, sparkTimer;

    /// <summary>Arma la barrera escondida: solo se ven los escombros con dos puntas asomando.</summary>
    public void Build()
    {
        wall = gameObject.AddComponent<BoxCollider2D>();
        wall.size = new Vector2(1f, 15f);
        wall.offset = new Vector2(0f, 6.5f);
        wall.enabled = false;

        glow = WorldFactory.AddVisual(transform, SpriteLibrary.Glow, WorldFactory.OrderGround - 2, new Vector2(0.2f, 2.2f), "Brillo");
        Vector3 size = SpriteLibrary.Glow.bounds.size;
        glow.transform.localScale = new Vector3(5.5f / size.x, 8f / size.y, 1f);
        SetGlow(0f);

        spikes = new Spike[Layout.GetLength(0)];
        for (int i = 0; i < spikes.Length; i++)
        {
            int height = (int)Layout[i, 1];
            var sprite = SpriteLibrary.CrystalSpike(height, (int)Layout[i, 2], (int)Layout[i, 3]);
            // detrás del terreno: lo que está bajo tierra no se ve
            var renderer = WorldFactory.AddVisual(transform, sprite, WorldFactory.OrderGround - 1, Vector2.zero, "Cristal");
            renderer.enabled = false;
            spikes[i] = new Spike { renderer = renderer, x = Layout[i, 0], height = height / 32f, delay = Layout[i, 4] };
        }

        WorldFactory.AddVisual(transform, SpriteLibrary.CrystalRubble, WorldFactory.OrderGround + 4, new Vector2(0.25f, -0.12f), "Escombros");
    }

    public void Raise()
    {
        wall.enabled = true;
        Begin(State.Rising);
        foreach (var spike in spikes) Place(spike, 0f);
        SoundFx.Play(SoundId.Gate);
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(Warning, 0.1f);
    }

    public void Lower()
    {
        wall.enabled = false;
        Begin(State.Sinking);
        SoundFx.Play(SoundId.Gate);
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.5f, 0.12f);
    }

    private void Begin(State next)
    {
        state = next;
        clock = 0f;
        sparkTimer = 0f;
        foreach (var spike in spikes) spike.moved = false;
    }

    private void Update()
    {
        if (state == State.Hidden) return;
        clock += Time.deltaTime;
        sparkTimer -= Time.deltaTime;

        if (state == State.Rising) UpdateRising();
        else if (state == State.Sinking) UpdateSinking();
        else
        {
            SetGlow(0.45f + 0.12f * Mathf.Sin(Time.time * 2.5f));
            if (sparkTimer <= 0f)
            {
                sparkTimer = 0.5f;
                FX.Burst(Point(Random.Range(-0.5f, 1.1f), Random.Range(1f, 5f)), Shard, 2, 1.2f, 0.6f, 0.1f);
            }
        }
    }

    private void UpdateRising()
    {
        SetGlow(Mathf.Clamp01(clock / Warning) * 0.7f);
        if (clock < Warning && sparkTimer <= 0f)
        {
            sparkTimer = 0.09f;
            float x = Random.Range(-0.6f, 1.2f);
            FX.Dust(Point(x, 0f), 3);
            FX.Burst(Point(x, 0.1f), Shard, 2, 4f, 0.35f, 0.1f);
        }

        bool done = true;
        foreach (var spike in spikes)
        {
            float t = Mathf.Clamp01((clock - Warning - spike.delay) / RiseTime);
            if (t > 0f && !spike.moved)
            {
                spike.moved = true;
                FX.Burst(Point(spike.x, 0.2f), Shard, 9, 7f);
                FX.Dust(Point(spike.x, 0f), 8);
                if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.18f, 0.2f);
                if (spike.delay <= 0f) SoundFx.Play(SoundId.Slam);
            }
            // sale de golpe, se pasa un poco y se asienta
            float u = t - 1f;
            Place(spike, 1f + 2.4f * u * u * u + 1.4f * u * u);
            done &= t >= 1f;
        }
        if (done) state = State.Up;
    }

    private void UpdateSinking()
    {
        bool done = true;
        foreach (var spike in spikes)
        {
            float t = Mathf.Clamp01((clock - spike.delay) / SinkTime);
            if (t > 0f && !spike.moved)
            {
                spike.moved = true;
                FX.Burst(Point(spike.x, spike.height * 0.7f), Shard, 12, 5f);
                FX.Dust(Point(spike.x, 0f), 6);
            }
            Place(spike, 1f - t * t);
            done &= t >= 1f;
        }
        SetGlow(0.45f * (1f - Mathf.Clamp01(clock / SinkTime)));

        if (!done) return;
        foreach (var spike in spikes) spike.renderer.enabled = false;
        state = State.Hidden;
    }

    /// <summary>0 = enterrado, 1 = completamente afuera.</summary>
    private static void Place(Spike spike, float amount)
    {
        spike.renderer.enabled = amount > 0f;
        spike.renderer.transform.localPosition = new Vector3(spike.x, -(spike.height + 0.2f) * (1f - amount), 0f);
    }

    private Vector2 Point(float x, float y) => (Vector2)transform.position + new Vector2(x, y);

    private void SetGlow(float alpha) => glow.color = new Color(0.72f, 0.3f, 1f, alpha);
}
