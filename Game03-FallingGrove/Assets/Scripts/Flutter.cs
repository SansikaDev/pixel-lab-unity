using UnityEngine;

// A butterfly. It loops around its starting spot and flaps the "Left Wing" and "Right Wing" children.
public class Flutter : MonoBehaviour
{
    public float radius = 1.6f;
    public float speed = 0.8f;
    public float flapSpeed = 18f;
    public float flapAngle = 55f;

    Vector3 home;
    Transform leftWing;
    Transform rightWing;
    float t;

    void Start()
    {
        home = transform.position;
        leftWing = transform.Find("Left Wing");
        rightWing = transform.Find("Right Wing");
        t = Random.value * 10f;
    }

    void Update()
    {
        t += Time.deltaTime * speed;
        Vector3 next = home + new Vector3(
            Mathf.Sin(t) * radius,
            Mathf.Sin(t * 2.3f) * 0.25f,
            Mathf.Sin(t * 2f) * radius * 0.5f);

        Vector3 heading = next - transform.position;
        heading.y = 0f;
        transform.position = next;
        if (heading.sqrMagnitude > 0.000001f)
            transform.rotation = Quaternion.LookRotation(heading.normalized, Vector3.up);

        float flap = Mathf.Sin(Time.time * flapSpeed) * flapAngle;
        if (leftWing != null)
            leftWing.localRotation = Quaternion.Euler(0f, 0f, flap);
        if (rightWing != null)
            rightWing.localRotation = Quaternion.Euler(0f, 0f, -flap);
    }
}
