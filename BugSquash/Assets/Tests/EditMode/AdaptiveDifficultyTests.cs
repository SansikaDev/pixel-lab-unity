using System;
using System.Collections.Generic;
using BugSquash.Core;
using NUnit.Framework;

namespace BugSquash.Tests
{
    /// <summary>Tests for <see cref="AdaptiveDifficulty"/>, <see cref="CombatStats"/> and <see cref="CombatTracker"/>.</summary>
    public class AdaptiveDifficultyTests
    {
        private const float Tolerance = 0.0001f;
        private const int MaxHealth = 100;
        private const int LevelCount = 5;

        private sealed class MemorySkillStore : ISkillStore
        {
            public readonly Dictionary<int, float> Values = new Dictionary<int, float>();
            public float Load(int slot, float fallback) => Values.TryGetValue(slot, out float value) ? value : fallback;
            public void Save(int slot, float rating) => Values[slot] = rating;
            public void Clear(int slot) => Values.Remove(slot);
        }

        private static MemorySkillStore StoreWithOverall(float rating)
        {
            var store = new MemorySkillStore();
            store.Values[AdaptiveDifficulty.OverallSlot] = rating;
            return store;
        }

        private static AdaptiveDifficulty Create(float overall) => new AdaptiveDifficulty(StoreWithOverall(overall), LevelCount);

        private static CombatStats Great() => new CombatStats(20, 18, 0, MaxHealth, 10f, 20f);
        private static CombatStats Poor() => new CombatStats(40, 6, 80, MaxHealth, 60f, 20f);

        private static WaveConfig SampleWave() =>
            new WaveConfig("Sample", normalCount: 10, fastCount: 5, tankCount: 2, spawnInterval: 1f, speedMultiplier: 1f);

        private static BossDefinition SampleBoss() =>
            new BossDefinition("Boss", "Epithet", BossAppearance.ScopeCreep, maxHealth: 40, speed: 1f, size: 1.5f, points: 200,
                contactDamage: 15, attacks: new[] { BossAttackType.Charge }, attackInterval: 2f, enrageHealthFraction: 0.5f);

        [Test]
        public void NewPlayer_StartsAtDefaultRating_WithAuthoredModifiers()
        {
            var difficulty = new AdaptiveDifficulty(new MemorySkillStore(), LevelCount);

            Assert.AreEqual(AdaptiveDifficulty.DefaultRating, difficulty.Rating, Tolerance);
            Assert.AreEqual(DifficultyTier.Steady, difficulty.Tier);
            DifficultyModifiers m = difficulty.Modifiers;
            Assert.AreEqual(1f, m.EnemySpeed, Tolerance);
            Assert.AreEqual(1f, m.SpawnInterval, Tolerance);
            Assert.AreEqual(1f, m.EnemyCount, Tolerance);
            Assert.AreEqual(1f, m.BossHealth, Tolerance);
            Assert.AreEqual(1f, m.BossAttackPower, Tolerance);
            Assert.AreEqual(1f, m.ScoreMultiplier, Tolerance);
        }

        [Test]
        public void Constructor_LoadsSavedRatings()
        {
            MemorySkillStore store = StoreWithOverall(0.9f);
            store.Values[2] = 0.1f;
            var difficulty = new AdaptiveDifficulty(store, LevelCount);

            Assert.AreEqual(0.9f, difficulty.OverallRating, Tolerance);
            Assert.IsTrue(difficulty.IsLevelRated(2));
            Assert.AreEqual(0.1f, difficulty.RatingForLevel(2), Tolerance);
            Assert.IsFalse(difficulty.IsLevelRated(0));
        }

        [Test]
        public void FirstVisitToALevel_StartsFromOverallRating()
        {
            var difficulty = Create(0.7f);
            difficulty.BeginLevel(3);

            Assert.IsTrue(difficulty.IsLevelRated(3));
            Assert.AreEqual(0.7f, difficulty.Rating, Tolerance);
        }

