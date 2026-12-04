using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Builds the menus and the program list from code, styled as a storybook page.
/// Buttons call GameManager; this class does not decide game rules.
/// </summary>
public sealed class GameUi : MonoBehaviour
{
    sealed class LineWidget
    {
        public Command command;
        public bool isHeader;
        public Button button;
        public Color baseColor;
    }

    static readonly string[] SerifFonts = { "Georgia", "Palatino", "Baskerville", "Book Antiqua", "Times New Roman" };

    GameManager game;
    Font font;
    GameObject playPanel;
    GameObject selectPanel;
    GameObject resultsPanel;
    GameObject repeatRow;
    GameObject conditionRow;
    RectTransform programContent;
    ScrollRect programScroll;
    Text titleText;
    Text hintText;
    Text statusText;
    Text counterText;
    Text berryText;
    Text repeatText;
    Text resultsBody;
    Button forwardButton;
    Button leftButton;
    Button rightButton;
    Button repeatButton;
    Button minusButton;
    Button plusButton;
    Button endButton;
    Button ifButton;
    Button elseButton;
    Button undoButton;
    Button clearButton;
    Button runButton;
    Button stepButton;
    Button stopButton;
    Button speedButton;
    Button nextButton;
    Button resumeButton;
    Button playSoundButton;
    Button selectSoundButton;
    Button levelsButton;
    Button resultsBackButton;
    Button[] levelButtons;
    Image[][] levelStars;
    readonly List<LineWidget> lines = new List<LineWidget>();

    void Awake()
    {
        font = LoadFont();
        EnsureEventSystem();
        Build();
    }

    void Update()
    {
        HandleGamepad();
    }

    public void Bind(GameManager manager)
    {
        game = manager;
    }

