using System;
using BugSquash.Core;
using NUnit.Framework;

namespace BugSquash.Tests
{
    /// <summary>Tests for <see cref="BossAttackScheduler"/>.</summary>
    public class BossAttackSchedulerTests
    {
        private const float Interval = 2f;
        private const float EnrageAt = 0.5f;
        private const float FullHealth = 1f;
        private const float Tolerance = 0.0001f;

        private static readonly BossAttackType[] Attacks = { BossAttackType.Charge, BossAttackType.RadialBurst, BossAttackType.Summon };

        private static BossAttackScheduler Create() => new BossAttackScheduler(Attacks, Interval, EnrageAt);

        [Test]
        public void FirstAttack_WaitsOneInterval()
        {
            BossAttackScheduler scheduler = Create();

            Assert.IsFalse(scheduler.Tick(Interval - 0.5f, FullHealth, out _));
            Assert.IsTrue(scheduler.Tick(0.5f, FullHealth, out BossAttackType attack));
            Assert.AreEqual(BossAttackType.Charge, attack);
        }

        [Test]
        public void Attacks_CycleRoundRobin()
        {
            BossAttackScheduler scheduler = Create();
            var seen = new BossAttackType[Attacks.Length + 1];

            for (int i = 0; i < seen.Length; i++)
            {
                Assert.IsTrue(scheduler.Tick(Interval, FullHealth, out seen[i]));
            }

            CollectionAssert.AreEqual(new[] { BossAttackType.Charge, BossAttackType.RadialBurst, BossAttackType.Summon, BossAttackType.Charge }, seen);
        }

        [Test]
        public void LowHealth_EnragesAndShortensInterval()
        {
            BossAttackScheduler scheduler = Create();

            scheduler.Tick(0f, FullHealth, out _);
            Assert.IsFalse(scheduler.IsEnraged);
            Assert.AreEqual(Interval, scheduler.CurrentInterval, Tolerance);

            scheduler.Tick(0f, EnrageAt, out _);
            Assert.IsTrue(scheduler.IsEnraged);
            Assert.AreEqual(Interval * BossAttackScheduler.EnragedIntervalMultiplier, scheduler.CurrentInterval, Tolerance);
        }

        [Test]
        public void Enrage_IsPermanent()
        {
            BossAttackScheduler scheduler = Create();

            scheduler.Tick(0f, 0.1f, out _);
            scheduler.Tick(0f, FullHealth, out _);

            Assert.IsTrue(scheduler.IsEnraged);
        }

        [Test]
        public void EveryCatalogBoss_BuildsAScheduler()
        {
            foreach (LevelConfig level in LevelCatalog.CreateDefaultLevels())
            {
                Assert.DoesNotThrow(() => new BossAttackScheduler(level.Boss), level.Boss.Name);
            }
        }

        [Test]
        public void InvalidSchedulers_Throw()
        {
            Assert.Throws<ArgumentException>(() => new BossAttackScheduler(new BossAttackType[0], Interval, EnrageAt));
            Assert.Throws<ArgumentOutOfRangeException>(() => new BossAttackScheduler(Attacks, 0f, EnrageAt));
        }
    }
}
