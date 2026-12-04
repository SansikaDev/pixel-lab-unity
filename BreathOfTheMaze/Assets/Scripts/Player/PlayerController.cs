using UnityEngine;

// Top-down movement. Walking into a dynamic block pushes it.
public class PlayerController : MonoBehaviour
{
    public float speed = 4.5f;

    Rigidbody2D body;

    void Awake()
    {
        body = gameObject.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.mass = 5f;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;

        // Round so the player slides around corners into one-tile doorways instead of catching on edges.
        CircleCollider2D collider = gameObject.AddComponent<CircleCollider2D>();
        collider.radius = 0.37f;
    }

    void FixedUpdate()
    {
        bool frozen = GameManager.Instance != null && GameManager.Instance.LevelCleared;
        Vector2 move = frozen ? Vector2.zero : PlayerInput.Move();
        body.linearVelocity = move * speed;
    }
}
