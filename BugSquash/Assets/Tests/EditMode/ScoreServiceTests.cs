using System;
using BugSquash.Core;
using NUnit.Framework;

namespace BugSquash.Tests
{
    /// <summary>Tests for <see cref="ScoreService"/> using an in-memory high score store.</summary>
    public class ScoreServiceTests
    {
        private sealed class FakeHighScoreStore : IHighScoreStore
        {
            public int Stored;
            public int SaveCount;

            public FakeHighScoreStore(int initial = 0) => Stored = initial;

            public int Load() => Stored;

            public void Save(int highScore)
            {
                Stored = highScore;
                SaveCount++;
            }
        }

        [TestCase(EnemyType.Normal, 10)]
        [TestCase(EnemyType.Fast, 15)]
        [TestCase(EnemyType.Tank, 30)]
        public void PointsFor_MatchesDesign(EnemyType type, int expected)
        {
            Assert.AreEqual(expected, ScoreService.PointsFor(type));
        }

        [Test]
        public void AddKill_AccumulatesScore()
        {
            var service = new ScoreService(new FakeHighScoreStore());

            service.AddKill(EnemyType.Normal);
            service.AddKill(EnemyType.Fast);
            service.AddKill(EnemyType.Tank);

            Assert.AreEqual(55, service.Score);
        }

        [Test]
        public void Constructor_LoadsStoredHighScore()
        {
            var service = new ScoreService(new FakeHighScoreStore(500));

            Assert.AreEqual(500, service.HighScore);
            Assert.AreEqual(0, service.Score);
        }

        [Test]
        public void HighScore_FollowsScoreOnceBeaten()
        {
            var service = new ScoreService(new FakeHighScoreStore(20));

            service.AddKill(EnemyType.Normal);
            Assert.AreEqual(20, service.HighScore);
            Assert.IsFalse(service.IsNewHighScore);

            service.AddKill(EnemyType.Fast);
            Assert.AreEqual(25, service.HighScore);
            Assert.IsTrue(service.IsNewHighScore);
        }

        [Test]
        public void SaveHighScore_OnlyWritesWhenHigher()
        {
            var store = new FakeHighScoreStore(100);
            var service = new ScoreService(store);

            service.AddKill(EnemyType.Tank);
            Assert.IsFalse(service.SaveHighScore());
            Assert.AreEqual(0, store.SaveCount);

            for (int i = 0; i < 4; i++) service.AddKill(EnemyType.Tank);
            Assert.IsTrue(service.SaveHighScore());
            Assert.AreEqual(150, store.Stored);
            Assert.AreEqual(1, store.SaveCount);
        }

        [Test]
        public void StartNewRun_ResetsScoreButKeepsHighScore()
        {
            var service = new ScoreService(new FakeHighScoreStore());
            service.AddKill(EnemyType.Tank);

            service.StartNewRun();

            Assert.AreEqual(0, service.Score);
            Assert.AreEqual(30, service.HighScore);
            Assert.IsFalse(service.IsNewHighScore);
        }

        [Test]
        public void NegativeStoredValue_IsTreatedAsZero()
        {
            var service = new ScoreService(new FakeHighScoreStore(-5));

            Assert.AreEqual(0, service.HighScore);
        }

        [Test]
        public void AddPoints_AddsBossRewardAndRaisesHighScore()
        {
            var service = new ScoreService(new FakeHighScoreStore(100));

            service.AddPoints(250);

            Assert.AreEqual(250, service.Score);
            Assert.AreEqual(250, service.HighScore);
            Assert.Throws<ArgumentOutOfRangeException>(() => service.AddPoints(-1));
        }

        [Test]
        public void NullStore_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new ScoreService(null));
        }
    }
}