    public void ShowSelect(int[] stars, bool canResume)
    {
        selectPanel.SetActive(true);
        resultsPanel.SetActive(false);
        resumeButton.gameObject.SetActive(canResume);
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int count = stars != null && i < stars.Length ? stars[i] : 0;
            for (int s = 0; s < levelStars[i].Length; s++)
                levelStars[i][s].color = s < count ? GameConfig.StarOn : GameConfig.StarOff;
        }
        Focus(levelButtons != null && levelButtons.Length > 0 ? levelButtons[0] : resumeButton);
    }

    public void ShowPlay(int levelNumber, string hint)
    {
        selectPanel.SetActive(false);
        resultsPanel.SetActive(false);
        titleText.text = "Level " + levelNumber;
        hintText.text = hint;
        statusText.text = "";
        Focus(runButton);
    }

    public void ShowResults(int total, int max)
    {
        selectPanel.SetActive(false);
        resultsPanel.SetActive(true);
        resultsBody.text = "Total stars: " + total + " / " + max
            + "\n\nYou learned three ideas. Sequence means the explorer follows commands from top to bottom. "
            + "A loop (Repeat) runs the same commands several times, so a long path can be a short program. "
            + "A condition (If Wall Ahead) lets the explorer choose what to do, so one rule can solve a maze.";
        Focus(resultsBackButton);
    }

    public void SetCounter(int count, int limit)
    {
        counterText.text = "Commands: " + count + " / " + limit;
        counterText.color = count >= limit ? GameConfig.Warning : GameConfig.Text;
    }

    public void SetBerries(int collected, int required, int total)
    {
        if (required <= 0)
        {
            berryText.gameObject.SetActive(false);
            return;
        }

        berryText.gameObject.SetActive(true);
        berryText.text = "Berries: " + collected + " / " + required
            + (total > required ? "  (optional extras on the map)" : "");
        berryText.color = collected >= required ? GameConfig.ButtonMove : GameConfig.Text;
    }

    public void SetStatus(string message)
    {
        statusText.text = message ?? "";
    }

    public void SetRepeatCount(int count)
    {
        repeatText.text = count.ToString();
    }

    public void SetSpeedLabel(string label)
    {
        SetLabel(speedButton, label);
    }

    public void SetSoundLabel(bool muted)
    {
        string label = muted ? "Sound: Off" : "Sound: On";
        SetLabel(playSoundButton, label);
        SetLabel(selectSoundButton, label);
    }

    public void ShowNext(string label)
    {
        SetLabel(nextButton, label);
        nextButton.gameObject.SetActive(true);
        Focus(nextButton);
    }

    public void HideNext()
    {
        nextButton.gameObject.SetActive(false);
    }

    public void RebuildProgram(IReadOnlyList<ProgramLine> source, bool canEdit)
    {
        for (int i = programContent.childCount - 1; i >= 0; i--)
        {
            GameObject child = programContent.GetChild(i).gameObject;
            child.SetActive(false);
            Destroy(child);
        }

        lines.Clear();
        for (int i = 0; i < source.Count; i++)
        {
            ProgramLine line = source[i];
            Command captured = line.command;
            Color color = LineColor(line);
            Button button = MakeButton(programContent, line.text, () =>
            {
                if (game != null)
                    game.DeleteCommand(captured);
            }, color);
            Image image = (Image)button.targetGraphic;
            image.sprite = SpriteFactory.UiFill;
            Destroy(button.GetComponent<Shadow>());
            Text label = button.GetComponentInChildren<Text>();
            label.rectTransform.offsetMin = new Vector2(14f + line.indent * 24f, 0f);
            label.rectTransform.offsetMax = new Vector2(-8f, 0f);
            label.alignment = TextAnchor.MiddleLeft;
            label.fontStyle = line.isHeader ? FontStyle.Bold : FontStyle.Normal;
            PaintLine(button, color);
            button.interactable = canEdit;

            LineWidget widget = new LineWidget();
            widget.command = line.command;
            widget.isHeader = line.isHeader;
            widget.button = button;
            widget.baseColor = color;
            lines.Add(widget);
        }

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(programContent);
        programScroll.verticalNormalizedPosition = 0f;
    }

    public void SetHighlight(Command current)
    {
        for (int i = 0; i < lines.Count; i++)
        {
            LineWidget widget = lines[i];
            bool on = current != null && widget.isHeader && widget.command == current;
            PaintLine(widget.button, on ? GameConfig.LineHighlight : widget.baseColor);
        }
    }

    public void SetProgramInteractable(bool canEdit)
    {
        for (int i = 0; i < lines.Count; i++)
            lines[i].button.interactable = canEdit;
    }

    public void ApplyTools(bool allowRepeat, bool allowIf, bool atLimit, bool canEnd, bool canElse, bool running)
    {
        repeatRow.SetActive(allowRepeat);
        conditionRow.SetActive(allowIf);
        bool canAdd = !running && !atLimit;
        forwardButton.interactable = canAdd;
        leftButton.interactable = canAdd;
        rightButton.interactable = canAdd;
        repeatButton.interactable = canAdd;
        ifButton.interactable = canAdd;
        minusButton.interactable = !running;
        plusButton.interactable = !running;
        endButton.interactable = !running && canEnd;
        elseButton.interactable = !running && canElse;
        undoButton.interactable = !running;
        clearButton.interactable = !running;
        runButton.interactable = !running;
        stepButton.interactable = !running;
        stopButton.interactable = true;
        speedButton.interactable = true;
    }

    void Build()
    {
        GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        playPanel = Card(canvasObject.transform, "Play", new Vector2(GameConfig.WorldViewportWidth, 0f), Vector2.one, new Vector2(6f, 18f), new Vector2(-18f, -18f));
        Vertical(playPanel);
        titleText = MakeText(playPanel.transform, "Level", 34, TextAnchor.MiddleLeft, 46);
        titleText.fontStyle = FontStyle.Bold;
        hintText = MakeText(playPanel.transform, "", 19, TextAnchor.UpperLeft, 100);
        hintText.fontStyle = FontStyle.Italic;
        Text controlsTitle = MakeText(playPanel.transform, "How to play", 17, TextAnchor.MiddleLeft, 26);
        controlsTitle.fontStyle = FontStyle.Bold;
        Text mouseHint = MakeText(playPanel.transform, "Mouse: Click the buttons below to build and run your program.", 15, TextAnchor.UpperLeft, 28);
        mouseHint.color = Color.Lerp(GameConfig.Text, GameConfig.Ink, 0.2f);
        Text padHint = MakeText(
            playPanel.transform,
            "Xbox:  D-pad / Stick = Move cursor    A = Run / Next / Confirm\n"
            + "       B = Stop (or Levels)    X = Step    Y = Undo\n"
            + "       LB = Forward    RB = Turn Right",
            15,
            TextAnchor.UpperLeft,
            64);
        padHint.color = Color.Lerp(GameConfig.Text, GameConfig.Ink, 0.2f);
        statusText = MakeText(playPanel.transform, "", 19, TextAnchor.UpperLeft, 52);
        statusText.color = Color.Lerp(GameConfig.Ink, GameConfig.Warning, 0.6f);
        counterText = MakeText(playPanel.transform, "Commands: 0 / 0", 20, TextAnchor.MiddleLeft, 28);
        berryText = MakeText(playPanel.transform, "Berries: 0 / 0", 18, TextAnchor.MiddleLeft, 26);
        berryText.gameObject.SetActive(false);
        programScroll = MakeScroll(playPanel.transform);

        GameObject moveRow = Row(playPanel.transform);
        forwardButton = MakeButton(moveRow.transform, "Forward", () => game.AddForward(), GameConfig.ButtonMove);
        leftButton = MakeButton(moveRow.transform, "Turn Left", () => game.AddTurnLeft(), GameConfig.ButtonMove);
        rightButton = MakeButton(moveRow.transform, "Turn Right", () => game.AddTurnRight(), GameConfig.ButtonMove);

        repeatRow = Row(playPanel.transform);
        repeatButton = MakeButton(repeatRow.transform, "Repeat", () => game.AddRepeat(), GameConfig.ButtonLoop);
        minusButton = MakeButton(repeatRow.transform, "-", () => game.ChangeRepeat(-1), GameConfig.ButtonLoop);
        FixedWidth(minusButton, 52f);
        repeatText = MakeText(repeatRow.transform, "2", 22, TextAnchor.MiddleCenter, 36);
        repeatText.fontStyle = FontStyle.Bold;
        repeatText.GetComponent<LayoutElement>().preferredWidth = 40f;
        repeatText.GetComponent<LayoutElement>().flexibleWidth = 0f;
        plusButton = MakeButton(repeatRow.transform, "+", () => game.ChangeRepeat(1), GameConfig.ButtonLoop);
        FixedWidth(plusButton, 52f);
        endButton = MakeButton(repeatRow.transform, "End", () => game.AddEnd(), GameConfig.ButtonLoop);

        conditionRow = Row(playPanel.transform);
        ifButton = MakeButton(conditionRow.transform, "If Wall Ahead", () => game.AddIf(), GameConfig.ButtonCondition);
        elseButton = MakeButton(conditionRow.transform, "Else", () => game.AddElse(), GameConfig.ButtonCondition);

        GameObject editRow = Row(playPanel.transform);
        undoButton = MakeButton(editRow.transform, "Undo", () => game.Undo(), GameConfig.ButtonEdit);
        clearButton = MakeButton(editRow.transform, "Clear", () => game.ClearProgram(), GameConfig.ButtonEdit);
        playSoundButton = MakeButton(editRow.transform, "Sound: On", () => game.ToggleSound(), GameConfig.ButtonNeutral);

        GameObject runRow = Row(playPanel.transform);
        runButton = MakeButton(runRow.transform, "Run", () => game.Run(), GameConfig.ButtonRun);
        stepButton = MakeButton(runRow.transform, "Step", () => game.Step(), GameConfig.ButtonRun);
        stopButton = MakeButton(runRow.transform, "Stop", () => game.Stop(), GameConfig.ButtonCondition);
        speedButton = MakeButton(runRow.transform, "Speed: Normal", () => game.CycleSpeed(), GameConfig.ButtonNeutral);
        levelsButton = MakeButton(runRow.transform, "Levels", () => game.ShowLevelSelect(), GameConfig.ButtonEdit);

        nextButton = MakeButton(playPanel.transform, "Next level", () => game.Next(), GameConfig.ButtonRun);
        nextButton.GetComponent<LayoutElement>().preferredHeight = 48f;
        nextButton.GetComponentInChildren<Text>().fontSize = 20;
        nextButton.gameObject.SetActive(false);

        selectPanel = FullPanel(canvasObject.transform, "Level Select");
        BuildSelect(selectPanel.transform);
        resultsPanel = FullPanel(canvasObject.transform, "Results");
        BuildResults(resultsPanel.transform);
        resultsPanel.SetActive(false);
    }

    void BuildSelect(Transform parent)
    {
        GameObject card = Card(parent, "Card", new Vector2(0.30f, 0.05f), new Vector2(0.70f, 0.95f), Vector2.zero, Vector2.zero);
        RectTransform column = Column(card.transform);
        Text title = MakeText(column, "Learn to Code", 42, TextAnchor.MiddleCenter, 56);
        title.fontStyle = FontStyle.Bold;
        Text subtitle = MakeText(column, "Ten walks through the valley. Lead the little explorer home.", 18, TextAnchor.MiddleCenter, 36);
        subtitle.fontStyle = FontStyle.Italic;
        Text selectControls = MakeText(
            column,
            "How to choose a level\n"
            + "Mouse: Click a level button.\n"
            + "Xbox: D-pad / Stick move · A confirm · B back to the current level",
            16,
            TextAnchor.MiddleCenter,
            72);
        selectControls.color = Color.Lerp(GameConfig.Text, GameConfig.Ink, 0.2f);

        ScrollRect levelScroll = MakeSelectScroll(column);
        RectTransform list = levelScroll.content;
        levelButtons = new Button[LevelData.Count];
        levelStars = new Image[LevelData.Count][];
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int captured = i;
            Button button = MakeButton(list, "Level " + (i + 1), () =>
            {
                if (game != null)
                    game.SelectLevel(captured);
            }, i % 2 == 0 ? GameConfig.ButtonMove : GameConfig.ButtonLoop);
            button.GetComponent<LayoutElement>().preferredHeight = 46f;
            Text label = button.GetComponentInChildren<Text>();
            label.alignment = TextAnchor.MiddleLeft;
            label.fontSize = 19;
            label.rectTransform.offsetMin = new Vector2(22f, 0f);
            levelButtons[i] = button;
            levelStars[i] = MakeStars(button.transform);
        }

        MakeButton(column, "Results", () =>
        {
            if (game != null)
                game.ShowResults();
        }, GameConfig.ButtonRun);
        selectSoundButton = MakeButton(column, "Sound: On", () =>
        {
            if (game != null)
                game.ToggleSound();
        }, GameConfig.ButtonNeutral);
        resumeButton = MakeButton(column, "Back", () =>
        {
            if (game != null)
                game.ResumeLevel();
        }, GameConfig.ButtonEdit);
        resumeButton.gameObject.SetActive(false);
    }

    ScrollRect MakeSelectScroll(Transform parent)
    {
        GameObject scrollObject = new GameObject("Levels", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(LayoutElement));
        scrollObject.transform.SetParent(parent, false);
        Image background = scrollObject.GetComponent<Image>();
        background.sprite = SpriteFactory.UiPanel;
        background.type = Image.Type.Sliced;
        background.pixelsPerUnitMultiplier = 1.5f;
        background.color = GameConfig.PaperDeep;
        LayoutElement element = scrollObject.GetComponent<LayoutElement>();
        element.flexibleHeight = 1f;
        element.minHeight = 280f;
        element.preferredHeight = 420f;

        GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
        viewport.transform.SetParent(scrollObject.transform, false);
        RectTransform viewportRect = viewport.GetComponent<RectTransform>();
        Stretch(viewportRect);
        viewportRect.offsetMin = new Vector2(8f, 8f);
        viewportRect.offsetMax = new Vector2(-8f, -8f);

        GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        content.transform.SetParent(viewport.transform, false);
        RectTransform contentRect = content.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = Vector2.zero;
        VerticalLayoutGroup layout = content.GetComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.spacing = 8f;
        layout.padding = new RectOffset(8, 8, 8, 8);
        ContentSizeFitter fitter = content.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect scroll = scrollObject.GetComponent<ScrollRect>();
        scroll.viewport = viewportRect;
        scroll.content = contentRect;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 28f;
        return scroll;
    }

    void BuildResults(Transform parent)
    {
        GameObject card = Card(parent, "Card", new Vector2(0.2f, 0.12f), new Vector2(0.8f, 0.88f), Vector2.zero, Vector2.zero);
        RectTransform column = Column(card.transform);
        Text title = MakeText(column, "Results", 46, TextAnchor.MiddleCenter, 66);
        title.fontStyle = FontStyle.Bold;
        resultsBody = MakeText(column, "", 22, TextAnchor.UpperLeft, 280);
        Text resultsHint = MakeText(column, "Mouse: Click Back.    Xbox: A or B returns to levels.", 16, TextAnchor.MiddleCenter, 32);
        resultsHint.color = Color.Lerp(GameConfig.Text, GameConfig.Ink, 0.25f);
        resultsBackButton = MakeButton(column, "Back to levels", () =>
        {
            if (game != null)
                game.ShowLevelSelect();
        }, GameConfig.ButtonEdit);
    }

    Image[] MakeStars(Transform button)
    {
        GameObject row = new GameObject("Stars", typeof(RectTransform), typeof(HorizontalLayoutGroup));
        row.transform.SetParent(button, false);
        RectTransform rect = row.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 0.5f);
        rect.anchorMax = new Vector2(1f, 0.5f);
        rect.pivot = new Vector2(1f, 0.5f);
        rect.anchoredPosition = new Vector2(-16f, 0f);
        rect.sizeDelta = new Vector2(108f, 32f);
        HorizontalLayoutGroup layout = row.GetComponent<HorizontalLayoutGroup>();
        layout.spacing = 4f;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;

        Image[] stars = new Image[3];
        for (int i = 0; i < stars.Length; i++)
        {
            Image star = UiImage(row.transform, "Star", SpriteFactory.Star, GameConfig.StarOff);
            star.preserveAspect = true;
            star.raycastTarget = false;
            stars[i] = star;
        }
        return stars;
    }

    /// <summary>A painted valley behind the full-screen menus.</summary>
    void Scenery(Transform parent)
    {
        Image sky = UiImage(parent, "Sky", SpriteFactory.Sky, Color.white);
        sky.raycastTarget = true;
        Stretch(sky.rectTransform);
        Place(UiImage(parent, "Sun", SpriteFactory.SunDisc, Color.white), new Vector2(0.1f, 0.8f), new Vector2(240f, 240f));

        float[] cloudHeights = { 0.88f, 0.74f, 0.82f, 0.66f };
        for (int i = 0; i < cloudHeights.Length; i++)
        {
            Image cloud = UiImage(parent, "Cloud", SpriteFactory.Cloud, new Color(1f, 1f, 1f, 0.95f));
            RectTransform rect = cloud.rectTransform;
            rect.anchorMin = new Vector2(0.5f, cloudHeights[i]);
            rect.anchorMax = new Vector2(0.5f, cloudHeights[i]);
            float scale = 0.8f + (i % 2) * 0.3f;
            rect.sizeDelta = new Vector2(360f, 180f) * scale;
            rect.anchoredPosition = new Vector2(-900f + i * 520f, 0f);
            cloud.gameObject.AddComponent<UiDrift>().speed = 10f + i * 4f;
        }

        Image far = UiImage(parent, "Far Hills", SpriteFactory.HillsFar, Color.white);
        Anchor(far.rectTransform, Vector2.zero, new Vector2(1f, 0.42f));
        Image near = UiImage(parent, "Near Hills", SpriteFactory.HillsNear, Color.white);
        Anchor(near.rectTransform, Vector2.zero, new Vector2(1f, 0.26f));

        Vector2[] pines = { new Vector2(0.05f, 0.2f), new Vector2(0.11f, 0.16f), new Vector2(0.9f, 0.18f), new Vector2(0.96f, 0.22f) };
        for (int i = 0; i < pines.Length; i++)
            Place(UiImage(parent, "Pine", SpriteFactory.Pine, Color.white), pines[i], new Vector2(120f, 150f) * (1f + (i % 2) * 0.2f));

        Place(UiImage(parent, "House", SpriteFactory.House, Color.white), new Vector2(0.82f, 0.24f), new Vector2(190f, 290f));
        Place(UiImage(parent, "Mushroom L", SpriteFactory.Mushroom, Color.white), new Vector2(0.08f, 0.12f), new Vector2(70f, 85f));
        Place(UiImage(parent, "Mushroom R", SpriteFactory.Mushroom, Color.white), new Vector2(0.92f, 0.11f), new Vector2(58f, 72f));
        Image explorer = UiImage(parent, "Explorer", SpriteFactory.Creature, Color.white);
        Place(explorer, new Vector2(0.2f, 0.14f), new Vector2(160f, 160f));
        explorer.gameObject.AddComponent<UiBob>();
        Place(UiImage(parent, "Berry", SpriteFactory.Berry, Color.white), new Vector2(0.27f, 0.09f), new Vector2(54f, 54f));

        float[] butterflyHeights = { 0.42f, 0.55f, 0.48f };
        for (int i = 0; i < butterflyHeights.Length; i++)
        {
            Image wing = UiImage(parent, "Butterfly", SpriteFactory.Butterfly, i % 2 == 0 ? GameConfig.Butterfly : new Color(0.86f, 0.92f, 1f, 0.95f));
            RectTransform rect = wing.rectTransform;
            rect.anchorMin = new Vector2(0.5f, butterflyHeights[i]);
            rect.anchorMax = new Vector2(0.5f, butterflyHeights[i]);
            rect.sizeDelta = new Vector2(48f, 40f) * (0.9f + i * 0.15f);
            rect.anchoredPosition = new Vector2(-420f + i * 380f, 0f);
            UiDrift drift = wing.gameObject.AddComponent<UiDrift>();
            drift.speed = 18f + i * 6f;
        }
    }

    void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null)
            return;

        GameObject system = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        UnityEngine.InputSystem.UI.InputSystemUIInputModule module =
            system.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        module.AssignDefaultActions();
