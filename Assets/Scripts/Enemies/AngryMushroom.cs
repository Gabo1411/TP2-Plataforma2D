using UnityEngine;

/// <summary>Hongo Enojado: patrulla por el piso entre dos puntos fijos. Si choca con el jugador, le hace daño.</summary>
public class AngryMushroom : EnemyBase
{
    private Sprite[] frames;
    private float pointA, pointB, speed = 1.8f, animTimer;
    private int dir = 1;

    protected override Color DeathColor => new Color(0.95f, 0.3f, 0.3f);

    public void Init(Sprite[] spriteFrames, float leftPoint, float rightPoint, float walkSpeed = 1.8f)
    {
        frames = spriteFrames;
        pointA = leftPoint;
        pointB = rightPoint;
        speed = walkSpeed;
        dir = Random.value < 0.5f ? -1 : 1;
    }

    protected override void Behave(float dt)
    {
        Vector3 pos = transform.position;
        pos.x += dir * speed * dt;
        if (pos.x <= pointA) { pos.x = pointA; dir = 1; }
        else if (pos.x >= pointB) { pos.x = pointB; dir = -1; }
        transform.position = pos;

        FaceDirection(dir);
        animTimer += dt * 5f;
        Renderer.sprite = frames[(int)animTimer % frames.Length];
    }
}
