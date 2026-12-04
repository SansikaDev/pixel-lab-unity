using System;

namespace BugSquash.Core
{
    /// <summary>Persistence abstraction for level progress.</summary>
    public interface ILevelProgressStore
    {
        /// <summary>Loads how many levels have been completed (0 if none).</summary>
        int LoadCompletedCount();

        /// <summary>Persists how many levels have been completed.</summary>
        void SaveCompletedCount(int completedCount);
    }

    /// <summary>
    /// Tracks which levels are completed and unlocked. Levels unlock strictly in order.
    /// </summary>
    public sealed class LevelProgress
    {
        private readonly ILevelProgressStore store;

        /// <summary>Total number of levels.</summary>
        public int TotalLevels { get; }

        /// <summary>Number of levels completed (levels 0..CompletedCount-1 are done).</summary>
        public int CompletedCount { get; private set; }

        /// <summary>Number of playable levels (completed ones plus the next).</summary>
        public int UnlockedCount => Math.Min(CompletedCount + 1, TotalLevels);

        /// <summary>True when every level has been completed.</summary>
        public bool IsAllComplete => CompletedCount >= TotalLevels;

        /// <summary>Creates progress and loads it from <paramref name="store"/>.</summary>
        public LevelProgress(ILevelProgressStore store, int totalLevels)
        {
            if (totalLevels <= 0) throw new ArgumentOutOfRangeException(nameof(totalLevels), "There must be at least one level.");
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            TotalLevels = totalLevels;
            CompletedCount = Clamp(store.LoadCompletedCount());
        }

        /// <summary>True if the zero-based level can be played.</summary>
        public bool IsUnlocked(int levelIndex) => levelIndex >= 0 && levelIndex < UnlockedCount;

        /// <summary>True if the zero-based level has been beaten.</summary>
        public bool IsCompleted(int levelIndex) => levelIndex >= 0 && levelIndex < CompletedCount;

        /// <summary>Marks a level as completed, unlocking the next one, and saves.</summary>
        /// <returns>True if this unlocked new progress.</returns>
        public bool MarkCompleted(int levelIndex)
        {
            if (levelIndex < 0 || levelIndex >= TotalLevels) throw new ArgumentOutOfRangeException(nameof(levelIndex));
            if (levelIndex < CompletedCount) return false;
            if (levelIndex > CompletedCount) throw new InvalidOperationException("Levels must be completed in order.");

            CompletedCount = levelIndex + 1;
            store.SaveCompletedCount(CompletedCount);
            return true;
        }

        /// <summary>Clears all progress and saves.</summary>
        public void Reset()
        {
            CompletedCount = 0;
            store.SaveCompletedCount(0);
        }

        private int Clamp(int value) => Math.Max(0, Math.Min(value, TotalLevels));
    }
}
