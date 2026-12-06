using UnityEngine;
using UnityEngine.InputSystem;

public class Ak47 : MonoBehaviour
{
    public int magazineSize = 30;
    public float shotsPerSecond = 10f;
    public float reloadTime = 1.15f;

    int ammo;
    float nextShotTime;
    float reloadDoneTime;
    float recoil;
    Transform muzzle;
    GameObject flash;
    AudioSource audioSource;
    AudioClip shotClip;

    public bool IsReloading => Time.time < reloadDoneTime;

    void Awake()
    {
        ammo = magazineSize;
        BuildModel();
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        shotClip = MakeShotClip();
    }

    void Update()
    {
        recoil = Mathf.Lerp(recoil, 0f, Time.deltaTime * 10f);
        transform.localRotation = Quaternion.Euler(-recoil, 4f, 0f);
        if (flash != null && flash.activeSelf && Time.time > nextShotTime - (1f / shotsPerSecond) + 0.04f)
            flash.SetActive(false);

        if (reloadDoneTime > 0f && Time.time >= reloadDoneTime)
        {
            ammo = magazineSize;
            reloadDoneTime = 0f;
        }

        var session = FindAnyObjectByType<GameSession>();
        if (session != null && !session.Playing)
            return;

        var mouse = Mouse.current;
        var keyboard = Keyboard.current;
        if (mouse == null || keyboard == null || Cursor.lockState != CursorLockMode.Locked)
            return;

        if (keyboard.rKey.wasPressedThisFrame && ammo < magazineSize && !IsReloading)
            reloadDoneTime = Time.time + reloadTime;

        if (IsReloading)
            return;

        if (ammo <= 0)
        {
            reloadDoneTime = Time.time + reloadTime;
            return;
        }

        if (mouse.leftButton.isPressed && Time.time >= nextShotTime)
            Fire();
    }

    void Fire()
    {
        ammo--;
        nextShotTime = Time.time + 1f / shotsPerSecond;
        recoil = Mathf.Min(recoil + 3.5f, 14f);
        if (flash != null)
            flash.SetActive(true);
        if (audioSource != null && shotClip != null)
            audioSource.PlayOneShot(shotClip, 1f);

        var camera = Camera.main;
        if (camera == null)
            return;

        if (!Physics.Raycast(camera.transform.position, camera.transform.forward, out var hit, 80f, ~0, QueryTriggerInteraction.Ignore))
            return;

        var orb = hit.collider.GetComponentInParent<OrbPickup>();
        if (orb != null)
            orb.Collect();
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

        var ammoText = IsReloading ? "Ladataan..." : ammo + " / ∞";
        style.alignment = TextAnchor.LowerRight;
        GUI.Label(new Rect(Screen.width - 260f, Screen.height - 64f, 230f, 36f), "AK-47  " + ammoText, style);
    }

    void BuildModel()
    {
        var metal = new Color(0.12f, 0.12f, 0.13f);
        var wood = new Color(0.46f, 0.28f, 0.12f);
        var dark = new Color(0.08f, 0.08f, 0.09f);

        Part("Receiver", PrimitiveType.Cube, new Vector3(0f, 0f, 0.16f), new Vector3(0.05f, 0.07f, 0.28f), metal);
        Part("Cover", PrimitiveType.Cube, new Vector3(0f, 0.035f, 0.14f), new Vector3(0.046f, 0.02f, 0.22f), metal);
        Part("Stock", PrimitiveType.Cube, new Vector3(0f, 0f, -0.08f), new Vector3(0.04f, 0.075f, 0.24f), wood);
        Part("Grip", PrimitiveType.Cube, new Vector3(0f, -0.07f, 0.04f), new Vector3(0.035f, 0.1f, 0.04f), wood, new Vector3(18f, 0f, 0f));
        Part("Magazine", PrimitiveType.Cube, new Vector3(0f, -0.09f, 0.14f), new Vector3(0.03f, 0.14f, 0.045f), dark, new Vector3(-12f, 0f, 0f));
        Part("Handguard", PrimitiveType.Cube, new Vector3(0f, 0f, 0.4f), new Vector3(0.04f, 0.045f, 0.2f), wood);
        Part("Barrel", PrimitiveType.Cylinder, new Vector3(0f, 0.012f, 0.62f), new Vector3(0.018f, 0.16f, 0.018f), metal, new Vector3(90f, 0f, 0f));
        Part("GasTube", PrimitiveType.Cylinder, new Vector3(0f, 0.04f, 0.48f), new Vector3(0.012f, 0.1f, 0.012f), metal, new Vector3(90f, 0f, 0f));
        Part("FrontSight", PrimitiveType.Cube, new Vector3(0f, 0.045f, 0.74f), new Vector3(0.012f, 0.04f, 0.012f), metal);
        Part("RearSight", PrimitiveType.Cube, new Vector3(0f, 0.06f, 0.08f), new Vector3(0.012f, 0.025f, 0.02f), metal);

        var muzzleObject = new GameObject("Muzzle");
        muzzleObject.transform.SetParent(transform, false);
        muzzleObject.transform.localPosition = new Vector3(0f, 0.012f, 0.8f);
        muzzle = muzzleObject.transform;

        flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        flash.name = "MuzzleFlash";
        flash.transform.SetParent(muzzle, false);
        flash.transform.localScale = Vector3.one * 0.08f;
        Object.Destroy(flash.GetComponent<Collider>());
        GameBootstrap.Paint(flash, new Color(1f, 0.75f, 0.2f), 6f);
        flash.SetActive(false);
    }

    void Part(string name, PrimitiveType type, Vector3 position, Vector3 scale, Color color, Vector3 euler = default)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(transform, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.transform.localRotation = Quaternion.Euler(euler);
        Object.Destroy(part.GetComponent<Collider>());
        GameBootstrap.Paint(part, color);
    }

    static AudioClip MakeShotClip()
    {
        const int sampleRate = 44100;
        const float length = 0.2f;
        var samples = (int)(sampleRate * length);
        var clip = AudioClip.Create("ak-shot", samples, 1, sampleRate, false);
        var data = new float[samples];
        var knockPhase = 0.0;

        for (var i = 0; i < samples; i++)
        {
            var t = i / (float)sampleRate;
            var noise = Hash(i * 19 + 7);
            var crack = noise * Mathf.Exp(-t * 42f);
            var body = noise * Mathf.Exp(-t * 12f) * 0.45f;
            knockPhase += (168.0 - t * 320.0) / sampleRate;
            var knock = Mathf.Sin((float)(knockPhase * Mathf.PI * 2.0)) * Mathf.Exp(-t * 18f) * 0.75f;
            var ring = Mathf.Sin(t * 860f * Mathf.PI * 2f) * Mathf.Exp(-t * 34f) * 0.16f;
            var click = t < 0.0035f ? 0.9f : 0f;
            var sample = (float)System.Math.Tanh((crack * 0.9f + body + knock + ring + click) * 1.7);
            data[i] = sample * 0.95f;
        }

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
