using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Builds the arena on play and runs a first-to-two side-view match.
/// </summary>
public class FightMatch : MonoBehaviour
{
    enum Phase { Intro, Fight, RoundEnd, MatchEnd }

    Fighter p1;
    Fighter p2;
    Camera cam;
    Phase phase;
    float phaseTime;
    float timer;
    float hitStop;
    int roundNumber = 1;
    bool scoredRound;
    string banner = "";
    AudioSource audioSource;
    AudioClip hitClip, blockClip, koClip;
    readonly List<Spark> sparks = new List<Spark>();

    Text bannerText;
    Text timerText;
    Text comboText;
    Text p1Name;
    Text p2Name;
    Image p1Fill;
    Image p2Fill;
    Image[] p1Pips;
    Image[] p2Pips;

    struct Spark
    {
        public Transform transform;
        public float life;
    }

    void Awake()
    {
        EnsureLight();
        EnsureCamera();
        BuildArena();
        BuildFighters();
        BuildHud();
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        hitClip = Tone(110f, 0.09f, true);
        blockClip = Tone(640f, 0.05f, false);
        koClip = Tone(70f, 0.45f, false);
    }

    void Start()
    {
        BeginMatch();
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (hitStop > 0f)
            hitStop -= Time.unscaledDeltaTime;
        bool frozen = hitStop > 0f;
        float fighterDt = frozen ? 0f : dt;

        UpdatePhase(dt);
        bool locked = phase != Phase.Fight;
        p1.Tick(fighterDt, locked);
        p2.Tick(fighterDt, locked);
        if (!frozen)
        {
            Separate();
            Resolve(p1, p2);
            Resolve(p2, p1);
            if (phase == Phase.Fight && timer > 0f)
                timer -= dt;
            CheckRoundEnd();
        }

        TickSparks(Time.unscaledDeltaTime);
        RefreshHud();
        ReadCpuToggle();
        ReadRematch();
    }

    void LateUpdate()
    {
        if (cam == null || p1 == null || p2 == null)
            return;
        Vector3 a = p1.transform.position;
        Vector3 b = p2.transform.position;
        float span = Mathf.Abs(a.x - b.x);
        float z = -8.6f - Mathf.Max(0f, span - 3f) * 0.5f;
        Vector3 desired = new Vector3((a.x + b.x) * 0.5f, 1.9f, z);
        cam.transform.position = Vector3.Lerp(cam.transform.position, desired, 1f - Mathf.Exp(-5.5f * Time.deltaTime));
        cam.transform.LookAt(new Vector3(desired.x, 1.15f, 0.2f));
    }

    void BeginMatch()
    {
        p1.Rounds = 0;
        p2.Rounds = 0;
        roundNumber = 1;
        StartRound();
    }

    void StartRound()
    {
        p1.ResetFighter(new Vector3(-2.6f, 0f, 0f), true);
        p2.ResetFighter(new Vector3(2.6f, 0f, 0f), false);
        timer = FightRules.RoundTime;
        phase = Phase.Intro;
        phaseTime = 0f;
        scoredRound = false;
        banner = "ROUND " + roundNumber;
    }

    void UpdatePhase(float dt)
    {
        phaseTime += dt;
        if (phase == Phase.Intro)
        {
            banner = phaseTime < 1.05f ? "ROUND " + roundNumber : "FIGHT!";
            if (phaseTime >= 1.7f)
            {
                phase = Phase.Fight;
                phaseTime = 0f;
                banner = "";
                timer = FightRules.RoundTime;
            }
        }
        else if (phase == Phase.RoundEnd && phaseTime >= 2.3f)
        {
            if (p1.Rounds >= FightRules.WinsNeeded || p2.Rounds >= FightRules.WinsNeeded)
            {
                phase = Phase.MatchEnd;
                phaseTime = 0f;
                Fighter champ = p1.Rounds >= p2.Rounds ? p1 : p2;
                banner = champ.Name + "\nWINS";
                champ.ForceWin();
            }
            else
            {
                if (scoredRound)
                    roundNumber++;
                StartRound();
            }
        }
    }

