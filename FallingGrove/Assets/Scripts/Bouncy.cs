using UnityEngine;

// Makes a character hop and squash while its parent moves, and gently breathe while it stands still.
// Put it on the "Model" child, so the hop never moves the parent's collider.
public class Bouncy : MonoBehaviour
{
    public float hopHeight = 0.18f;
    public float hopsPerSecond = 3.2f;
    public float squash = 0.14f;
    public float breathe = 0.03f;
    public bool airborne;

    Vector3 basePosition;
    Vector3 baseScale;
    Vector3 lastParentPosition;
    float phase;
    float pulse;
    float smoothSpeed;

    void Awake()
    {
        basePosition = transform.localPosition;
        baseScale = transform.localScale;
        lastParentPosition = ParentPosition();
    }

    // Positive squishes flat (a landing or a bump). Negative stretches tall (a jump).
    public void Squish(float amount)
    {
        pulse = amount;
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f)
            return;

        Vector3 now = ParentPosition();
        Vector3 delta = now - lastParentPosition;
        lastParentPosition = now;
        delta.y = 0f;
        smoothSpeed = Mathf.Lerp(smoothSpeed, delta.magnitude / dt, 1f - Mathf.Exp(-12f * dt));
        bool walking = smoothSpeed > 0.3f && !airborne;

        float hop = 0f;
        float stretch;
        if (walking)
        {
            // Half a sine wave is one hop, so the feet touch down twice per cycle.
            phase += dt * hopsPerSecond * Mathf.PI;
            float lift = Mathf.Abs(Mathf.Sin(phase));
            hop = lift * hopHeight;
            stretch = (lift - 0.5f) * 2f * squash;
        }
        else
        {
            phase += dt * 2f;
            stretch = Mathf.Sin(phase) * breathe;
        }

        if (airborne)
            stretch = squash * 0.8f;

        pulse = Mathf.MoveTowards(pulse, 0f, dt * 2.5f);
        stretch -= pulse;

        float wide = 1f - stretch * 0.5f;
        transform.localPosition = basePosition + Vector3.up * hop;
        transform.localScale = new Vector3(baseScale.x * wide, baseScale.y * (1f + stretch), baseScale.z * wide);
    }

    Vector3 ParentPosition()
    {
        return transform.parent != null ? transform.parent.position : transform.position;
    }
}
