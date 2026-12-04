using System;
using System.Collections.Generic;

namespace BugSquash.Core
{
    /// <summary>Every weapon Dev can carry, in unlock order.</summary>
    public enum WeaponType
    {
        Debugger,
        Refactor,
        StackTrace,
        UnitTest,
        Rollback
    }

    /// <summary>Immutable stats for one weapon. Behaviours combine: any weapon can pierce, home or explode.</summary>
    public sealed class WeaponDefinition
    {
        public WeaponType Type { get; }

        /// <summary>Display name, e.g. "Refactor".</summary>
        public string Name { get; }

        /// <summary>One-line description of how the weapon plays.</summary>
        public string Tagline { get; }

        /// <summary>Seconds between trigger pulls.</summary>
        public float FireInterval { get; }

        /// <summary>Projectiles per trigger pull.</summary>
        public int ProjectileCount { get; }

        /// <summary>Total fan angle across all projectiles of one pull, in degrees.</summary>
        public float SpreadDegrees { get; }

        /// <summary>Projectile speed in world units per second.</summary>
        public float Speed { get; }

        /// <summary>Seconds before a projectile expires (range = speed × lifetime).</summary>
        public float Lifetime { get; }

        /// <summary>Damage per direct hit.</summary>
        public int Damage { get; }

        /// <summary>Extra targets a projectile passes through before it is spent.</summary>
        public int Pierce { get; }

        /// <summary>Degrees per second a projectile turns toward the nearest bug (0 = straight).</summary>
        public float HomingDegreesPerSecond { get; }

        /// <summary>Radius of the blast when the projectile is spent (0 = no blast).</summary>
        public float ExplosionRadius { get; }

        /// <summary>Damage dealt to everything inside the blast.</summary>
        public int ExplosionDamage { get; }

        /// <summary>Projectile size in world units.</summary>
        public float Size { get; }

        /// <summary>Length-to-width ratio of the projectile (1 = round, larger = beam).</summary>
        public float Stretch { get; }

        public bool IsHoming => HomingDegreesPerSecond > 0f;
        public bool IsExplosive => ExplosionRadius > 0f && ExplosionDamage > 0;

        public WeaponDefinition(WeaponType type, string name, string tagline, float fireInterval, int projectileCount, float spreadDegrees,
            float speed, float lifetime, int damage, int pierce, float homingDegreesPerSecond, float explosionRadius, int explosionDamage,
            float size, float stretch)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Weapon name is required.", nameof(name));
            if (fireInterval <= 0f) throw new ArgumentOutOfRangeException(nameof(fireInterval), "Fire interval must be positive.");
            if (projectileCount < 1) throw new ArgumentOutOfRangeException(nameof(projectileCount), "At least one projectile is required.");
            if (speed <= 0f || lifetime <= 0f || size <= 0f || stretch < 1f)
                throw new ArgumentOutOfRangeException(nameof(speed), "Speed, lifetime and size must be positive; stretch at least 1.");
            if (damage < 0 || pierce < 0 || explosionDamage < 0 || spreadDegrees < 0f || homingDegreesPerSecond < 0f || explosionRadius < 0f)
                throw new ArgumentOutOfRangeException(nameof(damage), "Weapon stats cannot be negative.");

            Type = type;
            Name = name;
            Tagline = tagline ?? string.Empty;
            FireInterval = fireInterval;
            ProjectileCount = projectileCount;
            SpreadDegrees = spreadDegrees;
            Speed = speed;
            Lifetime = lifetime;
            Damage = damage;
            Pierce = pierce;
            HomingDegreesPerSecond = homingDegreesPerSecond;
            ExplosionRadius = explosionRadius;
            ExplosionDamage = explosionDamage;
            Size = size;
            Stretch = stretch;
        }