        [Test]
        public void EachLevel_KeepsItsOwnRating()
        {
            var difficulty = Create(AdaptiveDifficulty.DefaultRating);

            difficulty.BeginLevel(0);
            difficulty.RecordEncounter(Great());
            float levelOne = difficulty.Rating;

            difficulty.BeginLevel(1);
            difficulty.RecordEncounter(Poor());
            float levelTwo = difficulty.Rating;

            Assert.Greater(levelOne, levelTwo);
            Assert.AreEqual(levelOne, difficulty.RatingForLevel(0), Tolerance);
            difficulty.BeginLevel(0);
            Assert.AreEqual(levelOne, difficulty.Rating, Tolerance);
        }

        [Test]
        public void Encounter_MovesOverallRatingByHalfTheLevelChange()
        {
            var difficulty = Create(AdaptiveDifficulty.DefaultRating);
            difficulty.BeginLevel(0);
            difficulty.RecordEncounter(Great());

            float levelChange = difficulty.Rating - AdaptiveDifficulty.DefaultRating;
            float overallChange = difficulty.OverallRating - AdaptiveDifficulty.DefaultRating;
            Assert.AreEqual(levelChange * 0.5f, overallChange, Tolerance);
        }

        [Test]
        public void StrongPerformance_RaisesRatingAndSavesIt()
        {
            var store = new MemorySkillStore();
            var difficulty = new AdaptiveDifficulty(store, LevelCount);
            difficulty.BeginLevel(0);

            difficulty.RecordEncounter(Great());

            Assert.Greater(difficulty.Rating, AdaptiveDifficulty.DefaultRating);
            Assert.AreEqual(difficulty.Rating, store.Values[0], Tolerance);
            Assert.AreEqual(difficulty.OverallRating, store.Values[AdaptiveDifficulty.OverallSlot], Tolerance);
        }

        [Test]
        public void WeakPerformance_LowersRating()
        {
            var difficulty = Create(AdaptiveDifficulty.DefaultRating);
            difficulty.BeginLevel(0);
            difficulty.RecordEncounter(Poor());
            Assert.Less(difficulty.Rating, AdaptiveDifficulty.DefaultRating);
        }

        [Test]
        public void RepeatedGreatPlay_ClimbsToHotfixHell_AndClampsAtOne()
        {
            var difficulty = Create(AdaptiveDifficulty.DefaultRating);
            difficulty.BeginLevel(0);
            for (int i = 0; i < 30; i++) difficulty.RecordEncounter(Great());

            Assert.AreEqual(1f, difficulty.Rating, Tolerance);
            Assert.AreEqual(DifficultyTier.HotfixHell, difficulty.Tier);
        }

        [Test]
        public void Death_LowersRating_AndNeverGoesBelowZero()
        {
            var difficulty = Create(AdaptiveDifficulty.DefaultRating);
            difficulty.BeginLevel(0);
            difficulty.RecordDeath();
            Assert.Less(difficulty.Rating, AdaptiveDifficulty.DefaultRating);

            for (int i = 0; i < 10; i++) difficulty.RecordDeath();
            Assert.AreEqual(0f, difficulty.Rating, Tolerance);
            Assert.AreEqual(DifficultyTier.Chill, difficulty.Tier);
        }

        [Test]
        public void RecordEncounter_ReportsTierChanges()
        {
            var difficulty = Create(0.39f);
            difficulty.BeginLevel(0);
            Assert.IsTrue(difficulty.RecordEncounter(Great()));
            Assert.Greater(difficulty.Tier, DifficultyTier.Steady);
        }

        [Test]
        public void Reset_ReturnsToDefault_AndForgetsLevels()
        {
            MemorySkillStore store = StoreWithOverall(0.95f);
            var difficulty = new AdaptiveDifficulty(store, LevelCount);
            difficulty.BeginLevel(1);

            difficulty.Reset();

            Assert.AreEqual(AdaptiveDifficulty.DefaultRating, difficulty.OverallRating, Tolerance);
            Assert.IsFalse(difficulty.IsLevelRated(1));
            Assert.IsFalse(store.Values.ContainsKey(1));
            Assert.AreEqual(-1, difficulty.CurrentLevelIndex);
        }

        [Test]
        public void InvalidLevels_Throw()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new AdaptiveDifficulty(new MemorySkillStore(), 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => Create(0.5f).BeginLevel(LevelCount));
        }

