using System;
using System.Collections.Generic;

namespace BugSquash.Core
{
    /// <summary>
    /// Finite state machine with an explicit table of allowed transitions between <see cref="GameState"/> values.
    /// </summary>
    public sealed class GameStateMachine
    {
        private static readonly Dictionary<GameState, GameState[]> AllowedTransitions =
            new Dictionary<GameState, GameState[]>
            {
                { GameState.MainMenu, new[] { GameState.LevelSelect } },
                { GameState.LevelSelect, new[] { GameState.MainMenu, GameState.Dialogue } },
                { GameState.Dialogue, new[] { GameState.Playing, GameState.LevelComplete, GameState.Victory } },
                { GameState.Playing, new[] { GameState.Paused, GameState.Dialogue, GameState.GameOver } },
                { GameState.Paused, new[] { GameState.Playing, GameState.LevelSelect } },
                { GameState.GameOver, new[] { GameState.Playing, GameState.LevelSelect } },
                { GameState.LevelComplete, new[] { GameState.Dialogue, GameState.LevelSelect } },
                { GameState.Victory, new[] { GameState.LevelSelect, GameState.MainMenu } },
            };

        /// <summary>Raised after a successful transition with (previous, next).</summary>
        public event Action<GameState, GameState> StateChanged;

        /// <summary>The active state.</summary>
        public GameState Current { get; private set; }

        /// <summary>Creates a state machine in the given initial state.</summary>
        public GameStateMachine(GameState initial = GameState.MainMenu)
        {
            Current = initial;
        }

        /// <summary>True if moving from <see cref="Current"/> to <paramref name="next"/> is allowed.</summary>
        public bool CanTransition(GameState next)
        {
            return AllowedTransitions.TryGetValue(Current, out GameState[] targets)
                   && Array.IndexOf(targets, next) >= 0;
        }

        /// <summary>Moves to <paramref name="next"/> if allowed.</summary>
        /// <returns>True if the state changed.</returns>
        public bool TryTransition(GameState next)
        {
            if (!CanTransition(next)) return false;

            GameState previous = Current;
            Current = next;
            StateChanged?.Invoke(previous, next);
            return true;
        }
    }
}
