using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Interfaz durante la partida: corazones (arriba izquierda), puntaje de gotas, barra del power-up activo,
/// nombre de la zona y barra del jefe.
/// </summary>
public class Hud : MonoBehaviour
{
    public static Hud Instance { get; private set; }

    private Player player;
    private ToadBoss boss;
    private Image[] hearts;
    private PixelText scoreText, timeText, zoneText;
    private Image powerFill, bossFill, dropIcon;
    private GameObject content, powerPanel, bossPanel;
    private CanvasGroup zoneGroup;
    private float zoneTimer, scorePop, heartShake;
    private int lastHealth, lastScore;
    private string pendingZone;

    private const float PowerWidth = 86f, BossWidth = 300f;

    public static Hud Create(Player p)
    {
        UiKit.CreateCanvas("HUD", 100, out var go);
        var hud = go.AddComponent<Hud>();
        hud.player = p;
        hud.Build();
        return hud;
    }

    private void Awake() => Instance = this;
    private void OnDestroy() { if (Instance == this) Instance = null; }

    public void TrackBoss(ToadBoss b)
    {
        boss = b;
        bossPanel.SetActive(true);
    }

    public void ShowZone(string zoneName)
    {
        // En el menú se guarda para mostrarlo al empezar a jugar.
        if (!GameManager.IsPlaying) { pendingZone = zoneName; return; }
        zoneText.Text = zoneName;
        zoneTimer = 3.5f;
    }

    private void Build()
    {
        var root = new GameObject("Contenido", typeof(RectTransform));
        root.transform.SetParent(transform, false);
        var rt = (RectTransform)root.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        content = root;

        var topLeft = new Vector2(0, 1);
        var topRight = new Vector2(1, 1);
        var top = new Vector2(0.5f, 1);
        var bottom = new Vector2(0.5f, 0);

        // Corazones
        UiKit.Panel(rt, "Vida", topLeft, new Vector2(8, -8), new Vector2(22 * player.MaxHealth + 10, 28));
        hearts = new Image[player.MaxHealth];
        for (int i = 0; i < hearts.Length; i++)
            hearts[i] = UiKit.Icon(rt, SpriteLibrary.Heart, topLeft, new Vector2(14 + i * 22, -13));
        lastHealth = player.CurrentHealth;

        // Barra del power-up
        powerPanel = UiKit.Panel(rt, "PowerUp", topLeft, new Vector2(8, -40), new Vector2(PowerWidth + 30, 22)).gameObject;
        UiKit.Icon(powerPanel.transform, SpriteLibrary.Strawberry, new Vector2(0, 0.5f), new Vector2(3, 0), 0.5f);
        var barBg = UiKit.Image(powerPanel.transform, "Fondo", null, new Vector2(0, 0.5f), new Vector2(23, 0), new Vector2(PowerWidth, 8));
        barBg.color = new Color(0f, 0f, 0f, 0.55f);
        powerFill = UiKit.Image(barBg.transform, "Relleno", null, new Vector2(0, 0.5f), Vector2.zero, new Vector2(PowerWidth, 8));
        powerFill.color = new Color(1f, 0.38f, 0.45f);
        powerPanel.SetActive(false);

        // Puntaje
        UiKit.Panel(rt, "Puntaje", topRight, new Vector2(-8, -8), new Vector2(116, 28));
        dropIcon = UiKit.Icon(rt, SpriteLibrary.DewDrop[0], topRight, new Vector2(-100, -10));
        scoreText = UiKit.Text(rt, "0/0", topRight, new Vector2(-14, -10), 2);
        timeText = UiKit.Text(rt, "0:00", topRight, new Vector2(-12, -38), 1, UiKit.Muted);

        // Nombre de la zona
        var zone = new GameObject("Zona", typeof(RectTransform));
        zone.transform.SetParent(rt, false);
        var zrt = (RectTransform)zone.transform;
        zrt.anchorMin = zrt.anchorMax = zrt.pivot = top;
        zrt.anchoredPosition = new Vector2(0, -68);
        zrt.sizeDelta = new Vector2(400, 30);
        zoneGroup = zone.AddComponent<CanvasGroup>();
        zoneText = UiKit.Text(zrt, "", new Vector2(0.5f, 0.5f), Vector2.zero, 2, UiKit.Cream);
        zoneGroup.alpha = 0f;

        // Barra del jefe
        bossPanel = new GameObject("BarraJefe", typeof(RectTransform));
        bossPanel.transform.SetParent(rt, false);
        var brt = (RectTransform)bossPanel.transform;
        brt.anchorMin = brt.anchorMax = brt.pivot = bottom;
        brt.anchoredPosition = new Vector2(0, 10);
        brt.sizeDelta = new Vector2(BossWidth + 10, 34);
        UiKit.Text(brt, "SAPO CORRUPTO", new Vector2(0.5f, 1), Vector2.zero, 1, new Color(0.92f, 0.72f, 1f));
        UiKit.Panel(brt, "Marco", bottom, Vector2.zero, new Vector2(BossWidth + 8, 18));
        bossFill = UiKit.Image(brt, "Relleno", null, new Vector2(0, 0), new Vector2(5, 5), new Vector2(BossWidth, 8));
        bossFill.color = new Color(0.72f, 0.36f, 0.92f);
        // tres marcas: un tramo por cada golpe
        for (int i = 1; i < 3; i++)
            UiKit.Image(brt, "Marca", null, new Vector2(0, 0), new Vector2(5 + BossWidth * i / 3f, 5), new Vector2(2, 8)).color = new Color(0.1f, 0.06f, 0.18f);
        bossPanel.SetActive(false);
    }

