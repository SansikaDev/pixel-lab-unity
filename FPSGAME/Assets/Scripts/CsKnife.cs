using UnityEngine;
using UnityEngine.InputSystem;

public class CsKnife : MonoBehaviour
{
    public float slashRange = 2.15f;
    public float stabRange = 1.45f;

    float nextSwing;
    float swing;
    float poke;
    AudioSource audioSource;
    AudioClip swingClip;
    AudioClip hitClip;

    void Awake()
    {
        BuildModel();
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        swingClip = MakeSwingClip();
        hitClip = MakeHitClip();
    }

    void Update()
    {
        swing = Mathf.Lerp(swing, 0f, Time.deltaTime * 9f);
        poke = Mathf.Lerp(poke, 0f, Time.deltaTime * 12f);
        transform.localRotation = Quaternion.Euler(8f + poke * 18f, -swing, -22f - swing * 0.35f);
        transform.localPosition = new Vector3(0.28f, -0.26f, 0.38f + poke * 0.08f);

        var mouse = Mouse.current;
        if (mouse == null || Cursor.lockState != CursorLockMode.Locked || Time.time < nextSwing)
            return;

        if (mouse.leftButton.wasPressedThisFrame)
            Attack(slashRange, 0.42f, 78f, 0f);
        else if (mouse.rightButton.wasPressedThisFrame)
            Attack(stabRange, 0.85f, -12f, 1f);
    }

    void Attack(float range, float cooldown, float swingAmount, float pokeAmount)
    {
        nextSwing = Time.time + cooldown;
        swing = swingAmount;
        poke = pokeAmount;
        if (audioSource != null && swingClip != null)
            audioSource.PlayOneShot(swingClip, 0.7f);

        var camera = Camera.main;
        if (camera == null)
            return;

        if (!Physics.Raycast(camera.transform.position, camera.transform.forward, out var hit, range, ~0, QueryTriggerInteraction.Ignore))
            return;

        var target = hit.collider.GetComponentInParent<OrbPickup>();
        if (target == null)
            return;

        if (audioSource != null && hitClip != null)
            audioSource.PlayOneShot(hitClip, 0.9f);
        target.Collect();
    }

    void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.label)
        {
            fontSize = 22,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = Color.white }
        };

        var center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        GUI.Label(new Rect(center.x - 8f, center.y - 14f, 16f, 28f), "+", style);
        style.alignment = TextAnchor.LowerRight;
        GUI.Label(new Rect(Screen.width - 260f, Screen.height - 64f, 230f, 36f), "PUUKKO", style);
    }

    void BuildModel()
    {
        var steel = new Color(0.78f, 0.8f, 0.82f);
        var edge = new Color(0.9f, 0.91f, 0.93f);
        var handle = new Color(0.08f, 0.07f, 0.06f);
        var guard = new Color(0.2f, 0.2f, 0.21f);

        Part("Handle", PrimitiveType.Cube, new Vector3(0f, -0.02f, -0.02f), new Vector3(0.028f, 0.04f, 0.12f), handle);
        Part("Guard", PrimitiveType.Cube, new Vector3(0f, 0f, 0.05f), new Vector3(0.07f, 0.055f, 0.016f), guard);
        Part("Blade", PrimitiveType.Cube, new Vector3(0f, 0.004f, 0.2f), new Vector3(0.012f, 0.028f, 0.28f), steel);
        Part("Edge", PrimitiveType.Cube, new Vector3(0f, -0.012f, 0.2f), new Vector3(0.008f, 0.008f, 0.27f), edge);
        Part("Tip", PrimitiveType.Cube, new Vector3(0f, 0.002f, 0.35f), new Vector3(0.008f, 0.016f, 0.04f), steel);
    }

    void Part(string name, PrimitiveType type, Vector3 position, Vector3 scale, Color color)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(transform, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        Object.Destroy(part.GetComponent<Collider>());
        GameBootstrap.Paint(part, color);
    }

    static AudioClip MakeSwingClip()
    {
        const int sampleRate = 44100;
        var samples = (int)(sampleRate * 0.16f);
        var data = new float[samples];
        for (var i = 0; i < samples; i++)
        {
            var t = i / (float)sampleRate;
            var noise = Hash(i * 13 + 3);
            var air = noise * Mathf.Sin(t * 28f) * Mathf.Exp(-t * 10f);
            data[i] = air * 0.55f;
        }

        var clip = AudioClip.Create("knife-swing", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static AudioClip MakeHitClip()
    {
        const int sampleRate = 44100;
        var samples = (int)(sampleRate * 0.12f);
        var data = new float[samples];
        for (var i = 0; i < samples; i++)
        {
            var t = i / (float)sampleRate;
            var noise = Hash(i * 29 + 5);
            var thud = Mathf.Sin(t * 140f * Mathf.PI * 2f) * Mathf.Exp(-t * 22f);
            data[i] = (float)System.Math.Tanh((noise * Mathf.Exp(-t * 30f) * 0.6f + thud) * 1.5f) * 0.8f;
        }

        var clip = AudioClip.Create("knife-hit", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static float Hash(int n)
    {
        n = (n << 13) ^ n;
        var value = (n * (n * n * 15731 + 789221) + 1376312589) & 0x7fffffff;
        return value / 1073741824f - 1f;
    }
}
