using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(20)]
public class PlatformerGame : MonoBehaviour
{
    public static PlatformerGame I { get; private set; }

    public float timeLeft = 120f;
    public bool playing = true;
    public float CameraX { get; private set; }
    public float OriginCameraX { get; private set; }

    public Vector2 spawn;
    public float levelRight = 190f;

    static int stage = 1;

    PlayerController player;
    Camera cam;
    Vector3 cameraVelocity;
    float shake;
    bool cameraReady;

    AudioSource audioSource;
    AudioSource musicSource;
    AudioClip jumpClip;
    AudioClip hurtClip;
    AudioClip checkpointClip;
    AudioClip loseClip;

    Text timerText;
    Text objectiveText;
    GameObject endPanel;
    Text endTitle;
    Text endDetail;
    Text endHint;

    Transform sign;
    bool won;

    static readonly Color[] ConfettiColors =
    {
        new Color(0.16f, 0.27f, 0.55f),
        new Color(0.95f, 0.86f, 0.62f),
        new Color(0.86f, 0.28f, 0.27f),
        new Color(0.96f, 0.96f, 0.98f),
        new Color(0.28f, 0.62f, 0.95f)
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindAnyObjectByType<PlatformerGame>() != null)
            return;

        var host = new GameObject("KELA Platformer");
        host.AddComponent<PlatformerGame>();
    }

    void Awake()
    {
        I = this;
        SpriteBank.Load();
        BuildAudio();
        BuildCamera();
        BuildBackdrop();
        BuildLevel();
        BuildPlayer();
        BuildUi();
        SnapCamera();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            Restart();
            return;
        }

        if (!playing)
            return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            Lose();
        }

        RefreshTimer();
    }

    void LateUpdate()
    {
        if (player == null || cam == null)
            return;

        Vector3 target = player.transform.position + new Vector3(player.Facing * 1.7f, 1.45f, 0f);
        Vector3 current = cameraReady ? cam.transform.position : target;
        Vector3 next = Vector3.SmoothDamp(current, target, ref cameraVelocity, 0.18f);
        cameraReady = true;

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        float minX = halfW - 0.4f;
        float maxX = Mathf.Max(minX, levelRight - halfW + 0.6f);
        next.x = Mathf.Clamp(next.x, minX, maxX);
        next.y = Mathf.Clamp(next.y, 1.55f, 14f);
        CameraX = next.x;

        if (shake > 0f)
        {
            next.x += Random.Range(-shake, shake);
            next.y += Random.Range(-shake, shake);
            shake = Mathf.MoveTowards(shake, 0f, Time.deltaTime * 0.9f);
        }

        next.z = -10f;
        cam.transform.position = next;
    }

    public void PlayJump()
    {
        audioSource.PlayOneShot(jumpClip);
    }

    public void Claim(Checkpoint checkpoint)
    {
        spawn = checkpoint.spawnPoint;
        if (checkpoint.claimed)
            return;

        checkpoint.claimed = true;
        if (checkpoint.flagRenderer != null)
            checkpoint.flagRenderer.color = new Color(1f, 0.92f, 0.55f);
        audioSource.PlayOneShot(checkpointClip);
    }

    public void Respawn()
    {
        if (!playing || player.invulnerable > 0f)
            return;

        player.invulnerable = 0.75f;
        player.transform.SetParent(null, true);
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        body.position = spawn;
        player.transform.position = spawn;
        body.linearVelocity = Vector2.zero;
        shake = 0.2f;
        audioSource.PlayOneShot(hurtClip);
    }

    public void Win()
    {
        if (!playing)
            return;

        playing = false;
        player.Lock();
        if (stage < 2)
        {
            stage = 2;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        won = true;
        timerText.color = new Color(0.65f, 1f, 0.72f);
        objectiveText.text = "";
        ShowEnd("Pääsit maaliin", "Aikaa jäi " + timeLeft.ToString("0.0") + " sekuntia.", "Paina R ja pelaa uudelleen");
        Confetti();
        StartCoroutine(Fanfare());
    }

    public void Lose()
    {
        if (!playing)
            return;

        playing = false;
        timeLeft = 0f;
        player.Lock();
        RefreshTimer();
        timerText.color = new Color(1f, 0.45f, 0.4f);
        objectiveText.text = "";
        ShowEnd("Aika loppui", "KELA-kyltti on yhä edessä.", "Paina R ja yritä uudelleen");
        audioSource.PlayOneShot(loseClip);
    }

    void Restart()
    {
        if (won)
            stage = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void BuildCamera()
    {
        cam = Camera.main;
        if (cam == null)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }

        cam.orthographic = true;
        cam.orthographicSize = 5.05f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.58f, 0.8f, 0.95f);
        if (cam.GetComponent<AudioListener>() == null)
            cam.gameObject.AddComponent<AudioListener>();
    }

    void SnapCamera()
    {
        Vector3 pos = new Vector3(Mathf.Max(spawn.x, 6f), 2.1f, -10f);
        cam.transform.position = pos;
        CameraX = pos.x;
        OriginCameraX = pos.x;
    }

    void BuildBackdrop()
    {
        Stretch(SpriteBank.Pixel, new Color(0.08f, 0.13f, 0.24f), new Vector2(110f, -7.2f), new Vector2(280f, 12f), -40);

        for (int i = 0; i < 8; i++)
            Backdrop(SpriteBank.HillFar, -8f + i * 28f, -1.15f, 0.72f, 0f, -30, new Vector3(1.15f, 1f, 1f));

        for (int i = 0; i < 7; i++)
            Backdrop(SpriteBank.Hill, i * 32f, -0.85f, 0.45f, 0f, -20, Vector3.one);

        float[] cloudX = { 4f, 22f, 41f, 63f, 88f, 112f, 136f, 160f, 184f };
        float[] cloudY = { 4.6f, 5.5f, 4.1f, 5.8f, 4.4f, 5.3f, 4.2f, 5.6f, 4.8f };
        for (int i = 0; i < cloudX.Length; i++)
            Backdrop(SpriteBank.Cloud, cloudX[i], cloudY[i], 0.78f, 0.18f, -12, Vector3.one * (i % 2 == 0 ? 1f : 0.8f));
    }

    void Backdrop(Sprite sprite, float x, float y, float follow, float bob, int order, Vector3 scale)
    {
        var go = new GameObject(sprite.name);
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = order;
        SpriteBank.Apply(renderer);
        go.transform.localScale = scale;
        var parallax = go.AddComponent<Parallax>();
        parallax.anchorX = x;
        parallax.height = y;
        parallax.follow = follow;
        parallax.bob = bob;
        go.transform.position = new Vector3(x, y, 0f);
    }

    void BuildLevel()
    {
        if (stage <= 1)
            BuildLevel1();
        else
            BuildLevel2();
    }

    void BuildLevel1()
    {
        spawn = new Vector2(2.1f, 0.12f);

        // Opening run, then a few gaps so the jump lands before the clock matters.
        Solid(0f, 0f, 16f);
        Bush(6.5f, 0f);
        Solid(19.6f, 0f, 6f);
        Solid(29f, 0f, 5.2f);
        Solid(37.4f, 1.8f, 5f);
        Solid(45.6f, 1.8f, 11f);
        Spikes(48.3f, 1.8f);
        Spikes(51.6f, 1.8f);
        Spikes(54.9f, 1.8f);
        Bush(46.4f, 1.8f);

        Solid(60.2f, 1.8f, 4f);
        Solid(67f, 3.5f, 4.6f);
        Solid(74.4f, 5.1f, 5.2f);
        Flag(76.2f, 5.1f);

        Solid(82.4f, 5.1f, 3.6f);
        Solid(89f, 3.6f, 5f);

        Solid(97f, 4.9f, 6f);
        Solid(106f, 6.3f, 4.6f);
        Flag(107.6f, 6.3f);
        Bush(98.2f, 4.9f);

        Solid(113.4f, 6.3f, 3.4f);
        Solid(119.8f, 4.7f, 5.4f);

        Solid(128.6f, 6.3f, 4.4f);
        Solid(136.2f, 7.9f, 9f);
        Bush(137.4f, 7.9f);
        PlaceSign(141.6f, 7.9f);

        levelRight = 148f;
    }

    void BuildLevel2()
    {
        spawn = new Vector2(2.1f, 0.12f);

        // The first shuttle is the opening obstacle. Spikes come later, inset on long platforms.
        Solid(0f, 0f, 12f);
        Bush(5.2f, 0f);
        Mover(15.4f, 0.05f, 3.6f, new Vector2(8.5f, 0f), 3.1f, 0f);

        Solid(28.9f, 0.1f, 12f);
        Flag(30.6f, 0.1f);
        Spikes(33.4f, 0.1f);
        Spikes(36.2f, 0.1f);

        Solid(44.3f, 0.1f, 4.5f);
        Mover(52.2f, 0.15f, 3.3f, new Vector2(0f, 3.1f), 3.3f, 0.4f);

        Solid(57.2f, 3.1f, 13f);
        Bush(58.6f, 3.1f);
        Spikes(62.4f, 3.1f);
        Spikes(65.2f, 3.1f);

        Mover(73.8f, 3.15f, 3.5f, new Vector2(8.8f, 0f), 3f, 1.1f);
        Solid(87.5f, 3.15f, 5.5f);
        Flag(90f, 3.15f);

        Solid(96.4f, 3.15f, 4f);
        Mover(103.8f, 3.15f, 3.2f, new Vector2(0f, 2.7f), 3.2f, 0.3f);

        Solid(108.6f, 5.7f, 9f);
        Bush(109.8f, 5.7f);
        PlaceSign(113.4f, 5.7f);

        levelRight = 120f;
    }

    void BuildPlayer()
    {
        var go = new GameObject("Player");
        go.layer = LayerMask.NameToLayer("Ignore Raycast");
        go.transform.position = spawn;

        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = SpriteBank.PlayerIdle;
        renderer.sortingOrder = 10;
        SpriteBank.Apply(renderer);

        var box = go.AddComponent<BoxCollider2D>();
        box.size = new Vector2(0.46f, 1.72f);
        box.offset = new Vector2(0.02f, 0.86f);
        box.sharedMaterial = SpriteBank.Slippery;

        var body = go.AddComponent<Rigidbody2D>();
        body.position = spawn;
        body.gravityScale = 3.3f;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.sharedMaterial = SpriteBank.Slippery;

        player = go.AddComponent<PlayerController>();
    }

    void Solid(float x, float top, float width, float thickness = 1f)
    {
        Platform(SpriteBank.Ground, x, top, width, thickness, false, Vector2.zero, 0f, 0f);
    }

    void Mover(float x, float top, float width, Vector2 travel, float period, float phase)
    {
        float thickness = 0.62f;
        GameObject go = Platform(SpriteBank.Stone, x, top, width, thickness, true, travel, period, phase);
        go.name = "MovingPlatform";
    }

    GameObject Platform(Sprite sprite, float x, float top, float width, float thickness, bool moving, Vector2 travel, float period, float phase)
    {
        var go = new GameObject(moving ? "Mover" : "Platform");
        float centerX = x + width * 0.5f;
        float centerY = top - thickness * 0.5f;
        go.transform.position = new Vector3(centerX, centerY, 0f);

        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = new Vector2(width, thickness);
        renderer.sortingOrder = 0;
        SpriteBank.Apply(renderer);

        var box = go.AddComponent<BoxCollider2D>();
        box.size = new Vector2(width, thickness);
        box.sharedMaterial = SpriteBank.Slippery;

        if (moving)
        {
            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0f;
            var mover = go.AddComponent<MovingPlatform>();
            mover.origin = new Vector2(centerX, centerY);
            mover.travel = travel;
            mover.period = period;
            mover.phase = phase;
        }

        return go;
    }

    void Spikes(float x, float surface)
    {
        var go = new GameObject("Spikes");
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = SpriteBank.Spike;
        renderer.sortingOrder = 5;
        SpriteBank.Apply(renderer);
        float height = renderer.sprite.bounds.size.y;
        go.transform.position = new Vector3(x, surface, 0f);

        var box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(0.72f, height * 0.62f);
        box.offset = new Vector2(0f, height * 0.34f);
        go.AddComponent<Hazard>();
    }

    void Flag(float x, float surface)
    {
        var go = new GameObject("Checkpoint");
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = SpriteBank.Flag;
        renderer.sortingOrder = 4;
        SpriteBank.Apply(renderer);
        go.transform.position = new Vector3(x, surface, 0f);

        var box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(0.9f, 1.7f);
        box.offset = new Vector2(0.35f, 0.85f);

        var checkpoint = go.AddComponent<Checkpoint>();
        checkpoint.spawnPoint = new Vector2(x + 0.85f, surface + 0.12f);
        checkpoint.flagRenderer = renderer;
    }

    void Bush(float x, float surface)
    {
        var go = new GameObject("Bush");
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = SpriteBank.Bush;
        renderer.sortingOrder = 3;
        SpriteBank.Apply(renderer);
        go.transform.position = new Vector3(x, surface, 0f);
    }

    void PlaceSign(float x, float surface)
    {
        var go = new GameObject("KELA");
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = SpriteBank.Sign;
        renderer.sortingOrder = 12;
        SpriteBank.Apply(renderer);
        go.transform.position = new Vector3(x, surface, 0f);
        sign = go.transform;

        var box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        Bounds bounds = renderer.bounds;
        box.size = bounds.size;
        box.offset = (Vector2)(bounds.center - go.transform.position);
        go.AddComponent<GoalZone>();
    }

    void Stretch(Sprite sprite, Color color, Vector2 center, Vector2 size, int order)
    {
        var go = new GameObject("Backdrop");
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = order;
        SpriteBank.Apply(renderer);
        float unit = sprite.bounds.size.x;
        go.transform.localScale = new Vector3(size.x / unit, size.y / unit, 1f);
        go.transform.position = center;
    }

    void BuildUi()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        var canvasGo = new GameObject("HUD");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        timerText = MakeText("Timer", canvasGo.transform, font, 72, FontStyle.Bold, TextAnchor.UpperCenter, new Vector2(700f, 90f));
        Anchor(timerText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -18f));

        objectiveText = MakeText("Objective", canvasGo.transform, font, 30, FontStyle.Bold, TextAnchor.UpperCenter, new Vector2(900f, 50f));
        objectiveText.text = stage <= 1
            ? "Taso 1. Pääse KELA-kyltille 60 sekunnissa"
            : "Taso 2. Pääse KELA-kyltille 60 sekunnissa";
        objectiveText.color = new Color(1f, 0.95f, 0.82f);
        Anchor(objectiveText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -100f));

        Text controls = MakeText("Controls", canvasGo.transform, font, 24, FontStyle.Normal, TextAnchor.LowerCenter, new Vector2(1400f, 44f));
        controls.text = "A D tai nuolet: liiku      välilyönti: hyppää      R: alusta";
        controls.color = new Color(1f, 1f, 1f, 0.92f);
        Anchor(controls.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 22f));

        endPanel = new GameObject("EndPanel");
        endPanel.transform.SetParent(canvasGo.transform, false);
        var panelImage = endPanel.AddComponent<Image>();
        panelImage.color = new Color(0.06f, 0.09f, 0.16f, 0.82f);
        var panelRect = endPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(820f, 340f);

        endTitle = MakeText("EndTitle", endPanel.transform, font, 64, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(760f, 90f));
        endTitle.rectTransform.anchoredPosition = new Vector2(0f, 70f);
        endDetail = MakeText("EndDetail", endPanel.transform, font, 30, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(760f, 50f));
        endDetail.rectTransform.anchoredPosition = new Vector2(0f, -10f);
        endHint = MakeText("EndHint", endPanel.transform, font, 26, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(760f, 44f));
        endHint.color = new Color(1f, 0.92f, 0.62f);
        endHint.rectTransform.anchoredPosition = new Vector2(0f, -78f);
        endPanel.SetActive(false);

        RefreshTimer();
    }

    void RefreshTimer()
    {
        timerText.text = timeLeft.ToString("0.0");
        if (!playing)
            return;

        if (timeLeft <= 10f)
            timerText.color = new Color(1f, 0.38f, 0.34f);
        else if (timeLeft <= 20f)
            timerText.color = new Color(1f, 0.82f, 0.35f);
        else
            timerText.color = Color.white;

        float pulse = timeLeft <= 10f ? 1f + Mathf.Sin(Time.time * 8f) * 0.05f : 1f;
        timerText.rectTransform.localScale = new Vector3(pulse, pulse, 1f);
    }

    void ShowEnd(string title, string detail, string hint)
    {
        endTitle.text = title;
        endDetail.text = detail;
        endHint.text = hint;
        endPanel.SetActive(true);
    }

    static Text MakeText(string name, Transform parent, Font font, int size, FontStyle style, TextAnchor anchor, Vector2 rectSize)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.fontStyle = style;
        text.alignment = anchor;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.rectTransform.sizeDelta = rectSize;
        var outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.8f);
        outline.effectDistance = new Vector2(2f, -2f);
        return text;
    }

    static void Anchor(RectTransform rect, Vector2 min, Vector2 max, Vector2 position)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.pivot = new Vector2(0.5f, min.y > 0.5f ? 1f : 0f);
        rect.anchoredPosition = position;
    }

    void BuildAudio()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.volume = 0.35f;
        musicSource.clip = Resources.Load<AudioClip>("bgm");
        if (musicSource.clip != null)
            musicSource.Play();

        jumpClip = Tone(620f, 0.09f, 0.18f);
        hurtClip = Tone(150f, 0.22f, 0.22f);
        checkpointClip = Tone(740f, 0.12f, 0.18f);
        loseClip = Tone(110f, 0.45f, 0.22f);
    }

    IEnumerator Fanfare()
    {
        float[] notes = { 523f, 659f, 784f, 1046f };
        foreach (float note in notes)
        {
            audioSource.PlayOneShot(Tone(note, 0.2f, 0.2f));
            yield return new WaitForSeconds(0.13f);
        }
    }

    void Confetti()
    {
        Vector3 origin = sign != null ? sign.position + Vector3.up * 2.2f : player.transform.position;
        for (int i = 0; i < 36; i++)
        {
            var bit = new GameObject("Confetti");
            var renderer = bit.AddComponent<SpriteRenderer>();
            renderer.sprite = SpriteBank.Pixel;
            renderer.color = ConfettiColors[i % ConfettiColors.Length];
            renderer.sortingOrder = 40;
            SpriteBank.Apply(renderer);
            bit.transform.position = origin;
            bit.transform.localScale = Vector3.one * Random.Range(0.12f, 0.28f);
            var body = bit.AddComponent<Rigidbody2D>();
            body.gravityScale = 1.1f;
            body.linearVelocity = new Vector2(Random.Range(-5.5f, 5.5f), Random.Range(3.5f, 8.5f));
            body.angularVelocity = Random.Range(-360f, 360f);
        }
    }

    static AudioClip Tone(float frequency, float duration, float volume)
    {
        const int rate = 44100;
        int samples = Mathf.CeilToInt(rate * duration);
        var data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)rate;
            float envelope = 1f - (t / duration);
            envelope *= envelope;
            data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * volume;
        }

        var clip = AudioClip.Create("tone", samples, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
