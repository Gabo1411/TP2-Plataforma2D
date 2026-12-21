using UnityEngine;

/// <summary>
/// CLASE ABSTRACTA base de todo lo recolectable. Implementa ICollectible una sola vez:
/// las subclases solo definen QUÉ pasa al recogerlas (OnCollected).
/// Los coleccionables usan triggers (isTrigger = true) y se recogen pasando por encima.
/// </summary>
public abstract class Collectible : MonoBehaviour, ICollectible
{
    private Transform visual;
    private float phase;
    private bool collected;

    protected virtual Color BurstColor => Color.white;
    protected virtual SoundId Sfx => SoundId.Drop;

    public void SetVisual(Transform v)
    {
        visual = v;
        phase = Random.value * 6.28f;
    }

    public void Collect(Player collector)
    {
        if (collected) return;
        collected = true;

        OnCollected(collector);

        SoundFx.Play(Sfx);
        FX.Burst(transform.position, BurstColor, 8, 4f, 0.4f, 0.14f);
        Destroy(gameObject);
    }

    protected abstract void OnCollected(Player collector);

    private void Update()
    {
        if (visual != null)
            visual.localPosition = new Vector3(0f, Mathf.Sin(Time.time * 3f + phase) * 0.09f, 0f);
    }
}

/// <summary>Gota de Rocío: suma 1 punto al marcador.</summary>
public class DewDrop : Collectible
{
    protected override Color BurstColor => new Color(0.55f, 0.85f, 1f);

    protected override void OnCollected(Player collector)
    {
        if (GameManager.Instance != null) GameManager.Instance.AddDrop();
    }
}

/// <summary>CLASE ABSTRACTA de los power-ups: coleccionables con efecto temporal.</summary>
public abstract class PowerUp : Collectible
{
    protected abstract string PowerName { get; }
    protected abstract void Apply(Player player);

    protected override SoundId Sfx => SoundId.Power;

    protected override void OnCollected(Player collector)
    {
        Apply(collector);
        FX.Popup(transform.position + Vector3.up * 1.1f, PowerName, BurstColor);
    }
}

/// <summary>Fresa Mágica: aumenta el poder de salto durante 5 segundos (el slime se pone rojo).</summary>
public class MagicStrawberry : PowerUp
{
    protected override string PowerName => "¡SUPER SALTO!";
    protected override Color BurstColor => new Color(1f, 0.4f, 0.45f);
    protected override void Apply(Player player) => player.GrantSuperJump(Player.SuperJumpDuration);
}
