using UnityEngine;

/// <summary>Hongo Enojado: patrulla por el piso entre dos puntos fijos. Si choca con el jugador, le hace daño.</summary>
public class AngryMushroom : EnemyBase
{
    private Sprite[] frames;
    private float pointA, pointB, speed = 1.5f, animTimer;
    private int dir = 1;

    protected override Color DeathColor => new Color(0.95f, 0.35f, 0.35f);

    public void Init(Sprite[] spriteFrames, float leftPoint, float rightPoint, float walkSpeed = 1.5f)
    {
        frames = spriteFrames;
        pointA = leftPoint;
        pointB = rightPoint;
        speed = walkSpeed;
        dir = -1;
    }

    protected override void Behave(float dt)
    {
        Vector3 pos = transform.position;
        pos.x += dir * speed * dt;
        if (pos.x <= pointA) { pos.x = pointA; dir = 1; }
        else if (pos.x >= pointB) { pos.x = pointB; dir = -1; }
        transform.position = pos;

        FaceDirection(dir);
        animTimer += dt * 7f;
        Renderer.sprite = frames[(int)animTimer % frames.Length];
    }

    protected override void LeaveRemains() =>
        FX.Remains(SpriteLibrary.MushroomSquashed, transform.position, Renderer.flipX, false);
}
