using System;
using System.Collections.Generic;
using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Plays a dialogue sequence with a typewriter effect and voice blips. Space / Enter / click / A completes
    /// the current line or advances; Esc / Start skips the rest. Uses unscaled time because the game is frozen during dialogue.
    /// </summary>
    public sealed class DialogueController : MonoBehaviour
    {
        private readonly TypewriterText typewriter = new TypewriterText(GameConstants.Dialogue.CharactersPerSecond);
        private DialogueSequence sequence;
        private Action onComplete;
        private int startedFrame = -1;

        /// <summary>True while a sequence is playing.</summary>
        public bool IsActive => sequence != null && !sequence.IsFinished;

        /// <summary>The line being shown, or null.</summary>
        public DialogueLine CurrentLine => sequence?.Current;

        /// <summary>The revealed part of the current line.</summary>
        public string VisibleText => typewriter.VisibleText;

        /// <summary>True when the current line is fully revealed.</summary>
        public bool IsLineComplete => typewriter.IsComplete;

        /// <summary>One-based number of the current line.</summary>
        public int LineNumber => sequence != null ? sequence.Index + 1 : 0;

        /// <summary>Number of lines in the playing sequence.</summary>
        public int LineCount => sequence?.Count ?? 0;

        /// <summary>Starts a sequence; <paramref name="completed"/> runs when it finishes or is skipped (immediately if empty).</summary>
        public void Play(IReadOnlyList<DialogueLine> lines, Action completed)
        {
            sequence = new DialogueSequence(lines);
            onComplete = completed;
            startedFrame = Time.frameCount;

            if (sequence.IsFinished) Finish();
            else typewriter.Start(sequence.Current.Text);
        }

        /// <summary>Completes the current line, or moves to the next one.</summary>
        public void Advance()
        {
            if (!IsActive) return;
            if (!typewriter.IsComplete)
            {
                typewriter.Complete();
                return;
            }

            if (sequence.Advance()) typewriter.Start(sequence.Current.Text);
            else Finish();
        }

        /// <summary>Skips the rest of the sequence.</summary>
        public void SkipAll()
        {
            if (!IsActive) return;
            sequence.Skip();
            Finish();
        }

        /// <summary>Stops without invoking the completion callback (used when a level is torn down).</summary>
        public void Cancel()
        {
            sequence = null;
            onComplete = null;
        }

        private void Update()
        {
            if (!IsActive) return;

            int before = typewriter.VisibleCount;
            typewriter.Tick(Time.unscaledDeltaTime);
            PlayVoiceBlip(before, typewriter.VisibleCount);
            if (Time.frameCount == startedFrame) return;

            if (InputReader.AdvancePressed)
            {
                if (typewriter.IsComplete) GameFeedback.Play(SoundId.UiMove);
                Advance();
            }
            else if (InputReader.SkipPressed)
            {
                GameFeedback.Play(SoundId.UiBack);
                SkipAll();
            }
        }

        /// <summary>A short "voice" blip every few revealed letters, pitched per speaker.</summary>
        private void PlayVoiceBlip(int before, int after)
        {
            int every = GameConstants.Dialogue.BlipEveryCharacters;
            if (after <= before || after / every == before / every) return;

            char revealed = typewriter.FullText[after - 1];
            if (char.IsWhiteSpace(revealed)) return;
            GameFeedback.Play(SoundId.DialogueBlip, VoicePitch(CurrentLine.Speaker));
        }

        private static float VoicePitch(Speaker speaker)
        {
            switch (speaker)
            {
                case Speaker.Hero: return GameConstants.Audio.HeroVoicePitch;
                case Speaker.Boss: return GameConstants.Audio.BossVoicePitch;
                default: return GameConstants.Audio.NarratorVoicePitch;
            }
        }

        private void Finish()
        {
            Action callback = onComplete;
            sequence = null;
            onComplete = null;
            callback?.Invoke();
        }
    }
}
