using System;

namespace BugSquash.Core
{
    /// <summary>
    /// Pure health model: tracks hit points, healing, death and an optional
    /// invulnerability window after taking damage. Time is advanced explicitly
    /// through <see cref="Tick"/> so the class is fully unit-testable.
    /// </summary>
    public sealed class Health
    {
        private float invulnerabilityRemaining;

        /// <summary>Raised after damage is applied. Argument is the damage amount actually removed.</summary>
        public event Action<int> Damaged;

        /// <summary>Raised after healing is applied. Argument is the amount actually restored.</summary>
        public event Action<int> Healed;

        /// <summary>Raised once when health reaches zero.</summary>
        public event Action Died;

        /// <summary>Maximum hit points.</summary>
        public int Max { get; }

        /// <summary>Current hit points, between 0 and <see cref="Max"/>.</summary>
        public int Current { get; private set; }

        /// <summary>Seconds of invulnerability granted after each successful hit.</summary>
        public float InvulnerabilityDuration { get; }

        /// <summary>True when current health is zero.</summary>
        public bool IsDead => Current <= 0;

        /// <summary>True while the post-hit invulnerability window is active.</summary>
        public bool IsInvulnerable => invulnerabilityRemaining > 0f;

        /// <summary>Current health as a 0..1 fraction of <see cref="Max"/>.</summary>
        public float Fraction => (float)Current / Max;

        /// <summary>Creates a health model at full health.</summary>
        /// <param name="max">Maximum hit points; must be positive.</param>
        /// <param name="invulnerabilityDuration">Seconds of invulnerability after a hit; must be non-negative.</param>
        public Health(int max, float invulnerabilityDuration = 0f)
        {
            if (max <= 0) throw new ArgumentOutOfRangeException(nameof(max), "Max health must be positive.");
            if (invulnerabilityDuration < 0f)
                throw new ArgumentOutOfRangeException(nameof(invulnerabilityDuration), "Duration cannot be negative.");

            Max = max;
            Current = max;
            InvulnerabilityDuration = invulnerabilityDuration;
        }

        /// <summary>
        /// Applies damage unless the target is dead, invulnerable or the amount is zero.
        /// </summary>
        /// <param name="amount">Non-negative damage amount.</param>
        /// <returns>True if damage was applied.</returns>
        public bool TakeDamage(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), "Damage cannot be negative.");
            if (amount == 0 || IsDead || IsInvulnerable) return false;

            int applied = Math.Min(amount, Current);
            Current -= applied;
            invulnerabilityRemaining = InvulnerabilityDuration;

            Damaged?.Invoke(applied);
            if (IsDead) Died?.Invoke();
            return true;
        }

        /// <summary>Restores health up to <see cref="Max"/>. Dead targets cannot be healed.</summary>
        /// <param name="amount">Non-negative heal amount.</param>
        /// <returns>The amount of health actually restored.</returns>
        public int Heal(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), "Heal amount cannot be negative.");
            if (IsDead) return 0;

            int restored = Math.Min(amount, Max - Current);
            if (restored == 0) return 0;

            Current += restored;
            Healed?.Invoke(restored);
            return restored;
        }

        /// <summary>Advances the invulnerability timer.</summary>
        /// <param name="deltaTime">Elapsed seconds.</param>
        public void Tick(float deltaTime)
        {
            if (invulnerabilityRemaining > 0f)
            {
                invulnerabilityRemaining = Math.Max(0f, invulnerabilityRemaining - deltaTime);
            }
        }

        /// <summary>Restores full health and clears invulnerability.</summary>
        public void Reset()
        {
            Current = Max;
            invulnerabilityRemaining = 0f;
        }
    }
}
