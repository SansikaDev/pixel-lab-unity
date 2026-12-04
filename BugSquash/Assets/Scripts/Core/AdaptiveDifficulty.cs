using System;
using System.Collections.Generic;

namespace BugSquash.Core
{
    /// <summary>
    /// Persistence abstraction for skill ratings. A slot is a zero-based level index, or
    /// <see cref="AdaptiveDifficulty.OverallSlot"/> for the rating across all levels.
    /// </summary>
    public interface ISkillStore
    {
        /// <summary>Loads the saved rating for <paramref name="slot"/>, or returns <paramref name="fallback"/> if none is stored.</summary>
        float Load(int slot, float fallback);

        /// <summary>Persists the rating for <paramref name="slot"/>.</summary>
        void Save(int slot, float rating);

        /// <summary>Forgets the rating for <paramref name="slot"/>.</summary>
        void Clear(int slot);
    }

    /// <summary>Named bands of the skill rating, shown to the player as the "threat level".</summary>
    public enum DifficultyTier
    {
        Chill,
        Steady,
        Focused,
        Crunch,
        HotfixHell
    }

    /// <summary>Multipliers applied to the authored level data for the current skill rating.</summary>
    public readonly struct DifficultyModifiers
    {
        public float EnemySpeed { get; }
        public float SpawnInterval { get; }
        public float EnemyCount { get; }
        public float BossHealth { get; }
        public float BossSpeed { get; }
        public float BossAttackInterval { get; }
        public float BossAttackPower { get; }
        public float BossEnrageThreshold { get; }
        public float ProjectileSpeed { get; }
        public float DropChance { get; }
        public float ScoreMultiplier { get; }

        public DifficultyModifiers(float enemySpeed, float spawnInterval, float enemyCount, float bossHealth, float bossSpeed,
            float bossAttackInterval, float bossAttackPower, float bossEnrageThreshold, float projectileSpeed, float dropChance,
            float scoreMultiplier)
        {
            EnemySpeed = enemySpeed;
            SpawnInterval = spawnInterval;
            EnemyCount = enemyCount;
            BossHealth = bossHealth;
            BossSpeed = bossSpeed;
            BossAttackInterval = bossAttackInterval;
            BossAttackPower = bossAttackPower;
            BossEnrageThreshold = bossEnrageThreshold;
            ProjectileSpeed = projectileSpeed;
            DropChance = dropChance;
            ScoreMultiplier = scoreMultiplier;
        }
    }

    /// <summary>
    /// Dynamic difficulty adjustment. After every wave and boss fight it scores the player's performance
    /// (accuracy, damage avoided, pace) and nudges a 0..1 skill rating toward the level where the player is
    /// challenged but not overwhelmed: a feedback loop that settles at <see cref="TargetPerformance"/>.
    /// Each level keeps its own rating, because a player can be strong in one level and weak in another;
    /// a level played for the first time starts from the overall rating, which every encounter also moves.
    /// The current level's rating scales the authored waves (bug count, speed, spawn rate) and bosses
    /// (health, speed, attack rate and power, bonus attacks). At <see cref="DefaultRating"/> the game plays
    /// exactly as authored; below it the game eases off, above it the game pushes back harder.
    /// </summary>
    public sealed class AdaptiveDifficulty
    {
        /// <summary>Store slot of the rating across all levels.</summary>
        public const int OverallSlot = -1;

        /// <summary>Rating for a new player; maps to the authored, unmodified difficulty.</summary>
        public const float DefaultRating = 0.35f;

        /// <summary>Performance score at which the rating stays put.</summary>
        public const float TargetPerformance = 0.6f;

        private const float LearningRate = 0.5f;
        private const float OverallShare = 0.5f;
        private const float FlawlessBonus = 0.05f;
        private const float DeathPenalty = 0.15f;
        private const float AccuracyWeight = 0.3f;
        private const float SurvivalWeight = 0.4f;
        private const float PaceWeight = 0.3f;
        private const float GoodAccuracy = 0.75f;
        private const float TierWidth = 0.2f;
        private const float MaxEnrageThreshold = 0.8f;
        private const int FinalBossBonusAttacks = 1;
        private const float FinalBossBoost = 0.3f;

        private static readonly BossAttackType[] BonusAttackOrder =
        {
            BossAttackType.AimedVolley, BossAttackType.RadialBurst, BossAttackType.Summon, BossAttackType.Charge, BossAttackType.Teleport
        };

        private readonly ISkillStore store;
        private readonly float[] levelRatings;

        /// <summary>The rating across all levels; seeds levels played for the first time.</summary>
        public float OverallRating { get; private set; }

        /// <summary>The level being rated, or -1 outside a level.</summary>
        public int CurrentLevelIndex { get; private set; } = -1;

