using UnityEngine;

/// <summary>Zarzas con espinas: quitan un corazón al tocarlas.</summary>
public class Thorns : MonoBehaviour, IInteractable
{
    public void Interact(Player player) => player.TakeDamage(1, transform.position);
}

/// <summary>Agua: quita un corazón y devuelve al Slime al último suelo firme.</summary>
public class Water : MonoBehaviour, IInteractable
{
    private SpriteRenderer sr;
    private Sprite[] frames;

    public void Init(SpriteRenderer renderer, Sprite[] animation)
    {
        sr = renderer;
        frames = animation;
    }

    public void Interact(Player player) => player.FallIntoWater();

    private void Update()
    {
        if (sr != null) sr.sprite = frames[(int)(Time.time * 6f) % frames.Length];
    }
}

/// <summary>Seta saltarina: al caerle encima lanza al Slime muy alto.</summary>
public class BounceMushroom : MonoBehaviour, IInteractable
{
    private const float LaunchSpeed = 23f;
    private SpriteRenderer sr;
    private Sprite[] frames;
    private float squashTimer;

    public void Init(SpriteRenderer renderer, Sprite[] animation)
    {
        sr = renderer;
        frames = animation;
    }

    public void Interact(Player player)
    {
        if (player.VerticalVelocity > 1f) return;   // ya está saliendo disparado
        player.Bounce(LaunchSpeed);
        squashTimer = 0.18f;
        SoundFx.Play(SoundId.Bounce);
        FX.Ring(transform.position + Vector3.up * 0.8f, new Color(0.7f, 1f, 0.9f));
    }

    private void Update()
    {
        squashTimer -= Time.deltaTime;
        if (sr != null) sr.sprite = frames[squashTimer > 0f ? 1 : 0];
    }
}

/// <summary>Cartel: muestra un consejo en un globo mientras el Slime está cerca.</summary>
public class Sign : MonoBehaviour, IInteractable
{
    private GameObject bubble;
    private float lastTouch = -10f;

    public void Init(GameObject bubbleObject)
    {
        bubble = bubbleObject;
        bubble.SetActive(false);
    }

    public void Interact(Player player) => lastTouch = Time.time;

    private void Update()
    {
        bool show = Time.time - lastTouch < 0.12f && GameManager.IsPlaying;
        if (bubble.activeSelf != show) bubble.SetActive(show);
    }
}

/// <summary>Tronco que va y viene en horizontal; el Slime viaja encima.</summary>
[DefaultExecutionOrder(-50)]
public class MovingPlatform : MonoBehaviour
{
    private Rigidbody2D body;
    private float fromX, toX, speed, time;

    public float SpeedX { get; private set; }

    public void Init(float leftX, float rightX, float unitsPerSecond)
    {
        body = GetComponent<Rigidbody2D>();
        fromX = leftX;
        toX = rightX;
        speed = unitsPerSecond;
    }

    private void FixedUpdate()
    {
        time += Time.fixedDeltaTime;
        float travel = toX - fromX;
        // vaivén suave: frena en los extremos
        float t = 0.5f - 0.5f * Mathf.Cos(time * speed / travel * Mathf.PI);
        var next = new Vector2(fromX + travel * t, body.position.y);
        SpeedX = (next.x - body.position.x) / Time.fixedDeltaTime;
        body.MovePosition(next);
    }
}
