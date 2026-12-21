using UnityEngine;

/// <summary>Cámara suave que sigue al jugador, con límites, bloqueo para la arena del jefe y temblor.</summary>
public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance { get; private set; }

    public Transform target;
    /// <summary>Altura habitual de la cámara con el Slime en el piso.</summary>
    public const float GroundViewY = 3f;

    public float minX = 0f, maxX = 1000f, minY = 1.4f, maxY = 11f;

    private float? lockedX;
    private float floorY;       // altura del último suelo pisado
    private float shakeTime, shakeDuration, shakeMagnitude;
    private Vector3 smooth;

    private void Awake()
    {
        Instance = this;
        smooth = transform.position;
    }

    private void OnDestroy() { if (Instance == this) Instance = null; }

    public void LockX(float x) => lockedX = x;   // en la guarida la cámara queda fija
    public void Unlock() => lockedX = null;

    public void Shake(float magnitude, float duration)
    {
        shakeMagnitude = Mathf.Max(shakeMagnitude, magnitude);
        shakeDuration = duration;
        shakeTime = duration;
    }

    public void Snap()
    {
        if (target == null) return;
        floorY = target.position.y;
        smooth = Desired();
        transform.position = smooth;
    }

    private Vector3 Desired()
    {
        var rb = target.GetComponent<Rigidbody2D>();
        float look = rb != null ? Mathf.Clamp(rb.velocity.x * 0.3f, -2f, 2f) : 0f;
        float x = lockedX ?? Mathf.Clamp(target.position.x + look, minX, maxX);
        // La altura sigue al suelo, no a cada salto: solo se mueve si el Slime se escapa de la vista.
        var player = Player.Instance;
        if (player != null && player.IsGrounded) floorY = target.position.y;
        float height = lockedX.HasValue ? 0f : floorY;
        float y = Mathf.Clamp(height + GroundViewY, target.position.y - 1.6f, target.position.y + GroundViewY + 1f);
        y = Mathf.Clamp(y, minY, maxY);
        return new Vector3(x, y, -10f);
    }

    private void LateUpdate()
    {
        if (target == null || Time.deltaTime <= 0f) return;

        float k = 1f - Mathf.Exp(-6f * Time.deltaTime);
        smooth = Vector3.Lerp(smooth, Desired(), k);
        Vector3 pos = smooth;

        if (shakeTime > 0f)
        {
            shakeTime -= Time.deltaTime;
            float falloff = Mathf.Clamp01(shakeTime / shakeDuration);
            pos += (Vector3)(Random.insideUnitCircle * shakeMagnitude * falloff);
            if (shakeTime <= 0f) shakeMagnitude = 0f;
        }
        transform.position = pos;
    }
}