        /// <summary>The skill rating (0..1) that drives the current level, or the overall rating outside a level.</summary>
        public float Rating => CurrentLevelIndex >= 0 ? RatingForLevel(CurrentLevelIndex) : OverallRating;

        /// <summary>The performance score (0..1) of the last recorded encounter.</summary>
        public float LastPerformance { get; private set; } = TargetPerformance;

        /// <summary>The threat band for the current rating.</summary>
        public DifficultyTier Tier => TierFor(Rating);

        /// <summary>Multipliers for the current rating.</summary>
        public DifficultyModifiers Modifiers => ModifiersFor(Rating);

        /// <summary>Creates the system for <paramref name="levelCount"/> levels and loads the saved ratings.</summary>
        public AdaptiveDifficulty(ISkillStore store, int levelCount)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            if (levelCount <= 0) throw new ArgumentOutOfRangeException(nameof(levelCount), "At least one level is required.");

            OverallRating = CombatStats.Clamp01(store.Load(OverallSlot, DefaultRating));
            levelRatings = new float[levelCount];
            for (int i = 0; i < levelCount; i++)
            {
                float saved = store.Load(i, float.NaN);
                levelRatings[i] = float.IsNaN(saved) ? float.NaN : CombatStats.Clamp01(saved);
            }
        }

        /// <summary>True once the level has its own rating (it has been played).</summary>
        public bool IsLevelRated(int levelIndex) => !float.IsNaN(levelRatings[ValidLevel(levelIndex)]);

        /// <summary>The rating a level will be played at: its own rating, or the overall rating if never played.</summary>
        public float RatingForLevel(int levelIndex) => IsLevelRated(levelIndex) ? levelRatings[levelIndex] : OverallRating;

        /// <summary>Starts rating <paramref name="levelIndex"/>; a first visit seeds it from the overall rating.</summary>
        public void BeginLevel(int levelIndex)
        {
            CurrentLevelIndex = ValidLevel(levelIndex);
            if (IsLevelRated(levelIndex)) return;
            levelRatings[levelIndex] = OverallRating;
            store.Save(levelIndex, OverallRating);
        }

        /// <summary>0..1 score for one encounter: 30% accuracy, 40% damage avoided, 30% pace.</summary>
        public static float ScorePerformance(CombatStats stats)
        {
            float accuracy = CombatStats.Clamp01(stats.Accuracy / GoodAccuracy);
            float survival = 1f - stats.DamageFraction;
            return AccuracyWeight * accuracy + SurvivalWeight * survival + PaceWeight * stats.Pace;
        }

        /// <summary>Updates the ratings from a finished wave or boss fight.</summary>
        /// <returns>True if the current threat tier changed.</returns>
        public bool RecordEncounter(CombatStats stats)
        {
            LastPerformance = ScorePerformance(stats);
            float delta = LearningRate * (LastPerformance - TargetPerformance);
            if (stats.IsFlawless) delta += FlawlessBonus;
            return ApplyDelta(delta);
        }

        /// <summary>Eases off after the player dies.</summary>
        /// <returns>True if the current threat tier changed.</returns>
        public bool RecordDeath() => ApplyDelta(-DeathPenalty);

        /// <summary>Returns to the new-player rating and forgets every level's rating.</summary>
        public void Reset()
        {
            OverallRating = DefaultRating;
            store.Save(OverallSlot, DefaultRating);
            for (int i = 0; i < levelRatings.Length; i++)
            {
                levelRatings[i] = float.NaN;
                store.Clear(i);
            }
            CurrentLevelIndex = -1;
        }

        /// <summary>A copy of <paramref name="wave"/> scaled to the current rating: more, faster bugs for stronger players.</summary>
        public WaveConfig Adjust(WaveConfig wave)
        {
            if (wave == null) throw new ArgumentNullException(nameof(wave));
            DifficultyModifiers m = Modifiers;
            int normal = ScaleCount(wave.NormalCount, m.EnemyCount);
            int fast = ScaleCount(wave.FastCount, m.EnemyCount);
            int tank = ScaleCount(wave.TankCount, m.EnemyCount);
            if (normal + fast + tank == 0) normal = 1;
            return new WaveConfig(wave.Name, normal, fast, tank, wave.SpawnInterval * m.SpawnInterval, wave.SpeedMultiplier * m.EnemySpeed);
        }

