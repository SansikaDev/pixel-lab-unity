using UnityEngine;
using UnityEngine.SceneManagement;

// Switches between title, play, and game over. This object also keeps the score.
public class GameDirector : MonoBehaviour
{
    // Confirm on title / game over: Space, Enter, Xbox A, or Start.
    public enum Phase
    {
        Title,
        Playing,
        GameOver,
    }

    public static GameDirector Instance { get; private set; }
    public static bool IsPlaying => Instance != null && Instance.phase == Phase.Playing;

    public Phase phase = Phase.Title;
    public int score;

    PlayerSurvival player;
    GUIStyle label;
    GUIStyle hud;
    GUIStyle title;
    GUIStyle button;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        Coin.Alive = 0;
        player = FindAnyObjectByType<PlayerSurvival>();
    }

    public void AddScore(int amount)
    {
        if (phase != Phase.Playing)
            return;
        score += amount;
    }

    public void GameOver()
    {
        if (phase != Phase.Playing)
            return;
        phase = Phase.GameOver;
        Time.timeScale = 0f;
        SoundFx.Play(SoundFx.Sound.GameOver, 0.6f);
    }

    void StartGame()
    {
        phase = Phase.Playing;
        Time.timeScale = 1f;
        SoundFx.Play(SoundFx.Sound.Start, 0.55f);
    }

    void Restart()
    {
        SoundFx.Play(SoundFx.Sound.Pop, 0.5f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Update()
    {
        if (phase == Phase.Playing)
            return;

        if (GameControls.ConfirmPressed())
        {
            if (phase == Phase.Title)
                StartGame();
            else
                Restart();
        }
    }

    void OnGUI()
    {
        EnsureStyles();

        if (phase == Phase.Playing)
        {
            DrawHud();
            return;
        }

        if (phase == Phase.Title)
            DrawPanel(
                "Forest Survival",
                "Hazards aim nearer over time. Bomb acorns blink then explode!\nMud appears after score 20. Bees after score 70.\nMushrooms chase from all sides. Grab coins and survive!\n\n"
                + "Controls\n"
                + "Keyboard:  WASD / Arrows = Move    Space = Jump    Enter = Start\n"
                + "Xbox:  Left Stick / D-pad = Move    A = Jump / Start",
                "Start",
                StartGame);
        else
            DrawPanel(
                "Game Over",
                "Score  " + score + "\n\n"
                + "Keyboard: Space / Enter = Play again\n"
                + "Xbox: A / Start = Play again",
                "Play again",
                Restart);
    }

    void DrawHud()
    {
        int hp = player != null ? player.Hp : 0;
        int max = player != null ? player.maxHp : 0;
        GUI.Box(new Rect(16, 16, 460, 132), GUIContent.none);
        GUI.Label(
            new Rect(28, 22, 436, 118),
            "HP  " + hp + " / " + max + "    Score  " + score
            + "\nShadows · bombs · mud after 20 · bees after 70"
            + "\nKeyboard: WASD Move · Space Jump"
            + "\nXbox: Left Stick Move · A Jump",
            hud);
    }

    void DrawPanel(string heading, string body, string action, System.Action onClick)
    {
        float width = 680f;
        float height = 380f;
        float x = (Screen.width - width) * 0.5f;
        float y = (Screen.height - height) * 0.5f;

        GUI.Box(new Rect(x, y, width, height), GUIContent.none);
        GUI.Label(new Rect(x + 24, y + 28, width - 48, 52), heading, title);
        GUI.Label(new Rect(x + 24, y + 96, width - 48, 100), body, label);

        if (GUI.Button(new Rect(x + width * 0.5f - 110f, y + height - 72f, 220f, 46f), action, button))
            onClick();
    }

    void EnsureStyles()
    {
        if (label != null)
            return;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        label = new GUIStyle(GUI.skin.label)
        {
            font = font,
            fontSize = 18,
            wordWrap = true,
            alignment = TextAnchor.UpperCenter,
        };
        label.normal.textColor = Color.white;

        hud = new GUIStyle(label) { alignment = TextAnchor.UpperLeft };
        title = new GUIStyle(label) { fontSize = 32 };

        button = new GUIStyle(GUI.skin.button)
        {
            font = font,
            fontSize = 20,
        };
        button.normal.textColor = Color.white;
    }
}
