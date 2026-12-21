using UnityEngine;

/// <summary>
/// CLASE ABSTRACTA base de todo lo recolectable. Implementa ICollectible una sola vez:
/// las subclases solo definen QUÉ pasa al recogerlas (OnCollected).
/// Los coleccionables usan triggers (isTrigger = true) y se recogen pasando por encima.
/// </summary>
public abstract class Collectible : MonoBehaviour, ICollectible
{
    private SpriteRenderer visual;
    private Sprite[] frames;
    private float phase;
    private bool collected;

    protected virtual Color BurstColor => Color.white;
    protected virtual SoundId Sfx => SoundId.Drop;

    /// <summary>Permite rechazar la recogida (por ejemplo, curarse con la vida completa).</summary>
    protected virtual bool CanCollect(Player collector) => true;

    public void SetVisual(SpriteRenderer renderer, Sprite[] animation = null)
    {
        visual = renderer;
        frames = animation;
        phase = transform.position.x * 0.7f;
    }

    public void Collect(Player collector)
    {
        if (collected || !CanCollect(collector)) return;
        collected = true;

        OnCollected(collector);

        SoundFx.Play(Sfx);
        FX.Ring(transform.position, BurstColor);
        FX.Burst(transform.position, BurstColor, 6, 3.5f, 0.4f, 0.1f);
        Destroy(gameObject);
    }

    protected abstract void OnCollected(Player collector);

    private void Update()
    {
        if (visual == null) return;
        visual.transform.localPosition = new Vector3(0f, Mathf.Sin(Time.time * 3f + phase) * 0.09f, 0f);
        if (frames != null)
            visual.sprite = frames[(int)Mathf.Repeat(Time.time * 6f + phase * 2f, frames.Length)];
    }
}

/// <summary>Gota de Rocío: suma 1 punto al marcador.</summary>
public class DewDrop : Collectible
{
    protected override Color BurstColor => new Color(0.6f, 0.9f, 1f);

    protected override void OnCollected(Player collector)
    {
        if (GameManager.Instance != null) GameManager.Instance.AddDrop();
    }
}

/// <summary>CLASE ABSTRACTA de los objetos con efecto: muestran un cartel con su nombre.</summary>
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
    protected override string PowerName => "¡SÚPER SALTO!";
    protected override Color BurstColor => new Color(1f, 0.5f, 0.55f);
    protected override void Apply(Player player) => player.GrantSuperJump(Player.SuperJumpDuration);
}

/// <summary>Baya curativa: recupera un corazón (se queda en su sitio si la vida está completa).</summary>
public class LifeBerry : PowerUp
{
    protected override string PowerName => "+1 CORAZÓN";
    protected override Color BurstColor => new Color(1f, 0.6f, 0.8f);
    protected override SoundId Sfx => SoundId.Heal;
    protected override bool CanCollect(Player collector) => collector.CurrentHealth < collector.MaxHealth;
    protected override void Apply(Player player) => player.Heal(1);
}
