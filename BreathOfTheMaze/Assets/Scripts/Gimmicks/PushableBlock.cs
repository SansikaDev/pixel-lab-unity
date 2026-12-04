using UnityEngine;

// Dynamic box. The player pushes it by walking into it. High damping makes it stop on a plate.
public class PushableBlock : MonoBehaviour
{
    void Awake()
    {
        Rigidbody2D body = gameObject.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.mass = 1f;
        body.linearDamping = 12f;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;

        BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;
    }
}
