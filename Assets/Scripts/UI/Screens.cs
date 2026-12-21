using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Botón de menú que avisa cuando el mouse pasa por encima.</summary>
public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public Action Hovered;
    public Action Clicked;
    public void OnPointerEnter(PointerEventData eventData) => Hovered?.Invoke();
    public void OnPointerClick(PointerEventData eventData) => Clicked?.Invoke();
}

/// <summary>Lista vertical de botones que se maneja con teclado (flechas + Enter) o con el mouse.</summary>
public class Menu
{
    private readonly List<Image> panels = new List<Image>();
    private readonly List<PixelText> labels = new List<PixelText>();
    private readonly List<Action> actions = new List<Action>();
    private int selected;

    public void Add(Transform parent, string label, float y, Action action)
    {
        int index = actions.Count;
        var panel = UiKit.Panel(parent, label, new Vector2(0.5f, 0.5f), new Vector2(0, y), new Vector2(176, 24));
        panel.raycastTarget = true;
        var button = panel.gameObject.AddComponent<MenuButton>();
        button.Hovered = () => selected = index;
        button.Clicked = () => { SoundFx.Play(SoundId.Select); action(); };
        panels.Add(panel);
        labels.Add(UiKit.Text(panel.transform, label, new Vector2(0.5f, 0.5f), Vector2.zero));
        actions.Add(action);
    }

    public void Reset() => selected = 0;

    public void Tick()
    {
        if (GameInput.UpPressed) Move(-1);
        if (GameInput.DownPressed) Move(1);
        for (int i = 0; i < panels.Count; i++)
        {
            bool on = i == selected;
            panels[i].color = on ? new Color(1.5f, 1.5f, 1.2f, 1f) : new Color(0.85f, 0.85f, 0.9f, 0.92f);
            labels[i].Color = on ? UiKit.Leaf : UiKit.Muted;
        }
        if (GameInput.ConfirmPressed && actions.Count > 0)
        {
            SoundFx.Play(SoundId.Select);
            actions[selected]();
        }
    }

    private void Move(int step)
    {
        selected = (selected + step + actions.Count) % actions.Count;
        SoundFx.Play(SoundId.Select, 0.6f);
    }
}

/// <summary>
/// Pantallas completas: título, controles, historia, pausa, "Perdiste" y victoria.
/// </summary>
public class Screens : MonoBehaviour
{
    private enum Page { None, Title, Controls, Story, Pause, Lost, Won }

    private static readonly string[] Story =
    {
        "UN PEQUEÑO SLIME VERDE SE PERDIÓ\nEN LO PROFUNDO DE UN BOSQUE CORRUPTO.",
        "LAS CRIATURAS DEL BOSQUE SE VOLVIERON AGRESIVAS,\nLIDERADAS POR UN SAPO GIGANTE.",
        "PARA VOLVER A SU HOGAR\nDEBE ENCONTRAR EL ÁRBOL MADRE.",
    };

    private static readonly Vector2 Mid = new Vector2(0.5f, 0.5f);

    private Hud hud;
    private Page page = Page.None;
    private RectTransform root;
    private GameObject current;
    private UnityEngine.UI.Image titleSlime;
    private Menu menu;
    private Image fade;
    private float fadeAlpha = 1f, pageTime, endTimer;
    private int storyIndex;
    private CanvasGroup storyText;
    private Image storyArt;

    public static void Create(Hud hud)
    {
        UiKit.CreateCanvas("Pantallas", 110, out var go);
        var s = go.AddComponent<Screens>();
        s.hud = hud;
        s.root = (RectTransform)go.transform;
        s.fade = UiKit.Fill(s.root, "Fundido", Color.black);
        if (GameManager.Instance.State == GameState.Menu) s.Show(Page.Title);
    }

    private void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        fadeAlpha = Mathf.MoveTowards(fadeAlpha, 0f, Time.unscaledDeltaTime * 2f);
        fade.color = new Color(0.02f, 0.02f, 0.06f, fadeAlpha);
        fade.enabled = fadeAlpha > 0f;
        fade.transform.SetAsLastSibling();
        pageTime += Time.unscaledDeltaTime;

