using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Fire-and-forget access to sound and vibration for gameplay code (hits, deaths, boss attacks).
    /// A static facade keeps call sites one line long; it is a safe no-op until
    /// <see cref="Initialize"/> runs, so components still work in isolation.
    /// </summary>
    public static class GameFeedback
    {
        private static GameAudio audio;
        private static Haptics haptics;

        /// <summary>Connects the facade to the scene's audio and haptics components.</summary>
        public static void Initialize(GameAudio gameAudio, Haptics gameHaptics)
        {
            audio = gameAudio;
            haptics = gameHaptics;
        }

        /// <summary>Plays a sound effect.</summary>
        public static void Play(SoundId id, float pitch = 1f)
        {
            if (audio != null) audio.Play(id, pitch);
        }

        /// <summary>Starts a controller vibration pulse.</summary>
        public static void Rumble(RumbleProfile profile)
        {
            if (haptics != null) haptics.Pulse(profile);
        }

        /// <summary>Plays a sound and a vibration pulse together.</summary>
        public static void Play(SoundId id, RumbleProfile profile, float pitch = 1f)
        {
            Play(id, pitch);
            Rumble(profile);
        }

        /// <summary>Stops any vibration (used when pausing or entering dialogue/menus).</summary>
        public static void StopRumble()
        {
            if (haptics != null) haptics.Stop();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            audio = null;
            haptics = null;
        }
    }
}