    private void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || player == null) return;

        content.SetActive(gm.State != GameState.Menu);
        if (gm.State == GameState.Menu) return;

        if (pendingZone != null && gm.State == GameState.Playing)
        {
            ShowZone(pendingZone);
            pendingZone = null;
        }

        float dt = Time.deltaTime;
        if (player.CurrentHealth < lastHealth) heartShake = 0.4f;
        lastHealth = player.CurrentHealth;
        heartShake -= dt;
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].sprite = i < player.CurrentHealth ? SpriteLibrary.Heart : SpriteLibrary.HeartEmpty;
            float jitter = heartShake > 0f ? Mathf.Round(Mathf.Sin(Time.time * 60f + i) * 2f) : 0f;
            hearts[i].rectTransform.anchoredPosition = new Vector2(14 + i * 22 + jitter, -13);
        }

        if (gm.Score != lastScore) { lastScore = gm.Score; scorePop = 0.15f; }
        scorePop -= dt;
        scoreText.Text = gm.Score + "/" + gm.TotalDrops;
        scoreText.Color = scorePop > 0f ? new Color(0.6f, 0.92f, 1f) : Color.white;
        dropIcon.rectTransform.anchoredPosition = new Vector2(-100, -10 + (scorePop > 0f ? 2 : 0));
        timeText.Text = TimeText(gm.ElapsedTime);

        bool power = player.SuperJumpActive && !player.IsDead;
        powerPanel.SetActive(power);
        if (power)
            powerFill.rectTransform.sizeDelta = new Vector2(Mathf.Round(PowerWidth * Mathf.Clamp01(player.SuperJumpTimeLeft / Player.SuperJumpDuration)), 8);

        if (bossPanel.activeSelf)
        {
            if (boss == null || !boss.IsAlive) bossPanel.SetActive(false);
            else bossFill.rectTransform.sizeDelta = new Vector2(Mathf.Round(BossWidth * boss.CurrentHealth / boss.MaxHealth), 8);
        }

        zoneTimer -= dt;
        zoneGroup.alpha = Mathf.Clamp01(Mathf.Min(zoneTimer, (3.5f - zoneTimer) * 3f));
    }

    public static string TimeText(float seconds)
    {
        int s = Mathf.FloorToInt(seconds);
        return (s / 60) + ":" + (s % 60).ToString("00");
    }
}