        /// <summary>Angle offset in degrees of projectile <paramref name="index"/> within one pull, centred on the aim.</summary>
        public float AngleOffset(int index)
        {
            if (ProjectileCount == 1) return 0f;
            float step = SpreadDegrees / (ProjectileCount - 1);
            return -SpreadDegrees * 0.5f + step * index;
        }
    }

    /// <summary>
    /// The arsenal. Dev starts with the Debugger; each completed level unlocks the next weapon,
    /// so the final level can be played with all five. This is tuning data, like the level catalog.
    /// </summary>
    public static class WeaponCatalog
    {
        public static readonly WeaponDefinition Debugger = new WeaponDefinition(WeaponType.Debugger, "Debugger",
            "Reliable single shots", fireInterval: 0.25f, projectileCount: 1, spreadDegrees: 0f, speed: 14f, lifetime: 2f,
            damage: 1, pierce: 0, homingDegreesPerSecond: 0f, explosionRadius: 0f, explosionDamage: 0, size: 0.22f, stretch: 1f);

        public static readonly WeaponDefinition Refactor = new WeaponDefinition(WeaponType.Refactor, "Refactor",
            "Close-range spread of five pellets", fireInterval: 0.6f, projectileCount: 5, spreadDegrees: 40f, speed: 12f, lifetime: 0.45f,
            damage: 1, pierce: 0, homingDegreesPerSecond: 0f, explosionRadius: 0f, explosionDamage: 0, size: 0.18f, stretch: 1f);

        public static readonly WeaponDefinition StackTrace = new WeaponDefinition(WeaponType.StackTrace, "Stack Trace",
            "Piercing beam, hits a whole line of bugs", fireInterval: 0.45f, projectileCount: 1, spreadDegrees: 0f, speed: 26f, lifetime: 1f,
            damage: 2, pierce: 4, homingDegreesPerSecond: 0f, explosionRadius: 0f, explosionDamage: 0, size: 0.16f, stretch: 4f);

        public static readonly WeaponDefinition UnitTest = new WeaponDefinition(WeaponType.UnitTest, "Unit Test",
            "Twin seekers that find the nearest bug", fireInterval: 0.35f, projectileCount: 2, spreadDegrees: 24f, speed: 9f, lifetime: 2.5f,
            damage: 1, pierce: 0, homingDegreesPerSecond: 360f, explosionRadius: 0f, explosionDamage: 0, size: 0.24f, stretch: 1f);

        public static readonly WeaponDefinition Rollback = new WeaponDefinition(WeaponType.Rollback, "Rollback",
            "Slow charge that blasts a whole area", fireInterval: 0.9f, projectileCount: 1, spreadDegrees: 0f, speed: 9f, lifetime: 1.6f,
            damage: 1, pierce: 0, homingDegreesPerSecond: 0f, explosionRadius: 1.6f, explosionDamage: 3, size: 0.32f, stretch: 1f);

        private static readonly WeaponDefinition[] Ordered = { Debugger, Refactor, StackTrace, UnitTest, Rollback };

        /// <summary>All weapons in unlock order.</summary>
        public static IReadOnlyList<WeaponDefinition> All => Ordered;

        /// <summary>The definition for <paramref name="type"/>.</summary>
        public static WeaponDefinition Get(WeaponType type)
        {
            foreach (WeaponDefinition weapon in Ordered)
            {
                if (weapon.Type == type) return weapon;
            }
            throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown weapon.");
        }

        /// <summary>How many weapons are available after completing <paramref name="completedLevels"/> levels.</summary>
        public static int UnlockedCount(int completedLevels)
        {
            return Math.Max(1, Math.Min(Ordered.Length, completedLevels + 1));
        }
    }

    /// <summary>The weapons Dev is carrying this level and which one is selected.</summary>
    public sealed class WeaponLoadout
    {
        /// <summary>Number of unlocked weapons (always at least one).</summary>
        public int UnlockedCount { get; }

        /// <summary>Index of the selected weapon in <see cref="WeaponCatalog.All"/>.</summary>
        public int CurrentIndex { get; private set; }

        /// <summary>The selected weapon.</summary>
        public WeaponDefinition Current => WeaponCatalog.All[CurrentIndex];

        /// <summary>Creates a loadout with the first <paramref name="unlockedCount"/> weapons, selecting <paramref name="preferredIndex"/> if unlocked.</summary>
        public WeaponLoadout(int unlockedCount, int preferredIndex = 0)
        {
            UnlockedCount = Math.Max(1, Math.Min(unlockedCount, WeaponCatalog.All.Count));
            CurrentIndex = IsUnlocked(preferredIndex) ? preferredIndex : 0;
        }

        /// <summary>True if the weapon at <paramref name="index"/> can be used.</summary>
        public bool IsUnlocked(int index) => index >= 0 && index < UnlockedCount;

        /// <summary>Selects the weapon at <paramref name="index"/>.</summary>
        /// <returns>True if the selection changed.</returns>
        public bool Select(int index)
        {
            if (!IsUnlocked(index) || index == CurrentIndex) return false;
            CurrentIndex = index;
            return true;
        }

        /// <summary>Moves the selection by <paramref name="step"/>, wrapping around the unlocked weapons.</summary>
        /// <returns>True if the selection changed.</returns>
        public bool Cycle(int step)
        {
            if (step == 0 || UnlockedCount == 1) return false;
            int next = ((CurrentIndex + step) % UnlockedCount + UnlockedCount) % UnlockedCount;
            return Select(next);
        }
    }
}
