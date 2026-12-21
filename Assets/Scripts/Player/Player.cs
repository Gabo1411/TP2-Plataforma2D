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
    [SerializeField] private float coyoteTime = 0.12f;
    [SerializeField] private float jumpBufferTime = 0.14f;
    [SerializeField] private float stompBounce = 12f;

    private Rigidbody2D body;
    private BoxCollider2D box;
    private Sprite[] greenFrames, redFrames;
    private MovingPlatform platform;

    private float moveInput, facing = 1f, carry;
    private float coyote, jumpBuffer, hurtTimer, superTimer, knockLock, runTimer, idleTimer, landTimer, trailTimer, squash, celebrateTimer;
    private bool grounded, wasGrounded, isJumping, dead;
    private float lastFallSpeed;
    private Vector3 safePosition;

    // ---- Solo lectura desde afuera (encapsulamiento) ----
    public float SuperJumpTimeLeft => Mathf.Max(0f, superTimer);
    public bool SuperJumpActive => superTimer > 0f;
    public float VerticalVelocity => body != null ? body.velocity.y : 0f;
    public bool IsGrounded => grounded;
    public bool IsDead => dead;
    public float FeetY => box.bounds.min.y;
    public Vector2 Center => (Vector2)transform.position + Vector2.up * 0.4f;
    public override Faction Faction => Faction.Player;

    protected override bool IsInvulnerable => hurtTimer > 0f || dead;

    protected override Color BaseColor =>
        hurtTimer > 0f && Mathf.Repeat(Time.time * 14f, 1f) < 0.5f ? new Color(1f, 1f, 1f, 0.35f) : Color.white;

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        body = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        safePosition = transform.position;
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
        if (dt <= 0f) return;   // en pausa
        coyote -= dt;
        jumpBuffer -= dt;
        hurtTimer -= dt;
        superTimer -= dt;
        landTimer -= dt;

        if (dead)
        {
            VisualRoot.Rotate(0f, 0f, -420f * dt);
            return;
        }

        UpdateGrounded();

        var manager = GameManager.Instance;
        if (manager == null || !manager.AcceptsInput)
        {
            moveInput = 0f;
            if (manager != null && manager.State == GameState.Won) Celebrate(dt);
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

        if (transform.position.y < -12f) FallIntoWater();
        Trail(dt);
        Animate(dt);
    }

    private void FixedUpdate()
    {
        if (dead) return;
        if (body.velocity.y < -22f) body.velocity = new Vector2(body.velocity.x, -22f);
        if (knockLock > 0f)
        {
            knockLock -= Time.fixedDeltaTime;
            carry = 0f;
            return;
        }

        float platformSpeed = platform != null ? platform.SpeedX : 0f;
        float own = body.velocity.x - carry;
        float accel = grounded ? groundAcceleration : airAcceleration;
        if (Mathf.Approximately(moveInput, 0f) && grounded) accel *= 1.4f;
        own = Mathf.MoveTowards(own, moveInput * moveSpeed, accel * Time.fixedDeltaTime);
        carry = platformSpeed;
        body.velocity = new Vector2(own + carry, body.velocity.y);
    }

    private void UpdateGrounded()
    {
        wasGrounded = grounded;
        grounded = false;
        platform = null;
        if (body.velocity.y <= 0.1f)
        {
            var hits = Physics2D.OverlapBoxAll((Vector2)transform.position + new Vector2(0f, -0.04f), new Vector2(0.62f, 0.12f), 0f);
            foreach (var h in hits)
            {
                if (!h.TryGetComponent<Solid>(out _)) continue;
                grounded = true;
                h.TryGetComponent(out platform);
                break;
            }
        }

        if (grounded)
        {
            coyote = coyoteTime;
            // Recuerda el último suelo firme (lejos de los bordes) para volver ahí si se cae al agua.
            if (platform == null && HasGroundAt(-0.9f) && HasGroundAt(0.9f)) safePosition = transform.position;
            if (!wasGrounded)
            {
                isJumping = false;
                if (lastFallSpeed < -9f)
                {
                    squash = -0.2f;
                    landTimer = 0.1f;
                    FX.Dust(transform.position);
                }
            }
        }
        lastFallSpeed = body.velocity.y;
    }

    private bool HasGroundAt(float offsetX)
    {
        // Rayo hacia abajo: el collider del Tilemap es de contornos, así que hay que cruzar su borde.
        var hit = Physics2D.Raycast((Vector2)transform.position + new Vector2(offsetX, 0.3f), Vector2.down, 0.7f);
        return hit.collider != null && hit.collider.TryGetComponent<Solid>(out _);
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
        platform = null;
        squash = 0.2f;
        SoundFx.Play(SoundId.Jump);
        FX.Dust(transform.position);
    }

    /// <summary>Rebote vertical (al aplastar un enemigo o en una seta saltarina).</summary>
    public void Bounce(float velocity)
    {
        body.velocity = new Vector2(body.velocity.x, velocity);
        isJumping = false;
        grounded = false;
        coyote = 0f;
        squash = 0.25f;
    }

    /// <summary>Fresa Mágica: super salto temporal (el slime se vuelve rojo).</summary>
    public void GrantSuperJump(float seconds)
    {
        superTimer = Mathf.Max(superTimer, seconds);
    }

    /// <summary>Caer al agua cuesta un corazón y devuelve al último suelo firme.</summary>
    public void FallIntoWater()
    {
        if (dead) return;
        SoundFx.Play(SoundId.Splash);
        FX.Burst(Center, new Color(0.6f, 0.93f, 1f), 18, 7f);
        TakeDamage(1);
        if (dead) return;

        transform.position = safePosition;
        body.position = safePosition;
        body.velocity = Vector2.zero;
        knockLock = 0f;
        carry = 0f;
        hurtTimer = 1.4f;
        if (CameraFollow.Instance != null) CameraFollow.Instance.Snap();
    }

    // =====================================================================
    //  DAÑO Y MUERTE
    // =====================================================================
    protected override void OnDamaged(int amount, Vector2 hitSource)
    {
        hurtTimer = 1.6f;
        float dir = transform.position.x >= hitSource.x ? 1f : -1f;
        body.velocity = new Vector2(dir * 7f, 10f);
        knockLock = 0.22f;
        isJumping = false;
        SoundFx.Play(SoundId.Hurt);
        FX.Burst(Center, new Color(0.55f, 0.95f, 0.45f), 12, 5f);
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.22f, 0.25f);
        if (GameManager.Instance != null) GameManager.Instance.HitStop(0.08f);
    }

    protected override void OnDeath()
    {
        dead = true;
        box.enabled = false;
        body.velocity = new Vector2(0f, 13f);
        FX.Burst(Center, new Color(0.55f, 0.95f, 0.45f), 26, 7f);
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
        // Polimorfismo: da igual si es una gota, una fresa o una baya: todos son ICollectible.
        if (other.TryGetComponent<ICollectible>(out var collectible)) { collectible.Collect(this); return; }
        if (other.TryGetComponent<IInteractable>(out var interactable)) interactable.Interact(this);
    }

    private void ContactWithEnemy(EnemyBase enemy, Collider2D enemyCollider)
    {
        if (!enemy.IsAlive) return;

        bool falling = body.velocity.y < 0.5f;
        bool fromAbove = box.bounds.min.y > enemyCollider.bounds.center.y - 0.18f;

        if (falling && fromAbove && !grounded && enemy.Stompable)
        {
            enemy.TakeDamage(1);   // 1 golpe: los comunes mueren, el jefe necesita 3
            Bounce(GameInput.JumpHeld ? stompBounce * 1.25f : stompBounce);
            SoundFx.Play(SoundId.Stomp);
            FX.Ring(new Vector2(transform.position.x, box.bounds.min.y), Color.white);
            if (GameManager.Instance != null) GameManager.Instance.HitStop(0.06f);
        }
        else if (enemy.ContactDamage > 0)
        {
            TakeDamage(enemy.ContactDamage, enemy.transform.position);
        }
    }

    // =====================================================================
    //  ANIMACIÓN (por código)
    // =====================================================================
    private void Trail(float dt)
    {
        if (!SuperJumpActive || grounded || Renderer == null) return;
        trailTimer -= dt;
        if (trailTimer > 0f) return;
        trailTimer = 0.05f;
        FX.Ghost(Renderer, new Color(1f, 0.45f, 0.5f, 0.45f));
    }

    private void Animate(float dt)
    {
        if (Renderer == null || greenFrames == null) return;
        Renderer.flipX = facing < 0f;
        // Cuando al super salto le queda poco, parpadea entre rojo y verde.
        bool red = SuperJumpActive && (superTimer > 1.2f || Mathf.Repeat(superTimer * 7f, 1f) < 0.6f);
        var set = red ? redFrames : greenFrames;

        int frame;
        float own = Mathf.Abs(body.velocity.x - carry);
        if (hurtTimer > 1.15f) frame = SpriteLibrary.SlimeHurt;
        else if (!grounded) frame = body.velocity.y > 0.5f ? SpriteLibrary.SlimeJump : SpriteLibrary.SlimeFall;
        else if (landTimer > 0f) frame = SpriteLibrary.SlimeLand;
        else if (own > 0.6f && Mathf.Abs(moveInput) > 0.01f)
        {
            runTimer += dt * 11f;
            frame = SpriteLibrary.SlimeRun + (int)runTimer % 4;
        }
        else
        {
            idleTimer += dt;
            int[] breathe = { 0, 1, 2, 1 };
            frame = Mathf.Repeat(idleTimer, 3.2f) > 3.05f ? SpriteLibrary.SlimeBlink : breathe[(int)(idleTimer * 4f) % 4];
        }
        Renderer.sprite = set[frame];

        squash = Mathf.MoveTowards(squash, 0f, 1.8f * dt);
        VisualRoot.localScale = new Vector3(1f - squash * 0.6f, 1f + squash, 1f);
    }

    private void Celebrate(float dt)
    {
        celebrateTimer -= dt;
        if (celebrateTimer <= 0f && grounded)
        {
            celebrateTimer = 0.7f;
            body.velocity = new Vector2(0f, 9f);
            FX.Burst(Center + Vector2.up, Color.HSVToRGB(Random.value, 0.5f, 1f), 14, 5f);
        }
    }
}
