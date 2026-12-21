using UnityEngine;

/// <summary>
/// El Slime (jugador). Hereda de Entity (vida + IDamageable) y añade movimiento, salto y el
/// efecto temporal de la Fresa Mágica. Tiene 3 puntos de vida (corazones).
/// Interactúa con el mundo mediante interfaces (ICollectible / IInteractable) y la clase EnemyBase.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Player : Entity
{
    public static Player Instance { get; private set; }
    public const float SuperJumpDuration = 5f;

    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 6.5f;
    [SerializeField] private float groundAcceleration = 70f;
    [SerializeField] private float airAcceleration = 45f;
    [SerializeField] private float jumpVelocity = 16f;
    [SerializeField] private float superJumpMultiplier = 1.6f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.12f;
    [SerializeField] private float stompBounce = 12f;

    private Rigidbody2D body;
    private BoxCollider2D box;
    private Sprite[] greenFrames, redFrames;

    private float moveInput, facing = 1f;
    private float coyote, jumpBuffer, hurtTimer, superTimer, knockLock, runTimer, squash, celebrateTimer;
    private bool grounded, wasGrounded, isJumping, dead;
    private float lastFallSpeed;

    // ---- Solo lectura desde afuera (encapsulamiento) ----
    public float SuperJumpTimeLeft => Mathf.Max(0f, superTimer);
    public bool SuperJumpActive => superTimer > 0f;
    public float VerticalVelocity => body != null ? body.velocity.y : 0f;
    public bool IsDead => dead;
    public Vector2 Center => (Vector2)transform.position + Vector2.up * 0.4f;
    public override Faction Faction => Faction.Player;

    protected override bool IsInvulnerable => hurtTimer > 0f || dead;

    protected override Color BaseColor =>
        hurtTimer > 0f && Mathf.Repeat(Time.time * 14f, 1f) < 0.5f ? new Color(1f, 1f, 1f, 0.3f) : Color.white;

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        body = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Setup(Sprite[] green, Sprite[] red, int health, SpriteRenderer renderer)
    {
        greenFrames = green;
        redFrames = red;
        Configure(health, renderer);
    }

    // =====================================================================
    //  UPDATE
    // =====================================================================
    private void Update()
    {
        float dt = Time.deltaTime;
        coyote -= dt;
        jumpBuffer -= dt;
        hurtTimer -= dt;
        superTimer -= dt;

        if (dead)
        {
            VisualRoot.Rotate(0f, 0f, -420f * dt);
            return;
        }

        UpdateGrounded();

        if (!GameManager.IsPlaying)
        {
            moveInput = 0f;
            if (GameManager.Instance != null && GameManager.Instance.State == GameState.Won) Celebrate(dt);
            Animate(dt);
            return;
        }

        moveInput = GameInput.Horizontal;
        if (Mathf.Abs(moveInput) > 0.01f) facing = Mathf.Sign(moveInput);

        if (GameInput.JumpPressed) jumpBuffer = jumpBufferTime;
        if (jumpBuffer > 0f && coyote > 0f) Jump();

        // Salto variable: soltar el botón corta el impulso.
        if (isJumping && !GameInput.JumpHeld && body.velocity.y > 3f)
        {
            body.velocity = new Vector2(body.velocity.x, body.velocity.y * 0.5f);
            isJumping = false;
        }

        if (transform.position.y < -12f) Respawn();
        Animate(dt);
    }

    private void FixedUpdate()
    {
        if (dead) return;
        if (body.velocity.y < -26f) body.velocity = new Vector2(body.velocity.x, -26f);
        if (knockLock > 0f)
        {
            knockLock -= Time.fixedDeltaTime;
            return;
        }

        float target = moveInput * moveSpeed;
        float accel = grounded ? groundAcceleration : airAcceleration;
        if (Mathf.Approximately(moveInput, 0f) && grounded) accel *= 1.4f;
        body.velocity = new Vector2(Mathf.MoveTowards(body.velocity.x, target, accel * Time.fixedDeltaTime), body.velocity.y);
    }

    private void UpdateGrounded()
    {
        wasGrounded = grounded;
        grounded = false;
        if (body.velocity.y <= 0.1f)
        {
            var hits = Physics2D.OverlapBoxAll((Vector2)transform.position + new Vector2(0f, -0.04f), new Vector2(0.62f, 0.12f), 0f);
            foreach (var h in hits)
            {
                if (h.TryGetComponent<Solid>(out _)) { grounded = true; break; }
            }
        }

        if (grounded)
        {
            coyote = coyoteTime;
            if (!wasGrounded)
            {
                isJumping = false;
                if (lastFallSpeed < -9f)
                {
                    squash = -0.3f;
                    FX.Dust(transform.position);
                }
            }
        }
        lastFallSpeed = body.velocity.y;
    }

    // =====================================================================
    //  ACCIONES
    // =====================================================================
    private void Jump()
    {
        float v = jumpVelocity * (SuperJumpActive ? superJumpMultiplier : 1f);
        body.velocity = new Vector2(body.velocity.x, v);
        jumpBuffer = 0f;
        coyote = 0f;
        isJumping = true;
        grounded = false;
        squash = 0.3f;
        SoundFx.Play(SoundId.Jump);
        FX.Dust(transform.position);
    }

    /// <summary>Rebote vertical al aplastar un enemigo.</summary>
    public void Bounce(float velocity)
    {
        body.velocity = new Vector2(body.velocity.x, velocity);
        isJumping = false;
        grounded = false;
        coyote = 0f;
        squash = 0.3f;
    }

    /// <summary>Fresa Mágica: super salto temporal (el slime se vuelve rojo).</summary>
    public void GrantSuperJump(float seconds)
    {
        superTimer = Mathf.Max(superTimer, seconds);
        SoundFx.Play(SoundId.Power);
    }

    private void Respawn()
    {
        transform.position = new Vector3(2f, 0.2f, 0f);
        body.velocity = Vector2.zero;
        if (CameraFollow.Instance != null) CameraFollow.Instance.Snap();
    }

    // =====================================================================
    //  DAÑO Y MUERTE
    // =====================================================================
    protected override void OnDamaged(int amount, Vector2 hitSource)
    {
        hurtTimer = 1.4f;
        float dir = transform.position.x >= hitSource.x ? 1f : -1f;
        body.velocity = new Vector2(dir * 7f, 10f);
        knockLock = 0.22f;
        isJumping = false;
        SoundFx.Play(SoundId.Hurt);
        FX.Burst(Center, new Color(0.45f, 0.9f, 0.4f), 10, 5f);
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.25f, 0.25f);
    }

    protected override void OnDeath()
    {
        dead = true;
        box.enabled = false;
        body.velocity = new Vector2(0f, 13f);
        FX.Burst(Center, new Color(0.45f, 0.9f, 0.4f), 22, 7f);
        if (GameManager.Instance != null) GameManager.Instance.Lose();
    }

    // =====================================================================
    //  COLISIONES
    // =====================================================================
    private void OnTriggerEnter2D(Collider2D other) => HandleContact(other);
    private void OnTriggerStay2D(Collider2D other) => HandleContact(other);

    private void HandleContact(Collider2D other)
    {
        if (dead || !GameManager.IsPlaying) return;

        if (other.TryGetComponent<EnemyBase>(out var enemy)) { ContactWithEnemy(enemy, other); return; }
        // Polimorfismo: da igual si es una gota o una fresa, todos son ICollectible.
        if (other.TryGetComponent<ICollectible>(out var collectible)) { collectible.Collect(this); return; }
        if (other.TryGetComponent<IInteractable>(out var interactable)) interactable.Interact(this);
    }

    private void ContactWithEnemy(EnemyBase enemy, Collider2D enemyCollider)
    {
        if (!enemy.IsAlive) return;

        bool falling = body.velocity.y < 0.5f;
        bool fromAbove = box.bounds.min.y > enemyCollider.bounds.center.y - 0.05f;

        if (falling && fromAbove && enemy.Stompable)
        {
            enemy.TakeDamage(1, transform.position);   // 1 golpe: los comunes mueren, el jefe necesita 3
            Bounce(stompBounce);
            SoundFx.Play(SoundId.Stomp);
            FX.Dust(new Vector2(transform.position.x, box.bounds.min.y));
        }
        else if (enemy.ContactDamage > 0)
        {
            TakeDamage(enemy.ContactDamage, enemy.transform.position);
        }
    }

    // =====================================================================
    //  ANIMACIÓN (por código)
    // =====================================================================
    private void Animate(float dt)
    {
        if (Renderer == null || greenFrames == null) return;
        Renderer.flipX = facing < 0f;
        var set = SuperJumpActive ? redFrames : greenFrames;

        Sprite s;
        if (!grounded) s = set[3];
        else if (Mathf.Abs(body.velocity.x) > 0.6f && Mathf.Abs(moveInput) > 0.01f)
        {
            runTimer += dt * 10f;
            s = set[1 + ((int)runTimer % 2)];
        }
        else s = set[0];
        Renderer.sprite = s;

        squash = Mathf.MoveTowards(squash, 0f, 2.2f * dt);
        VisualRoot.localScale = new Vector3(1f - squash * 0.6f, 1f + squash, 1f);
    }

    private void Celebrate(float dt)
    {
        celebrateTimer -= dt;
        if (celebrateTimer <= 0f && grounded)
        {
            celebrateTimer = 0.7f;
            body.velocity = new Vector2(0f, 9f);
        }
    }
}
