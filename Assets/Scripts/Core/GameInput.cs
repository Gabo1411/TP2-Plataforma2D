using UnityEngine;

/// <summary>Capa de entrada: centraliza los controles (WASD o flechas).</summary>
public static class GameInput
{
    public static float Horizontal => Mathf.Clamp(Input.GetAxisRaw("Horizontal"), -1f, 1f);

    public static bool JumpPressed =>
        Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);

    public static bool JumpHeld =>
        Input.GetButton("Jump") || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);

    public static bool RestartPressed => Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Return);
}
