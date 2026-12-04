using System;
using System.Collections.Generic;

namespace BugSquash.Core
{
    /// <summary>The moves a boss can perform.</summary>
    public enum BossAttackType
    {
        Charge,
        RadialBurst,
        AimedVolley,
        Teleport,
        Summon
    }

    /// <summary>Which procedural look the runtime builds for a boss.</summary>
    public enum BossAppearance
    {
        ScopeCreep,
        SpaghettiArchitect,
        NullPointer,
        FlakyTest,
        MergeConflict
    }

    /// <summary>
    /// Immutable data describing a level boss: identity, stats and attack rotation.
    /// </summary>
    public sealed class BossDefinition
    {
        /// <summary>Display name, e.g. "Scope Creep".</summary>
        public string Name { get; }

        /// <summary>Short epithet shown under the name.</summary>
        public string Epithet { get; }

        /// <summary>Visual style used by the runtime.</summary>
        public BossAppearance Appearance { get; }

        /// <summary>Hit points.</summary>
        public int MaxHealth { get; }

        /// <summary>Chase speed in world units per second.</summary>
        public float Speed { get; }

        /// <summary>World-space size (diameter).</summary>
        public float Size { get; }

        /// <summary>Score awarded on defeat.</summary>
        public int Points { get; }

        /// <summary>Damage dealt to the player on contact.</summary>
        public int ContactDamage { get; }

        /// <summary>Attacks used in round-robin order.</summary>
        public IReadOnlyList<BossAttackType> Attacks { get; }

        /// <summary>Seconds between attacks before enraging.</summary>
        public float AttackInterval { get; }

        /// <summary>Health fraction at or below which the boss enrages and attacks faster.</summary>
        public float EnrageHealthFraction { get; }

        /// <summary>Multiplier on projectiles and minions per attack (1 = authored).</summary>
        public float AttackPower { get; }

        /// <summary>Creates and validates a boss definition.</summary>
        public BossDefinition(string name, string epithet, BossAppearance appearance, int maxHealth, float speed, float size,
            int points, int contactDamage, IReadOnlyList<BossAttackType> attacks, float attackInterval, float enrageHealthFraction,
            float attackPower = 1f)
        {
            if (attackPower <= 0f) throw new ArgumentOutOfRangeException(nameof(attackPower), "Attack power must be positive.");
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Boss name is required.", nameof(name));
            if (maxHealth <= 0) throw new ArgumentOutOfRangeException(nameof(maxHealth), "Max health must be positive.");
            if (speed < 0f || size <= 0f) throw new ArgumentOutOfRangeException(nameof(size), "Speed must be non-negative and size positive.");
            if (attacks == null || attacks.Count == 0) throw new ArgumentException("A boss needs at least one attack.", nameof(attacks));
            if (attackInterval <= 0f) throw new ArgumentOutOfRangeException(nameof(attackInterval), "Attack interval must be positive.");
            if (enrageHealthFraction < 0f || enrageHealthFraction > 1f)
                throw new ArgumentOutOfRangeException(nameof(enrageHealthFraction), "Enrage fraction must be between 0 and 1.");

            Name = name;
            Epithet = epithet ?? string.Empty;
            Appearance = appearance;
            MaxHealth = maxHealth;
            Speed = speed;
            Size = size;
            Points = points;
            ContactDamage = contactDamage;
            Attacks = attacks;
            AttackInterval = attackInterval;
            EnrageHealthFraction = enrageHealthFraction;
            AttackPower = attackPower;
        }
    }
}
