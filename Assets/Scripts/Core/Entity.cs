using System;
using UnityEngine;

/// <summary>
/// CLASE ABSTRACTA base de todo lo que tiene vida (jugador, enemigos, jefe).
/// - Encapsulamiento: la vida es privada, solo se modifica con TakeDamage / Heal.
/// - Abstracción: las subclases deben definir Faction, OnDamaged y OnDeath.
/// - Implementa IDamageable.
/// </summary>
public abstract class Entity : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 3;
    private int currentHealth;
    private float flashTimer;
    private static readonly Color FlashColor = new Color(1f, 0.35f, 0.35f);

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsAlive => currentHealth > 0;
    public abstract Faction Faction { get; }
    public SpriteRenderer Renderer { get; private set; }

    /// <summary>Transform del dibujo (hijo), útil para animaciones de escala sin tocar el collider.</summary>
    protected Transform VisualRoot => Renderer != null ? Renderer.transform : transform;

    public event Action<Entity> HealthChanged;
    public event Action<Entity> Died;

    protected virtual bool IsInvulnerable => false;
    protected virtual Color BaseColor => Color.white;

    protected virtual void Awake() => currentHealth = maxHealth;

    public void Configure(int health, SpriteRenderer renderer)
    {
        maxHealth = health;
        currentHealth = health;
        Renderer = renderer;
    }

    public bool TakeDamage(int amount) => TakeDamage(amount, transform.position);

    public bool TakeDamage(int amount, Vector2 hitSource)
    {
        if (!IsAlive || amount <= 0 || IsInvulnerable) return false;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        flashTimer = 0.12f;
        HealthChanged?.Invoke(this);
        OnDamaged(amount, hitSource);
        if (!IsAlive) Die();
        return true;
    }

    public void Heal(int amount)
    {
        if (!IsAlive || amount <= 0) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        HealthChanged?.Invoke(this);
    }

    private void Die()
    {
        Died?.Invoke(this);
        OnDeath();
    }

    protected abstract void OnDamaged(int amount, Vector2 hitSource);
    protected abstract void OnDeath();

    protected virtual void LateUpdate()
    {
        if (Renderer == null) return;
        Renderer.color = flashTimer > 0f ? FlashColor : BaseColor;
        if (flashTimer > 0f) flashTimer -= Time.deltaTime;
    }
}
