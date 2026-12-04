using UnityEngine;

// A grumpy mushroom that hops toward the player, stays spaced from other mushrooms, and damages on touch.
public class Chaser : MonoBehaviour
{
    public Transform target;
    public float speed = 2.8f;
    public float limit = 8.2f;
    public float separationRadius = 1.6f;
    public float separationStrength = 2.4f;

    Rigidbody body;
    static readonly Collider[] Nearby = new Collider[12];

    void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (!GameDirector.IsPlaying || target == null)
            return;

        Vector3 to = target.position - transform.position;
        to.y = 0f;

        Vector3 chase = to.sqrMagnitude > 0.05f ? to.normalized : Vector3.zero;
        Vector3 separate = Separation();
        Vector3 combined = chase + separate;
        if (combined.sqrMagnitude < 0.0001f)
            return;

        Vector3 direction = combined.normalized;
        Vector3 next = transform.position + direction * (speed * Time.fixedDeltaTime);
        next.x = Mathf.Clamp(next.x, -limit, limit);
        next.z = Mathf.Clamp(next.z, -limit, limit);
        next.y = transform.position.y;

        Vector3 face = chase.sqrMagnitude > 0.01f ? chase : direction;
        Quaternion facing = Quaternion.RotateTowards(
            transform.rotation, Quaternion.LookRotation(face, Vector3.up), 540f * Time.fixedDeltaTime);

        if (body != null)
        {
            body.MovePosition(next);
            body.MoveRotation(facing);
        }
        else
        {
            transform.SetPositionAndRotation(next, facing);
        }
    }

    Vector3 Separation()
    {
        Vector3 push = Vector3.zero;
        int count = Physics.OverlapSphereNonAlloc(transform.position, separationRadius, Nearby);
        for (int i = 0; i < count; i++)
        {
            Collider other = Nearby[i];
            if (other == null || other.gameObject == gameObject)
                continue;
            if (other.GetComponent<Chaser>() == null)
                continue;

            Vector3 away = transform.position - other.transform.position;
            away.y = 0f;
            float distance = away.magnitude;
            if (distance < 0.001f)
            {
                away = Random.insideUnitSphere;
                away.y = 0f;
                distance = 0.2f;
            }

            float weight = 1f - Mathf.Clamp01(distance / separationRadius);
            push += away.normalized * (weight * separationStrength);
        }

        return push;
    }

    void OnTriggerStay(Collider other)
    {
        PlayerSurvival player = other.GetComponentInParent<PlayerSurvival>();
        if (player != null)
            player.Damage(1);
    }
}
