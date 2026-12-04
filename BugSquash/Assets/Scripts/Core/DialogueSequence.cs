using System;
using System.Collections.Generic;

namespace BugSquash.Core
{
    /// <summary>
    /// Steps through an ordered list of <see cref="DialogueLine"/>s.
    /// </summary>
    public sealed class DialogueSequence
    {
        private readonly IReadOnlyList<DialogueLine> lines;

        /// <summary>Index of the current line (equals <see cref="Count"/> when finished).</summary>
        public int Index { get; private set; }

        /// <summary>Number of lines in the sequence.</summary>
        public int Count => lines.Count;

        /// <summary>True once every line has been shown.</summary>
        public bool IsFinished => Index >= lines.Count;

        /// <summary>The current line, or null when finished.</summary>
        public DialogueLine Current => IsFinished ? null : lines[Index];

        /// <summary>Creates a sequence over <paramref name="lines"/> (may be empty).</summary>
        public DialogueSequence(IReadOnlyList<DialogueLine> lines)
        {
            this.lines = lines ?? throw new ArgumentNullException(nameof(lines));
        }

        /// <summary>Moves to the next line.</summary>
        /// <returns>True if another line is now current; false if the sequence finished.</returns>
        public bool Advance()
        {
            if (IsFinished) return false;
            Index++;
            return !IsFinished;
        }

        /// <summary>Jumps to the end of the sequence.</summary>
        public void Skip()
        {
            Index = lines.Count;
        }
    }
}