        /// <summary>
        /// A copy of <paramref name="boss"/> scaled to the current rating. From the Focused tier up the boss learns
        /// extra attacks, and the final boss always brings one more and grows extra health and power for strong players.
        /// </summary>
        public BossDefinition Adjust(BossDefinition boss, bool isFinalBoss = false)
        {
            if (boss == null) throw new ArgumentNullException(nameof(boss));
            DifficultyModifiers m = Modifiers;
            float finalBoost = isFinalBoss ? 1f + FinalBossBoost * HardSide(Rating) : 1f;
            int bonusAttacks = BonusAttacksFor(Tier) + (isFinalBoss ? FinalBossBonusAttacks : 0);

            int health = Math.Max(1, (int)Math.Round(boss.MaxHealth * m.BossHealth * finalBoost));
            float enrage = Math.Min(MaxEnrageThreshold, boss.EnrageHealthFraction * m.BossEnrageThreshold);
            return new BossDefinition(boss.Name, boss.Epithet, boss.Appearance, health, boss.Speed * m.BossSpeed, boss.Size,
                boss.Points, boss.ContactDamage, WithBonusAttacks(boss.Attacks, bonusAttacks), boss.AttackInterval * m.BossAttackInterval,
                enrage, boss.AttackPower * m.BossAttackPower * finalBoost);
        }

        /// <summary>Scales a score award: harder settings pay more.</summary>
        public int ScalePoints(int points) => Math.Max(0, (int)Math.Round(points * Modifiers.ScoreMultiplier));

        /// <summary>The tier a rating falls into.</summary>
        public static DifficultyTier TierFor(float rating)
        {
            int index = (int)(CombatStats.Clamp01(rating) / TierWidth);
            return (DifficultyTier)Math.Min(index, (int)DifficultyTier.HotfixHell);
        }

        /// <summary>Attacks a boss learns at <paramref name="tier"/>: none up to Steady, then one more per tier.</summary>
        public static int BonusAttacksFor(DifficultyTier tier) => Math.Max(0, (int)tier - (int)DifficultyTier.Steady);

        /// <summary>Modifiers for a rating: 1.0 (authored) at <see cref="DefaultRating"/>, easier below, harder above.</summary>
        public static DifficultyModifiers ModifiersFor(float rating)
        {
            float r = CombatStats.Clamp01(rating);
            return new DifficultyModifiers(
                enemySpeed: Scale(r, 0.8f, 1f, 1.45f),
                spawnInterval: Scale(r, 1.3f, 1f, 0.6f),
                enemyCount: Scale(r, 0.7f, 1f, 2f),
                bossHealth: Scale(r, 0.75f, 1f, 1.7f),
                bossSpeed: Scale(r, 0.85f, 1f, 1.3f),
                bossAttackInterval: Scale(r, 1.25f, 1f, 0.6f),
                bossAttackPower: Scale(r, 0.8f, 1f, 1.6f),
                bossEnrageThreshold: Scale(r, 0.8f, 1f, 1.4f),
                projectileSpeed: Scale(r, 0.85f, 1f, 1.4f),
                dropChance: Scale(r, 1.5f, 1f, 0.6f),
                scoreMultiplier: Scale(r, 0.8f, 1f, 1.75f));
        }

        private bool ApplyDelta(float delta)
        {
            DifficultyTier previous = Tier;
            OverallRating = CombatStats.Clamp01(OverallRating + delta * (CurrentLevelIndex >= 0 ? OverallShare : 1f));
            store.Save(OverallSlot, OverallRating);
            if (CurrentLevelIndex >= 0)
            {
                levelRatings[CurrentLevelIndex] = CombatStats.Clamp01(RatingForLevel(CurrentLevelIndex) + delta);
                store.Save(CurrentLevelIndex, levelRatings[CurrentLevelIndex]);
            }
            return Tier != previous;
        }

        private static IReadOnlyList<BossAttackType> WithBonusAttacks(IReadOnlyList<BossAttackType> authored, int bonus)
        {
            var attacks = new List<BossAttackType>(authored);
            foreach (BossAttackType candidate in BonusAttackOrder)
            {
                if (bonus <= 0) break;
                if (attacks.Contains(candidate)) continue;
                attacks.Add(candidate);
                bonus--;
            }
            return attacks;
        }

        private int ValidLevel(int levelIndex)
        {
            if (levelIndex < 0 || levelIndex >= levelRatings.Length)
                throw new ArgumentOutOfRangeException(nameof(levelIndex), levelIndex, "No such level.");
            return levelIndex;
        }

        private static int ScaleCount(int count, float multiplier) => (int)Math.Round(count * multiplier, MidpointRounding.AwayFromZero);

        private static float HardSide(float rating) => Math.Max(0f, (rating - DefaultRating) / (1f - DefaultRating));

        private static float Scale(float rating, float easiest, float authored, float hardest)
        {
            if (rating <= DefaultRating) return Lerp(easiest, authored, rating / DefaultRating);
            return Lerp(authored, hardest, (rating - DefaultRating) / (1f - DefaultRating));
        }

        private static float Lerp(float a, float b, float t) => a + (b - a) * t;
    }
}