    void CheckRoundEnd()
    {
        if (phase != Phase.Fight)
            return;
        bool p1Down = p1.Health <= 0f;
        bool p2Down = p2.Health <= 0f;
        if (!p1Down && !p2Down && timer > 0f)
            return;

        phase = Phase.RoundEnd;
        phaseTime = 0f;
        if (p1Down && p2Down)
        {
            banner = "DOUBLE K.O.";
            p1.ForceDown();
            p2.ForceDown();
            audioSource.PlayOneShot(koClip);
            return;
        }

        if (p1Down || p2Down)
        {
            Fighter winner = p1Down ? p2 : p1;
            Fighter loser = p1Down ? p1 : p2;
            winner.Rounds++;
            scoredRound = true;
            winner.ForceWin();
            loser.ForceDown();
            banner = "K.O.";
            audioSource.PlayOneShot(koClip);
            return;
        }

        banner = "TIME UP";
        if (Mathf.Abs(p1.Health - p2.Health) < 0.5f)
        {
            banner = "TIME UP\nDRAW";
            return;
        }

        Fighter ahead = p1.Health > p2.Health ? p1 : p2;
        ahead.Rounds++;
        scoredRound = true;
        ahead.ForceWin();
    }

    void Resolve(Fighter attacker, Fighter defender)
    {
        if (!attacker.PollHit(defender, out Fighter.HitConnect hit))
            return;
        attacker.CommitHit(defender, hit);
        SpawnSpark(hit.point, hit.blocked ? new Color(0.85f, 0.9f, 1f) : new Color(1f, 0.82f, 0.2f));
        audioSource.PlayOneShot(hit.blocked ? blockClip : hitClip);
        hitStop = hit.blocked ? 0.03f : 0.05f;
    }

    void Separate()
    {
        Vector3 a = p1.transform.position;
        Vector3 b = p2.transform.position;
        float dx = b.x - a.x;
        const float min = 0.82f;
        if (Mathf.Abs(dx) < min)
        {
            float push = (min - Mathf.Abs(dx)) * 0.5f;
            float sign = dx >= 0f ? 1f : -1f;
            a.x -= sign * push;
            b.x += sign * push;
        }
        a.x = Mathf.Clamp(a.x, -FightRules.ArenaX, FightRules.ArenaX);
        b.x = Mathf.Clamp(b.x, -FightRules.ArenaX, FightRules.ArenaX);
        p1.transform.position = a;
        p2.transform.position = b;
    }

