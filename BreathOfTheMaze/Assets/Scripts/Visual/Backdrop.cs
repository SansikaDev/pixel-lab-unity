using UnityEngine;

// Night sky, full moon, and drifting wisteria petals. Lives on the camera so it follows every level framing.
public class Backdrop : MonoBehaviour
{
    const int PetalCount = 40;
    const float Depth = 20f;

    Camera cam;
    Transform sky;
    Transform moon;
    Transform[] petals;
    Vector2[] velocities;
    float[] spins;
    float[] phases;

    void Start()
    {
        cam = GetComponent<Camera>();
        sky = Spawn("Sky", SpriteFactory.Sky(), -100, Color.white);
        moon = Spawn("Moon", SpriteFactory.Moon(), -90, Color.white);

        float h = cam.orthographicSize;
        float w = h * cam.aspect;
        petals = new Transform[PetalCount];
        velocities = new Vector2[PetalCount];
        spins = new float[PetalCount];
        phases = new float[PetalCount];
        for (int i = 0; i < PetalCount; i++)
        {
            Transform petal = Spawn("Petal", SpriteFactory.Petal(), 50, new Color(1f, 1f, 1f, Random.Range(0.35f, 0.7f)));
            petal.localPosition = new Vector3(Random.Range(-w, w), Random.Range(-h, h), Depth);
            petal.localScale = Vector3.one * Random.Range(0.12f, 0.24f);
            petal.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            petals[i] = petal;
            velocities[i] = new Vector2(Random.Range(-0.9f, -0.4f), Random.Range(-1.1f, -0.6f));
            spins[i] = Random.Range(-120f, 120f);
            phases[i] = Random.Range(0f, Mathf.PI * 2f);
        }
    }

    Transform Spawn(string objectName, Sprite sprite, int sortingOrder, Color tint)
    {
        var go = new GameObject(objectName);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(0f, 0f, Depth);

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = tint;
        renderer.sortingOrder = sortingOrder;
        return go.transform;
    }

    void LateUpdate()
    {
        float h = cam.orthographicSize;
        float w = h * cam.aspect;
        sky.localScale = new Vector3(w * 2.2f, h * 2.2f, 1f);
        moon.localPosition = new Vector3(w - h * 0.4f, h - h * 0.4f, Depth);
        moon.localScale = Vector3.one * h * 0.9f;

        float dt = Time.deltaTime;
        for (int i = 0; i < petals.Length; i++)
        {
            Vector3 p = petals[i].localPosition;
            p.x += (velocities[i].x + Mathf.Sin(Time.time * 1.5f + phases[i]) * 0.4f) * dt;
            p.y += velocities[i].y * dt;
            if (p.y < -h - 0.5f)
            {
                p.y = h + 0.5f;
                p.x = Random.Range(-w, w + 2f);
            }
            if (p.x < -w - 0.5f)
                p.x = w + 0.5f;

            petals[i].localPosition = p;
            petals[i].Rotate(0f, 0f, spins[i] * dt);
        }
    }
}
