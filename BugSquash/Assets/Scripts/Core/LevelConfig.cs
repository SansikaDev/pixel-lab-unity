using System;
using System.Collections.Generic;

namespace BugSquash.Core
{
    /// <summary>
    /// One story level: its waves, its boss and the dialogue played around them.
    /// </summary>
    public sealed class LevelConfig
    {
        /// <summary>One-based level number.</summary>
        public int Number { get; }

        /// <summary>Level (SDLC phase) name.</summary>
        public string Name { get; }

        /// <summary>One-line description shown on the map.</summary>
        public string Tagline { get; }

        /// <summary>Waves fought before the boss appears.</summary>
        public IReadOnlyList<WaveConfig> Waves { get; }

        /// <summary>The boss fought after the last wave.</summary>
        public BossDefinition Boss { get; }

        /// <summary>Dialogue before the first wave.</summary>
        public IReadOnlyList<DialogueLine> Intro { get; }

        /// <summary>Dialogue when the boss appears.</summary>
        public IReadOnlyList<DialogueLine> BossIntro { get; }

        /// <summary>Dialogue after the boss is defeated.</summary>
        public IReadOnlyList<DialogueLine> Outro { get; }

        /// <summary>Creates and validates a level.</summary>
        public LevelConfig(int number, string name, string tagline, IReadOnlyList<WaveConfig> waves, BossDefinition boss,
            IReadOnlyList<DialogueLine> intro, IReadOnlyList<DialogueLine> bossIntro, IReadOnlyList<DialogueLine> outro)
        {
            if (number <= 0) throw new ArgumentOutOfRangeException(nameof(number), "Level numbers start at 1.");
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Level name is required.", nameof(name));
            if (waves == null || waves.Count == 0) throw new ArgumentException("A level needs at least one wave.", nameof(waves));

            Number = number;
            Name = name;
            Tagline = tagline ?? string.Empty;
            Waves = waves;
            Boss = boss ?? throw new ArgumentNullException(nameof(boss));
            Intro = intro ?? Array.Empty<DialogueLine>();
            BossIntro = bossIntro ?? Array.Empty<DialogueLine>();
            Outro = outro ?? Array.Empty<DialogueLine>();
        }
    }
}