    void ReadCpuToggle()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.f1Key.wasPressedThisFrame)
            p2.AutoFight = !p2.AutoFight;
    }

    void ReadRematch()
    {
        if (phase != Phase.MatchEnd)
            return;
        Keyboard keyboard = Keyboard.current;
        bool enter = keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame);
        bool pad = Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame;
        if (enter || pad)
            BeginMatch();
    }

    void BuildFighters()
    {
        p1 = CreateFighter(0, new Fighter.Style
        {
            name = "SHEN",
            torso = new Color(0.1f, 0.52f, 0.26f),
            legs = new Color(0.72f, 0.1f, 0.14f),
            skin = new Color(0.84f, 0.64f, 0.46f),
            hair = new Color(0.06f, 0.05f, 0.05f),
            boots = new Color(0.08f, 0.08f, 0.1f),
            gloves = new Color(0.84f, 0.64f, 0.46f),
            mask = false
        });
        p2 = CreateFighter(1, new Fighter.Style
        {
            name = "KAISER",
            torso = new Color(0.93f, 0.76f, 0.58f),
            legs = new Color(0.16f, 0.26f, 0.78f),
            skin = new Color(0.93f, 0.74f, 0.52f),
            hair = new Color(0.9f, 0.52f, 0.1f),
            boots = new Color(0.95f, 0.74f, 0.16f),
            gloves = new Color(0.95f, 0.74f, 0.16f),
            mask = true
        });
        p1.Opponent = p2;
        p2.Opponent = p1;
        p2.AutoFight = true;
    }

    Fighter CreateFighter(int index, Fighter.Style style)
    {
        var go = new GameObject(style.name);
        go.transform.SetParent(transform, false);
        var fighter = go.AddComponent<Fighter>();
        fighter.Init(index, style);
        return fighter;
    }

    void EnsureLight()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.62f, 0.76f, 0.95f);
        RenderSettings.ambientEquatorColor = new Color(0.5f, 0.46f, 0.4f);
        RenderSettings.ambientGroundColor = new Color(0.22f, 0.18f, 0.14f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.62f, 0.76f, 0.92f);
        RenderSettings.fogStartDistance = 16f;
        RenderSettings.fogEndDistance = 48f;
        QualitySettings.shadowDistance = 40f;

        Light sun = RenderSettings.sun;
        if (sun == null)
        {
            var existing = FindAnyObjectByType<Light>();
            sun = existing;
        }
        if (sun == null)
        {
            var go = new GameObject("Sun");
            sun = go.AddComponent<Light>();
            sun.type = LightType.Directional;
            go.transform.rotation = Quaternion.Euler(52f, -32f, 0f);
        }
        sun.color = new Color(1f, 0.96f, 0.86f);
        sun.intensity = 1.35f;
        sun.shadows = LightShadows.Soft;
        RenderSettings.sun = sun;
    }

    void EnsureCamera()
    {
        cam = Camera.main;
        if (cam == null)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
        }
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 30f;
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 80f;
        cam.transform.position = new Vector3(0f, 1.9f, -9f);
        cam.transform.rotation = Quaternion.Euler(8f, 0f, 0f);
        cam.backgroundColor = new Color(0.45f, 0.68f, 0.9f);
    }

    void BuildArena()
    {
        var root = new GameObject("Arena").transform;
        root.SetParent(transform, false);

        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.SetParent(root, false);
        floor.transform.localScale = new Vector3(1.8f, 1f, 1.15f);
        Destroy(floor.GetComponent<Collider>());
        var floorRenderer = floor.GetComponent<MeshRenderer>();
        floorRenderer.sharedMaterial = Checker();
        floorRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        floorRenderer.receiveShadows = true;

        var baseDeck = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseDeck.name = "Deck";
        baseDeck.transform.SetParent(root, false);
        baseDeck.transform.localPosition = new Vector3(0f, -0.28f, 0f);
        baseDeck.transform.localScale = new Vector3(18f, 0.5f, 11.5f);
        Destroy(baseDeck.GetComponent<Collider>());
        baseDeck.GetComponent<MeshRenderer>().sharedMaterial = FightArt.Shared(new Color(0.18f, 0.16f, 0.15f));

        BuildRailing(root, 3.15f);
        BuildTower(root);
        BuildMountains(root);
    }

    void BuildRailing(Transform root, float z)
    {
        Color post = new Color(0.38f, 0.24f, 0.14f);
        Color rope = new Color(0.82f, 0.8f, 0.78f);
        for (float x = -8f; x <= 8.01f; x += 2f)
        {
            var column = GameObject.CreatePrimitive(PrimitiveType.Cube);
            column.transform.SetParent(root, false);
            column.transform.localPosition = new Vector3(x, 0.7f, z);
            column.transform.localScale = new Vector3(0.12f, 1.4f, 0.12f);
            Destroy(column.GetComponent<Collider>());
            column.GetComponent<MeshRenderer>().sharedMaterial = FightArt.Shared(post);
        }
        for (int i = 0; i < 3; i++)
        {
            var line = GameObject.CreatePrimitive(PrimitiveType.Cube);
            line.transform.SetParent(root, false);
            line.transform.localPosition = new Vector3(0f, 0.35f + i * 0.38f, z);
            line.transform.localScale = new Vector3(16f, 0.05f, 0.05f);
            Destroy(line.GetComponent<Collider>());
            line.GetComponent<MeshRenderer>().sharedMaterial = FightArt.Shared(rope);
        }
    }

    void BuildTower(Transform root)
    {
        Color wood = new Color(0.48f, 0.28f, 0.14f);
        Color dark = new Color(0.32f, 0.18f, 0.1f);
        for (int i = 0; i < 5; i++)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.transform.SetParent(root, false);
            float width = 2.4f - i * 0.28f;
            block.transform.localPosition = new Vector3(-9.2f, 0.55f + i * 1.05f, 1.4f);
            block.transform.localScale = new Vector3(width, 0.9f, width * 0.7f);
            Destroy(block.GetComponent<Collider>());
            block.GetComponent<MeshRenderer>().sharedMaterial = FightArt.Shared(i % 2 == 0 ? wood : dark);
        }
    }

    void BuildMountains(Transform root)
    {
        Color far = new Color(0.55f, 0.62f, 0.72f);
        Color near = new Color(0.42f, 0.5f, 0.6f);
        PlaceRock(root, new Vector3(-6f, 2.2f, 14f), new Vector3(10f, 5f, 4f), far, 18f);
        PlaceRock(root, new Vector3(4f, 2.8f, 16f), new Vector3(14f, 6.5f, 5f), far, -12f);
        PlaceRock(root, new Vector3(11f, 1.4f, 9f), new Vector3(5f, 3f, 3f), near, 8f);
        PlaceRock(root, new Vector3(-13f, 1f, 8f), new Vector3(4f, 2.4f, 3f), near, -6f);
    }

    static void PlaceRock(Transform root, Vector3 pos, Vector3 scale, Color color, float yaw)
    {
        var rock = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rock.transform.SetParent(root, false);
        rock.transform.localPosition = pos;
        rock.transform.localScale = scale;
        rock.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Destroy(rock.GetComponent<Collider>());
        rock.GetComponent<MeshRenderer>().sharedMaterial = FightArt.Shared(color);
    }

    Material Checker()
    {
        var tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Point;
        Color tan = new Color(0.78f, 0.64f, 0.42f);
        Color blue = new Color(0.2f, 0.4f, 0.58f);
        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                bool on = ((x / 8) + (y / 8)) % 2 == 0;
                tex.SetPixel(x, y, on ? tan : blue);
            }
        }
        tex.Apply();
        Material mat = FightArt.Create(Color.white);
        mat.SetTexture("_BaseMap", tex);
        mat.SetTexture("_MainTex", tex);
        mat.SetTextureScale("_BaseMap", new Vector2(9f, 6f));
        mat.SetTextureScale("_MainTex", new Vector2(9f, 6f));
        return mat;
    }

    void BuildHud()
    {
        var canvasGo = new GameObject("Fight HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        Label(canvas.transform, "Stage", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(36f, -18f), new Vector2(420f, 36f), 28, TextAnchor.MiddleLeft, new Color(1f, 0.78f, 0.2f));
        var stage = canvas.transform.Find("Stage").GetComponent<Text>();
        stage.text = "STAGE  1";
        Label(canvas.transform, "Mode", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-36f, -18f), new Vector2(420f, 36f), 28, TextAnchor.MiddleRight, new Color(1f, 0.78f, 0.2f)).text = "FREE PLAY";

        p1Name = Label(canvas.transform, "P1 Name", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(48f, -58f), new Vector2(560f, 32f), 26, TextAnchor.MiddleLeft, Color.white);
        p2Name = Label(canvas.transform, "P2 Name", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-48f, -58f), new Vector2(560f, 32f), 26, TextAnchor.MiddleRight, Color.white);
        p1Fill = Bar(canvas.transform, false);
        p2Fill = Bar(canvas.transform, true);
        p1Pips = Pips(canvas.transform, false);
        p2Pips = Pips(canvas.transform, true);

        timerText = Label(canvas.transform, "Timer", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -48f), new Vector2(180f, 72f), 54, TextAnchor.MiddleCenter, Color.white);
        comboText = Label(canvas.transform, "Combo", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -128f), new Vector2(280f, 36f), 24, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.4f));
        bannerText = Label(canvas.transform, "Banner", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(900f, 220f), 92, TextAnchor.MiddleCenter, new Color(1f, 0.86f, 0.2f));

        Text help = Label(canvas.transform, "Help", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 16f), new Vector2(1700f, 78f), 18, TextAnchor.LowerCenter, new Color(1f, 1f, 1f, 0.92f));
        help.text =
            "Shen   A/D move   W jump   S crouch   Q/E sidestep   F punch   G kick   R heavy punch   T heavy kick\n" +
            "Kaiser   Arrows   , and . sidestep   H punch   J kick   Y heavy punch   U heavy kick    (keypad 1/2/4/5 too)\n" +
            "Hold away to block. Crouch ducks highs. Crouch+kick is a low. Toward+heavy punch launches. Double-tap forward dashes. F1 toggles Kaiser CPU. Enter rematches.";
    }

    static Image Bar(Transform parent, bool right)
    {
        var back = new GameObject(right ? "P2 Bar" : "P1 Bar", typeof(RectTransform), typeof(Image));
        var rt = back.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = right ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
        rt.pivot = right ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
        rt.anchoredPosition = right ? new Vector2(-48f, -96f) : new Vector2(48f, -96f);
        rt.sizeDelta = new Vector2(560f, 34f);
        back.GetComponent<Image>().sprite = FightArt.White;
        back.GetComponent<Image>().color = new Color(0.25f, 0.05f, 0.05f);

        var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        var fillRt = fillGo.GetComponent<RectTransform>();
        fillRt.SetParent(rt, false);
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = new Vector2(4f, 4f);
        fillRt.offsetMax = new Vector2(-4f, -4f);
        var fill = fillGo.GetComponent<Image>();
        fill.sprite = FightArt.White;
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)(right ? Image.OriginHorizontal.Right : Image.OriginHorizontal.Left);
        fill.color = new Color(0.25f, 0.9f, 0.35f);
        return fill;
    }

    static Image[] Pips(Transform parent, bool right)
    {
        var pips = new Image[FightRules.WinsNeeded];
        for (int i = 0; i < pips.Length; i++)
        {
            var go = new GameObject("Pip", typeof(RectTransform), typeof(Image));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = right ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            float x = 70f + i * 28f;
            rt.anchoredPosition = right ? new Vector2(-x, -148f) : new Vector2(x, -148f);
            rt.sizeDelta = new Vector2(16f, 16f);
            var image = go.GetComponent<Image>();
            image.sprite = FightArt.White;
            image.color = new Color(0.3f, 0.3f, 0.3f);
            pips[i] = image;
        }
        return pips;
    }

    static Text Label(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, int fontSize, TextAnchor align, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(Shadow));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var text = go.GetComponent<Text>();
        text.font = FightArt.Font();
        text.fontSize = fontSize;
        text.alignment = align;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        var shadow = go.GetComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.9f);
        shadow.effectDistance = new Vector2(2f, -2f);
        return text;
    }

    void RefreshHud()
    {
        p1Name.text = p1.Name;
        p2Name.text = p2.Name + (p2.AutoFight ? "   CPU" : "");
        SetBar(p1Fill, p1);
        SetBar(p2Fill, p2);
        SetPips(p1Pips, p1.Rounds);
        SetPips(p2Pips, p2.Rounds);
        timerText.text = phase == Phase.Fight || phase == Phase.RoundEnd ? Mathf.CeilToInt(Mathf.Max(0f, timer)).ToString("00") : "";
        int combo = Mathf.Max(p1.ShownCombo, p2.ShownCombo);
        comboText.text = combo > 1 ? combo + " HITS" : "";
        bannerText.text = banner;
        if (phase == Phase.MatchEnd)
            bannerText.text = banner + "\n<size=36>ENTER TO REMATCH</size>";
    }

    static void SetBar(Image fill, Fighter fighter)
    {
        fill.fillAmount = fighter.Health / fighter.MaxHealth;
        float amount = fill.fillAmount;
        fill.color = fighter.HurtFlash > 0f
            ? Color.white
            : Color.Lerp(new Color(0.9f, 0.12f, 0.1f), new Color(0.25f, 0.95f, 0.38f), amount);
    }

    static void SetPips(Image[] pips, int rounds)
    {
        for (int i = 0; i < pips.Length; i++)
            pips[i].color = i < rounds ? new Color(1f, 0.82f, 0.15f) : new Color(0.25f, 0.25f, 0.25f, 0.8f);
    }

    void SpawnSpark(Vector3 point, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(go.GetComponent<Collider>());
        go.transform.position = point;
        go.transform.localScale = Vector3.one * 0.35f;
        go.GetComponent<MeshRenderer>().sharedMaterial = FightArt.Shared(color);
        sparks.Add(new Spark { transform = go.transform, life = 0.16f });
    }

    void TickSparks(float dt)
    {
        for (int i = sparks.Count - 1; i >= 0; i--)
        {
            Spark spark = sparks[i];
            spark.life -= dt;
            if (spark.life <= 0f || spark.transform == null)
            {
                if (spark.transform != null)
                    Destroy(spark.transform.gameObject);
                sparks.RemoveAt(i);
                continue;
            }
            spark.transform.localScale = Vector3.one * Mathf.Lerp(0.05f, 0.55f, spark.life / 0.16f);
            sparks[i] = spark;
        }
    }

    static AudioClip Tone(float freq, float duration, bool noise)
    {
        int rate = 44100;
        int count = Mathf.CeilToInt(rate * duration);
        float[] data = new float[count];
        var random = new System.Random(freq.GetHashCode());
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float env = 1f - (i / (float)count);
            env *= env;
            float wave = Mathf.Sin(Mathf.PI * 2f * freq * t);
            if (noise)
                wave = wave * 0.6f + ((float)random.NextDouble() * 2f - 1f) * 0.5f;
            data[i] = wave * env * 0.35f;
        }
        var clip = AudioClip.Create("hit", count, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}

