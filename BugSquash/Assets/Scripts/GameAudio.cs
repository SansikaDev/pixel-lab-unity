using System;
using System.Collections.Generic;
using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Synthesizes every <see cref="SoundId"/> into an <see cref="AudioClip"/> at startup and plays them
    /// through a small pool of 2D <see cref="AudioSource"/>s. Respects the player's sound setting.
    /// </summary>
    public sealed class GameAudio : MonoBehaviour
    {
        private readonly Dictionary<SoundId, AudioClip> clips = new Dictionary<SoundId, AudioClip>();
        private readonly Dictionary<SoundId, float> lastPlayed = new Dictionary<SoundId, float>();
        private AudioSource[] voices;
        private int nextVoice;
        private FeedbackSettings settings;

        /// <summary>Builds the clips and the voice pool. Call once right after AddComponent.</summary>
        public void Initialize(FeedbackSettings feedbackSettings)
        {
            settings = feedbackSettings;
            CreateVoices();
            foreach (SoundId id in Enum.GetValues(typeof(SoundId))) clips[id] = CreateClip(id);
        }

        /// <summary>Plays a sound; <paramref name="pitch"/> also shortens or lengthens it.</summary>
        public void Play(SoundId id, float pitch = 1f)
        {
            if (settings == null || !settings.SoundEnabled || !clips.TryGetValue(id, out AudioClip clip)) return;

            float now = Time.unscaledTime;
            if (lastPlayed.TryGetValue(id, out float last) && now - last < SoundLibrary.MinRepeatSeconds(id)) return;
            lastPlayed[id] = now;

            float jitter = SoundLibrary.PitchJitter(id);
            AudioSource voice = NextVoice();
            voice.pitch = pitch * (1f + UnityEngine.Random.Range(-jitter, jitter));
            voice.clip = clip;
            voice.Play();
        }

        /// <summary>Roar pitch per boss so each one sounds different.</summary>
        public static float RoarPitchFor(BossAppearance appearance)
        {
            switch (appearance)
            {
                case BossAppearance.ScopeCreep: return 1f;
                case BossAppearance.SpaghettiArchitect: return 0.88f;
                case BossAppearance.NullPointer: return 1.2f;
                case BossAppearance.FlakyTest: return 1.35f;
                default: return 0.72f;
            }
        }

        private void CreateVoices()
        {
            voices = new AudioSource[GameConstants.Audio.VoiceCount];
            for (int i = 0; i < voices.Length; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                source.volume = GameConstants.Audio.MasterVolume;
                source.ignoreListenerPause = true;
                voices[i] = source;
            }
        }

        private AudioSource NextVoice()
        {
            for (int i = 0; i < voices.Length; i++)
            {
                AudioSource candidate = voices[(nextVoice + i) % voices.Length];
                if (candidate.isPlaying) continue;
                nextVoice = (nextVoice + i + 1) % voices.Length;
                return candidate;
            }

            AudioSource oldest = voices[nextVoice];
            nextVoice = (nextVoice + 1) % voices.Length;
            return oldest;
        }

        private static AudioClip CreateClip(SoundId id)
        {
            int sampleRate = GameConstants.Audio.SampleRate;
            float[] samples = SoundSynth.Render(SoundLibrary.Layers(id), sampleRate, seed: (int)id);
            AudioClip clip = AudioClip.Create(id.ToString(), samples.Length, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void OnDestroy()
        {
            foreach (AudioClip clip in clips.Values)
            {
                if (clip != null) Destroy(clip);
            }
            clips.Clear();
        }
    }
}
