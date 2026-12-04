using UnityEngine;

// A small fast bee that buzzes toward the player once the score climbs high enough.
public class BeeChaser : MonoBehaviour
{
    public Transform target;
    public float speed = 5.8f;
    public float limit = 8.2f;
    public float flyHeight = 1.15f;
    public float bobAmount = 0.18f;
    public float bobSpeed = 9f;

    Rigidbody body;
    float phase;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        phase = Random.Range(0f, Mathf.PI * 2f);
    }

    void FixedUpdate()
    {
        if (!GameDirector.IsPlaying || target == null)
            return;

        phase += Time.fixedDeltaTime * bobSpeed;

        Vector3 to = target.position - transform.position;
        to.y = 0f;
        if (to.sqrMagnitude < 0.01f)
            to = transform.forward;

        Vector3 direction = to.normalized;
        // Slight side weave so bees do not stack on one line.
        Vector3 weave = Vector3.Cross(Vector3.up, direction) * Mathf.Sin(phase) * 0.55f;
        Vector3 next = transform.position + (direction + weave).normalized * (speed * Time.fixedDeltaTime);
        next.x = Mathf.Clamp(next.x, -limit, limit);
        next.z = Mathf.Clamp(next.z, -limit, limit);
        next.y = flyHeight + Mathf.Sin(phase) * bobAmount;

        Quaternion facing = Quaternion.RotateTowards(
            transform.rotation,
            Quaternion.LookRotation(direction, Vector3.up),
            720f * Time.fixedDeltaTime);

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

    void OnTriggerStay(Collider other)
    {
        PlayerSurvival player = other.GetComponentInParent<PlayerSurvival>();
        if (player != null)
            player.Damage(1);
    }
}
