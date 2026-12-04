using System;
using System.Linq;
using BugSquash.Core;
using NUnit.Framework;

namespace BugSquash.Tests
{
    /// <summary>Tests for <see cref="WeaponCatalog"/>, <see cref="WeaponDefinition"/> and <see cref="WeaponLoadout"/>.</summary>
    public class WeaponTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void Catalog_HasOneWeaponPerType_InEnumOrder()
        {
            WeaponType[] types = (WeaponType[])Enum.GetValues(typeof(WeaponType));
            CollectionAssert.AreEqual(types, WeaponCatalog.All.Select(w => w.Type).ToArray());
            foreach (WeaponType type in types) Assert.AreEqual(type, WeaponCatalog.Get(type).Type);
        }

        [Test]
        public void Catalog_EachWeaponHasADistinctSpecialty()
        {
            Assert.Greater(WeaponCatalog.Refactor.ProjectileCount, 1);
            Assert.Greater(WeaponCatalog.StackTrace.Pierce, 0);
            Assert.IsTrue(WeaponCatalog.UnitTest.IsHoming);
            Assert.IsTrue(WeaponCatalog.Rollback.IsExplosive);
            Assert.IsFalse(WeaponCatalog.Debugger.IsHoming || WeaponCatalog.Debugger.IsExplosive);
        }

        [TestCase(0, 1)]
        [TestCase(1, 2)]
        [TestCase(4, 5)]
        [TestCase(5, 5)]
        [TestCase(-3, 1)]
        public void UnlockedCount_GrowsWithCompletedLevels(int completed, int expected)
        {
            Assert.AreEqual(expected, WeaponCatalog.UnlockedCount(completed));
        }

        [Test]
        public void AngleOffset_SpreadsSymmetricallyAroundAim()
        {
            WeaponDefinition shotgun = WeaponCatalog.Refactor;
            Assert.AreEqual(-shotgun.SpreadDegrees * 0.5f, shotgun.AngleOffset(0), Tolerance);
            Assert.AreEqual(shotgun.SpreadDegrees * 0.5f, shotgun.AngleOffset(shotgun.ProjectileCount - 1), Tolerance);
            Assert.AreEqual(0f, shotgun.AngleOffset(shotgun.ProjectileCount / 2), Tolerance);
            Assert.AreEqual(0f, WeaponCatalog.Debugger.AngleOffset(0), Tolerance);
        }

        [Test]
        public void Definition_RejectsInvalidStats()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new WeaponDefinition(WeaponType.Debugger, "Bad", "", 0f, 1, 0f, 1f, 1f, 1, 0, 0f, 0f, 0, 0.1f, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WeaponDefinition(WeaponType.Debugger, "Bad", "", 1f, 0, 0f, 1f, 1f, 1, 0, 0f, 0f, 0, 0.1f, 1f));
            Assert.Throws<ArgumentException>(() => new WeaponDefinition(WeaponType.Debugger, " ", "", 1f, 1, 0f, 1f, 1f, 1, 0, 0f, 0f, 0, 0.1f, 1f));
        }

        [Test]
        public void Loadout_StartsOnPreferredWeaponIfUnlocked()
        {
            Assert.AreEqual(2, new WeaponLoadout(3, preferredIndex: 2).CurrentIndex);
            Assert.AreEqual(0, new WeaponLoadout(2, preferredIndex: 4).CurrentIndex);
        }

        [Test]
        public void Loadout_SelectRejectsLockedAndUnchangedSlots()
        {
            var loadout = new WeaponLoadout(2);

            Assert.IsFalse(loadout.Select(0));
            Assert.IsFalse(loadout.Select(3));
            Assert.IsTrue(loadout.Select(1));
            Assert.AreEqual(WeaponType.Refactor, loadout.Current.Type);
        }

        [Test]
        public void Loadout_CycleWrapsWithinUnlockedWeapons()
        {
            var loadout = new WeaponLoadout(3);

            Assert.IsTrue(loadout.Cycle(-1));
            Assert.AreEqual(2, loadout.CurrentIndex);
            Assert.IsTrue(loadout.Cycle(1));
            Assert.AreEqual(0, loadout.CurrentIndex);
        }

        [Test]
        public void Loadout_WithOneWeapon_CannotCycle()
        {
            var loadout = new WeaponLoadout(1);
            Assert.IsFalse(loadout.Cycle(1));
            Assert.AreEqual(WeaponType.Debugger, loadout.Current.Type);
        }
    }
}
