using UnityEngine;

namespace BugSquash
{
    /// <summary>A controller vibration pulse: motor strengths (0..1) that fade out over a duration.</summary>
    public readonly struct RumbleProfile
    {
        /// <summary>Heavy, low-frequency motor strength.</summary>
        public readonly float Low;

        /// <summary>Light, high-frequency motor strength.</summary>
        public readonly float High;

        /// <summary>Seconds until the pulse has faded out.</summary>
        public readonly float Seconds;

        /// <summary>Creates a profile.</summary>
        public RumbleProfile(float low, float high, float seconds)
        {
            Low = Mathf.Clamp01(low);
            High = Mathf.Clamp01(high);
            Seconds = Mathf.Max(0f, seconds);
        }
    }

    /// <summary>Vibration presets for game events. Strengths are intentionally punchy on Xbox controllers.</summary>
    public static class RumblePresets
    {
        public static readonly RumbleProfile StartupTest = new RumbleProfile(0.9f, 1f, 0.45f);
        public static readonly RumbleProfile PlayerHurt = new RumbleProfile(0.75f, 1f, 0.35f);
        public static readonly RumbleProfile PlayerDeath = new RumbleProfile(1f, 1f, 0.85f);
        public static readonly RumbleProfile Shoot = new RumbleProfile(0.15f, 0.45f, 0.09f);
        public static readonly RumbleProfile ShootSpread = new RumbleProfile(0.5f, 0.6f, 0.13f);
        public static readonly RumbleProfile ShootBeam = new RumbleProfile(0.2f, 0.75f, 0.1f);
        public static readonly RumbleProfile ShootSeeker = new RumbleProfile(0.1f, 0.4f, 0.08f);
        public static readonly RumbleProfile ShootLauncher = new RumbleProfile(0.6f, 0.45f, 0.15f);
        public static readonly RumbleProfile Explosion = new RumbleProfile(0.9f, 0.8f, 0.3f);
        public static readonly RumbleProfile WeaponSwitch = new RumbleProfile(0.05f, 0.35f, 0.06f);
        public static readonly RumbleProfile EnemyHit = new RumbleProfile(0.35f, 0.75f, 0.16f);
        public static readonly RumbleProfile EnemyKill = new RumbleProfile(0.55f, 0.9f, 0.22f);
        public static readonly RumbleProfile TankKill = new RumbleProfile(0.85f, 0.7f, 0.35f);
        public static readonly RumbleProfile Pickup = new RumbleProfile(0.1f, 0.55f, 0.18f);
        public static readonly RumbleProfile BossRoar = new RumbleProfile(0.85f, 0.55f, 1f);
        public static readonly RumbleProfile BossCharge = new RumbleProfile(0.7f, 0.4f, 0.7f);
        public static readonly RumbleProfile BossBurst = new RumbleProfile(1f, 0.8f, 0.4f);
        public static readonly RumbleProfile BossHit = new RumbleProfile(0.4f, 0.85f, 0.14f);
        public static readonly RumbleProfile BossEnrage = new RumbleProfile(1f, 0.8f, 0.7f);
        public static readonly RumbleProfile BossDefeat = new RumbleProfile(1f, 1f, 1.2f);
    }

    /// <summary>
    /// Drives gamepad rumble from short pulses. Strongest active pulse wins, each fading linearly.
    /// Uses unscaled time and always stops the motors when disabled, paused or the app loses focus,
    /// so a controller is never left vibrating.
    /// </summary>
    public sealed class Haptics : MonoBehaviour
    {
        private const float ChangeEpsilon = 0.01f;

        private FeedbackSettings settings;
        private RumbleProfile current;
        private float remaining;
        private float appliedLow;
        private float appliedHigh;

        /// <summary>Injects settings. Call once right after AddComponent.</summary>
        public void Initialize(FeedbackSettings feedbackSettings)
        {
            settings = feedbackSettings;
            MacNativeHaptics.Prepare();
            if (settings.VibrationEnabled) Pulse(RumblePresets.StartupTest);
        }

        /// <summary>Starts a pulse unless a stronger one is already playing.</summary>
        public void Pulse(RumbleProfile profile)
        {
            if (settings == null || !settings.VibrationEnabled || profile.Seconds <= 0f) return;

            float currentStrength = remaining > 0f ? Strength(current) * remaining / current.Seconds : 0f;
            if (Strength(profile) < currentStrength) return;

            current = profile;
            remaining = profile.Seconds;
            // Apply immediately so a one-frame pulse is not lost until the next Update.
            Apply(profile.Low, profile.High, force: true);
        }

        /// <summary>Stops any vibration immediately.</summary>
        public void Stop()
        {
            remaining = 0f;
            Apply(0f, 0f, force: true);
        }

        private void Update()
        {
            if (remaining <= 0f || settings == null || !settings.VibrationEnabled)
            {
                if (appliedLow > 0f || appliedHigh > 0f) Stop();
                return;
            }

            remaining = Mathf.Max(0f, remaining - Time.unscaledDeltaTime);
            if (remaining <= 0f)
            {
                Stop();
                return;
            }

            float fade = remaining / current.Seconds;
            Apply(current.Low * fade, current.High * fade, force: false);
        }

        private void Apply(float low, float high, bool force)
        {
            if (!force && Mathf.Abs(low - appliedLow) < ChangeEpsilon && Mathf.Abs(high - appliedHigh) < ChangeEpsilon) return;

            appliedLow = low;
            appliedHigh = high;
            if (low <= 0f && high <= 0f) GamepadReader.StopRumble();
            else GamepadReader.SetMotorSpeeds(low, high);
        }

        private static float Strength(RumbleProfile profile) => Mathf.Max(profile.Low, profile.High);

        private void OnApplicationFocus(bool hasFocus)
        {
            // In the Editor, clicking other Unity panels fires this and would kill every rumble mid-pulse.
            // Keep vibrating while Play Mode is running; stop only when the whole app actually loses focus.
            if (!hasFocus && !Application.isEditor) Stop();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) Stop();
        }

        private void OnDisable() => Stop();

        private void OnApplicationQuit() => Stop();
    }
}
