using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// <see cref="ILevelProgressStore"/> backed by Unity's PlayerPrefs.
    /// </summary>
    public sealed class PlayerPrefsLevelProgressStore : ILevelProgressStore
    {
        private const string CompletedKey = "BugSquash.SprintSurvival.LevelsCompleted";

        /// <inheritdoc />
        public int LoadCompletedCount()
        {
            return PlayerPrefs.GetInt(CompletedKey, 0);
        }

        /// <inheritdoc />
        public void SaveCompletedCount(int completedCount)
        {
            PlayerPrefs.SetInt(CompletedKey, completedCount);
            PlayerPrefs.Save();
        }
    }
}