public static class FightArt
{
    static Shader shader;
    static Sprite white;
    static Font font;
    static readonly Dictionary<int, Material> shared = new Dictionary<int, Material>();

    public static Material Shared(Color color)
    {
        int key = ColorKey(color);
        if (!shared.TryGetValue(key, out Material material) || material == null)
        {
            material = Create(color);
            shared[key] = material;
        }
        return material;
    }

    public static Material Create(Color color)
    {
        Shader found = FindLitShader();
        if (found == null)
            found = UnityEngine.Shader.Find("Hidden/InternalErrorShader");
        var material = new Material(found);
        material.color = color;
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
        return material;
    }

    public static Sprite White
    {
        get
        {
            if (white == null)
            {
                var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                tex.SetPixel(0, 0, Color.white);
                tex.Apply();
                white = Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            }
            return white;
        }
    }

    public static Font Font()
    {
        if (font == null)
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return font;
    }

    static Shader FindLitShader()
    {
        if (shader != null)
            return shader;

        string[] names =
        {
            "Universal Render Pipeline/Lit",
            "Universal Render Pipeline/Simple Lit",
            "Universal Render Pipeline/Unlit",
            "Sprites/Default"
        };
        for (int i = 0; i < names.Length; i++)
        {
            Shader found = UnityEngine.Shader.Find(names[i]);
            if (found != null)
            {
                shader = found;
                return shader;
            }
        }

        return null;
    }

    static int ColorKey(Color color)
    {
        return Mathf.RoundToInt(color.r * 255f) << 24
            ^ Mathf.RoundToInt(color.g * 255f) << 16
            ^ Mathf.RoundToInt(color.b * 255f) << 8
            ^ Mathf.RoundToInt(color.a * 255f);
    }
}