        [Test]
        public void ScorePerformance_IsHigherForBetterPlay_AndWithinZeroToOne()
        {
            float great = AdaptiveDifficulty.ScorePerformance(Great());
            float poor = AdaptiveDifficulty.ScorePerformance(Poor());

            Assert.Greater(great, poor);
            Assert.That(great, Is.InRange(0f, 1f));
            Assert.That(poor, Is.InRange(0f, 1f));
        }

        [Test]
        public void HighRating_SendsMoreAndFasterBugs()
        {
            WaveConfig authored = SampleWave();
            WaveConfig adjusted = Create(1f).Adjust(authored);

            Assert.AreEqual(authored.TotalEnemies * 2, adjusted.TotalEnemies);
            Assert.Greater(adjusted.SpeedMultiplier, authored.SpeedMultiplier);
            Assert.Less(adjusted.SpawnInterval, authored.SpawnInterval);
            Assert.AreEqual(authored.Name, adjusted.Name);
        }

        [Test]
        public void LowRating_SendsFewerAndSlowerBugs()
        {
            WaveConfig authored = SampleWave();
            WaveConfig adjusted = Create(0f).Adjust(authored);

            Assert.Less(adjusted.TotalEnemies, authored.TotalEnemies);
            Assert.Less(adjusted.SpeedMultiplier, authored.SpeedMultiplier);
            Assert.Greater(adjusted.SpawnInterval, authored.SpawnInterval);
        }

        [Test]
        public void BugCount_GrowsWithRating()
        {
            WaveConfig authored = SampleWave();
            int previous = 0;
            foreach (float rating in new[] { 0f, 0.35f, 0.6f, 0.8f, 1f })
            {
                int total = Create(rating).Adjust(authored).TotalEnemies;
                Assert.GreaterOrEqual(total, previous);
                previous = total;
            }
        }

        [Test]
        public void TinyWave_NeverDropsToZeroBugs()
        {
            var tiny = new WaveConfig("Tiny", 0, 1, 0, 1f, 1f);
            Assert.GreaterOrEqual(Create(0f).Adjust(tiny).TotalEnemies, 1);
        }

        [Test]
        public void HighRating_MakesBossTougher_WithBonusAttacksAndPower()
        {
            BossDefinition authored = SampleBoss();
            BossDefinition adjusted = Create(1f).Adjust(authored);

            Assert.Greater(adjusted.MaxHealth, authored.MaxHealth);
            Assert.Less(adjusted.AttackInterval, authored.AttackInterval);
            Assert.Greater(adjusted.AttackPower, authored.AttackPower);
            Assert.Greater(adjusted.EnrageHealthFraction, authored.EnrageHealthFraction);
            Assert.AreEqual(authored.Attacks.Count + AdaptiveDifficulty.BonusAttacksFor(DifficultyTier.HotfixHell), adjusted.Attacks.Count);
            Assert.AreEqual(authored.Attacks[0], adjusted.Attacks[0]);
            Assert.AreEqual(authored.Points, adjusted.Points);
        }

        [Test]
        public void DefaultRating_LeavesBossAttacksAsAuthored()
        {
            BossDefinition authored = SampleBoss();
            BossDefinition adjusted = Create(AdaptiveDifficulty.DefaultRating).Adjust(authored);

            Assert.AreEqual(authored.Attacks.Count, adjusted.Attacks.Count);
            Assert.AreEqual(authored.MaxHealth, adjusted.MaxHealth);
            Assert.AreEqual(1f, adjusted.AttackPower, Tolerance);
        }

        [Test]
        public void BonusAttacks_AreNeverDuplicated()
        {
            BossDefinition adjusted = Create(1f).Adjust(SampleBoss(), isFinalBoss: true);
            CollectionAssert.AllItemsAreUnique(adjusted.Attacks);
            Assert.LessOrEqual(adjusted.Attacks.Count, Enum.GetValues(typeof(BossAttackType)).Length);
        }

