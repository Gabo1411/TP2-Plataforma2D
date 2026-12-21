using UnityEngine;

/// <summary>Mosca Molesta: vuela en el aire haciendo movimientos circulares alrededor de un punto.</summary>
public class AnnoyingFly : EnemyBase
{
    private Sprite[] frames;
    private Vector2 center;
    private float radius = 1.6f, angularSpeed = 1.8f, angle, animTimer;

    protected override Color DeathColor => new Color(0.7f, 0.55f, 0.85f);

    public void Init(Sprite[] spriteFrames, Vector2 circleCenter, float circleRadius)
    {
        frames = spriteFrames;
        center = circleCenter;
        radius = circleRadius;
        angle = Random.value * Mathf.PI * 2f;
        angularSpeed = Random.value < 0.5f ? 1.8f : -1.8f;
    }

    protected override void Behave(float dt)
    {
        angle += angularSpeed * dt;
        Vector2 prev = transform.position;
        Vector2 pos = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        transform.position = pos;

        FaceDirection(pos.x - prev.x);
        animTimer += dt * 20f;
        int[] flap = { 0, 1, 2, 1 };
        Renderer.sprite = frames[flap[(int)animTimer % flap.Length]];
    }

    protected override void LeaveRemains() => FX.Remains(Renderer.sprite, transform.position, Renderer.flipX, true);
}
