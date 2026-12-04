using System;

namespace BugSquash.Core
{
    /// <summary>
    /// Tracks the score of the current run and the persistent high score.
    /// </summary>
    public sealed class ScoreService
    {
        private readonly IHighScoreStore store;
        private int highScoreAtRunStart;

        /// <summary>Score of the current run.</summary>
        public int Score { get; private set; }

        /// <summary>Best score seen so far, including the current run (may not be saved yet).</summary>
        public int HighScore { get; private set; }

        /// <summary>True when the current run has beaten the high score that existed when it started.</summary>
        public bool IsNewHighScore => Score > highScoreAtRunStart;

        /// <summary>Creates the service and loads the stored high score.</summary>
        public ScoreService(IHighScoreStore store)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            HighScore = Math.Max(0, store.Load());
            highScoreAtRunStart = HighScore;
        }

        /// <summary>Points awarded for squashing an enemy of the given type.</summary>
        public static int PointsFor(EnemyType type) => EnemyDefinitions.Get(type).Points;

        /// <summary>Adds the points for a killed enemy and updates the high score if beaten.</summary>
        /// <returns>The points awarded.</returns>
        public int AddKill(EnemyType type)
        {
            int points = PointsFor(type);
            AddPoints(points);
            return points;
        }

        /// <summary>Adds an arbitrary non-negative number of points (e.g. a boss reward).</summary>
        public void AddPoints(int points)
        {
            if (points < 0) throw new ArgumentOutOfRangeException(nameof(points), "Points cannot be negative.");
            Score += points;
            if (Score > HighScore) HighScore = Score;
        }

        /// <summary>Resets the run score to zero.</summary>
        public void StartNewRun()
        {
            Score = 0;
            highScoreAtRunStart = HighScore;
        }

        /// <summary>Persists the high score if it is higher than the stored value.</summary>
        /// <returns>True if a new value was written.</returns>
        public bool SaveHighScore()
        {
            if (HighScore <= store.Load()) return false;
            store.Save(HighScore);
            return true;
        }
    }
}
