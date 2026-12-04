using System;
using System.Linq;
using BugSquash.Core;
using NUnit.Framework;

namespace BugSquash.Tests
{
    /// <summary>Tests for the procedural sound renderer in <see cref="SoundSynth"/>.</summary>
    public class SoundSynthTests
    {
        private const int SampleRate = 8000;

        [Test]
        public void Render_LengthCoversLongestLayerIncludingDelay()
        {
            var layers = new[]
            {
                new ToneLayer(Waveform.Sine, 440f, 440f, 0.25f),
                new ToneLayer(Waveform.Square, 220f, 110f, 0.5f, delay: 0.25f),
            };

            Assert.AreEqual(0.75f, SoundSynth.Duration(layers), 0.0001f);
            Assert.AreEqual(6000, SoundSynth.Render(layers, SampleRate).Length);
        }

        [TestCase(Waveform.Sine)]
        [TestCase(Waveform.Square)]
        [TestCase(Waveform.Triangle)]
        [TestCase(Waveform.Saw)]
        [TestCase(Waveform.Noise)]
        public void Render_NeverClipsEvenWhenLayersStack(Waveform wave)
        {
            var layer = new ToneLayer(wave, 300f, 600f, 0.2f, volume: 1f, attack: 0f);

            float[] samples = SoundSynth.Render(new[] { layer, layer, layer }, SampleRate);

            Assert.That(samples.All(s => s >= -1f && s <= 1f));
            Assert.Greater(samples.Max(Math.Abs), 0f, "Sound should not be silent.");
        }

        [Test]
        public void Render_DelayedLayerIsSilentBeforeItStarts()
        {
            var layer = new ToneLayer(Waveform.Square, 200f, 200f, 0.1f, delay: 0.1f);

            float[] samples = SoundSynth.Render(new[] { layer }, SampleRate);

            Assert.That(samples.Take(SampleRate / 10).All(s => s == 0f));
        }

        [Test]
        public void Render_FadesOutToSilence()
        {
            var layer = new ToneLayer(Waveform.Square, 200f, 200f, 0.1f);

            float[] samples = SoundSynth.Render(new[] { layer }, SampleRate);

            Assert.Less(Math.Abs(samples[samples.Length - 1]), 0.02f);
        }

        [Test]
        public void Render_IsDeterministicForASeed()
        {
            var layers = new[] { new ToneLayer(Waveform.Noise, 2000f, 500f, 0.1f) };

            CollectionAssert.AreEqual(SoundSynth.Render(layers, SampleRate, seed: 7), SoundSynth.Render(layers, SampleRate, seed: 7));
        }

        [Test]
        public void ZeroVolume_IsSilent()
        {
            float[] samples = SoundSynth.Render(new[] { new ToneLayer(Waveform.Saw, 100f, 100f, 0.1f, volume: 0f) }, SampleRate);

            Assert.That(samples.All(s => s == 0f));
        }

        [Test]
        public void InvalidInput_Throws()
        {
            Assert.Throws<ArgumentException>(() => SoundSynth.Render(new ToneLayer[0], SampleRate));
            Assert.Throws<ArgumentOutOfRangeException>(() => SoundSynth.Render(new[] { new ToneLayer(Waveform.Sine, 1f, 1f, 1f) }, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ToneLayer(Waveform.Sine, 0f, 100f, 0.1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ToneLayer(Waveform.Sine, 100f, 100f, 0f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ToneLayer(Waveform.Sine, 100f, 100f, 0.1f, volume: 1.5f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ToneLayer(Waveform.Sine, 100f, 100f, 0.1f, decayPower: 0f));
        }
    }
}