#else
        system.AddComponent<StandaloneInputModule>();
#endif
    }

    void Focus(Button button)
    {
        if (button == null || !button.gameObject.activeInHierarchy)
            return;
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem != null)
            eventSystem.SetSelectedGameObject(button.gameObject);
    }

    void HandleGamepad()
    {
#if ENABLE_INPUT_SYSTEM
        if (game == null)
            return;

        Gamepad pad = Gamepad.current;
        if (pad == null)
            return;

        bool onSelect = selectPanel != null && selectPanel.activeSelf;
        bool onResults = resultsPanel != null && resultsPanel.activeSelf;

        if (onResults)
        {
            if (pad.buttonEast.wasPressedThisFrame || pad.buttonSouth.wasPressedThisFrame)
                game.ShowLevelSelect();
            return;
        }

        if (onSelect)
        {
            if (pad.buttonEast.wasPressedThisFrame && resumeButton != null && resumeButton.gameObject.activeSelf)
                game.ResumeLevel();
            return;
        }

        // Play screen shortcuts.
        if (pad.buttonSouth.wasPressedThisFrame)
        {
            if (nextButton != null && nextButton.gameObject.activeSelf)
                game.Next();
            else if (runButton != null && runButton.interactable)
                game.Run();
        }

        if (pad.buttonEast.wasPressedThisFrame)
        {
            // While a program is running, Run is disabled — B stops. Otherwise B opens Levels.
            if (runButton != null && !runButton.interactable)
                game.Stop();
            else
                game.ShowLevelSelect();
        }

        if (pad.buttonWest.wasPressedThisFrame && stepButton != null && stepButton.interactable)
            game.Step();

        if (pad.buttonNorth.wasPressedThisFrame && undoButton != null && undoButton.interactable)
            game.Undo();

        if (pad.leftShoulder.wasPressedThisFrame && forwardButton != null && forwardButton.interactable)
            game.AddForward();

        if (pad.rightShoulder.wasPressedThisFrame && rightButton != null && rightButton.interactable)
            game.AddTurnRight();
#endif
    }

    ScrollRect MakeScroll(Transform parent)
    {
        GameObject scrollObject = new GameObject("Program", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(LayoutElement));
        scrollObject.transform.SetParent(parent, false);
        Image background = scrollObject.GetComponent<Image>();
        background.sprite = SpriteFactory.UiPanel;
        background.type = Image.Type.Sliced;
        background.pixelsPerUnitMultiplier = 1.5f;
        background.color = GameConfig.PaperDeep;
        LayoutElement element = scrollObject.GetComponent<LayoutElement>();
        element.flexibleHeight = 1f;
        element.minHeight = 140f;
        element.preferredHeight = 260f;

        GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
        viewport.transform.SetParent(scrollObject.transform, false);
        RectTransform viewportRect = viewport.GetComponent<RectTransform>();
        Stretch(viewportRect);
        viewportRect.offsetMin = new Vector2(6f, 6f);
        viewportRect.offsetMax = new Vector2(-6f, -6f);

        GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        content.transform.SetParent(viewport.transform, false);
        programContent = content.GetComponent<RectTransform>();
        programContent.anchorMin = new Vector2(0f, 1f);
        programContent.anchorMax = new Vector2(1f, 1f);
        programContent.pivot = new Vector2(0.5f, 1f);
        programContent.anchoredPosition = Vector2.zero;
        programContent.sizeDelta = new Vector2(0f, 0f);
        VerticalLayoutGroup layout = content.GetComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.spacing = 4f;
        layout.padding = new RectOffset(6, 6, 6, 6);
        ContentSizeFitter fitter = content.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect scroll = scrollObject.GetComponent<ScrollRect>();
        scroll.viewport = viewportRect;
        scroll.content = programContent;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 24f;
        return scroll;
    }

    /// <summary>A rounded paper card with an ink border and a soft drop shadow.</summary>
    static GameObject Card(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        GameObject card = new GameObject(name, typeof(RectTransform), typeof(Image));
        card.transform.SetParent(parent, false);
        RectTransform rect = card.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
        Image image = card.GetComponent<Image>();
        image.sprite = SpriteFactory.UiPanel;
        image.type = Image.Type.Sliced;
        image.color = GameConfig.Paper;
        Shadow shadow = card.AddComponent<Shadow>();
        shadow.effectColor = new Color(GameConfig.Ink.r, GameConfig.Ink.g, GameConfig.Ink.b, 0.25f);
        shadow.effectDistance = new Vector2(4f, -6f);
        return card;
    }

    GameObject FullPanel(Transform parent, string name)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform));
        panel.transform.SetParent(parent, false);
        Stretch(panel.GetComponent<RectTransform>());
        Scenery(panel.transform);
        return panel;
    }

    static RectTransform Column(Transform parent)
    {
        GameObject column = new GameObject("Column", typeof(RectTransform), typeof(VerticalLayoutGroup));
        column.transform.SetParent(parent, false);
        RectTransform rect = column.GetComponent<RectTransform>();
        Stretch(rect);
        VerticalLayoutGroup layout = column.GetComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.spacing = 10f;
        layout.padding = new RectOffset(34, 34, 26, 26);
        return rect;
    }

    static void Vertical(GameObject panel)
    {
        VerticalLayoutGroup layout = panel.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.spacing = 8f;
        layout.padding = new RectOffset(26, 26, 22, 22);
    }

    static GameObject Row(Transform parent)
    {
        GameObject row = new GameObject("Row", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        row.transform.SetParent(parent, false);
        HorizontalLayoutGroup layout = row.GetComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;
        layout.spacing = 8f;
        LayoutElement element = row.GetComponent<LayoutElement>();
        element.preferredHeight = 44f;
        element.minHeight = 44f;
        return row;
    }

    Button MakeButton(Transform parent, string label, UnityEngine.Events.UnityAction action, Color color)
    {
        GameObject buttonObject = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        buttonObject.transform.SetParent(parent, false);
        Image image = buttonObject.GetComponent<Image>();
        image.sprite = SpriteFactory.UiPanel;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 2.2f;
        image.color = Color.white;
        Shadow shadow = buttonObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(GameConfig.Ink.r, GameConfig.Ink.g, GameConfig.Ink.b, 0.22f);
        shadow.effectDistance = new Vector2(0f, -3f);

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        Navigation navigation = button.navigation;
        navigation.mode = Navigation.Mode.Automatic;
        button.navigation = navigation;
        button.onClick.AddListener(SoundFx.Click);
        button.onClick.AddListener(action);
        LayoutElement element = buttonObject.GetComponent<LayoutElement>();
        element.preferredHeight = 40f;
        element.minHeight = 40f;
        element.flexibleWidth = 1f;
        Paint(button, color);

        GameObject textObject = new GameObject("Label", typeof(RectTransform));
        textObject.transform.SetParent(buttonObject.transform, false);
        Text text = textObject.AddComponent<Text>();
        text.font = font;
        text.text = label;
        text.fontSize = 17;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = GameConfig.Text;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        Stretch(text.rectTransform);
        text.rectTransform.offsetMin = new Vector2(6f, 2f);
        text.rectTransform.offsetMax = new Vector2(-6f, -2f);
        return button;
    }

    Text MakeText(Transform parent, string value, int size, TextAnchor anchor, int height)
    {
        GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
        textObject.transform.SetParent(parent, false);
        Text text = textObject.GetComponent<Text>();
        text.font = font;
        text.text = value;
        text.fontSize = size;
        text.alignment = anchor;
        text.color = GameConfig.Text;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        LayoutElement element = textObject.GetComponent<LayoutElement>();
        element.preferredHeight = height;
        element.minHeight = height;
        return text;
    }

    static Image UiImage(Transform parent, string name, Sprite sprite, Color color)
    {
        GameObject imageObject = new GameObject(name, typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        Image image = imageObject.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    static void Place(Image image, Vector2 anchor, Vector2 size)
    {
        RectTransform rect = image.rectTransform;
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
    }

    static void Anchor(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    static Color LineColor(ProgramLine line)
    {
        if (line.command == null)
            return GameConfig.Line;
        switch (line.command.kind)
        {
            case CommandKind.Repeat:
                return Color.Lerp(GameConfig.Line, GameConfig.ButtonLoop, 0.6f);
            case CommandKind.IfWall:
                return Color.Lerp(GameConfig.Line, GameConfig.ButtonCondition, 0.6f);
            default:
                return Color.Lerp(GameConfig.Line, GameConfig.ButtonMove, 0.45f);
        }
    }

    static Font LoadFont()
    {
        Font serif = Font.CreateDynamicFontFromOSFont(SerifFonts, 18);
        if (serif != null)
            return serif;
        return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    static void PaintLine(Button button, Color color)
    {
        button.transition = Selectable.Transition.None;
        Image image = button.targetGraphic as Image;
        if (image != null)
            image.color = color;
    }

    static void Paint(Button button, Color color)
    {
        ColorBlock colors = button.colors;
        colors.normalColor = color;
        colors.highlightedColor = Color.Lerp(color, Color.white, 0.3f);
        colors.pressedColor = Color.Lerp(color, GameConfig.Ink, 0.15f);
        colors.selectedColor = color;
        colors.disabledColor = new Color(color.r, color.g, color.b, 0.45f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        button.colors = colors;
    }

    static void SetLabel(Button button, string label)
    {
        button.GetComponentInChildren<Text>().text = label;
    }

    static void FixedWidth(Button button, float width)
    {
        LayoutElement element = button.GetComponent<LayoutElement>();
        element.preferredWidth = width;
        element.minWidth = width;
        element.flexibleWidth = 0f;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
