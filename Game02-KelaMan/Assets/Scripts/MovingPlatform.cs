using UnityEngine;

[DefaultExecutionOrder(-20)]
public class MovingPlatform : MonoBehaviour
{
    public Vector2 origin;
    public Vector2 travel;
    public float period = 3f;
    public float phase;

    Rigidbody2D body;
    Vector2 previousPosition;

    public Vector2 Velocity { get; private set; }

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.position = origin;
        previousPosition = origin;
    }

    void FixedUpdate()
    {
        float wave = Mathf.Sin((Time.time / period) * Mathf.PI * 2f + phase);
        float t = (wave + 1f) * 0.5f;
        Vector2 nextPosition = origin + travel * t;
        Velocity = (nextPosition - previousPosition) / Time.fixedDeltaTime;
        body.MovePosition(nextPosition);
        previousPosition = nextPosition;
    }
}
