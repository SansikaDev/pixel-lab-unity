using System;

namespace BugSquash.Core
{
    /// <summary>
    /// Reveals a string character by character over time for the dialogue "typewriter" effect.
    /// </summary>
    public sealed class TypewriterText
    {
        private readonly float charactersPerSecond;
        private float revealed;

        /// <summary>The full text being revealed.</summary>
        public string FullText { get; private set; } = string.Empty;

        /// <summary>Number of characters currently visible.</summary>
        public int VisibleCount => Math.Min(FullText.Length, (int)revealed);

        /// <summary>The visible portion of the text.</summary>
        public string VisibleText => FullText.Substring(0, VisibleCount);

        /// <summary>True when the whole text is visible.</summary>
        public bool IsComplete => VisibleCount >= FullText.Length;

        /// <summary>Creates a typewriter with the given reveal speed.</summary>
        public TypewriterText(float charactersPerSecond)
        {
            if (charactersPerSecond <= 0f)
                throw new ArgumentOutOfRangeException(nameof(charactersPerSecond), "Reveal speed must be positive.");
            this.charactersPerSecond = charactersPerSecond;
        }

        /// <summary>Starts revealing <paramref name="text"/> from the beginning.</summary>
        public void Start(string text)
        {
            FullText = text ?? string.Empty;
            revealed = 0f;
        }

        /// <summary>Reveals more characters based on elapsed time.</summary>
        public void Tick(float deltaTime)
        {
            if (deltaTime > 0f && !IsComplete) revealed += deltaTime * charactersPerSecond;
        }

        /// <summary>Shows the whole text immediately.</summary>
        public void Complete()
        {
            revealed = FullText.Length;
        }
    }
}
