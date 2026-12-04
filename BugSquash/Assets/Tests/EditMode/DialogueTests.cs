using System;
using BugSquash.Core;
using NUnit.Framework;

namespace BugSquash.Tests
{
    /// <summary>Tests for <see cref="DialogueSequence"/>, <see cref="DialogueLine"/> and <see cref="TypewriterText"/>.</summary>
    public class DialogueTests
    {
        private const float CharsPerSecond = 10f;

        private static DialogueSequence ThreeLines()
        {
            return new DialogueSequence(new[]
            {
                new DialogueLine(Speaker.Narrator, "One"),
                new DialogueLine(Speaker.Hero, "Two"),
                new DialogueLine(Speaker.Boss, "Three"),
            });
        }

        [Test]
        public void Sequence_StepsThroughLinesThenFinishes()
        {
            DialogueSequence sequence = ThreeLines();

            Assert.AreEqual("One", sequence.Current.Text);
            Assert.IsTrue(sequence.Advance());
            Assert.AreEqual(Speaker.Hero, sequence.Current.Speaker);
            Assert.IsTrue(sequence.Advance());
            Assert.IsFalse(sequence.Advance());

            Assert.IsTrue(sequence.IsFinished);
            Assert.IsNull(sequence.Current);
            Assert.IsFalse(sequence.Advance());
        }

        [Test]
        public void Sequence_SkipJumpsToEnd()
        {
            DialogueSequence sequence = ThreeLines();

            sequence.Skip();

            Assert.IsTrue(sequence.IsFinished);
            Assert.AreEqual(sequence.Count, sequence.Index);
        }

        [Test]
        public void EmptySequence_IsFinishedImmediately()
        {
            Assert.IsTrue(new DialogueSequence(new DialogueLine[0]).IsFinished);
        }

        [Test]
        public void InvalidDialogue_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new DialogueSequence(null));
            Assert.Throws<ArgumentException>(() => new DialogueLine(Speaker.Hero, " "));
        }

        [Test]
        public void Typewriter_RevealsOverTime()
        {
            var typewriter = new TypewriterText(CharsPerSecond);
            typewriter.Start("Hello world");

            Assert.AreEqual(string.Empty, typewriter.VisibleText);

            typewriter.Tick(0.5f);

            Assert.AreEqual("Hello", typewriter.VisibleText);
            Assert.IsFalse(typewriter.IsComplete);
        }

        [Test]
        public void Typewriter_NeverRevealsPastEnd()
        {
            var typewriter = new TypewriterText(CharsPerSecond);
            typewriter.Start("Hi");

            typewriter.Tick(100f);

            Assert.AreEqual("Hi", typewriter.VisibleText);
            Assert.IsTrue(typewriter.IsComplete);
        }

        [Test]
        public void Typewriter_CompleteShowsEverythingAndStartRestarts()
        {
            var typewriter = new TypewriterText(CharsPerSecond);
            typewriter.Start("Long line");

            typewriter.Complete();
            Assert.IsTrue(typewriter.IsComplete);

            typewriter.Start("Next");
            Assert.AreEqual(0, typewriter.VisibleCount);
        }

        [Test]
        public void Typewriter_InvalidSpeed_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new TypewriterText(0f));
        }
    }
}
