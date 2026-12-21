using UnityEngine;

/// <summary>Teclado: WASD o flechas para moverse, Espacio / W / flecha arriba para saltar.</summary>
public sealed class KeyboardInput : IInputSource
{
    public float Horizontal => Mathf.Clamp(Input.GetAxisRaw("Horizontal"), -1f, 1f);

    public bool JumpPressed =>
        Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);

    public bool JumpHeld =>
        Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
}

/// <summary>Capa de entrada: centraliza los controles del juego y de los menús.</summary>
public static class GameInput
{
    /// <summary>Fuente de las órdenes del jugador (por defecto el teclado).</summary>
    public static IInputSource Source { get; set; } = new KeyboardInput();

    public static float Horizontal => Source.Horizontal;
    public static bool JumpPressed => Source.JumpPressed;
    public static bool JumpHeld => Source.JumpHeld;

    public static bool UpPressed => Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W);
    public static bool DownPressed => Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S);
    public static bool ConfirmPressed =>
        Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space);
    public static bool BackPressed => Input.GetKeyDown(KeyCode.Escape);
    public static bool PausePressed => Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
    public static bool RestartPressed => Input.GetKeyDown(KeyCode.R);
}
