using UnityEngine;

/// <summary>Mosca Molesta: vuela en el aire haciendo movimientos circulares alrededor de un punto.</summary>
public class AnnoyingFly : EnemyBase
{
    private Sprite[] frames;
    private Vector2 center;
    private float radius = 1.6f, angularSpeed = 2.2f, angle, animTimer;

    protected override Color DeathColor => new Color(0.6f, 0.6f, 0.7f);

    public void Init(Sprite[] spriteFrames, Vector2 circleCenter, float circleRadius)
    {
        frames = spriteFrames;
        center = circleCenter;
        radius = circleRadius;
        angle = Random.value * Mathf.PI * 2f;
        angularSpeed = Random.value < 0.5f ? 2.2f : -2.2f;
    }

    protected override void Behave(float dt)
    {
        angle += angularSpeed * dt;
        Vector2 prev = transform.position;
        Vector2 pos = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        transform.position = pos;

        FaceDirection(pos.x - prev.x);
        animTimer += dt * 16f;
        Renderer.sprite = frames[(int)animTimer % frames.Length];
    }
}
