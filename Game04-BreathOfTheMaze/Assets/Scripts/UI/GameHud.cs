using UnityEngine;
using UnityEngine.UI;

// Compact HUD: level + timer always visible. Control help appears briefly when requested.
public class GameHud : MonoBehaviour
{
    const float HelpVisibleSeconds = 5f;

    static readonly string[] NightNames =
    {
        "First Night", "Second Night", "Third Night", "Fourth Night", "Fifth Night", "Sixth Night",
    };
    static readonly Color Gold = new Color(0.95f, 0.8f, 0.45f);
    static readonly Color Crimson = new Color(0.45f, 0.03f, 0.08f);

    Text levelLabel;
    Text timerLabel;
    Text messageLabel;
    GameObject messagePanel;
    GameObject helpPanel;
    float helpHideAt;
    int shownLevelIndex;

    public static GameHud Create()
    {
        Font font = LoadFont();

        var canvasObject = new GameObject("Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        var hud = canvasObject.AddComponent<GameHud>();

        // Slim always-on bar (level title only).
        CreatePanel(canvasObject.transform, "TitleBar", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), Vector2.zero, new Vector2(0f, 56f), new Color(0.03f, 0.02f, 0.06f, 0.55f));
        CreatePanel(canvasObject.transform, "TitleTrim", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(0f, -56f), new Vector2(0f, 3f), Gold);

        hud.levelLabel = CreateText(canvasObject.transform, font, "LevelLabel", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -10f), new Vector2(1100f, 40f), 32, TextAnchor.UpperLeft, Gold);
        CreateText(canvasObject.transform, font, "HelpCue", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -42f), new Vector2(700f, 24f), 18, TextAnchor.UpperLeft, new Color(0.7f, 0.68f, 0.75f)).text =
            "H / Y : Show controls";

        hud.timerLabel = CreateText(canvasObject.transform, font, "Timer", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -8f), new Vector2(520f, 120f), 24, TextAnchor.UpperRight, new Color(0.95f, 0.92f, 0.85f));
        hud.timerLabel.alignment = TextAnchor.UpperRight;

        // Help overlay — hidden until H / Y is pressed.
        hud.helpPanel = CreatePanel(canvasObject.transform, "HelpPanel", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -64f), new Vector2(-80f, 150f), new Color(0.03f, 0.02f, 0.06f, 0.88f));
        RectTransform helpRect = hud.helpPanel.GetComponent<RectTransform>();
        helpRect.anchorMin = new Vector2(0.08f, 1f);
        helpRect.anchorMax = new Vector2(0.92f, 1f);
        helpRect.pivot = new Vector2(0.5f, 1f);
        helpRect.anchoredPosition = new Vector2(0f, -64f);
        helpRect.sizeDelta = new Vector2(0f, 150f);

        CreateText(hud.helpPanel.transform, font, "HelpTitle", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -10f), new Vector2(-40f, 32f), 24, TextAnchor.UpperLeft, Gold).text =
            "Controls";
        CreateText(hud.helpPanel.transform, font, "HelpKeyboard", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -44f), new Vector2(-40f, 28f), 20, TextAnchor.UpperLeft, new Color(0.9f, 0.88f, 0.92f)).text =
            "Keyboard:  WASD / Arrows = Move      R = Restart      Space = Next level      H = Help";
        CreateText(hud.helpPanel.transform, font, "HelpXbox", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -74f), new Vector2(-40f, 28f), 20, TextAnchor.UpperLeft, new Color(0.85f, 0.82f, 0.9f)).text =
            "Xbox:  Left Stick / D-pad = Move      B / View = Restart      A / Start = Next      Y = Help";
        CreateText(hud.helpPanel.transform, font, "HelpGoal", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -104f), new Vector2(-40f, 28f), 18, TextAnchor.UpperLeft, new Color(0.75f, 0.72f, 0.8f)).text =
            "Time attack: beat Best Level / Best Run. Reach the torii exit.";
        hud.helpPanel.SetActive(false);

        hud.messagePanel = CreatePanel(canvasObject.transform, "MessagePanel", new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(0f, 320f), new Color(0.02f, 0.01f, 0.04f, 0.82f));
        CreatePanel(hud.messagePanel.transform, "TrimTop", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 6f), Crimson);
        CreatePanel(hud.messagePanel.transform, "TrimBottom", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 6f), Crimson);
        hud.messageLabel = CreateText(hud.messagePanel.transform, font, "Message", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1500f, 280f), 48, TextAnchor.MiddleCenter, Color.white);
        hud.messageLabel.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        hud.messagePanel.SetActive(false);
        return hud;
    }

    void Update()
    {
        if (PlayerInput.HelpPressed())
            ShowHelpTemporarily();

        if (helpPanel != null && helpPanel.activeSelf && Time.unscaledTime >= helpHideAt)
            helpPanel.SetActive(false);
    }

    void ShowHelpTemporarily()
    {
        if (helpPanel == null)
            return;

        helpPanel.SetActive(true);
        helpHideAt = Time.unscaledTime + HelpVisibleSeconds;
    }

    public void ShowLevel(int index, int count)
    {
        shownLevelIndex = index;
        string night = index < NightNames.Length ? NightNames[index] : "Night " + (index + 1);
        levelLabel.text = night + "   Level " + (index + 1) + " / " + count;
        messagePanel.SetActive(false);
        if (helpPanel != null)
            helpPanel.SetActive(false);
        UpdateTimer(index, 0f, TimeAttack.RunElapsed);
    }

    public void UpdateTimer(int levelIndex, float levelTime, float runTime)
    {
        if (timerLabel == null)
            return;

        shownLevelIndex = levelIndex;
        string bestLevel = TimeAttack.HasBestLevel(levelIndex)
            ? TimeAttack.Format(TimeAttack.GetBestLevel(levelIndex))
            : "--:--.--";
        string bestRun = TimeAttack.HasBestRun()
            ? TimeAttack.Format(TimeAttack.GetBestRun())
            : "--:--.--";

        timerLabel.text =
            "Level  " + TimeAttack.Format(levelTime) + "\n"
            + "Run    " + TimeAttack.Format(runTime) + "\n"
            + "<color=#F2CC73>Best Level  " + bestLevel + "</color>\n"
            + "<color=#F2CC73>Best Run    " + bestRun + "</color>";
    }

    public void ShowLevelClear(float levelTime, bool newBest)
    {
        messagePanel.SetActive(true);
        if (helpPanel != null)
            helpPanel.SetActive(false);

        string best = TimeAttack.HasBestLevel(shownLevelIndex)
            ? TimeAttack.Format(TimeAttack.GetBestLevel(shownLevelIndex))
            : TimeAttack.Format(levelTime);

        messageLabel.text =
            "<size=78><color=#F2CC73>Demon Slain</color></size>\n"
            + "Level Clear!   Time  " + TimeAttack.Format(levelTime) + "\n"
            + (newBest ? "<color=#F2CC73>NEW BEST LEVEL!</color>\n" : "Best Level  " + best + "\n")
            + "Press <color=#F2CC73>Space</color> or Xbox <color=#F2CC73>A</color> for the next night";
    }

    public void ShowGameClear(float levelTime, float runTime, bool newBestLevel, bool newBestRun)
    {
        messagePanel.SetActive(true);
        if (helpPanel != null)
            helpPanel.SetActive(false);

        string levelNote = newBestLevel ? "  <color=#F2CC73>NEW BEST</color>" : "";
        string runNote = newBestRun ? "  <color=#F2CC73>NEW BEST RUN!</color>" : "";
        string bestRun = TimeAttack.HasBestRun()
            ? TimeAttack.Format(TimeAttack.GetBestRun())
            : TimeAttack.Format(runTime);

        messageLabel.text =
            "<size=78><color=#F2CC73>Dawn Breaks</color></size>\n"
            + "All demons slain — Game Clear\n"
            + "Last Level  " + TimeAttack.Format(levelTime) + levelNote + "\n"
            + "Total Run   " + TimeAttack.Format(runTime) + runNote + "\n"
            + "Best Run    " + bestRun + "\n"
            + "Press <color=#F2CC73>Space</color> or Xbox <color=#F2CC73>A</color> to start a new run";
    }

    static Font LoadFont()
    {
        string[] preferred = { "Georgia", "Palatino", "Times New Roman", "Arial", "Helvetica" };
        Font font = Font.CreateDynamicFontFromOSFont(preferred, 48);
        return font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    static GameObject CreatePanel(Transform parent, string objectName, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta, Color color)
    {
        var go = new GameObject(objectName);
        go.transform.SetParent(parent, false);

        Image image = go.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

        RectTransform rect = image.rectTransform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = sizeDelta;
        return go;
    }

    static Text CreateText(Transform parent, Font font, string objectName, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 size, int fontSize, TextAnchor alignment, Color color)
    {
        var go = new GameObject(objectName);
        go.transform.SetParent(parent, false);

        Text text = go.AddComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.supportRichText = true;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;

        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        outline.effectDistance = new Vector2(2f, -2f);

        RectTransform rect = text.rectTransform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(anchorMin.x, anchorMin.y);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        return text;
    }
}
