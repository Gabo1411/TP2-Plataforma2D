using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Interfaz construida por código: corazones (arriba izquierda), puntaje de gotas, barra del power-up activo,
/// nombre de la zona, barra del jefe y las pantallas de Game Over y Victoria.
/// </summary>
public class Hud : MonoBehaviour
{
    public static Hud Instance { get; private set; }

    private Player player;
    private ToadBoss boss;
    private Image[] hearts;
    private Text scoreText, timeText, titleText, subText, hintText, bossName, zoneText;
    private Image powerBarFill, bossFill, overlay;
    private GameObject powerPanel, bossPanel;
    private float hintTimer = 10f, zoneTimer;
    private bool endShown;

    public static Hud Create(Player p)
    {
        var go = new GameObject("HUD");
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
        bossName.text = b.DisplayName.ToUpper();
        bossPanel.SetActive(true);
    }

    public void ShowZone(string zoneName)
    {
        zoneText.text = zoneName;
        zoneTimer = 3.5f;
        zoneText.gameObject.SetActive(true);
    }

    // ------------------------------------------------------------------
    //  Construcción
    // ------------------------------------------------------------------
    private void Build()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        gameObject.AddComponent<GraphicRaycaster>();
        var root = canvas.transform;

        if (FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        // --- Corazones (arriba izquierda) ---
        var lifePanel = MakePanel(root, "Vida", new Vector2(0, 1), new Vector2(24, -24), new Vector2(66f * player.MaxHealth + 24f, 76));
        hearts = new Image[player.MaxHealth];
        for (int i = 0; i < hearts.Length; i++)
            hearts[i] = MakeImage(lifePanel, "Corazon" + i, SpriteLibrary.Heart, new Vector2(0, 0.5f), new Vector2(18 + i * 66, 0), new Vector2(56, 52));

        // --- Barra del power-up activo ---
        powerPanel = MakePanel(root, "PowerUp", new Vector2(0, 1), new Vector2(24, -112), new Vector2(330, 64)).gameObject;
        var pp = (RectTransform)powerPanel.transform;
        MakeImage(pp, "Icono", SpriteLibrary.Strawberry, new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(44, 48));
        var barBg = MakeImage(pp, "Fondo", null, new Vector2(0, 0.5f), new Vector2(74, 0), new Vector2(240, 26));
        barBg.color = new Color(0f, 0f, 0f, 0.6f);
        powerBarFill = MakeStretch(barBg.transform, "Relleno", new Color(1f, 0.35f, 0.4f));
        MakeText(pp, "Texto", "SUPER SALTO", 20, TextAnchor.MiddleCenter, new Vector2(0, 0.5f), new Vector2(74, 0), new Vector2(240, 26));
        powerPanel.SetActive(false);

        // --- Puntaje: gotas de rocío (arriba derecha) ---
        var scorePanel = MakePanel(root, "Puntaje", new Vector2(1, 1), new Vector2(-24, -24), new Vector2(360, 76));
        MakeImage(scorePanel, "Gota", SpriteLibrary.DewDrop, new Vector2(0, 0.5f), new Vector2(18, 0), new Vector2(38, 52));
        scoreText = MakeText(scorePanel, "Gotas", "0 / 0", 50, TextAnchor.MiddleRight, new Vector2(1, 0.5f), new Vector2(-18, 0), new Vector2(240, 60));
        timeText = MakeText(root, "Tiempo", "0:00", 30, TextAnchor.MiddleRight, new Vector2(1, 1), new Vector2(-30, -108), new Vector2(160, 40));

        // --- Barra del jefe ---
        bossPanel = new GameObject("BarraJefe", typeof(RectTransform));
        bossPanel.transform.SetParent(root, false);
        var bpRt = (RectTransform)bossPanel.transform;
        SetRect(bpRt, new Vector2(0.5f, 0), new Vector2(0, 54), new Vector2(900, 80));
        bossName = MakeText(bpRt, "Nombre", "SAPO CORRUPTO", 34, TextAnchor.MiddleCenter, new Vector2(0.5f, 1), new Vector2(0, -2), new Vector2(600, 40));
        var bg = MakeImage(bpRt, "Fondo", null, new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(880, 30));
        bg.color = new Color(0f, 0f, 0f, 0.65f);
        bossFill = MakeStretch(bg.transform, "Relleno", new Color(0.55f, 0.85f, 0.35f));
        bossPanel.SetActive(false);

        // --- Textos centrales ---
        hintText = MakeText(root, "Controles",
            "A / D o flechas: mover     ESPACIO o W: saltar     ¡Salta sobre los enemigos para vencerlos!",
            30, TextAnchor.MiddleCenter, new Vector2(0.5f, 0), new Vector2(0, 150), new Vector2(1700, 50));
        zoneText = MakeText(root, "Zona", "ZONA 1 · BORDE DEL BOSQUE", 76, TextAnchor.MiddleCenter, new Vector2(0.5f, 1), new Vector2(0, -250), new Vector2(1700, 110));
        zoneText.gameObject.SetActive(false);
        ShowZone("ZONA 1 · BORDE DEL BOSQUE");

        // --- Pantalla final (Perdiste / Victoria) ---
        overlay = MakeImage(root, "Overlay", null, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(4000, 3000));
        overlay.color = new Color(0.03f, 0.08f, 0.06f, 0.78f);
        overlay.raycastTarget = true;
        titleText = MakeText(overlay.transform, "Titulo", "", 120, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0, 170), new Vector2(1700, 170));
        subText = MakeText(overlay.transform, "Detalle", "", 46, TextAnchor.UpperCenter, new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(1400, 200));
        MakeButton(overlay.transform, "REINICIAR NIVEL  (R)", new Vector2(0, -250), new Vector2(560, 100),
            () => { if (GameManager.Instance != null) GameManager.Instance.Restart(); });
        overlay.gameObject.SetActive(false);
    }

    // ------------------------------------------------------------------
    //  Actualización
    // ------------------------------------------------------------------
    private void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || player == null) return;

        for (int i = 0; i < hearts.Length; i++)
            hearts[i].sprite = i < player.CurrentHealth ? SpriteLibrary.Heart : SpriteLibrary.HeartEmpty;

        scoreText.text = gm.Score + " / " + gm.TotalDrops;
        int secs = Mathf.FloorToInt(gm.ElapsedTime);
        timeText.text = (secs / 60) + ":" + (secs % 60).ToString("00");

        bool power = player.SuperJumpActive;
        powerPanel.SetActive(power);
        if (power)
        {
            var rt = (RectTransform)powerBarFill.transform;
            rt.anchorMax = new Vector2(Mathf.Clamp01(player.SuperJumpTimeLeft / Player.SuperJumpDuration), 1);
        }

        if (boss != null && bossPanel.activeSelf)
        {
            float ratio = Mathf.Clamp01(boss.CurrentHealth / (float)boss.MaxHealth);
            ((RectTransform)bossFill.transform).anchorMax = new Vector2(ratio, 1);
        }

        if (hintTimer > 0f)
        {
            hintTimer -= Time.deltaTime;
            hintText.color = new Color(1, 1, 1, Mathf.Clamp01(hintTimer));
            if (hintTimer <= 0f) hintText.gameObject.SetActive(false);
        }
        if (zoneTimer > 0f)
        {
            zoneTimer -= Time.deltaTime;
            zoneText.color = new Color(1, 0.97f, 0.7f, Mathf.Clamp01(zoneTimer));
            if (zoneTimer <= 0f) zoneText.gameObject.SetActive(false);
        }

        if (!endShown && gm.State != GameState.Playing) ShowEnd(gm);

        if (endShown && gm.State == GameState.Lost)
        {
            int secsLeft = Mathf.CeilToInt(gm.AutoRestartIn);
            subText.text = "Gotas recolectadas: " + gm.Score + "     Tiempo: " + TimeText(gm.ElapsedTime) +
                           "\nEl nivel se reinicia en " + secsLeft + "...";
        }
    }

    private static string TimeText(float seconds)
    {
        int s = Mathf.FloorToInt(seconds);
        return (s / 60) + ":" + (s % 60).ToString("00");
    }

    private void ShowEnd(GameManager gm)
    {
        endShown = true;
        overlay.gameObject.SetActive(true);
        int secs = Mathf.FloorToInt(gm.ElapsedTime);
        string time = (secs / 60) + ":" + (secs % 60).ToString("00");

        if (gm.State == GameState.Won)
        {
            titleText.text = "¡LLEGASTE AL ÁRBOL MADRE!";
            titleText.fontSize = 96;
            titleText.color = new Color(0.7f, 1f, 0.6f);
            subText.text = "¡Felicitaciones! El Slime por fin volvió a casa.\n" +
                           "Puntaje final: " + gm.Score + " gotas de " + gm.TotalDrops + "     Tiempo: " + time;
        }
        else
        {
            titleText.text = "PERDISTE";
            titleText.fontSize = 120;
            titleText.color = new Color(1f, 0.45f, 0.45f);
            subText.text = "Gotas recolectadas: " + gm.Score + "     Tiempo: " + time;
        }
    }

    // ------------------------------------------------------------------
    //  Helpers de UI
    // ------------------------------------------------------------------
    private static void SetRect(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    private static RectTransform MakePanel(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var img = MakeImage(parent, name, null, anchor, pos, size);
        img.color = new Color(0.04f, 0.1f, 0.08f, 0.55f);
        return (RectTransform)img.transform;
    }

    private static Image MakeImage(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;
        SetRect((RectTransform)go.transform, anchor, pos, size);
        return img;
    }

    private static Image MakeStretch(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        var rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(0, 0); rt.anchorMax = new Vector2(1, 1);
        rt.offsetMin = new Vector2(4, 4); rt.offsetMax = new Vector2(-4, -4);
        return img;
    }

    private static Text MakeText(Transform parent, string name, string content, int size, TextAnchor align,
                                 Vector2 anchor, Vector2 pos, Vector2 boxSize)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<Text>();
        t.font = FX.UiFont;
        t.text = content;
        t.fontSize = size;
        t.fontStyle = FontStyle.Bold;
        t.alignment = align;
        t.color = Color.white;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        var o = go.AddComponent<Outline>();
        o.effectColor = new Color(0.04f, 0.14f, 0.1f, 1f);
        o.effectDistance = new Vector2(3, -3);
        SetRect((RectTransform)go.transform, anchor, pos, boxSize);
        return t;
    }

    private static void MakeButton(Transform parent, string label, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject("Boton", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = new Color(0.25f, 0.65f, 0.35f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(onClick);
        SetRect((RectTransform)go.transform, new Vector2(0.5f, 0.5f), pos, size);
        MakeText(go.transform, "Texto", label, 42, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, size);
    }
}
