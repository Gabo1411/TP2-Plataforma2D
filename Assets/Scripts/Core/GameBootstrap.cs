using UnityEngine;

/// <summary>
/// Punto de entrada del juego. La escena solo contiene una cámara y este componente:
/// todo lo demás (nivel, enemigos, interfaz, sonido) se genera por código al iniciar.
/// </summary>
[DefaultExecutionOrder(-1000)]
public class GameBootstrap : MonoBehaviour
{
    private void Awake()
    {
        Application.targetFrameRate = 60;
        Physics2D.queriesHitTriggers = false;
        Time.timeScale = 1f;

        var cam = Camera.main;
        if (cam == null)
        {
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.55f, 0.78f, 0.96f);
        cam.transform.position = new Vector3(2f, 3f, -10f);

        new GameObject("GameManager").AddComponent<GameManager>();

        var player = LevelBuilder.Build(cam);
        Hud.Create(player);
    }
}
