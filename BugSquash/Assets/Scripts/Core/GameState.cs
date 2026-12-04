namespace BugSquash.Core
{
    /// <summary>
    /// High-level states of the game.
    /// </summary>
    public enum GameState
    {
        MainMenu,
        LevelSelect,
        Dialogue,
        Playing,
        Paused,
        LevelComplete,
        GameOver,
        Victory
    }
}
