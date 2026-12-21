using System.Collections;
using UnityEngine;

/// <summary>
/// JEFE FINAL: Sapo Corrupto. Hereda de EnemyBase.
/// Salta muy alto (sale de la pantalla) e intenta caer sobre el jugador; una sombra en el suelo avisa dónde va a aterrizar.
/// A diferencia de los enemigos comunes (1 golpe), necesita 3 golpes: cada pisotón llama a TakeDamage(1).
/// </summary>
public class ToadBoss : EnemyBase
{
    private enum State { Dormant, Idle, Crouch, Rising, Falling, Dying }

    private Sprite[] frames;
    private Transform shadow;
    private State state = State.Dormant;
    private float minX, maxX, floorY;
    private float timer, velocityY, hurtCooldown, hurtPose, squash, aimX, animTimer;

    private const float Gravity = 45f;
    private const float JumpSpeed = 33f;
    private const float FallGravityFactor = 1.2f;
    private const float CrouchTime = 0.8f;

    public override bool Stompable => state != State.Dormant;
    protected override bool IsInvulnerable => state == State.Dormant || state == State.Dying || hurtCooldown > 0f;
    protected override Color DeathColor => new Color(0.6f, 0.4f, 0.9f);
    protected override Color BaseColor => hurtCooldown > 0.6f && Mathf.Repeat(Time.time * 12f, 1f) < 0.5f
        ? new Color(1f, 1f, 1f, 0.45f) : Color.white;

    public void Init(Sprite[] spriteFrames, float leftLimit, float rightLimit, Transform shadowTransform)
    {
        frames = spriteFrames;
        minX = leftLimit;
        maxX = rightLimit;
        floorY = transform.position.y;
        shadow = shadowTransform;
        shadow.gameObject.SetActive(false);
    }

    public void Activate()
    {
        if (state != State.Dormant) return;
        state = State.Idle;
        timer = 1.2f;
        SoundFx.Play(SoundId.BossRoar);
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.4f, 0.8f);
    }

    protected override void Update()
    {
        hurtCooldown -= Time.deltaTime;
        hurtPose -= Time.deltaTime;
        base.Update();
    }

    protected override void Behave(float dt)
    {
        var player = Target;
        if (state != State.Dormant && state != State.Dying && player != null)
            FaceDirection(player.transform.position.x - transform.position.x);

        switch (state)
        {
            case State.Idle:
                timer -= dt;
                squash = Mathf.MoveTowards(squash, 0f, 0.8f * dt);
                if (timer <= 0f) { state = State.Crouch; timer = CrouchTime; }
                break;

            case State.Crouch:
                timer -= dt;
                aimX = player != null ? Mathf.Clamp(player.transform.position.x, minX, maxX) : transform.position.x;
                squash = -0.08f * (1f - Mathf.Clamp01(timer / CrouchTime));
                ShowShadow(aimX, 0f);
                if (timer <= 0f)
                {
                    velocityY = JumpSpeed;
                    state = State.Rising;
                    squash = 0.1f;
                    SoundFx.Play(SoundId.Jump, 0.9f);
                }
                break;

            case State.Rising:
                Move(dt, Gravity, 8f);
                if (velocityY <= 0f) state = State.Falling;
                break;

            case State.Falling:
                Move(dt, Gravity * FallGravityFactor, 4f);
                break;
        }
        Animate(dt);
    }

    private void Move(float dt, float gravity, float horizontalSpeed)
    {
        var player = Target;
        if (player != null) aimX = Mathf.Clamp(player.transform.position.x, minX, maxX);

        Vector3 pos = transform.position;
        pos.x = Mathf.MoveTowards(pos.x, aimX, horizontalSpeed * Time.deltaTime);
        velocityY -= gravity * dt;
        pos.y += velocityY * dt;

        ShowShadow(pos.x, pos.y - floorY);

        if (pos.y <= floorY && velocityY < 0f)
        {
            pos.y = floorY;
            Land(pos);
        }
        transform.position = pos;
    }

    private void ShowShadow(float x, float height)
    {
        if (shadow == null) return;
        shadow.gameObject.SetActive(true);
        float s = Mathf.Lerp(2.8f, 1.1f, Mathf.Clamp01(height / 11f));
        shadow.position = new Vector3(x, floorY + 0.06f, 0f);
        shadow.localScale = new Vector3(s, s, 1f);
    }

    private void Land(Vector3 pos)
    {
        squash = -0.2f;
        SoundFx.Play(SoundId.Slam);
        FX.Ring(pos + Vector3.left * 1.2f, new Color(0.9f, 0.85f, 0.75f));
        FX.Ring(pos + Vector3.right * 1.2f, new Color(0.9f, 0.85f, 0.75f));
        FX.Dust(pos, 14);
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.4f, 0.45f);
        if (shadow != null) shadow.gameObject.SetActive(false);

        state = State.Idle;
        int lost = MaxHealth - CurrentHealth;                // se vuelve más rápido al recibir golpes
        timer = Mathf.Max(1f, 2f - 0.4f * lost);
    }

    private void Animate(float dt)
    {
        animTimer += dt * 2.2f;
        if (Renderer == null) return;
        int frame;
        if (hurtPose > 0f) frame = SpriteLibrary.ToadHurt;
        else if (state == State.Crouch) frame = SpriteLibrary.ToadCrouch;
        else if (state == State.Rising) frame = SpriteLibrary.ToadRise;
        else if (state == State.Falling) frame = SpriteLibrary.ToadFall;
        else frame = SpriteLibrary.ToadIdle + (int)animTimer % 2;
        Renderer.sprite = frames[frame];
        VisualRoot.localScale = new Vector3(1f - squash * 0.6f, 1f + squash, 1f);
    }

    // ------------------------------------------------------------------
    protected override void OnDamaged(int amount, Vector2 hitSource)
    {
        hurtCooldown = 1.2f;
        hurtPose = 0.5f;
        Renderer.sprite = frames[SpriteLibrary.ToadHurt];
        SoundFx.Play(SoundId.BossHit);
        FX.Burst(transform.position + Vector3.up * 1.2f, new Color(0.7f, 0.5f, 0.95f), 14, 6f);
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.25f, 0.25f);
        if (IsAlive && state == State.Idle) timer = Mathf.Max(timer, 0.9f);
    }

    protected override void OnDeath()
    {
        state = State.Dying;
        GetComponent<Collider2D>().enabled = false;
        if (shadow != null) shadow.gameObject.SetActive(false);
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        SoundFx.Play(SoundId.BossRoar);
        Renderer.sprite = frames[SpriteLibrary.ToadHurt];
        float t = 0f;
        while (t < 1.4f)
        {
            t += Time.deltaTime;
            Vector3 p = transform.position + new Vector3(Random.Range(-1.3f, 1.3f), Random.Range(0.2f, 2.2f), 0f);
            if (Random.value < 0.35f) FX.Burst(p, new Color(0.7f, 0.9f, 0.5f), 8, 5f);
            if (Random.value < 0.2f) SoundFx.Play(SoundId.EnemyDie, 0.6f);
            VisualRoot.localScale = Vector3.one * (1f + Mathf.Sin(t * 40f) * 0.05f);
            if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.15f, 0.1f);
            yield return null;
        }
        FX.Burst(transform.position + Vector3.up * 1.2f, new Color(1f, 0.95f, 0.6f), 40, 9f, 0.9f, 0.25f);
        Destroy(gameObject);
    }
}
