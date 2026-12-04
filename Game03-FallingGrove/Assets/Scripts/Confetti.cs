using UnityEngine;

// One piece of a pop effect. It flies out, falls, spins, shrinks, and then removes itself.
public class Confetti : MonoBehaviour
{
    Vector3 velocity;
    Vector3 spin;
    Vector3 startScale;
    float life;
    float total;

    public void Launch(Vector3 startVelocity, float seconds)
    {
        velocity = startVelocity;
        spin = Random.insideUnitSphere * 720f;
        startScale = transform.localScale;
        life = total = Mathf.Max(0.05f, seconds);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        velocity += Physics.gravity * 0.6f * dt;
        transform.position += velocity * dt;
        transform.Rotate(spin * dt);

        life -= dt;
        transform.localScale = startScale * Mathf.Clamp01(life / total);
        if (life <= 0f)
            Destroy(gameObject);
    }
}
