using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// <see cref="IHighScoreStore"/> backed by Unity's PlayerPrefs.
    /// </summary>
    public sealed class PlayerPrefsHighScoreStore : IHighScoreStore
    {
        private const string HighScoreKey = "BugSquash.SprintSurvival.HighScore";

        /// <inheritdoc />
        public int Load()
        {
            return PlayerPrefs.GetInt(HighScoreKey, 0);
        }

        /// <inheritdoc />
        public void Save(int highScore)
        {
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }
    }
}
