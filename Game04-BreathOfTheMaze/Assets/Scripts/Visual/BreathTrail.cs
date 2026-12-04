using UnityEngine;

// Leaves water-breathing style ripples while the player moves, and faces the move direction.
public class BreathTrail : MonoBehaviour
{
    public float interval = 0.07f;
    public Color color = new Color(0.45f, 0.75f, 1f, 0.7f);

    Rigidbody2D body;
    SpriteRenderer spriteRenderer;
    float timer;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Vector2 velocity = body != null ? body.linearVelocity : Vector2.zero;
        if (spriteRenderer != null && Mathf.Abs(velocity.x) > 0.1f)
            spriteRenderer.flipX = velocity.x < 0f;

        if (velocity.sqrMagnitude < 0.25f)
        {
            timer = 0f;
            return;
        }

        timer -= Time.deltaTime;
        if (timer > 0f)
            return;

        timer = interval;
        FadeRipple.Spawn(transform.parent, transform.position, color);
    }
}
