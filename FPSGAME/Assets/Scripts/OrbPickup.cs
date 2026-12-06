using UnityEngine;

public class OrbPickup : MonoBehaviour
{
    bool collected;

    void Awake()
    {
        var body = GetComponent<Rigidbody>();
        if (body == null)
            body = gameObject.AddComponent<Rigidbody>();

        body.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.mass = 1f;
        body.linearDamping = 0.2f;

        var direction = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)).normalized;
        body.linearVelocity = direction * Random.Range(4.5f, 8f);

        var triggerObject = new GameObject("Pickup");
        triggerObject.transform.SetParent(transform, false);
        triggerObject.transform.localPosition = new Vector3(0f, 0.9f, 0f);
        var trigger = triggerObject.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 0.7f;
        triggerObject.AddComponent<OrbTouch>().owner = this;
    }

    public void Collect()
    {
        if (collected)
            return;

        collected = true;
        var session = FindAnyObjectByType<GameSession>();
        if (session != null)
            session.Collect();

        Destroy(gameObject);
    }
}

public class OrbTouch : MonoBehaviour
{
    public OrbPickup owner;

    void OnTriggerEnter(Collider other)
    {
        if (owner == null || !other.CompareTag("Player"))
            return;

        owner.Collect();
    }
}
