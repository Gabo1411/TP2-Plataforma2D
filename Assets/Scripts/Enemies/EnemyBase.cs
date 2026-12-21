using UnityEngine;

/// <summary>
/// CLASE ABSTRACTA padre de todos los enemigos (Herencia y Abstracción).
/// Define lo común (bando, daño por contacto, muerte) y obliga a cada enemigo concreto a
/// implementar su movimiento en Behave() (Polimorfismo).
/// </summary>
public abstract class EnemyBase : Entity
{
    [SerializeField] protected int contactDamage = 1;
    [SerializeField] protected string displayName = "Enemigo";

    public override Faction Faction => Faction.Enemy;
    public int ContactDamage => contactDamage;
    public string DisplayName => displayName;

    /// <summary>¿Se puede golpear saltando encima?</summary>
    public virtual bool Stompable => true;

    protected abstract Color DeathColor { get; }
    protected Player Target => Player.Instance;

    public void Setup(int health, int contact, string enemyName, SpriteRenderer renderer)
    {
        contactDamage = contact;
        displayName = enemyName;
        Configure(health, renderer);
    }

    protected virtual void Update()
    {
        if (!IsAlive || !GameManager.WorldActive || Time.deltaTime <= 0f) return;
        Behave(Time.deltaTime);
    }

    /// <summary>Comportamiento de movimiento propio de cada enemigo.</summary>
    protected abstract void Behave(float dt);

    /// <summary>Qué queda en pantalla al derrotarlo (cada enemigo puede cambiarlo).</summary>
    protected virtual void LeaveRemains() { }

    protected void FaceDirection(float dir)
    {
        if (Mathf.Abs(dir) > 0.01f && Renderer != null) Renderer.flipX = dir < 0f;
    }

    protected override void OnDamaged(int amount, Vector2 hitSource) => SoundFx.Play(SoundId.EnemyHit);

    protected override void OnDeath()
    {
        LeaveRemains();
        FX.Burst(transform.position + Vector3.up * 0.3f, DeathColor, 16, 6f);
        SoundFx.Play(SoundId.EnemyDie);
        Destroy(gameObject);
    }
}
