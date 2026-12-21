using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Escala la interfaz por números enteros para que el pixel-art se vea nítido.
/// Una unidad del Canvas equivale a un pixel de arte (pantalla base de 640x360).
/// </summary>
public class PixelScaler : MonoBehaviour
{
    private CanvasScaler scaler;

    private void Awake()
    {
        scaler = GetComponent<CanvasScaler>();
        Apply();
    }

    private void Update() => Apply();

    private void Apply()
    {
        float factor = Mathf.Max(1, Mathf.FloorToInt(Mathf.Min(Screen.width / 640f, Screen.height / 360f) + 0.02f));
        if (!Mathf.Approximately(scaler.scaleFactor, factor)) scaler.scaleFactor = factor;
    }
}

/// <summary>Imagen de la interfaz que muestra un texto con la fuente pixel.</summary>
public class PixelText : MonoBehaviour
{
    private Image image;
    private string current;
    private int scale = 1;

    public void Init(Image target, int pixelScale)
    {
        image = target;
        scale = pixelScale;
    }

    public RectTransform Rect => (RectTransform)transform;

    public Color Color
    {
        get => image.color;
        set => image.color = value;
    }

    public string Text
    {
        set
        {
            if (value == current) return;
            current = value;
            image.enabled = !string.IsNullOrEmpty(value);
            if (!image.enabled) return;
            image.sprite = PixelFont.Render(value);
            Rect.sizeDelta = image.sprite.rect.size * scale;
        }
    }
}

/// <summary>Funciones para armar la interfaz por código.</summary>
public static class UiKit
{
    public static readonly Color Cream = new Color(1f, 0.95f, 0.78f);
    public static readonly Color Leaf = new Color(0.68f, 1f, 0.55f);
    public static readonly Color Muted = new Color(0.72f, 0.76f, 0.9f);

    public static RectTransform CreateCanvas(string name, int order, out GameObject canvasObject)
    {
        canvasObject = new GameObject(name);
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;
        canvas.pixelPerfect = true;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        scaler.referencePixelsPerUnit = 32f;
        canvasObject.AddComponent<PixelScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();
        if (Object.FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        return (RectTransform)canvas.transform;
    }

    private static RectTransform Node(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    public static Image Image(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var rt = Node(parent, name, anchor, pos, size);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        return img;
    }

    /// <summary>Imagen a su tamaño en pixeles (multiplicado por un entero).</summary>
    public static Image Icon(Transform parent, Sprite sprite, Vector2 anchor, Vector2 pos, float scale = 1f) =>
        Image(parent, sprite.name, sprite, anchor, pos, sprite.rect.size * scale);

    public static Image Panel(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var img = Image(parent, name, SpriteLibrary.Bubble, anchor, pos, size);
        img.type = UnityEngine.UI.Image.Type.Sliced;
        return img;
    }

    /// <summary>Rectángulo de color que ocupa toda la pantalla.</summary>
    public static Image Fill(Transform parent, string name, Color color)
    {
        var img = Image(parent, name, null, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        var rt = (RectTransform)img.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        img.color = color;
        return img;
    }

    public static PixelText Text(Transform parent, string content, Vector2 anchor, Vector2 pos, int scale = 1, Color? color = null)
    {
        var img = Image(parent, "Texto", null, anchor, pos, Vector2.zero);
        var text = img.gameObject.AddComponent<PixelText>();
        text.Init(img, scale);
        img.color = color ?? Color.white;
        text.Text = content;
        return text;
    }
}
