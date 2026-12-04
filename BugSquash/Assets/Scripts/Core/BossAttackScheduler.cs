using System;
using System.Collections.Generic;

namespace BugSquash.Core
{
    /// <summary>
    /// Decides when a boss attacks and which attack comes next (round-robin).
    /// Attacks come faster once the boss is enraged by low health.
    /// </summary>
    public sealed class BossAttackScheduler
    {
        /// <summary>Interval multiplier applied while enraged.</summary>
        public const float EnragedIntervalMultiplier = 0.6f;

        private readonly IReadOnlyList<BossAttackType> attacks;
        private readonly float baseInterval;
        private readonly float enrageHealthFraction;
        private float timer;
        private int nextIndex;

        /// <summary>True once health has dropped to the enrage threshold.</summary>
        public bool IsEnraged { get; private set; }

        /// <summary>Seconds between attacks in the current mood.</summary>
        public float CurrentInterval => IsEnraged ? baseInterval * EnragedIntervalMultiplier : baseInterval;

        /// <summary>Creates a scheduler; the first attack happens after one full interval.</summary>
        public BossAttackScheduler(IReadOnlyList<BossAttackType> attacks, float interval, float enrageHealthFraction)
        {
            if (attacks == null || attacks.Count == 0) throw new ArgumentException("At least one attack is required.", nameof(attacks));
            if (interval <= 0f) throw new ArgumentOutOfRangeException(nameof(interval), "Interval must be positive.");

            this.attacks = attacks;
            baseInterval = interval;
            this.enrageHealthFraction = enrageHealthFraction;
            timer = interval;
        }

        /// <summary>Convenience constructor reading values from a <see cref="BossDefinition"/>.</summary>
        public BossAttackScheduler(BossDefinition boss)
            : this(boss?.Attacks, boss?.AttackInterval ?? 0f, boss?.EnrageHealthFraction ?? 0f)
        {
        }

        /// <summary>Advances time and reports an attack when one is due.</summary>
        /// <param name="deltaTime">Elapsed seconds.</param>
        /// <param name="healthFraction">Boss health as 0..1, used for enraging.</param>
        /// <param name="attack">The attack to perform when the method returns true.</param>
        public bool Tick(float deltaTime, float healthFraction, out BossAttackType attack)
        {
            if (!IsEnraged && healthFraction <= enrageHealthFraction) IsEnraged = true;

            timer -= deltaTime;
            if (timer > 0f)
            {
                attack = default;
                return false;
            }

            attack = attacks[nextIndex];
            nextIndex = (nextIndex + 1) % attacks.Count;
            timer = CurrentInterval;
            return true;
        }
    }
}
