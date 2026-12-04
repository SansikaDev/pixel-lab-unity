namespace BugSquash.Core
{
    /// <summary>
    /// Persistence abstraction for the high score, so <see cref="ScoreService"/>
    /// can be tested without PlayerPrefs.
    /// </summary>
    public interface IHighScoreStore
    {
        /// <summary>Loads the stored high score, or 0 if none exists.</summary>
        int Load();

        /// <summary>Persists a new high score.</summary>
        void Save(int highScore);
    }
}
