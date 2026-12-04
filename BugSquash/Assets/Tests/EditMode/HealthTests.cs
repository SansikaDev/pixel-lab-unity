using System;
using BugSquash.Core;
using NUnit.Framework;

namespace BugSquash.Tests
{
    /// <summary>Tests for the pure <see cref="Health"/> model behind HealthComponent.</summary>
    public class HealthTests
    {
        private const int MaxHealth = 100;
        private const float Invulnerability = 0.5f;

        [Test]
        public void NewHealth_StartsFullAndAlive()
        {
            var health = new Health(MaxHealth);

            Assert.AreEqual(MaxHealth, health.Current);
            Assert.IsFalse(health.IsDead);
            Assert.AreEqual(1f, health.Fraction);
        }

        [Test]
        public void TakeDamage_ReducesCurrentHealth()
        {
            var health = new Health(MaxHealth);

            bool applied = health.TakeDamage(30);

            Assert.IsTrue(applied);
            Assert.AreEqual(70, health.Current);
        }

        [Test]
        public void TakeDamage_BeyondCurrent_ClampsToZeroAndRaisesDiedOnce()
        {
            var health = new Health(MaxHealth);
            int deaths = 0;
            health.Died += () => deaths++;

            health.TakeDamage(150);
            health.TakeDamage(10);

            Assert.AreEqual(0, health.Current);
            Assert.IsTrue(health.IsDead);
            Assert.AreEqual(1, deaths);
        }

        [Test]
        public void TakeDamage_WhileInvulnerable_IsIgnored()
        {
            var health = new Health(MaxHealth, Invulnerability);

            health.TakeDamage(10);
            bool secondApplied = health.TakeDamage(10);

            Assert.IsFalse(secondApplied);
            Assert.AreEqual(90, health.Current);
            Assert.IsTrue(health.IsInvulnerable);
        }

        [Test]
        public void Tick_PastInvulnerabilityWindow_AllowsDamageAgain()
        {
            var health = new Health(MaxHealth, Invulnerability);
            health.TakeDamage(10);

            health.Tick(Invulnerability);
            bool applied = health.TakeDamage(10);

            Assert.IsTrue(applied);
            Assert.AreEqual(80, health.Current);
        }

        [Test]
        public void Tick_BeforeWindowEnds_KeepsInvulnerability()
        {
            var health = new Health(MaxHealth, Invulnerability);
            health.TakeDamage(10);

            health.Tick(Invulnerability * 0.5f);

            Assert.IsTrue(health.IsInvulnerable);
        }

        [Test]
        public void Damaged_ReportsActualAmountRemoved()
        {
            var health = new Health(10);
            int reported = -1;
            health.Damaged += amount => reported = amount;

            health.TakeDamage(25);

            Assert.AreEqual(10, reported);
        }

        [Test]
        public void Heal_DoesNotExceedMax()
        {
            var health = new Health(MaxHealth);
            health.TakeDamage(10);

            int restored = health.Heal(20);

            Assert.AreEqual(10, restored);
            Assert.AreEqual(MaxHealth, health.Current);
        }

        [Test]
        public void Heal_WhenDead_DoesNothing()
        {
            var health = new Health(MaxHealth);
            health.TakeDamage(MaxHealth);

            int restored = health.Heal(20);

            Assert.AreEqual(0, restored);
            Assert.IsTrue(health.IsDead);
        }

        [Test]
        public void Reset_RestoresFullHealthAndClearsInvulnerability()
        {
            var health = new Health(MaxHealth, Invulnerability);
            health.TakeDamage(40);

            health.Reset();

            Assert.AreEqual(MaxHealth, health.Current);
            Assert.IsFalse(health.IsInvulnerable);
        }

        [Test]
        public void ZeroDamage_IsNotApplied()
        {
            var health = new Health(MaxHealth, Invulnerability);

            Assert.IsFalse(health.TakeDamage(0));
            Assert.IsFalse(health.IsInvulnerable);
        }

        [Test]
        public void InvalidArguments_Throw()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(MaxHealth, -1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(MaxHealth).TakeDamage(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(MaxHealth).Heal(-1));
        }
    }
}
