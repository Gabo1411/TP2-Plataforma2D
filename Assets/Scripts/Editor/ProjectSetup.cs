using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Utilidades del editor: crea la escena jugable (cámara + GameBootstrap) y configura el proyecto.
/// Menú: TP2 > Crear escena del juego.
/// Si la escena no existe, se crea sola al abrir el proyecto.
/// </summary>
public static class ProjectSetup
{
    public const string ScenePath = "Assets/Scenes/Nivel1.unity";

    [InitializeOnLoadMethod]
    private static void AutoCreate()
    {
        EditorApplication.delayCall += () =>
        {
            if (!File.Exists(ScenePath) && !EditorApplication.isPlayingOrWillChangePlaymode) CreateScene();
        };
    }

    [MenuItem("TP2/Crear escena del juego")]
    public static void CreateScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        camGo.AddComponent<AudioListener>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.55f, 0.78f, 0.96f);
        camGo.transform.position = new Vector3(2f, 3f, -10f);

        new GameObject("GameBootstrap").AddComponent<GameBootstrap>();

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

        PlayerSettings.productName = "Travesía del Slime";
        PlayerSettings.companyName = "TP2";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        AssetDatabase.SaveAssets();
        Debug.Log("[TP2] Escena creada en " + ScenePath);
    }
}
