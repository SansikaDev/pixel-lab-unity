using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>Display names, colours and messages for <see cref="DifficultyTier"/>.</summary>
    public static class DifficultyPresentation
    {
        /// <summary>Player-facing tier name.</summary>
        public static string NameFor(DifficultyTier tier)
        {
            switch (tier)
            {
                case DifficultyTier.Chill: return "Chill";
                case DifficultyTier.Steady: return "Steady";
                case DifficultyTier.Focused: return "Focused";
                case DifficultyTier.Crunch: return "Crunch";
                default: return "Hotfix Hell";
            }
        }

        /// <summary>Accent colour, cool to hot.</summary>
        public static Color ColorFor(DifficultyTier tier)
        {
            switch (tier)
            {
                case DifficultyTier.Chill: return GamePalette.Green400;
                case DifficultyTier.Steady: return GamePalette.Blue400;
                case DifficultyTier.Focused: return GamePalette.Amber400;
                case DifficultyTier.Crunch: return GamePalette.Orange500;
                default: return GamePalette.Red500;
            }
        }

        /// <summary>Toast shown when the tier changes.</summary>
        public static string ChangeMessage(DifficultyTier previous, DifficultyTier next)
        {
            return next > previous
                ? $"Threat up: {NameFor(next)}  ·  you're on fire, the bugs are adapting"
                : $"Threat down: {NameFor(next)}  ·  easing off so you can regroup";
        }
    }
}
