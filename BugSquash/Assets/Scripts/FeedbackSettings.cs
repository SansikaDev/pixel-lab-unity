using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Player preferences for sound and controller vibration, persisted with <see cref="PlayerPrefs"/>.
    /// Both default to on.
    /// </summary>
    public sealed class FeedbackSettings
    {
        private const string SoundKey = "BugSquash.SprintSurvival.SoundEnabled";
        private const string VibrationKey = "BugSquash.SprintSurvival.VibrationEnabled";
        private const int On = 1;
        private const int Off = 0;

        /// <summary>True when sound effects play.</summary>
        public bool SoundEnabled { get; private set; }

        /// <summary>True when the gamepad may vibrate.</summary>
        public bool VibrationEnabled { get; private set; }

        /// <summary>Loads saved preferences.</summary>
        public FeedbackSettings()
        {
            SoundEnabled = PlayerPrefs.GetInt(SoundKey, On) == On;
            VibrationEnabled = PlayerPrefs.GetInt(VibrationKey, On) == On;
        }

        /// <summary>Flips and saves the sound preference.</summary>
        public void ToggleSound()
        {
            SoundEnabled = !SoundEnabled;
            Save(SoundKey, SoundEnabled);
        }

        /// <summary>Flips and saves the vibration preference.</summary>
        public void ToggleVibration()
        {
            VibrationEnabled = !VibrationEnabled;
            Save(VibrationKey, VibrationEnabled);
        }

        private static void Save(string key, bool value)
        {
            PlayerPrefs.SetInt(key, value ? On : Off);
            PlayerPrefs.Save();
        }
    }
}
