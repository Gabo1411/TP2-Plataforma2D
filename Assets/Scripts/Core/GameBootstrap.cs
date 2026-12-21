using UnityEngine;

/// <summary>
/// Punto de entrada del juego. La escena solo contiene una cámara y este componente:
/// todo lo demás (nivel, enemigos, interfaz, sonido) se genera por código al iniciar.
/// </summary>
[DefaultExecutionOrder(-1000)]
public class GameBootstrap : MonoBehaviour
{
    /// <summary>Con este tamaño se ven 360 pixeles de arte de alto: a 720p o 1080p quedan nítidos.</summary>
    public const float CameraSize = 5.625f;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        Physics2D.queriesHitTriggers = false;

        var cam = Camera.main;
        if (cam == null)
        {
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }
        cam.orthographic = true;
        cam.orthographicSize = CameraSize;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.08f, 0.09f, 0.18f);
        cam.transform.position = new Vector3(0f, CameraFollow.GroundViewY, -10f);

        new GameObject("GameManager").AddComponent<GameManager>();

        var player = LevelBuilder.Build(cam);
        var hud = Hud.Create(player);
        Screens.Create(hud);
    }
}
