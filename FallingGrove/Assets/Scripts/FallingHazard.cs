using UnityEngine;

// An apple or acorn that falls from the trees. A shadow on the grass shows where it will land.
// Apples pop on impact. Bomb acorns land, blink, then explode in a radius.
public class FallingHazard : MonoBehaviour
{
    public Color burstColor = Toys.AppleRed;
    public bool explodes;
    public float fuseSeconds = 0.65f;
    public float blastRadius = 2.2f;

    static readonly Color ShadowColor = new Color(0.12f, 0.22f, 0.08f);

    Transform shadow;
    Rigidbody body;
    bool spent;
    float popTimer;
    Vector3 popScale;
    float fuseLeft = -1f;
    float blinkTimer;
    Renderer[] parts;

    void Start()
    {
        body = GetComponent<Rigidbody>();
        parts = GetComponentsInChildren<Renderer>();
        shadow = Toys.Part(null, "Drop Shadow", PrimitiveType.Cylinder, ShadowColor,
            new Vector3(transform.position.x, 0.02f, transform.position.z), Vector3.one * 0.1f);
    }

    void Update()
    {
        if (transform.position.y < -3f)
        {
            Destroy(gameObject);
            return;
        }

        if (shadow != null && fuseLeft < 0f)
        {
            float closeness = 1f - Mathf.Clamp01(transform.position.y / 10f);
            float size = transform.localScale.x * Mathf.Lerp(0.3f, 1f, closeness);
            shadow.position = new Vector3(transform.position.x, 0.02f, transform.position.z);
            shadow.localScale = new Vector3(size, 0.005f, size);
        }

        if (fuseLeft >= 0f)
        {
            fuseLeft -= Time.deltaTime;
            blinkTimer += Time.deltaTime;
            bool lit = Mathf.Repeat(blinkTimer * 8f, 1f) < 0.5f;
            SetVisible(lit);

            if (fuseLeft <= 0f)
                Explode();
            return;
        }

        if (popTimer > 0f)
        {
            popTimer -= Time.deltaTime;
            float t = 1f - Mathf.Clamp01(popTimer / 0.45f);
            transform.localScale = new Vector3(
                popScale.x * (1f + t * 0.6f),
                popScale.y * (1f - t * 0.9f),
                popScale.z * (1f + t * 0.6f));
            if (popTimer <= 0f)
                Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (spent)
            return;

        PlayerSurvival player = collision.collider.GetComponentInParent<PlayerSurvival>();
        if (player != null)
        {
            spent = true;
            player.Damage(1);
            Toys.Burst(transform.position, new[] { burstColor, Toys.Cream }, 10, 4f);
            Destroy(gameObject);
            return;
        }

        if (collision.collider.GetComponent<FallingHazard>() != null)
            return;

        spent = true;
        HideShadow();

        if (explodes)
        {
            ArmBomb();
            return;
        }

        SoundFx.Play(SoundFx.Sound.Thud, 0.22f, Random.Range(0.85f, 1.2f));
        popScale = transform.localScale;
        popTimer = 0.45f;
    }

    void ArmBomb()
    {
        if (body != null)
        {
            body.isKinematic = true;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        Vector3 p = transform.position;
        p.y = Mathf.Max(0.35f, p.y);
        transform.position = p;
        fuseLeft = fuseSeconds;
        blinkTimer = 0f;
        SoundFx.Play(SoundFx.Sound.Thud, 0.28f, 0.7f);
    }

    void Explode()
    {
        Vector3 center = transform.position;
        Toys.Burst(center, new[] { burstColor, Toys.Cream, new Color(1f, 0.4f, 0.1f) }, 18, 6f);
        SoundFx.Play(SoundFx.Sound.Hit, 0.7f, 0.55f);

        PlayerSurvival player = FindAnyObjectByType<PlayerSurvival>();
        if (player != null)
        {
            Vector3 flat = player.transform.position - center;
            flat.y = 0f;
            if (flat.magnitude <= blastRadius)
                player.Damage(1);
        }

        Destroy(gameObject);
    }

    void SetVisible(bool visible)
    {
        if (parts == null)
            return;
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i] != null)
                parts[i].enabled = visible;
        }
    }

    void OnDestroy()
    {
        HideShadow();
    }

    void HideShadow()
    {
        if (shadow == null)
            return;
        Destroy(shadow.gameObject);
        shadow = null;
    }
}
