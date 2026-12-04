using UnityEngine;

/// <summary>Gently floats an object up and down around where it was placed.</summary>
public sealed class Bobber : MonoBehaviour
{
    public float amplitude = 0.05f;
    public float speed = 2.4f;

    Vector3 origin;
    float phase;

    void Start()
    {
        origin = transform.localPosition;
        phase = Random.value * Mathf.PI * 2f;
    }

    void Update()
    {
        transform.localPosition = origin + Vector3.up * (Mathf.Sin(Time.time * speed + phase) * amplitude);
    }
}

/// <summary>Short-lived sparkles and droplets for pickups, the goal and puddles.</summary>
public static class Sparkles
{
    public static void Burst(Vector3 position, Color color, int count)
    {
        Spawn(position, color, count, SpriteFactory.Sparkle, 2.2f, 0f, 0.24f);
    }

    public static void Splash(Vector3 position)
    {
        Spawn(position, GameConfig.PuddleLight, 14, SpriteFactory.Circle, 2.4f, 7f, 0.12f);
    }

    static void Spawn(Vector3 position, Color color, int count, Sprite sprite, float speed, float gravity, float size)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject dot = new GameObject("Sparkle");
            dot.transform.position = new Vector3(position.x, position.y, -1f);
            SpriteRenderer renderer = dot.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = Color.Lerp(color, Color.white, Random.value * 0.35f);
            renderer.sortingOrder = 200;

            float angle = Random.value * Mathf.PI * 2f;
            Particle particle = dot.AddComponent<Particle>();
            particle.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed * Random.Range(0.4f, 1f);
            if (gravity > 0f)
                particle.velocity += Vector2.up * speed * 0.8f;
            particle.gravity = gravity;
            particle.life = Random.Range(0.5f, 0.9f);
            particle.size = size * Random.Range(0.7f, 1.25f);
            particle.spin = gravity > 0f ? 0f : Random.Range(-240f, 240f);
        }
    }
}

public sealed class Particle : MonoBehaviour
{
    public Vector2 velocity;
    public float gravity;
    public float life = 0.7f;
    public float size = 0.2f;
    public float spin;

    SpriteRenderer sprite;
    Color baseColor;
    float age;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        baseColor = sprite.color;
        transform.localScale = Vector3.one * size;
    }

    void Update()
    {
        age += Time.deltaTime;
        if (age >= life)
        {
            Destroy(gameObject);
            return;
        }

        float k = age / life;
        velocity.y -= gravity * Time.deltaTime;
        if (gravity <= 0f)
            velocity *= Mathf.Max(0f, 1f - 3f * Time.deltaTime);
        transform.position += (Vector3)(velocity * Time.deltaTime);
        transform.Rotate(0f, 0f, spin * Time.deltaTime);
        transform.localScale = Vector3.one * (size * (1f - k * k * 0.6f));
        sprite.color = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * (1f - k * k));
    }
}
