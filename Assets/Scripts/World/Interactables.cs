using UnityEngine;

/// <summary>Árbol Madre: la meta del nivel. Está marchito hasta derrotar al Sapo Corrupto.</summary>
public class MotherTree : MonoBehaviour, IInteractable
{
    private SpriteRenderer sr;
    private Sprite aliveSprite;
    private bool unlocked;
    private float messageCooldown;

    public bool IsUnlocked => unlocked;

    public void Init(SpriteRenderer renderer, Sprite alive)
    {
        sr = renderer;
        aliveSprite = alive;
    }

    public void Unlock()
    {
        if (unlocked) return;
        unlocked = true;
        sr.sprite = aliveSprite;
        SoundFx.Play(SoundId.Gate);
        FX.Burst(transform.position + Vector3.up * 4f, new Color(0.8f, 1f, 0.6f), 40, 8f, 0.9f);
        FX.Popup(transform.position + Vector3.up * 5.6f, "¡EL ÁRBOL MADRE REVIVE!", new Color(0.7f, 1f, 0.7f));
    }

    public void Interact(Player player)
    {
        if (!unlocked)
        {
            if (messageCooldown <= 0f)
            {
                messageCooldown = 2f;
                SoundFx.Play(SoundId.Locked);
                FX.Popup(transform.position + Vector3.up * 4.4f, "DERROTA AL SAPO PRIMERO", new Color(1f, 0.7f, 0.5f));
            }
            return;
        }
        if (GameManager.Instance != null) GameManager.Instance.Win();
    }

    private void Update()
    {
        messageCooldown -= Time.deltaTime;
        if (unlocked && Random.value < 0.08f)
            FX.Burst(transform.position + new Vector3(Random.Range(-2.8f, 2.8f), Random.Range(1.5f, 6.5f), 0f),
                new Color(1f, 0.95f, 0.5f), 1, 0.6f, 0.9f, 0.09f);
    }
}

/// <summary>Disparador invisible: al entrar a una zona muestra su nombre en pantalla.</summary>
public class ZoneTrigger : MonoBehaviour, IInteractable
{
    private string zoneName;
    private bool shown;

    public void Init(string name) => zoneName = name;

    public void Interact(Player player)
    {
        if (shown) return;
        shown = true;
        if (Hud.Instance != null) Hud.Instance.ShowZone(zoneName);
    }
}

/// <summary>Disparador invisible a la entrada de la guarida del jefe.</summary>
public class BossArenaTrigger : MonoBehaviour, IInteractable
{
    private BossArena arena;
    public void Init(BossArena bossArena) => arena = bossArena;
    public void Interact(Player player) => arena.Begin();
}

/// <summary>Zona 3: cierra la puerta, bloquea la cámara, despierta al Sapo y revive el Árbol Madre al ganar.</summary>
public class BossArena : MonoBehaviour
{
    private ToadBoss boss;
    private MotherTree tree;
    private GameObject gate;
    private float cameraX;
    private string zoneName;
    private bool started;

    public void Init(ToadBoss b, MotherTree t, GameObject gateObject, float lockCameraX, string name)
    {
        boss = b;
        tree = t;
        gate = gateObject;
        cameraX = lockCameraX;
        zoneName = name;
        gate.SetActive(false);
        boss.Died += OnBossDied;
    }

    public void Begin()
    {
        if (started) return;
        started = true;
        gate.SetActive(true);
        SoundFx.Play(SoundId.Gate);
        FX.Dust(gate.transform.position + Vector3.down * 3f, 14);
        if (CameraFollow.Instance != null) CameraFollow.Instance.LockX(cameraX);
        boss.Activate();
        if (Hud.Instance != null)
        {
            Hud.Instance.ShowZone(zoneName);
            Hud.Instance.TrackBoss(boss);
        }
    }

    private void OnBossDied(Entity e)
    {
        gate.SetActive(false);
        SoundFx.Play(SoundId.Gate);
        tree.Unlock();
        if (CameraFollow.Instance != null) CameraFollow.Instance.Unlock();
    }
}
