using UnityEngine;

/// <summary>Capa de fondo con parallax infinito (el sprite se repite en horizontal).</summary>
[DefaultExecutionOrder(200)]
public class ParallaxLayer : MonoBehaviour
{
    private Transform cam;
    private SpriteRenderer sr;
    private float factor, tileWidth, yFollow, baseY;

    /// <param name="factor">0 = fijo en pantalla (muy lejano), 1 = se mueve con el mundo.</param>
    /// <param name="yFollow">Cuánto acompaña a la cámara en vertical (1 = fijo en pantalla).</param>
    /// <param name="bottomAtStart">Altura en el mundo del borde inferior con la cámara en su posición habitual.</param>
    public static ParallaxLayer Create(Transform parent, Transform camera, Sprite sprite, float factor, float yFollow, float bottomAtStart, int order)
    {
        var go = new GameObject(sprite.name);
        go.transform.SetParent(parent);
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = order;
        float tile = sprite.rect.width / sprite.pixelsPerUnit;
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.tileMode = SpriteTileMode.Continuous;
        renderer.size = new Vector2(tile * 3f, sprite.rect.height / sprite.pixelsPerUnit);

        var layer = go.AddComponent<ParallaxLayer>();
        layer.cam = camera;
        layer.sr = renderer;
        layer.factor = factor;
        layer.tileWidth = tile;
        layer.yFollow = yFollow;
        layer.baseY = bottomAtStart - CameraFollow.GroundViewY * yFollow;
        return layer;
    }

    public void SetAlpha(float alpha)
    {
        sr.enabled = alpha > 0.001f;
        sr.color = new Color(1f, 1f, 1f, alpha);
    }

    private void LateUpdate()
    {
        if (cam == null) return;
        float camX = cam.position.x;
        float x = camX - Mathf.Repeat(camX * factor, tileWidth);
        float y = baseY + cam.position.y * yFollow;
        transform.position = new Vector3(x, y, 0f);
    }
}
