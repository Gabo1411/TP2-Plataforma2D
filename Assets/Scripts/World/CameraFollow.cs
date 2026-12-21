using UnityEngine;

/// <summary>Cámara suave que sigue al jugador, con límites, bloqueo para la arena del jefe y temblor.</summary>
public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance { get; private set; }

    public Transform target;
    public float minX = 0f, maxX = 1000f, minY = 3f, maxY = 8f;

    private float? lockedX;
    private float shakeTime, shakeDuration, shakeMagnitude;

    private void Awake() => Instance = this;
    private void OnDestroy() { if (Instance == this) Instance = null; }

    public void LockX(float x) => lockedX = x;
    public void Unlock() => lockedX = null;

    public void Shake(float magnitude, float duration)
    {
        shakeMagnitude = Mathf.Max(shakeMagnitude, magnitude);
        shakeDuration = duration;
        shakeTime = duration;
    }

    public void Snap()
    {
        if (target != null) transform.position = Desired();
    }

    private Vector3 Desired()
    {
        var rb = target.GetComponent<Rigidbody2D>();
        float look = rb != null ? Mathf.Clamp(rb.velocity.x * 0.25f, -2f, 2f) : 0f;
        float x = lockedX ?? Mathf.Clamp(target.position.x + look, minX, maxX);
        float y = Mathf.Clamp(target.position.y + 1.6f, minY, maxY);
        return new Vector3(x, y, -10f);
    }

    private void LateUpdate()
    {
        if (target == null) return;

        float k = 1f - Mathf.Exp(-6f * Time.deltaTime);
        Vector3 pos = Vector3.Lerp(transform.position, Desired(), k);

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
