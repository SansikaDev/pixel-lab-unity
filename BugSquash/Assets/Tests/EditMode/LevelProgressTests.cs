using System;
using BugSquash.Core;
using NUnit.Framework;

namespace BugSquash.Tests
{
    /// <summary>Tests for <see cref="LevelProgress"/> using an in-memory store.</summary>
    public class LevelProgressTests
    {
        private const int LevelCount = 5;

        private sealed class FakeProgressStore : ILevelProgressStore
        {
            public int Stored;
            public int SaveCount;

            public FakeProgressStore(int initial = 0) => Stored = initial;

            public int LoadCompletedCount() => Stored;

            public void SaveCompletedCount(int completedCount)
            {
                Stored = completedCount;
                SaveCount++;
            }
        }

        [Test]
        public void FreshProgress_UnlocksOnlyFirstLevel()
        {
            var progress = new LevelProgress(new FakeProgressStore(), LevelCount);

            Assert.AreEqual(0, progress.CompletedCount);
            Assert.AreEqual(1, progress.UnlockedCount);
            Assert.IsTrue(progress.IsUnlocked(0));
            Assert.IsFalse(progress.IsUnlocked(1));
            Assert.IsFalse(progress.IsCompleted(0));
        }

        [Test]
        public void MarkCompleted_UnlocksNextLevelAndSaves()
        {
            var store = new FakeProgressStore();
            var progress = new LevelProgress(store, LevelCount);

            Assert.IsTrue(progress.MarkCompleted(0));

            Assert.IsTrue(progress.IsCompleted(0));
            Assert.IsTrue(progress.IsUnlocked(1));
            Assert.AreEqual(1, store.Stored);
            Assert.AreEqual(1, store.SaveCount);
        }

        [Test]
        public void ReplayingCompletedLevel_ChangesNothing()
        {
            var store = new FakeProgressStore(2);
            var progress = new LevelProgress(store, LevelCount);

            Assert.IsFalse(progress.MarkCompleted(0));
            Assert.AreEqual(2, progress.CompletedCount);
            Assert.AreEqual(0, store.SaveCount);
        }

        [Test]
        public void CompletingOutOfOrder_Throws()
        {
            var progress = new LevelProgress(new FakeProgressStore(), LevelCount);

            Assert.Throws<InvalidOperationException>(() => progress.MarkCompleted(2));
            Assert.Throws<ArgumentOutOfRangeException>(() => progress.MarkCompleted(LevelCount));
        }

        [Test]
        public void CompletingEveryLevel_IsAllComplete()
        {
            var progress = new LevelProgress(new FakeProgressStore(), LevelCount);

            for (int i = 0; i < LevelCount; i++) progress.MarkCompleted(i);

            Assert.IsTrue(progress.IsAllComplete);
            Assert.AreEqual(LevelCount, progress.UnlockedCount);
        }

        [TestCase(-3, 0)]
        [TestCase(99, LevelCount)]
        public void CorruptStoredValues_AreClamped(int stored, int expected)
        {
            Assert.AreEqual(expected, new LevelProgress(new FakeProgressStore(stored), LevelCount).CompletedCount);
        }

        [Test]
        public void Reset_ClearsAndSaves()
        {
            var store = new FakeProgressStore(3);
            var progress = new LevelProgress(store, LevelCount);

            progress.Reset();

            Assert.AreEqual(0, progress.CompletedCount);
            Assert.AreEqual(0, store.Stored);
        }

        [Test]
        public void InvalidConstruction_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new LevelProgress(null, LevelCount));
            Assert.Throws<ArgumentOutOfRangeException>(() => new LevelProgress(new FakeProgressStore(), 0));
        }
    }
}
