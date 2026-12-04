using System;

namespace BugSquash.Core
{
    /// <summary>
    /// Immutable gameplay stats for one enemy type. This is the single source of truth
    /// for speed, health, size, score value and contact damage.
    /// </summary>
    public readonly struct EnemyDefinition
    {
        /// <summary>Which enemy type these stats describe.</summary>
        public EnemyType Type { get; }

        /// <summary>Movement speed in world units per second.</summary>
        public float Speed { get; }

        /// <summary>Hit points (one bullet removes one point by default).</summary>
        public int MaxHealth { get; }

        /// <summary>World-space diameter of the enemy.</summary>
        public float Size { get; }

        /// <summary>Score awarded when this enemy is squashed.</summary>
        public int Points { get; }

        /// <summary>Damage dealt to the player on contact.</summary>
        public int ContactDamage { get; }

        /// <summary>Creates a new enemy definition.</summary>
        public EnemyDefinition(EnemyType type, float speed, int maxHealth, float size, int points, int contactDamage)
        {
            Type = type;
            Speed = speed;
            MaxHealth = maxHealth;
            Size = size;
            Points = points;
            ContactDamage = contactDamage;
        }
    }

    /// <summary>
    /// Lookup table for <see cref="EnemyDefinition"/> values per <see cref="EnemyType"/>.
    /// </summary>
    public static class EnemyDefinitions
    {
        /// <summary>Stats for the standard bug.</summary>
        public static readonly EnemyDefinition Normal =
            new EnemyDefinition(EnemyType.Normal, speed: 2f, maxHealth: 1, size: 0.8f, points: 10, contactDamage: 10);

        /// <summary>Stats for the small, quick bug.</summary>
        public static readonly EnemyDefinition Fast =
            new EnemyDefinition(EnemyType.Fast, speed: 3.5f, maxHealth: 1, size: 0.55f, points: 15, contactDamage: 8);

        /// <summary>Stats for the large, slow, durable bug.</summary>
        public static readonly EnemyDefinition Tank =
            new EnemyDefinition(EnemyType.Tank, speed: 1.2f, maxHealth: 4, size: 1.25f, points: 30, contactDamage: 20);

        /// <summary>Returns the definition for the given enemy type.</summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown for unknown enemy types.</exception>
        public static EnemyDefinition Get(EnemyType type)
        {
            switch (type)
            {
                case EnemyType.Normal: return Normal;
                case EnemyType.Fast: return Fast;
                case EnemyType.Tank: return Tank;
                default: throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown enemy type.");
            }
        }
    }
}
