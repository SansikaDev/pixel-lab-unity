using UnityEngine;

public class TerroristModule : MonoBehaviour
{
    Transform legL;
    Transform legR;
    Transform armL;
    Transform armR;
    Rigidbody body;

    void Start()
    {
        body = GetComponent<Rigidbody>();
        var skin = new Color(0.55f, 0.4f, 0.28f);
        var shirt = new Color(0.1f, 0.08f, 0.07f);
        var pants = new Color(0.42f, 0.34f, 0.22f);
        var cloth = new Color(0.16f, 0.1f, 0.08f);
        var red = new Color(0.55f, 0.08f, 0.07f);

        legL = Limb("LegL", PrimitiveType.Capsule, new Vector3(-0.12f, 0.42f, 0f), new Vector3(0.16f, 0.22f, 0.16f), pants);
        legR = Limb("LegR", PrimitiveType.Capsule, new Vector3(0.12f, 0.42f, 0f), new Vector3(0.16f, 0.22f, 0.16f), pants);
        Limb("Torso", PrimitiveType.Cube, new Vector3(0f, 1.05f, 0f), new Vector3(0.42f, 0.48f, 0.24f), shirt);
        Limb("Mask", PrimitiveType.Cube, new Vector3(0f, 1.58f, 0.02f), new Vector3(0.26f, 0.28f, 0.26f), cloth);
        Limb("Eyes", PrimitiveType.Cube, new Vector3(0f, 1.6f, 0.14f), new Vector3(0.16f, 0.05f, 0.04f), skin);
        armL = Limb("ArmL", PrimitiveType.Capsule, new Vector3(-0.3f, 1.05f, 0.05f), new Vector3(0.1f, 0.2f, 0.1f), shirt);
        armR = Limb("ArmR", PrimitiveType.Capsule, new Vector3(0.3f, 1.02f, 0.18f), new Vector3(0.1f, 0.16f, 0.1f), shirt, new Vector3(70f, 0f, 0f));
        Limb("Rifle", PrimitiveType.Cube, new Vector3(0.16f, 0.98f, 0.42f), new Vector3(0.06f, 0.06f, 0.55f), new Color(0.08f, 0.08f, 0.08f));
        Limb("Band", PrimitiveType.Cube, new Vector3(-0.3f, 1.16f, 0.06f), new Vector3(0.12f, 0.06f, 0.12f), red);
    }

    void Update()
    {
        if (body == null)
            return;

        var speed = new Vector3(body.linearVelocity.x, 0f, body.linearVelocity.z).magnitude;
        var swing = Mathf.Sin(Time.time * Mathf.Max(6f, speed * 3f)) * Mathf.Clamp(speed * 5f, 0f, 32f);
        if (legL != null) legL.localRotation = Quaternion.Euler(swing, 0f, 0f);
        if (legR != null) legR.localRotation = Quaternion.Euler(-swing, 0f, 0f);
        if (armL != null) armL.localRotation = Quaternion.Euler(-swing * 0.6f, 0f, 8f);
    }

    void FixedUpdate()
    {
        if (body == null)
            return;

        var velocity = body.linearVelocity;
        velocity.y = 0f;
        if (velocity.sqrMagnitude < 0.3f)
            return;

        body.MoveRotation(Quaternion.LookRotation(velocity.normalized));
    }

    Transform Limb(string name, PrimitiveType type, Vector3 position, Vector3 scale, Color color, Vector3 euler = default)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(transform, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.transform.localRotation = Quaternion.Euler(euler);
        Object.Destroy(part.GetComponent<Collider>());
        GameBootstrap.Paint(part, color);
        return part.transform;
    }
}
