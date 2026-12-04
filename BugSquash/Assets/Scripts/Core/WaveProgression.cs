using System;
using System.Collections.Generic;

namespace BugSquash.Core
{
    /// <summary>
    /// Pure wave state: which wave is active, how many of its enemies remain,
    /// and whether the final wave has been cleared.
    /// </summary>
    public sealed class WaveProgression
    {
        private const int NotStartedIndex = -1;

        private readonly IReadOnlyList<WaveConfig> waves;
        private readonly Func<WaveConfig, WaveConfig> adjustWave;
        private WaveConfig currentWave;

        /// <summary>Total number of waves.</summary>
        public int TotalWaves => waves.Count;

        /// <summary>Zero-based index of the active wave, or -1 before the first wave.</summary>
        public int CurrentWaveIndex { get; private set; } = NotStartedIndex;

        /// <summary>One-based number of the active wave (0 before the first wave).</summary>
        public int CurrentWaveNumber => CurrentWaveIndex + 1;

        /// <summary>The active wave (after adjustment), or null before the first wave.</summary>
        public WaveConfig CurrentWave => HasStarted ? currentWave : null;

        /// <summary>Enemies of the active wave that have not been killed yet (spawned or pending).</summary>
        public int EnemiesRemaining { get; private set; }

        /// <summary>True once the first wave has begun.</summary>
        public bool HasStarted => CurrentWaveIndex != NotStartedIndex;

        /// <summary>True when the active wave has no enemies left.</summary>
        public bool IsCurrentWaveCleared => HasStarted && EnemiesRemaining == 0;

        /// <summary>True if another wave follows the active one.</summary>
        public bool HasNextWave => CurrentWaveIndex + 1 < waves.Count;

        /// <summary>True when the last wave has been cleared.</summary>
        public bool IsComplete => !HasNextWave && IsCurrentWaveCleared;

        /// <summary>
        /// Creates a progression over the given waves. <paramref name="adjustWave"/>, if given, transforms each wave
        /// at the moment it starts (used by <see cref="AdaptiveDifficulty"/> so later waves reflect the latest rating).
        /// </summary>
        public WaveProgression(IReadOnlyList<WaveConfig> waves, Func<WaveConfig, WaveConfig> adjustWave = null)
        {
            if (waves == null) throw new ArgumentNullException(nameof(waves));
            if (waves.Count == 0) throw new ArgumentException("At least one wave is required.", nameof(waves));
            for (int i = 0; i < waves.Count; i++)
            {
                if (waves[i] == null) throw new ArgumentException($"Wave at index {i} is null.", nameof(waves));
            }
            this.waves = waves;
            this.adjustWave = adjustWave;
        }

        /// <summary>Moves to the next wave and resets the remaining-enemy counter.</summary>
        /// <returns>The newly active wave.</returns>
        /// <exception cref="InvalidOperationException">If the active wave is not cleared or no wave remains.</exception>
        public WaveConfig AdvanceToNextWave()
        {
            if (HasStarted && !IsCurrentWaveCleared)
                throw new InvalidOperationException("Cannot advance before the current wave is cleared.");
            if (!HasNextWave)
                throw new InvalidOperationException("There are no more waves.");

            CurrentWaveIndex++;
            WaveConfig authored = waves[CurrentWaveIndex];
            currentWave = adjustWave?.Invoke(authored) ?? authored;
            EnemiesRemaining = currentWave.TotalEnemies;
            return CurrentWave;
        }

        /// <summary>Records one enemy kill in the active wave.</summary>
        /// <returns>False if no wave is active or it was already cleared.</returns>
        public bool RecordEnemyKilled()
        {
            if (!HasStarted || EnemiesRemaining == 0) return false;
            EnemiesRemaining--;
            return true;
        }

        /// <summary>Returns to the state before the first wave.</summary>
        public void Reset()
        {
            CurrentWaveIndex = NotStartedIndex;
            currentWave = null;
            EnemiesRemaining = 0;
        }
    }
}
