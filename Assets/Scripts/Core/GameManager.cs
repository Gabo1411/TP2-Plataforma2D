using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Playing, Won, Lost }

/// <summary>
/// Estado global de la partida: puntaje (gotas de rocío), tiempo y fin del nivel.
/// Singleton sencillo (una instancia por escena).
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static bool IsPlaying => Instance != null && Instance.State == GameState.Playing;

    /// <summary>El puntaje es la cantidad de gotas de rocío recolectadas.</summary>
    public int Score { get; private set; }
    public int TotalDrops { get; set; }
    public float ElapsedTime { get; private set; }
    public GameState State { get; private set; } = GameState.Playing;

    public event Action<int> ScoreChanged;
    public event Action<GameState> StateChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;

    private void Awake()
    {
        Instance = this;
        State = GameState.Playing;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (State == GameState.Playing) ElapsedTime += Time.deltaTime;
        else if (GameInput.RestartPressed) Restart();
    }

    public void AddDrop()
    {
        Score++;
        ScoreChanged?.Invoke(Score);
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

    private void SetState(GameState s)
    {
        State = s;
        StateChanged?.Invoke(s);
    }

    /// <summary>Reinicia el nivel.</summary>
    public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}
