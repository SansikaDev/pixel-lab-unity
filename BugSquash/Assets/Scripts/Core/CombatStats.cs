using System;

namespace BugSquash.Core
{
    /// <summary>
    /// How the player performed during one wave or boss fight: shots, hits, damage taken and time,
    /// measured against a par time. Input to <see cref="AdaptiveDifficulty"/>.
    /// </summary>
    public readonly struct CombatStats
    {
        private const float NeutralAccuracy = 0.5f;
        private const float WaveParBufferSeconds = 6f;
        private const float BossParSecondsPerHealth = 0.3f;
        private const float BossParBufferSeconds = 8f;

        /// <summary>Projectiles fired.</summary>
        public int ShotsFired { get; }

        /// <summary>Projectiles that damaged at least one target.</summary>
        public int ShotsLanded { get; }

        /// <summary>Total damage the player took.</summary>
        public int DamageTaken { get; }

        /// <summary>The player's maximum health (used to normalise damage).</summary>
        public int MaxHealth { get; }

        /// <summary>Seconds the encounter took.</summary>
        public float Seconds { get; }

        /// <summary>Seconds a competent player is expected to need.</summary>
        public float ParSeconds { get; }

        /// <summary>Creates and validates a stats snapshot.</summary>
        public CombatStats(int shotsFired, int shotsLanded, int damageTaken, int maxHealth, float seconds, float parSeconds)
        {
            if (shotsFired < 0 || shotsLanded < 0 || damageTaken < 0)
                throw new ArgumentOutOfRangeException(nameof(shotsFired), "Counts cannot be negative.");
            if (maxHealth <= 0) throw new ArgumentOutOfRangeException(nameof(maxHealth), "Max health must be positive.");
            if (parSeconds <= 0f) throw new ArgumentOutOfRangeException(nameof(parSeconds), "Par time must be positive.");

            ShotsFired = shotsFired;
            ShotsLanded = Math.Min(shotsLanded, shotsFired);
            DamageTaken = damageTaken;
            MaxHealth = maxHealth;
            Seconds = Math.Max(0f, seconds);
            ParSeconds = parSeconds;
        }

        /// <summary>0..1 share of projectiles that landed (neutral 0.5 when nothing was fired).</summary>
        public float Accuracy => ShotsFired == 0 ? NeutralAccuracy : (float)ShotsLanded / ShotsFired;

        /// <summary>0..1 share of max health that was lost.</summary>
        public float DamageFraction => Clamp01((float)DamageTaken / MaxHealth);

        /// <summary>0..1 speed rating: 1 at or under par, 0.5 at twice par, and so on.</summary>
        public float Pace => Seconds <= ParSeconds ? 1f : ParSeconds / Seconds;

        /// <summary>True when no damage was taken.</summary>
        public bool IsFlawless => DamageTaken == 0;

        /// <summary>Par time for a wave: the time it takes to spawn every bug plus a buffer to squash the last ones.</summary>
        public static float ParForWave(WaveConfig wave)
        {
            if (wave == null) throw new ArgumentNullException(nameof(wave));
            return wave.TotalEnemies * wave.SpawnInterval + WaveParBufferSeconds;
        }

        /// <summary>Par time for a boss fight, proportional to its health.</summary>
        public static float ParForBoss(BossDefinition boss)
        {
            if (boss == null) throw new ArgumentNullException(nameof(boss));
            return boss.MaxHealth * BossParSecondsPerHealth + BossParBufferSeconds;
        }

        internal static float Clamp01(float value) => value < 0f ? 0f : value > 1f ? 1f : value;
    }

    /// <summary>Accumulates <see cref="CombatStats"/> during an encounter.</summary>
    public sealed class CombatTracker
    {
        private int shotsFired;
        private int shotsLanded;
        private int damageTaken;
        private float seconds;

        /// <summary>Records one projectile fired.</summary>
        public void RecordShot() => shotsFired++;

        /// <summary>Records one projectile that damaged something.</summary>
        public void RecordLanded() => shotsLanded++;

        /// <summary>Records damage taken by the player.</summary>
        public void RecordDamage(int amount)
        {
            if (amount > 0) damageTaken += amount;
        }

        /// <summary>Advances the encounter clock.</summary>
        public void Tick(float deltaTime)
        {
            if (deltaTime > 0f) seconds += deltaTime;
        }

        /// <summary>Starts a new encounter.</summary>
        public void Reset()
        {
            shotsFired = 0;
            shotsLanded = 0;
            damageTaken = 0;
            seconds = 0f;
        }

        /// <summary>Returns the stats gathered since the last <see cref="Reset"/>.</summary>
        public CombatStats Snapshot(int maxHealth, float parSeconds)
        {
            return new CombatStats(shotsFired, shotsLanded, damageTaken, maxHealth, seconds, parSeconds);
        }
    }
}
