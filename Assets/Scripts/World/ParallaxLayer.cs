using UnityEngine;

/// <summary>Capa de fondo con parallax infinito (el sprite se repite en horizontal).</summary>
[DefaultExecutionOrder(200)]
public class ParallaxLayer : MonoBehaviour
{
    private Transform cam;
    private float factor, tileWidth, yFollow, baseY;

    /// <param name="factor">0 = fijo en pantalla (muy lejano), 1 = se mueve con el mundo.</param>
    public static ParallaxLayer Create(Transform camera, Sprite sprite, float factor, float yFollow, float baseY, int order, string name, float scale = 1f)
    {
        var go = new GameObject(name);
        go.transform.localScale = new Vector3(scale, scale, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        float tile = sprite.rect.width / sprite.pixelsPerUnit;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.tileMode = SpriteTileMode.Continuous;
        sr.size = new Vector2(tile * 3f, sprite.rect.height / sprite.pixelsPerUnit);

        var layer = go.AddComponent<ParallaxLayer>();
        layer.cam = camera;
        layer.factor = factor;
        layer.tileWidth = tile * scale;
        layer.yFollow = yFollow;
        layer.baseY = baseY;
        return layer;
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
