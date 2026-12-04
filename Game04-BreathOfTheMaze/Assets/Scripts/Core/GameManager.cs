using UnityEngine;

// Tracks the current level and the clear / restart flow. The only singleton.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool LevelCleared { get; private set; }

    LevelLoader loader;
    GameHud hud;
    int levelIndex;
    bool gameCleared;
    bool restartQueued;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void Initialize(LevelLoader levelLoader, GameHud gameHud)
    {
        loader = levelLoader;
        hud = gameHud;
    }

    public void LoadLevel(int index)
    {
        levelIndex = index;
        LevelCleared = false;
        gameCleared = false;
        restartQueued = false;
        loader.Build(index);

        if (index == 0)
            TimeAttack.BeginRun();
        TimeAttack.BeginLevel();

        hud.ShowLevel(index, LevelData.Levels.Length);
        GameAudio.LevelStart();
    }

    public void RestartLevel()
    {
        // Physics callbacks must not destroy the level. Apply this on the next Update.
        if (restartQueued || LevelCleared)
            return;

        restartQueued = true;
        GameAudio.Defeated();
    }

    public void CompleteLevel()
    {
        if (LevelCleared)
            return;

        LevelCleared = true;
        bool finalLevel = levelIndex >= LevelData.Levels.Length - 1;
        float levelTime = TimeAttack.FinishLevel(levelIndex, finalLevel);

        if (finalLevel)
        {
            gameCleared = true;
            hud.ShowGameClear(levelTime, TimeAttack.LastRunTime, TimeAttack.LastLevelWasBest, TimeAttack.LastRunWasBest);
            GameAudio.GameClear();
            return;
        }

        hud.ShowLevelClear(levelTime, TimeAttack.LastLevelWasBest);
        GameAudio.LevelClear();
    }

    void Update()
    {
        if (!LevelCleared)
            hud.UpdateTimer(levelIndex, TimeAttack.LevelElapsed, TimeAttack.RunElapsed);

        if (restartQueued || PlayerInput.RestartPressed())
        {
            TimeAttack.CancelLevel();
            LoadLevel(levelIndex);
            return;
        }

        if (LevelCleared && PlayerInput.NextPressed())
        {
            if (gameCleared)
                LoadLevel(0);
            else
                LoadLevel(levelIndex + 1);
        }
    }
}
