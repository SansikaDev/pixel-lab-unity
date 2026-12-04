using System;

namespace BugSquash.Core
{
    /// <summary>Who is talking in a dialogue line.</summary>
    public enum Speaker
    {
        Narrator,
        Hero,
        Boss
    }

    /// <summary>
    /// One line of story dialogue.
    /// </summary>
    public sealed class DialogueLine
    {
        /// <summary>The character speaking.</summary>
        public Speaker Speaker { get; }

        /// <summary>The spoken text.</summary>
        public string Text { get; }

        /// <summary>Creates a dialogue line.</summary>
        public DialogueLine(Speaker speaker, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Dialogue text is required.", nameof(text));
            Speaker = speaker;
            Text = text;
        }
    }
}
