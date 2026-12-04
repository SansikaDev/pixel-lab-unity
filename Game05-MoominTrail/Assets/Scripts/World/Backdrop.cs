using UnityEngine;

/// <summary>
/// Soft Moominvalley-inspired backdrop: pastel sky, warm sun, mist bands,
/// rolling hills, drifting clouds, petals and butterflies.
/// Lives on the camera and refits every frame, because each level changes the orthographic size.
/// </summary>
[RequireComponent(typeof(Camera))]
public sealed class Backdrop : MonoBehaviour
{
    sealed class Drifter
    {
        public SpriteRenderer sprite;
        public float u;
        public float v;
        public float speedU;
        public float speedV;
        public float size;
        public float phase;
        public bool flap;
    }

    const float Depth = 20f;

    Camera cam;
    SpriteRenderer sky;
    SpriteRenderer sun;
    SpriteRenderer mistFar;
    SpriteRenderer mistNear;
    SpriteRenderer farHills;
    SpriteRenderer nearHills;
    Drifter[] clouds;
    Drifter[] petals;
    Drifter[] butterflies;

    void Awake()
    {
        cam = GetComponent<Camera>();
        sky = Layer("Sky", SpriteFactory.Sky, -100, Color.white);
        sun = Layer("Sun", SpriteFactory.SunDisc, -99, Color.white);
        mistFar = Layer("Mist Far", SpriteFactory.MistBand, -92, GameConfig.Mist);
        farHills = Layer("Far Hills", SpriteFactory.HillsFar, -90, Color.white);
        mistNear = Layer("Mist Near", SpriteFactory.MistBand, -85, new Color(1f, 1f, 1f, 0.28f));
        nearHills = Layer("Near Hills", SpriteFactory.HillsNear, -80, Color.white);

        clouds = new Drifter[5];
        for (int i = 0; i < clouds.Length; i++)
        {
            clouds[i] = new Drifter
            {
                sprite = Layer("Cloud", SpriteFactory.Cloud, -95, new Color(1f, 1f, 1f, 0.97f)),
                u = -0.7f + i * 0.28f,
                v = 0.20f + (i % 3) * 0.09f + Random.value * 0.04f,
                speedU = 0.006f + Random.value * 0.007f,
                size = 0.14f + Random.value * 0.09f,
            };
        }

        Color[] petalColors =
        {
            new Color(1f, 0.84f, 0.88f, 0.88f),
            new Color(1f, 1f, 1f, 0.88f),
            new Color(1f, 0.94f, 0.74f, 0.88f),
            new Color(0.86f, 0.92f, 1f, 0.85f),
        };
        petals = new Drifter[14];
        for (int i = 0; i < petals.Length; i++)
        {
            petals[i] = new Drifter
            {
                sprite = Layer("Petal", SpriteFactory.Petal, 150, petalColors[i % petalColors.Length]),
                u = Random.Range(-0.5f, 0.5f),
                v = Random.Range(-0.5f, 0.5f),
                speedU = Random.Range(0.005f, 0.016f),
                speedV = -Random.Range(0.01f, 0.028f),
                size = Random.Range(0.011f, 0.02f),
                phase = Random.value * Mathf.PI * 2f,
            };
        }

        Color[] wingColors =
        {
            GameConfig.Butterfly,
            new Color(0.86f, 0.92f, 1f, 0.95f),
            new Color(1f, 0.94f, 0.78f, 0.95f),
            new Color(0.88f, 0.98f, 0.90f, 0.95f),
        };
        butterflies = new Drifter[6];
        for (int i = 0; i < butterflies.Length; i++)
        {
            butterflies[i] = new Drifter
            {
                sprite = Layer("Butterfly", SpriteFactory.Butterfly, 155, wingColors[i % wingColors.Length]),
                u = Random.Range(-0.45f, 0.45f),
                v = Random.Range(-0.15f, 0.35f),
                speedU = Random.Range(0.03f, 0.06f) * (i % 2 == 0 ? 1f : -1f),
                speedV = Random.Range(0.01f, 0.025f),
                size = Random.Range(0.018f, 0.028f),
                phase = Random.value * Mathf.PI * 2f,
                flap = true,
            };
        }
    }

    SpriteRenderer Layer(string name, Sprite sprite, int order, Color color)
    {
        GameObject layer = new GameObject(name);
        layer.transform.SetParent(transform, false);
        SpriteRenderer renderer = layer.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = order;
        return renderer;
    }

    void LateUpdate()
    {
        float h = cam.orthographicSize * 2f;
        float w = h * Mathf.Max(0.01f, cam.aspect);
        float dt = Time.deltaTime;

        Fit(sky, w * 1.02f, h * 1.02f, 0f, 0f);
        Fit(sun, h * 0.26f, h * 0.26f, -w * 0.34f, h * 0.32f);
        Fit(mistFar, w * 1.1f, h * 0.18f, Mathf.Sin(Time.time * 0.05f) * w * 0.04f, -h * 0.08f);
        Fit(farHills, w * 1.04f, h * 0.42f, 0f, -h * 0.5f + h * 0.21f);
        Fit(mistNear, w * 1.1f, h * 0.14f, Mathf.Cos(Time.time * 0.07f) * w * 0.05f, -h * 0.22f);
        Fit(nearHills, w * 1.04f, h * 0.27f, 0f, -h * 0.5f + h * 0.135f);

        for (int i = 0; i < clouds.Length; i++)
        {
            Drifter c = clouds[i];
            c.u += c.speedU * dt;
            if (c.u > 0.75f)
                c.u = -0.75f;
            Fit(c.sprite, h * c.size * 2.1f, h * c.size, c.u * w, c.v * h);
        }

        for (int i = 0; i < petals.Length; i++)
        {
            Drifter p = petals[i];
            p.u += p.speedU * dt;
            p.v += p.speedV * dt;
            if (p.v < -0.55f)
            {
                p.v = 0.55f;
                p.u = Random.Range(-0.6f, 0.4f);
            }
            if (p.u > 0.55f)
                p.u = -0.55f;
            float sway = Mathf.Sin(Time.time * 1.3f + p.phase) * 0.015f;
            Fit(p.sprite, h * p.size * 2f, h * p.size * 2f, (p.u + sway) * w, p.v * h);
            p.sprite.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 0.9f + p.phase) * 70f);
        }

        for (int i = 0; i < butterflies.Length; i++)
        {
            Drifter b = butterflies[i];
            b.u += b.speedU * dt;
            b.v += Mathf.Sin(Time.time * 1.6f + b.phase) * b.speedV * dt;
            if (b.u > 0.6f || b.u < -0.6f)
                b.speedU = -b.speedU;
            if (b.v > 0.4f)
                b.v = 0.4f;
            if (b.v < -0.25f)
                b.v = -0.25f;
            float flap = 0.85f + 0.15f * Mathf.Abs(Mathf.Sin(Time.time * 8f + b.phase));
            Fit(b.sprite, h * b.size * 2f * flap, h * b.size * 1.6f, b.u * w, b.v * h);
            b.sprite.flipX = b.speedU < 0f;
            b.sprite.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 2f + b.phase) * 18f);
        }
    }

    static void Fit(SpriteRenderer renderer, float width, float height, float x, float y)
    {
        Vector2 size = renderer.sprite.bounds.size;
        renderer.transform.localScale = new Vector3(width / size.x, height / size.y, 1f);
        renderer.transform.localPosition = new Vector3(x, y, Depth);
    }
}