        switch (page)
        {
            case Page.None:
                if (gm.State == GameState.Playing && GameInput.PausePressed)
                {
                    gm.Pause();
                    Show(Page.Pause);
                }
                else if (gm.State == GameState.Lost || gm.State == GameState.Won)
                {
                    // Un momento para ver la animación antes de tapar la pantalla.
                    endTimer += Time.unscaledDeltaTime;
                    float wait = gm.State == GameState.Won ? 2.2f : 1.3f;
                    if (endTimer >= wait) Show(gm.State == GameState.Won ? Page.Won : Page.Lost);
                }
                break;

            case Page.Title:
                // el Slime de la portada respira y parpadea
                float idle = Time.unscaledTime;
                titleSlime.sprite = SpriteLibrary.SlimeGreen[Mathf.Repeat(idle, 3.2f) > 3.05f
                    ? SpriteLibrary.SlimeBlink : new[] { 0, 1, 2, 1 }[(int)(idle * 4f) % 4]];
                menu.Tick();
                break;

            case Page.Controls:
                if (pageTime > 0.15f && (GameInput.ConfirmPressed || GameInput.BackPressed)) Show(Page.Title);
                break;

            case Page.Story:
                UpdateStory(gm);
                break;

            case Page.Pause:
                if (pageTime > 0.1f && GameInput.PausePressed) Resume();
                else menu.Tick();
                break;

            case Page.Lost:
            case Page.Won:
                if (GameInput.RestartPressed) gm.Restart();
                else if (pageTime > 0.4f) menu.Tick();
                break;
        }
    }

    private void Resume()
    {
        Show(Page.None);
        GameManager.Instance.Resume();
    }

    private void Show(Page next)
    {
        if (current != null) Destroy(current);
        current = null;
        page = next;
        pageTime = 0f;

        // en la portada se dibuja un Slime grande; el del nivel quedaría tapado por los botones
        if (Player.Instance != null)
            foreach (var visual in Player.Instance.GetComponentsInChildren<SpriteRenderer>()) visual.enabled = next != Page.Title;

        if (next == Page.None) return;

        current = new GameObject(next.ToString(), typeof(RectTransform));
        var rt = (RectTransform)current.transform;
        rt.SetParent(root, false);
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        menu = new Menu();

        switch (next)
        {
            case Page.Title: BuildTitle(rt); break;
            case Page.Controls: BuildControls(rt); break;
            case Page.Story: BuildStory(rt); break;
            case Page.Pause: BuildPause(rt); break;
            default: BuildEnd(rt, next == Page.Won); break;
        }
    }

    private void BuildTitle(RectTransform rt)
    {
        UiKit.Fill(rt, "Velo", new Color(0.03f, 0.05f, 0.14f, 0.35f));
        var top = new Vector2(0.5f, 1);
        UiKit.Text(rt, "TRAVESÍA", top, new Vector2(0, -26), 5, UiKit.Leaf);
        UiKit.Text(rt, "DEL SLIME", top, new Vector2(0, -80), 5, UiKit.Cream);
        UiKit.Text(rt, "UN BOSQUE CORRUPTO. UN CAMINO A CASA.", top, new Vector2(0, -144), 1, UiKit.Cream);

        titleSlime = UiKit.Icon(rt, SpriteLibrary.SlimeGreen[0], Mid, new Vector2(0, 8), 2f);

        menu.Add(rt, "JUGAR", -54, () => { storyIndex = 0; Show(Page.Story); });
        menu.Add(rt, "CONTROLES", -82, () => Show(Page.Controls));
        menu.Add(rt, "SALIR", -110, Quit);

        UiKit.Text(rt, "FLECHAS PARA ELEGIR · ENTER PARA ACEPTAR", new Vector2(0.5f, 0), new Vector2(0, 8), 1, UiKit.Muted);
    }

    private static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void BuildControls(RectTransform rt)
    {
        UiKit.Fill(rt, "Velo", new Color(0.03f, 0.05f, 0.14f, 0.8f));
        UiKit.Text(rt, "CONTROLES", Mid, new Vector2(0, 112), 3, UiKit.Cream);
        UiKit.Panel(rt, "Panel", Mid, new Vector2(0, -4), new Vector2(360, 150));
        string[,] rows =
        {
            { "A / D  O  FLECHAS", "MOVERSE" },
            { "ESPACIO / W / ARRIBA", "SALTAR" },
            { "SALTAR SOBRE ENEMIGOS", "VENCERLOS" },
            { "ESC / P", "PAUSA" },
            { "R", "REINICIAR AL TERMINAR" },
        };
        for (int i = 0; i < rows.GetLength(0); i++)
        {
            UiKit.Text(rt, rows[i, 0], Mid, new Vector2(-82, 46 - i * 24), 1, UiKit.Leaf);
            UiKit.Text(rt, rows[i, 1], Mid, new Vector2(96, 46 - i * 24));
        }
        UiKit.Text(rt, "ENTER PARA VOLVER", Mid, new Vector2(0, -112), 1, UiKit.Muted);
    }

    private void BuildStory(RectTransform rt)
    {
        UiKit.Fill(rt, "Fondo", new Color(0.05f, 0.05f, 0.13f, 0.96f));

        Sprite art = storyIndex == 0 ? SpriteLibrary.SlimeGreen[0] : storyIndex == 1 ? SpriteLibrary.Toad[0] : SpriteLibrary.MotherTree[1];
        float scale = storyIndex == 0 ? 3f : storyIndex == 1 ? 1.5f : 0.75f;
        var glow = UiKit.Image(rt, "Halo", SpriteLibrary.Glow, Mid, new Vector2(0, 46), new Vector2(230, 230));
        glow.color = storyIndex == 1 ? new Color(0.7f, 0.3f, 1f, 0.9f) : new Color(0.6f, 1f, 0.5f, 0.8f);
        storyArt = UiKit.Icon(rt, art, Mid, new Vector2(0, 46), scale);

        var holder = new GameObject("Relato", typeof(RectTransform), typeof(CanvasGroup));
        var hrt = (RectTransform)holder.transform;
        hrt.SetParent(rt, false);
        hrt.anchoredPosition = new Vector2(0, -88);
        storyText = holder.GetComponent<CanvasGroup>();
        storyText.alpha = 0f;
        UiKit.Text(hrt, Story[storyIndex], Mid, Vector2.zero, 1, UiKit.Cream);

        UiKit.Text(rt, "ENTER: SEGUIR      ESC: SALTAR", new Vector2(0.5f, 0), new Vector2(0, 10), 1, UiKit.Muted);
    }

    private void UpdateStory(GameManager gm)
    {
        storyText.alpha = Mathf.Clamp01(pageTime * 1.8f);
        storyArt.rectTransform.anchoredPosition = new Vector2(0, 46 + Mathf.Round(Mathf.Sin(Time.unscaledTime * 2.4f) * 3f));
        if (pageTime < 0.2f) return;

        bool skip = GameInput.BackPressed;
        bool next = GameInput.ConfirmPressed || Input.GetMouseButtonDown(0);
        if (!skip && !next) return;

        SoundFx.Play(SoundId.Select);
        if (!skip && storyIndex < Story.Length - 1)
        {
            storyIndex++;
            Show(Page.Story);
            return;
        }
        fadeAlpha = 1f;
        Show(Page.None);
        gm.StartGame();
    }

    private void BuildPause(RectTransform rt)
    {
        UiKit.Fill(rt, "Velo", new Color(0.03f, 0.05f, 0.14f, 0.65f));
        UiKit.Text(rt, "PAUSA", Mid, new Vector2(0, 66), 4, UiKit.Cream);
        menu.Add(rt, "CONTINUAR", 8, Resume);
        menu.Add(rt, "REINICIAR NIVEL", -20, () => GameManager.Instance.Restart());
        menu.Add(rt, "MENÚ PRINCIPAL", -48, () => GameManager.Instance.ToMenu());
    }

    private void BuildEnd(RectTransform rt, bool won)
    {
        var gm = GameManager.Instance;
        UiKit.Fill(rt, "Velo", won ? new Color(0.04f, 0.16f, 0.12f, 0.72f) : new Color(0.14f, 0.03f, 0.1f, 0.78f));

        if (won)
        {
            UiKit.Text(rt, "¡VOLVISTE A CASA!", Mid, new Vector2(0, 108), 4, UiKit.Leaf);
            UiKit.Text(rt, "¡FELICITACIONES! LLEGASTE AL ÁRBOL MADRE.", Mid, new Vector2(0, 74), 1, UiKit.Cream);
        }
        else
        {
            UiKit.Text(rt, "PERDISTE", Mid, new Vector2(0, 104), 6, new Color(1f, 0.45f, 0.5f));
            UiKit.Text(rt, "EL BOSQUE TODAVÍA TE ESPERA.", Mid, new Vector2(0, 66), 1, UiKit.Cream);
        }

        UiKit.Panel(rt, "Resumen", Mid, new Vector2(0, 28), new Vector2(250, 46));
        UiKit.Icon(rt, SpriteLibrary.DewDrop[0], Mid, new Vector2(-96, 28));
        UiKit.Text(rt, "PUNTAJE  " + gm.Score + " / " + gm.TotalDrops, Mid, new Vector2(10, 36));
        UiKit.Text(rt, "TIEMPO  " + Hud.TimeText(gm.ElapsedTime), Mid, new Vector2(10, 20), 1, UiKit.Muted);

        menu.Add(rt, won ? "JUGAR DE NUEVO" : "REINICIAR NIVEL", -30, () => GameManager.Instance.Restart());
        menu.Add(rt, "MENÚ PRINCIPAL", -58, () => GameManager.Instance.ToMenu());
    }
}
