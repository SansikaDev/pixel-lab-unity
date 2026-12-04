using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// <see cref="ISkillStore"/> backed by Unity's PlayerPrefs: one key for the overall rating and one per level.
    /// </summary>
    public sealed class PlayerPrefsSkillStore : ISkillStore
    {
        private const string RatingKey = "BugSquash.SprintSurvival.SkillRating";

        /// <inheritdoc />
        public float Load(int slot, float fallback)
        {
            return PlayerPrefs.GetFloat(KeyFor(slot), fallback);
        }

        /// <inheritdoc />
        public void Save(int slot, float rating)
        {
            PlayerPrefs.SetFloat(KeyFor(slot), rating);
            PlayerPrefs.Save();
        }

        /// <inheritdoc />
        public void Clear(int slot)
        {
            PlayerPrefs.DeleteKey(KeyFor(slot));
            PlayerPrefs.Save();
        }

        private static string KeyFor(int slot)
        {
            return slot == AdaptiveDifficulty.OverallSlot ? RatingKey : $"{RatingKey}.Level{slot + 1}";
        }
    }
}
