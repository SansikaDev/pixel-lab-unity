using UnityEngine;

// Local time-attack records. Compare with friends using Best Level / Best Run on screen.
public static class TimeAttack
{
    const string LevelKeyPrefix = "TimeAttack.BestLevel.";
    const string RunKey = "TimeAttack.BestRun";
    const float NoRecord = -1f;

    static float levelStartUnscaled;
    static float runStartUnscaled;
    static bool levelRunning;
    static bool runRunning;
    static float lastLevelTime;
    static float lastRunTime;
    static bool lastLevelWasBest;
    static bool lastRunWasBest;
    static int lastClearedLevelIndex = -1;

    public static int LastClearedLevelIndex => lastClearedLevelIndex;
    public static float LastLevelTime => lastLevelTime;
    public static float LastRunTime => lastRunTime;
    public static bool LastLevelWasBest => lastLevelWasBest;
    public static bool LastRunWasBest => lastRunWasBest;

    public static float LevelElapsed =>
        levelRunning ? Time.unscaledTime - levelStartUnscaled : lastLevelTime;

    // Continuous clock from Night 1 until the final clear (or until a new run starts).
    public static float RunElapsed =>
        runRunning ? Time.unscaledTime - runStartUnscaled : lastRunTime;

    public static void BeginRun()
    {
        runStartUnscaled = Time.unscaledTime;
        runRunning = true;
        lastRunTime = 0f;
        lastRunWasBest = false;
    }

    public static void BeginLevel()
    {
        levelStartUnscaled = Time.unscaledTime;
        levelRunning = true;
        lastLevelTime = 0f;
        lastLevelWasBest = false;
    }

    public static void CancelLevel()
    {
        levelRunning = false;
        lastLevelTime = 0f;
        lastLevelWasBest = false;
    }

    public static float FinishLevel(int levelIndex, bool isFinalLevel)
    {
        float levelTime = Time.unscaledTime - levelStartUnscaled;
        levelRunning = false;
        lastLevelTime = levelTime;
        lastClearedLevelIndex = levelIndex;
        lastLevelWasBest = TrySaveBestLevel(levelIndex, levelTime);

        float runTime = Time.unscaledTime - runStartUnscaled;
        lastRunTime = runTime;

        if (isFinalLevel && runRunning)
        {
            runRunning = false;
            lastRunWasBest = TrySaveBestRun(runTime);
        }
        else
        {
            lastRunWasBest = false;
        }

        return levelTime;
    }

    public static float GetBestLevel(int levelIndex)
    {
        return PlayerPrefs.GetFloat(LevelKeyPrefix + levelIndex, NoRecord);
    }

    public static float GetBestRun()
    {
        return PlayerPrefs.GetFloat(RunKey, NoRecord);
    }

    public static bool HasBestLevel(int levelIndex)
    {
        return GetBestLevel(levelIndex) > 0f;
    }

    public static bool HasBestRun()
    {
        return GetBestRun() > 0f;
    }

    public static string Format(float seconds)
    {
        if (seconds < 0f)
            return "--:--.--";

        int minutes = Mathf.FloorToInt(seconds / 60f);
        float remainder = seconds - minutes * 60f;
        return string.Format("{0:00}:{1:00.00}", minutes, remainder);
    }

    static bool TrySaveBestLevel(int levelIndex, float time)
    {
        float best = GetBestLevel(levelIndex);
        if (best > 0f && time >= best)
            return false;

        PlayerPrefs.SetFloat(LevelKeyPrefix + levelIndex, time);
        PlayerPrefs.Save();
        return true;
    }

    static bool TrySaveBestRun(float time)
    {
        float best = GetBestRun();
        if (best > 0f && time >= best)
            return false;

        PlayerPrefs.SetFloat(RunKey, time);
        PlayerPrefs.Save();
        return true;
    }
}
