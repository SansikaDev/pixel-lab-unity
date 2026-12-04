using BugSquash.Core;
using NUnit.Framework;

namespace BugSquash.Tests
{
    /// <summary>Tests for the allowed transitions in <see cref="GameStateMachine"/>.</summary>
    public class GameStateMachineTests
    {
        [Test]
        public void StartsInMainMenu()
        {
            Assert.AreEqual(GameState.MainMenu, new GameStateMachine().Current);
        }

        [TestCase(GameState.MainMenu, GameState.LevelSelect, true)]
        [TestCase(GameState.MainMenu, GameState.Playing, false)]
        [TestCase(GameState.LevelSelect, GameState.Dialogue, true)]
        [TestCase(GameState.LevelSelect, GameState.Playing, false)]
        [TestCase(GameState.Dialogue, GameState.Playing, true)]
        [TestCase(GameState.Dialogue, GameState.Victory, true)]
        [TestCase(GameState.Playing, GameState.Paused, true)]
        [TestCase(GameState.Playing, GameState.Dialogue, true)]
        [TestCase(GameState.Playing, GameState.MainMenu, false)]
        [TestCase(GameState.Playing, GameState.LevelComplete, false)]
        [TestCase(GameState.Paused, GameState.Playing, true)]
        [TestCase(GameState.Paused, GameState.LevelSelect, true)]
        [TestCase(GameState.GameOver, GameState.Playing, true)]
        [TestCase(GameState.GameOver, GameState.Paused, false)]
        [TestCase(GameState.LevelComplete, GameState.Dialogue, true)]
        [TestCase(GameState.Victory, GameState.MainMenu, true)]
        public void CanTransition_FollowsTable(GameState from, GameState to, bool expected)
        {
            var machine = new GameStateMachine(from);

            Assert.AreEqual(expected, machine.CanTransition(to));
        }

        [Test]
        public void TryTransition_RaisesEventWithPreviousAndNext()
        {
            var machine = new GameStateMachine();
            GameState? previous = null;
            GameState? next = null;
            machine.StateChanged += (p, n) => { previous = p; next = n; };

            bool changed = machine.TryTransition(GameState.LevelSelect);

            Assert.IsTrue(changed);
            Assert.AreEqual(GameState.MainMenu, previous);
            Assert.AreEqual(GameState.LevelSelect, next);
        }

        [Test]
        public void TryTransition_Invalid_DoesNotChangeStateOrRaiseEvent()
        {
            var machine = new GameStateMachine();
            bool raised = false;
            machine.StateChanged += (p, n) => raised = true;

            bool changed = machine.TryTransition(GameState.Victory);

            Assert.IsFalse(changed);
            Assert.IsFalse(raised);
            Assert.AreEqual(GameState.MainMenu, machine.Current);
        }
    }
}
