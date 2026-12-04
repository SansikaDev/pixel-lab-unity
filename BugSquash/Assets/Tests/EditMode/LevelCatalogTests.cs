using System.Linq;
using BugSquash.Core;
using NUnit.Framework;

namespace BugSquash.Tests
{
    /// <summary>Tests for the built-in story levels in <see cref="LevelCatalog"/>.</summary>
    public class LevelCatalogTests
    {
        private LevelConfig[] levels;

        [SetUp]
        public void CreateLevels()
        {
            levels = LevelCatalog.CreateDefaultLevels();
        }

        [Test]
        public void Levels_AreTheFiveSdlcPhasesInOrder()
        {
            string[] names = levels.Select(l => l.Name).ToArray();

            CollectionAssert.AreEqual(new[] { "Requirements", "Design", "Implementation", "Testing", "Deployment" }, names);
        }

        [Test]
        public void Levels_AreNumberedFromOne()
        {
            for (int i = 0; i < levels.Length; i++) Assert.AreEqual(i + 1, levels[i].Number);
        }

        [Test]
        public void EveryLevel_HasWavesBossAndStory()
        {
            foreach (LevelConfig level in levels)
            {
                Assert.IsNotEmpty(level.Waves, level.Name);
                Assert.IsNotNull(level.Boss, level.Name);
                Assert.IsNotEmpty(level.Intro, level.Name);
                Assert.IsNotEmpty(level.BossIntro, level.Name);
                Assert.IsNotEmpty(level.Outro, level.Name);
            }
        }

        [Test]
        public void Bosses_AreDistinct()
        {
            int distinct = levels.Select(l => l.Boss.Appearance).Distinct().Count();

            Assert.AreEqual(levels.Length, distinct);
        }

        [Test]
        public void Levels_GetHarder()
        {
            for (int i = 1; i < levels.Length; i++)
            {
                LevelConfig previous = levels[i - 1];
                LevelConfig current = levels[i];
                Assert.Greater(TotalEnemies(current), TotalEnemies(previous), $"{current.Name} should have more bugs.");
                Assert.Greater(current.Boss.MaxHealth, previous.Boss.MaxHealth, $"{current.Name} boss should be tougher.");
                Assert.Greater(current.Boss.Points, previous.Boss.Points, $"{current.Name} boss should be worth more.");
            }
        }

        private static int TotalEnemies(LevelConfig level) => level.Waves.Sum(w => w.TotalEnemies);
    }
}
