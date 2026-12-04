using System;
using System.Linq;
using BugSquash.Core;
using NUnit.Framework;

namespace BugSquash.Tests
{
    /// <summary>Tests for <see cref="WaveProgression"/> and <see cref="WaveConfig"/>.</summary>
    public class WaveProgressionTests
    {
        private static WaveConfig[] TwoSmallWaves()
        {
            return new[]
            {
                new WaveConfig("First", normalCount: 2, fastCount: 0, tankCount: 0, spawnInterval: 1f, speedMultiplier: 1f),
                new WaveConfig("Second", normalCount: 1, fastCount: 1, tankCount: 1, spawnInterval: 1f, speedMultiplier: 1f),
            };
        }

        private static void KillAll(WaveProgression progression)
        {
            while (progression.EnemiesRemaining > 0) progression.RecordEnemyKilled();
        }

        [Test]
        public void NewProgression_HasNotStarted()
        {
            var progression = new WaveProgression(TwoSmallWaves());

            Assert.IsFalse(progression.HasStarted);
            Assert.IsNull(progression.CurrentWave);
            Assert.AreEqual(0, progression.CurrentWaveNumber);
            Assert.IsFalse(progression.IsCurrentWaveCleared);
        }

        [Test]
        public void AdvanceToNextWave_ActivatesFirstWaveWithAllEnemiesRemaining()
        {
            var progression = new WaveProgression(TwoSmallWaves());

            WaveConfig wave = progression.AdvanceToNextWave();

            Assert.AreEqual("First", wave.Name);
            Assert.AreEqual(1, progression.CurrentWaveNumber);
            Assert.AreEqual(2, progression.EnemiesRemaining);
        }

        [Test]
        public void KillingAllEnemies_ClearsWave()
        {
            var progression = new WaveProgression(TwoSmallWaves());
            progression.AdvanceToNextWave();

            progression.RecordEnemyKilled();
            Assert.IsFalse(progression.IsCurrentWaveCleared);

            progression.RecordEnemyKilled();
            Assert.IsTrue(progression.IsCurrentWaveCleared);
            Assert.IsTrue(progression.HasNextWave);
            Assert.IsFalse(progression.IsComplete);
        }

        [Test]
        public void AdvanceBeforeCleared_Throws()
        {
            var progression = new WaveProgression(TwoSmallWaves());
            progression.AdvanceToNextWave();

            Assert.Throws<InvalidOperationException>(() => progression.AdvanceToNextWave());
        }

        [Test]
        public void ClearingFinalWave_CompletesProgression()
        {
            var progression = new WaveProgression(TwoSmallWaves());
            progression.AdvanceToNextWave();
            KillAll(progression);
            progression.AdvanceToNextWave();
            KillAll(progression);

            Assert.IsTrue(progression.IsComplete);
            Assert.IsFalse(progression.HasNextWave);
            Assert.Throws<InvalidOperationException>(() => progression.AdvanceToNextWave());
        }

        [Test]
        public void RecordEnemyKilled_WhenClearedOrNotStarted_ReturnsFalse()
        {
            var progression = new WaveProgression(TwoSmallWaves());
            Assert.IsFalse(progression.RecordEnemyKilled());

            progression.AdvanceToNextWave();
            KillAll(progression);
            Assert.IsFalse(progression.RecordEnemyKilled());
            Assert.AreEqual(0, progression.EnemiesRemaining);
        }

        [Test]
        public void Reset_ReturnsToBeforeFirstWave()
        {
            var progression = new WaveProgression(TwoSmallWaves());
            progression.AdvanceToNextWave();
            progression.RecordEnemyKilled();

            progression.Reset();

            Assert.IsFalse(progression.HasStarted);
            Assert.AreEqual(0, progression.EnemiesRemaining);
            Assert.AreEqual("First", progression.AdvanceToNextWave().Name);
        }

        [Test]
        public void CreateSpawnList_ContainsExactComposition()
        {
            var wave = new WaveConfig("Mix", normalCount: 3, fastCount: 2, tankCount: 1, spawnInterval: 1f, speedMultiplier: 1f);

            var list = wave.CreateSpawnList();

            Assert.AreEqual(6, list.Count);
            Assert.AreEqual(3, list.Count(t => t == EnemyType.Normal));
            Assert.AreEqual(2, list.Count(t => t == EnemyType.Fast));
            Assert.AreEqual(1, list.Count(t => t == EnemyType.Tank));
        }

        [Test]
        public void InvalidConfigs_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => new WaveProgression(null));
            Assert.Throws<ArgumentException>(() => new WaveProgression(new WaveConfig[0]));
            Assert.Throws<ArgumentException>(() => new WaveConfig("Empty", 0, 0, 0, 1f, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WaveConfig("Bad", -1, 1, 0, 1f, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WaveConfig("Bad", 1, 0, 0, 0f, 1f));
        }

        [Test]
        public void AdjustWave_IsAppliedWhenEachWaveStarts()
        {
            int calls = 0;
            var progression = new WaveProgression(TwoSmallWaves(), wave =>
            {
                calls++;
                return new WaveConfig(wave.Name, wave.NormalCount + 1, wave.FastCount, wave.TankCount, wave.SpawnInterval, wave.SpeedMultiplier);
            });

            progression.AdvanceToNextWave();
            Assert.AreEqual(1, calls);
            Assert.AreEqual(3, progression.EnemiesRemaining);
            Assert.AreEqual(3, progression.CurrentWave.TotalEnemies);

            KillAll(progression);
            progression.AdvanceToNextWave();
            Assert.AreEqual(2, calls);
            Assert.AreEqual(4, progression.EnemiesRemaining);
        }
    }
}
