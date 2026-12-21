using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Menu, Playing, Paused, Won, Lost }

/// <summary>
/// Estado global de la partida: menú, pausa, puntaje (gotas de rocío), tiempo y fin del nivel.
/// Singleton sencillo (una instancia por escena).
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static bool IsPlaying => Instance != null && Instance.State == GameState.Playing;

    /// <summary>Los enemigos se mueven mientras se juega y también de fondo en el menú.</summary>
    public static bool WorldActive => Instance != null && (Instance.State == GameState.Playing || Instance.State == GameState.Menu);

    // Al reiniciar el nivel se vuelve directo al juego, sin pasar por el menú.
    private static bool skipMenu;

    /// <summary>El puntaje es la cantidad de gotas de rocío recolectadas.</summary>
    public int Score { get; private set; }
    public int TotalDrops { get; set; }
    public float ElapsedTime { get; private set; }
    public GameState State { get; private set; }

    /// <summary>Verdadero un instante después de empezar, para que el Enter del menú no haga saltar.</summary>
    public bool AcceptsInput => State == GameState.Playing && Time.unscaledTime - playingSince > 0.15f;

    public event Action<int> ScoreChanged;
    public event Action<GameState> StateChanged;

    private float playingSince;
    private bool hitStopping;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
        skipMenu = false;
    }

    private void Awake()
    {
        Instance = this;
        State = skipMenu ? GameState.Playing : GameState.Menu;
        playingSince = Time.unscaledTime;
        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (State == GameState.Playing) ElapsedTime += Time.deltaTime;
    }

    public void AddDrop()
    {
        Score++;
        ScoreChanged?.Invoke(Score);
    }

    public void StartGame()
    {
        if (State != GameState.Menu) return;
        playingSince = Time.unscaledTime;
        SetState(GameState.Playing);
    }

    public void Pause()
    {
        if (State != GameState.Playing) return;
        SetState(GameState.Paused);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (State != GameState.Paused) return;
        Time.timeScale = 1f;
        playingSince = Time.unscaledTime;
        SetState(GameState.Playing);
    }

    public void Win()
    {
        if (State != GameState.Playing) return;
        SetState(GameState.Won);
        SoundFx.Play(SoundId.Win);
    }

    public void Lose()
    {
        if (State != GameState.Playing) return;
        SetState(GameState.Lost);
        SoundFx.Play(SoundId.Lose);
    }

    /// <summary>Congela la acción una fracción de segundo para que los golpes se sientan.</summary>
    public void HitStop(float seconds)
    {
        if (!hitStopping && State == GameState.Playing) StartCoroutine(HitStopRoutine(seconds));
    }

    private IEnumerator HitStopRoutine(float seconds)
    {
        hitStopping = true;
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(seconds);
        if (State != GameState.Paused) Time.timeScale = 1f;
        hitStopping = false;
    }

    private void SetState(GameState s)
    {
        State = s;
        StateChanged?.Invoke(s);
    }

    /// <summary>Reinicia el nivel.</summary>
    public void Restart()
    {
        skipMenu = true;
        Reload();
    }

    public void ToMenu()
    {
        skipMenu = false;
        Reload();
    }

    private static void Reload()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