        [Test]
        public void FinalBoss_IsHarderThanARegularBossAtTheSameRating()
        {
            AdaptiveDifficulty difficulty = Create(0.8f);
            BossDefinition regular = difficulty.Adjust(SampleBoss());
            BossDefinition final = difficulty.Adjust(SampleBoss(), isFinalBoss: true);

            Assert.Greater(final.MaxHealth, regular.MaxHealth);
            Assert.Greater(final.AttackPower, regular.AttackPower);
            Assert.Greater(final.Attacks.Count, regular.Attacks.Count);
        }

        [Test]
        public void FinalBoss_AlwaysLearnsOneExtraAttack()
        {
            BossDefinition final = Create(AdaptiveDifficulty.DefaultRating).Adjust(SampleBoss(), isFinalBoss: true);
            Assert.AreEqual(SampleBoss().Attacks.Count + 1, final.Attacks.Count);
        }

        [TestCase(DifficultyTier.Chill, 0)]
        [TestCase(DifficultyTier.Steady, 0)]
        [TestCase(DifficultyTier.Focused, 1)]
        [TestCase(DifficultyTier.Crunch, 2)]
        [TestCase(DifficultyTier.HotfixHell, 3)]
        public void BonusAttacksFor_GrowsAboveSteady(DifficultyTier tier, int expected)
        {
            Assert.AreEqual(expected, AdaptiveDifficulty.BonusAttacksFor(tier));
        }

        [Test]
        public void ScalePoints_PaysMoreOnHarderSettings()
        {
            Assert.Greater(Create(1f).ScalePoints(100), Create(0f).ScalePoints(100));
        }

        [TestCase(0f, DifficultyTier.Chill)]
        [TestCase(0.25f, DifficultyTier.Steady)]
        [TestCase(0.5f, DifficultyTier.Focused)]
        [TestCase(0.7f, DifficultyTier.Crunch)]
        [TestCase(1f, DifficultyTier.HotfixHell)]
        public void TierFor_MapsRatingBands(float rating, DifficultyTier expected)
        {
            Assert.AreEqual(expected, AdaptiveDifficulty.TierFor(rating));
        }

        [Test]
        public void CombatStats_DerivedValues()
        {
            var stats = new CombatStats(10, 5, 25, MaxHealth, 40f, 20f);

            Assert.AreEqual(0.5f, stats.Accuracy, Tolerance);
            Assert.AreEqual(0.25f, stats.DamageFraction, Tolerance);
            Assert.AreEqual(0.5f, stats.Pace, Tolerance);
            Assert.IsFalse(stats.IsFlawless);
        }

        [Test]
        public void CombatStats_NoShots_UsesNeutralAccuracy()
        {
            Assert.AreEqual(0.5f, new CombatStats(0, 0, 0, MaxHealth, 5f, 10f).Accuracy, Tolerance);
        }

        [Test]
        public void CombatStats_RejectsInvalidInput()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CombatStats(-1, 0, 0, MaxHealth, 1f, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CombatStats(1, 0, 0, 0, 1f, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CombatStats(1, 0, 0, MaxHealth, 1f, 0f));
        }

        [Test]
        public void Par_ScalesWithWaveSizeAndBossHealth()
        {
            Assert.Greater(CombatStats.ParForWave(SampleWave()), SampleWave().TotalEnemies * SampleWave().SpawnInterval);
            Assert.Greater(CombatStats.ParForBoss(SampleBoss()), 0f);
        }

        [Test]
        public void CombatTracker_AccumulatesAndResets()
        {
            var tracker = new CombatTracker();
            tracker.RecordShot();
            tracker.RecordShot();
            tracker.RecordLanded();
            tracker.RecordDamage(15);
            tracker.RecordDamage(-5);
            tracker.Tick(2f);
            tracker.Tick(-1f);

            CombatStats stats = tracker.Snapshot(MaxHealth, 10f);
            Assert.AreEqual(2, stats.ShotsFired);
            Assert.AreEqual(1, stats.ShotsLanded);
            Assert.AreEqual(15, stats.DamageTaken);
            Assert.AreEqual(2f, stats.Seconds, Tolerance);

            tracker.Reset();
            Assert.AreEqual(0, tracker.Snapshot(MaxHealth, 10f).ShotsFired);
        }
    }
}
