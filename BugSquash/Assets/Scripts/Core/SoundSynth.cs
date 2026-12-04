using System;
using System.Collections.Generic;

namespace BugSquash.Core
{
    /// <summary>Basic oscillator shapes used by <see cref="SoundSynth"/>.</summary>
    public enum Waveform
    {
        Sine,
        Square,
        Triangle,
        Saw,

        /// <summary>Sample-and-hold noise; the frequency sets how often a new random value is picked.</summary>
        Noise
    }

    /// <summary>
    /// One oscillator voice of a synthesized sound: a waveform sweeping exponentially from a start to an
    /// end frequency, shaped by a linear attack and a power-curve decay, with optional vibrato.
    /// </summary>
    public sealed class ToneLayer
    {
        /// <summary>Oscillator shape.</summary>
        public Waveform Wave { get; }

        /// <summary>Frequency in Hz at the start of the layer.</summary>
        public float StartFrequency { get; }

        /// <summary>Frequency in Hz at the end of the layer.</summary>
        public float EndFrequency { get; }

        /// <summary>Length of the layer in seconds (excluding <see cref="Delay"/>).</summary>
        public float Duration { get; }

        /// <summary>Peak amplitude, 0..1.</summary>
        public float Volume { get; }

        /// <summary>Seconds of silence before the layer starts.</summary>
        public float Delay { get; }

        /// <summary>Seconds to ramp from silence to full volume.</summary>
        public float Attack { get; }

        /// <summary>Decay curve exponent: 1 = linear fade, higher = punchier.</summary>
        public float DecayPower { get; }

        /// <summary>Vibrato rate in Hz (0 = none).</summary>
        public float VibratoHz { get; }

        /// <summary>Vibrato depth as a fraction of the frequency.</summary>
        public float VibratoDepth { get; }

        /// <summary>Seconds from the start of the sound until this layer ends.</summary>
        public float EndTime => Delay + Duration;

        /// <summary>Creates a layer, validating every parameter.</summary>
        public ToneLayer(Waveform wave, float startFrequency, float endFrequency, float duration, float volume = 1f,
            float delay = 0f, float attack = 0.005f, float decayPower = 1f, float vibratoHz = 0f, float vibratoDepth = 0f)
        {
            if (startFrequency <= 0f) throw new ArgumentOutOfRangeException(nameof(startFrequency), "Frequency must be positive.");
            if (endFrequency <= 0f) throw new ArgumentOutOfRangeException(nameof(endFrequency), "Frequency must be positive.");
            if (duration <= 0f) throw new ArgumentOutOfRangeException(nameof(duration), "Duration must be positive.");
            if (volume < 0f || volume > 1f) throw new ArgumentOutOfRangeException(nameof(volume), "Volume must be 0..1.");
            if (delay < 0f) throw new ArgumentOutOfRangeException(nameof(delay), "Delay cannot be negative.");
            if (attack < 0f) throw new ArgumentOutOfRangeException(nameof(attack), "Attack cannot be negative.");
            if (decayPower <= 0f) throw new ArgumentOutOfRangeException(nameof(decayPower), "Decay power must be positive.");
            if (vibratoHz < 0f || vibratoDepth < 0f) throw new ArgumentOutOfRangeException(nameof(vibratoDepth), "Vibrato cannot be negative.");

            Wave = wave;
            StartFrequency = startFrequency;
            EndFrequency = endFrequency;
            Duration = duration;
            Volume = volume;
            Delay = delay;
            Attack = attack;
            DecayPower = decayPower;
            VibratoHz = vibratoHz;
            VibratoDepth = vibratoDepth;
        }
    }

    /// <summary>
    /// Renders <see cref="ToneLayer"/>s into mono PCM samples in the -1..1 range. Pure and deterministic
    /// for a given seed, so sounds can be generated at runtime without audio assets and unit-tested.
    /// </summary>
    public static class SoundSynth
    {
        private const double TwoPi = Math.PI * 2.0;
        private const float SquareHalfCycle = 0.5f;

        /// <summary>Total length in seconds of a set of layers.</summary>
        public static float Duration(IReadOnlyList<ToneLayer> layers)
        {
            if (layers == null || layers.Count == 0) throw new ArgumentException("At least one layer is required.", nameof(layers));

            float end = 0f;
            foreach (ToneLayer layer in layers) end = Math.Max(end, layer.EndTime);
            return end;
        }

        /// <summary>Mixes all layers into one buffer. Peaks above 1 are scaled down so the result never clips.</summary>
        public static float[] Render(IReadOnlyList<ToneLayer> layers, int sampleRate, int seed = 0)
        {
            if (sampleRate <= 0) throw new ArgumentOutOfRangeException(nameof(sampleRate), "Sample rate must be positive.");

            var buffer = new float[(int)Math.Ceiling(Duration(layers) * sampleRate)];
            var random = new Random(seed);
            foreach (ToneLayer layer in layers) RenderLayer(layer, buffer, sampleRate, random);

            Normalize(buffer);
            return buffer;
        }

        private static void RenderLayer(ToneLayer layer, float[] buffer, int sampleRate, Random random)
        {
            int start = (int)(layer.Delay * sampleRate);
            int length = Math.Min((int)(layer.Duration * sampleRate), buffer.Length - start);
            double ratio = layer.EndFrequency / layer.StartFrequency;
            double phase = 0.0;
            float held = NextNoise(random);

            for (int i = 0; i < length; i++)
            {
                float t = (float)i / sampleRate;
                float progress = t / layer.Duration;
                double frequency = layer.StartFrequency * Math.Pow(ratio, progress);
                if (layer.VibratoHz > 0f) frequency *= 1.0 + layer.VibratoDepth * Math.Sin(TwoPi * layer.VibratoHz * t);

                phase += frequency / sampleRate;
                if (phase >= 1.0)
                {
                    phase -= Math.Floor(phase);
                    held = NextNoise(random);
                }

                buffer[start + i] += Oscillate(layer.Wave, (float)phase, held) * Envelope(layer, t, progress);
            }
        }

        private static float Envelope(ToneLayer layer, float t, float progress)
        {
            float attack = layer.Attack > 0f ? Math.Min(1f, t / layer.Attack) : 1f;
            float decay = (float)Math.Pow(Math.Max(0f, 1f - progress), layer.DecayPower);
            return layer.Volume * attack * decay;
        }

        private static float Oscillate(Waveform wave, float phase, float noise)
        {
            switch (wave)
            {
                case Waveform.Sine: return (float)Math.Sin(TwoPi * phase);
                case Waveform.Square: return phase < SquareHalfCycle ? 1f : -1f;
                case Waveform.Triangle: return 1f - 4f * Math.Abs(phase - SquareHalfCycle);
                case Waveform.Saw: return 2f * phase - 1f;
                default: return noise;
            }
        }

        private static float NextNoise(Random random) => (float)(random.NextDouble() * 2.0 - 1.0);

        private static void Normalize(float[] buffer)
        {
            float peak = 0f;
            foreach (float sample in buffer) peak = Math.Max(peak, Math.Abs(sample));
            if (peak <= 1f) return;

            for (int i = 0; i < buffer.Length; i++) buffer[i] /= peak;
        }
    }
}
