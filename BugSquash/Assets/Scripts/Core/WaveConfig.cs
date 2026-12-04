using System;
using System.Collections.Generic;

namespace BugSquash.Core
{
    /// <summary>
    /// Data describing one wave: its name, enemy composition, spawn pacing and difficulty.
    /// Waves for each level are defined in <see cref="LevelCatalog"/>.
    /// </summary>
    public sealed class WaveConfig
    {
        /// <summary>Display name of the wave (an SDLC phase).</summary>
        public string Name { get; }

        /// <summary>Number of Normal bugs.</summary>
        public int NormalCount { get; }

        /// <summary>Number of Fast bugs.</summary>
        public int FastCount { get; }

        /// <summary>Number of Tank bugs.</summary>
        public int TankCount { get; }

        /// <summary>Seconds between two spawns.</summary>
        public float SpawnInterval { get; }

        /// <summary>Multiplier applied to every enemy's base speed in this wave.</summary>
        public float SpeedMultiplier { get; }

        /// <summary>Total number of enemies in the wave.</summary>
        public int TotalEnemies => NormalCount + FastCount + TankCount;

        /// <summary>Creates and validates a wave configuration.</summary>
        public WaveConfig(string name, int normalCount, int fastCount, int tankCount, float spawnInterval, float speedMultiplier)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Wave name is required.", nameof(name));
            if (normalCount < 0 || fastCount < 0 || tankCount < 0)
                throw new ArgumentOutOfRangeException(nameof(normalCount), "Enemy counts cannot be negative.");
            if (normalCount + fastCount + tankCount == 0)
                throw new ArgumentException("A wave must contain at least one enemy.");
            if (spawnInterval <= 0f) throw new ArgumentOutOfRangeException(nameof(spawnInterval), "Spawn interval must be positive.");
            if (speedMultiplier <= 0f) throw new ArgumentOutOfRangeException(nameof(speedMultiplier), "Speed multiplier must be positive.");

            Name = name;
            NormalCount = normalCount;
            FastCount = fastCount;
            TankCount = tankCount;
            SpawnInterval = spawnInterval;
            SpeedMultiplier = speedMultiplier;
        }

        /// <summary>Returns the wave's enemies as an ordered list (Normal, then Fast, then Tank).</summary>
        public List<EnemyType> CreateSpawnList()
        {
            var list = new List<EnemyType>(TotalEnemies);
            for (int i = 0; i < NormalCount; i++) list.Add(EnemyType.Normal);
            for (int i = 0; i < FastCount; i++) list.Add(EnemyType.Fast);
            for (int i = 0; i < TankCount; i++) list.Add(EnemyType.Tank);
            return list;
        }
    }
}
