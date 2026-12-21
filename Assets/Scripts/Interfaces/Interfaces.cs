using UnityEngine;

/// <summary>Bando al que pertenece un objeto dañable.</summary>
public enum Faction { Player, Enemy, Neutral }

/// <summary>
/// Todo objeto que pueda recibir daño la implementa: el Slime, los enemigos y el jefe.
/// </summary>
public interface IDamageable
{
    int CurrentHealth { get; }
    int MaxHealth { get; }
    bool IsAlive { get; }
    Faction Faction { get; }

    /// <summary>Recibe daño (el origen del golpe se toma de la propia posición).</summary>
    /// <returns>true si el daño fue aplicado.</returns>
    bool TakeDamage(int amount);

    /// <summary>Recibe daño indicando de dónde viene el golpe (para el retroceso).</summary>
    bool TakeDamage(int amount, Vector2 hitSource);
    void Heal(int amount);
}

/// <summary>Todo objeto que se pueda juntar (usa triggers): gotas de rocío, fresas y bayas.</summary>
public interface ICollectible
{
    void Collect(Player collector);
}

/// <summary>
/// Objetos que reaccionan cuando el jugador los toca: Árbol Madre, carteles, setas saltarinas,
/// espinas, agua y disparadores de zona.
/// </summary>
public interface IInteractable
{
    void Interact(Player player);
}

/// <summary>De dónde salen las órdenes del jugador (teclado; podría ser un mando o una demo automática).</summary>
public interface IInputSource
{
    float Horizontal { get; }
    bool JumpPressed { get; }
    bool JumpHeld { get; }
}
