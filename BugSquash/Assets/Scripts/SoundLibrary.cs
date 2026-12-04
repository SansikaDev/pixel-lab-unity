using BugSquash.Core;

namespace BugSquash
{
    /// <summary>Every sound effect in the game.</summary>
    public enum SoundId
    {
        Shoot,
        ShootSpread,
        ShootBeam,
        ShootSeeker,
        ShootLauncher,
        Explosion,
        WeaponSwitch,
        ThreatUp,
        ThreatDown,
        EnemyHit,
        EnemyDeath,
        TankDeath,
        PlayerHurt,
        PlayerDeath,
        PickupHeal,
        PickupRapidFire,
        WaveStart,
        BossRoar,
        BossTelegraph,
        BossCharge,
        BossBurst,
        BossVolley,
        BossTeleport,
        BossSummon,
        BossHit,
        BossEnrage,
        BossDefeat,
        DialogueBlip,
        UiMove,
        UiConfirm,
        UiBack,
        UiToggle,
        LevelComplete,
        GameOver,
        Victory
    }

    /// <summary>
    /// Synthesis recipes for every <see cref="SoundId"/>: layered oscillators rendered by <see cref="SoundSynth"/>.
    /// This is tuning data, like the level catalog; tweak the numbers here to change how the game sounds.
    /// </summary>
    public static class SoundLibrary
    {
        private const float C4 = 261.63f, E4 = 329.63f, F4 = 349.23f, G4 = 392f;
        private const float C5 = 523.25f, E5 = 659.25f, F5 = 698.46f, G5 = 783.99f, A5 = 880f, C6 = 1046.5f;

        private const float NoJitter = 0f;

        /// <summary>The layers that make up <paramref name="id"/>.</summary>
        public static ToneLayer[] Layers(SoundId id)
        {
            switch (id)
            {
                case SoundId.Shoot: return new[]
                {
                    L(Waveform.Square, 880f, 440f, 0.07f, 0.22f, decay: 2f),
                    L(Waveform.Noise, 6000f, 3000f, 0.03f, 0.08f),
                };
                case SoundId.ShootSpread: return new[]
                {
                    L(Waveform.Noise, 2500f, 600f, 0.12f, 0.4f, decay: 2f),
                    L(Waveform.Square, 300f, 120f, 0.1f, 0.25f, decay: 2f),
                };
                case SoundId.ShootBeam: return new[]
                {
                    L(Waveform.Saw, 1800f, 600f, 0.14f, 0.2f, decay: 1.5f),
                    L(Waveform.Sine, 2400f, 1200f, 0.12f, 0.15f),
                };
                case SoundId.ShootSeeker: return new[]
                {
                    L(Waveform.Triangle, 700f, 1400f, 0.08f, 0.22f),
                    L(Waveform.Triangle, 900f, 1800f, 0.08f, 0.15f, delay: 0.04f),
                };
                case SoundId.ShootLauncher: return new[]
                {
                    L(Waveform.Sine, 220f, 90f, 0.18f, 0.45f, decay: 1.5f),
                    L(Waveform.Noise, 1500f, 500f, 0.12f, 0.2f),
                };
                case SoundId.Explosion: return new[]
                {
                    L(Waveform.Noise, 2200f, 120f, 0.4f, 0.55f, decay: 1.8f),
                    L(Waveform.Sine, 110f, 35f, 0.4f, 0.6f, decay: 1.5f),
                };
                case SoundId.WeaponSwitch: return new[]
                {
                    L(Waveform.Square, 600f, 600f, 0.03f, 0.15f),
                    L(Waveform.Square, 900f, 900f, 0.04f, 0.15f, delay: 0.04f),
                };
                case SoundId.ThreatUp: return new[]
                {
                    L(Waveform.Saw, A5 / 2f, A5 / 2f, 0.12f, 0.22f),
                    L(Waveform.Saw, C6 / 2f, C6 / 2f, 0.12f, 0.22f, delay: 0.12f),
                    L(Waveform.Saw, E5, E5, 0.25f, 0.22f, delay: 0.24f, vibratoHz: 8f, vibratoDepth: 0.03f),
                };
                case SoundId.ThreatDown: return new[]
                {
                    L(Waveform.Triangle, G5, G5, 0.12f, 0.22f),
                    L(Waveform.Triangle, E5, E5, 0.12f, 0.22f, delay: 0.12f),
                    L(Waveform.Triangle, C5, C5, 0.25f, 0.22f, delay: 0.24f),
                };
                case SoundId.EnemyHit: return new[]
                {
                    L(Waveform.Triangle, 600f, 300f, 0.05f, 0.35f, decay: 2f),
                    L(Waveform.Noise, 3000f, 1500f, 0.03f, 0.15f),
                };
                case SoundId.EnemyDeath: return new[]
                {
                    L(Waveform.Saw, 500f, 90f, 0.18f, 0.4f, decay: 1.5f),
                    L(Waveform.Noise, 2500f, 400f, 0.15f, 0.3f, decay: 2f),
                    L(Waveform.Square, 1200f, 1800f, 0.05f, 0.12f),
                };
                case SoundId.TankDeath: return new[]
                {
                    L(Waveform.Saw, 220f, 40f, 0.4f, 0.45f),
                    L(Waveform.Noise, 1200f, 150f, 0.35f, 0.4f),
                    L(Waveform.Sine, 90f, 40f, 0.4f, 0.6f),
                };
                case SoundId.PlayerHurt: return new[]
                {
                    L(Waveform.Square, 220f, 110f, 0.18f, 0.4f, decay: 1.2f, vibratoHz: 30f, vibratoDepth: 0.1f),
                    L(Waveform.Noise, 900f, 200f, 0.15f, 0.35f),
                };
                case SoundId.PlayerDeath: return new[]
                {
                    L(Waveform.Saw, 440f, 55f, 0.9f, 0.45f, decay: 0.8f, vibratoHz: 6f, vibratoDepth: 0.05f),
                    L(Waveform.Square, 330f, 40f, 0.9f, 0.25f, delay: 0.05f),
                    L(Waveform.Noise, 800f, 100f, 0.7f, 0.3f),
                };
                case SoundId.PickupHeal: return new[]
                {
                    L(Waveform.Sine, C5, C5, 0.12f, 0.4f),
                    L(Waveform.Sine, E5, E5, 0.12f, 0.4f, delay: 0.08f),
                    L(Waveform.Sine, G5, G5, 0.22f, 0.4f, delay: 0.16f, decay: 1.5f),
                    L(Waveform.Triangle, G5 * 2f, G5 * 2f, 0.2f, 0.12f, delay: 0.16f),
                };
                case SoundId.PickupRapidFire: return new[]
                {
                    L(Waveform.Square, 440f, 880f, 0.1f, 0.22f),
                    L(Waveform.Square, 660f, 1320f, 0.1f, 0.22f, delay: 0.07f),
                    L(Waveform.Square, 880f, 1760f, 0.18f, 0.22f, delay: 0.14f),
                };
                case SoundId.WaveStart: return new[]
                {
                    L(Waveform.Square, E5, E5, 0.14f, 0.25f, decay: 0.5f),
                    L(Waveform.Square, A5, A5, 0.14f, 0.25f, delay: 0.16f, decay: 0.5f),
                    L(Waveform.Square, E5, E5, 0.14f, 0.25f, delay: 0.32f, decay: 0.5f),
                    L(Waveform.Square, A5, A5, 0.24f, 0.25f, delay: 0.48f),
                };
                case SoundId.BossRoar: return new[]
                {
                    L(Waveform.Saw, 140f, 70f, 1f, 0.5f, attack: 0.08f, decay: 0.7f, vibratoHz: 9f, vibratoDepth: 0.08f),
                    L(Waveform.Square, 70f, 55f, 1f, 0.3f, attack: 0.1f, vibratoHz: 5f, vibratoDepth: 0.05f),
                    L(Waveform.Noise, 900f, 250f, 0.8f, 0.35f, attack: 0.05f),
                };
                case SoundId.BossTelegraph: return new[]
                {
                    L(Waveform.Sine, 1200f, 1500f, 0.1f, 0.3f),
                    L(Waveform.Sine, 1200f, 1500f, 0.1f, 0.3f, delay: 0.18f),
                };
                case SoundId.BossCharge: return new[]
                {
                    L(Waveform.Noise, 400f, 3000f, 0.55f, 0.45f, attack: 0.1f, decay: 0.6f),
                    L(Waveform.Saw, 90f, 180f, 0.55f, 0.3f, attack: 0.1f),
                };
                case SoundId.BossBurst: return new[]
                {
                    L(Waveform.Noise, 2000f, 200f, 0.45f, 0.55f, decay: 2f),
                    L(Waveform.Sine, 120f, 40f, 0.5f, 0.7f, decay: 1.5f),
                    L(Waveform.Square, 600f, 150f, 0.2f, 0.2f),
                };
                case SoundId.BossVolley: return new[]
                {
                    L(Waveform.Square, 1000f, 350f, 0.12f, 0.3f, decay: 1.5f),
                    L(Waveform.Noise, 4000f, 1000f, 0.06f, 0.15f),
                };
                case SoundId.BossTeleport: return new[]
                {
                    L(Waveform.Sine, 300f, 2400f, 0.3f, 0.35f, vibratoHz: 40f, vibratoDepth: 0.1f),
                    L(Waveform.Triangle, 600f, 4800f, 0.3f, 0.15f),
                };
                case SoundId.BossSummon: return new[]
                {
                    L(Waveform.Triangle, 200f, 400f, 0.4f, 0.35f, vibratoHz: 12f, vibratoDepth: 0.2f),
                    L(Waveform.Square, 100f, 200f, 0.4f, 0.15f, vibratoHz: 12f, vibratoDepth: 0.2f),
                    L(Waveform.Sine, 800f, 800f, 0.12f, 0.2f, delay: 0.3f),
                };
                case SoundId.BossHit: return new[]
                {
                    L(Waveform.Square, 300f, 200f, 0.06f, 0.3f, decay: 2f),
                    L(Waveform.Triangle, 1500f, 900f, 0.05f, 0.2f),
                };
                case SoundId.BossEnrage: return new[]
                {
                    L(Waveform.Saw, 110f, 220f, 0.7f, 0.5f, attack: 0.05f, decay: 0.8f, vibratoHz: 14f, vibratoDepth: 0.12f),
                    L(Waveform.Square, 55f, 110f, 0.7f, 0.3f),
                    L(Waveform.Noise, 1500f, 600f, 0.5f, 0.3f),
                };
                case SoundId.BossDefeat: return new[]
                {
                    L(Waveform.Noise, 3000f, 80f, 1.6f, 0.6f, decay: 1.3f),
                    L(Waveform.Sine, 150f, 30f, 1.5f, 0.8f),
                    L(Waveform.Saw, 600f, 60f, 1f, 0.3f),
                    L(Waveform.Square, C5, C5, 0.15f, 0.2f, delay: 0.9f),
                    L(Waveform.Square, E5, E5, 0.15f, 0.2f, delay: 1.05f),
                    L(Waveform.Square, G5, G5, 0.3f, 0.2f, delay: 1.2f),
                };
                case SoundId.DialogueBlip: return new[]
                {
                    L(Waveform.Square, 520f, 520f, 0.035f, 0.1f),
                };
                case SoundId.UiMove: return new[]
                {
                    L(Waveform.Triangle, 700f, 800f, 0.05f, 0.2f),
                };
                case SoundId.UiConfirm: return new[]
                {
                    L(Waveform.Square, E5, E5, 0.06f, 0.18f),
                    L(Waveform.Square, E5 * 1.5f, E5 * 1.5f, 0.1f, 0.18f, delay: 0.06f),
                };
                case SoundId.UiBack: return new[]
                {
                    L(Waveform.Square, E5, E5, 0.06f, 0.18f),
                    L(Waveform.Square, E5 / 1.5f, E5 / 1.5f, 0.1f, 0.18f, delay: 0.06f),
                };
                case SoundId.UiToggle: return new[]
                {
                    L(Waveform.Triangle, 900f, 900f, 0.05f, 0.25f),
                };
                case SoundId.LevelComplete: return new[]
                {
                    L(Waveform.Square, C5, C5, 0.12f, 0.22f),
                    L(Waveform.Square, E5, E5, 0.12f, 0.22f, delay: 0.12f),
                    L(Waveform.Square, G5, G5, 0.12f, 0.22f, delay: 0.24f),
                    L(Waveform.Square, C6, C6, 0.45f, 0.22f, delay: 0.36f, decay: 1.5f),
                    L(Waveform.Triangle, C4, C4, 0.8f, 0.25f),
                };
                case SoundId.GameOver: return new[]
                {
                    L(Waveform.Square, G4, G4, 0.25f, 0.22f, delay: 0.4f),
                    L(Waveform.Square, E4, E4, 0.25f, 0.22f, delay: 0.65f),
                    L(Waveform.Square, C4, C4, 0.6f, 0.22f, delay: 0.9f, vibratoHz: 5f, vibratoDepth: 0.03f),
                    L(Waveform.Triangle, C4 / 2f, C4 / 2f, 1.1f, 0.25f, delay: 0.4f),
                };
                case SoundId.Victory: return new[]
                {
                    L(Waveform.Square, C5, C5, 0.13f, 0.2f),
                    L(Waveform.Square, C5, C5, 0.1f, 0.2f, delay: 0.15f),
                    L(Waveform.Square, C5, C5, 0.1f, 0.2f, delay: 0.27f),
                    L(Waveform.Square, F5, F5, 0.5f, 0.2f, delay: 0.4f),
                    L(Waveform.Square, G5, G5, 0.15f, 0.2f, delay: 0.95f),
                    L(Waveform.Square, C6, C6, 0.8f, 0.2f, delay: 1.1f, decay: 1.4f),
                    L(Waveform.Triangle, C4, C4, 0.4f, 0.25f),
                    L(Waveform.Triangle, F4, F4, 0.55f, 0.25f, delay: 0.4f),
                    L(Waveform.Triangle, C5, C5, 0.8f, 0.25f, delay: 1.1f),
                };
                default: throw new System.ArgumentOutOfRangeException(nameof(id), id, "No recipe for this sound.");
            }
        }

        /// <summary>Random pitch variation (as a fraction) so repeated sounds don't feel robotic.</summary>
        public static float PitchJitter(SoundId id)
        {
            switch (id)
            {
                case SoundId.Shoot:
                case SoundId.ShootSpread:
                case SoundId.ShootBeam:
                case SoundId.ShootSeeker:
                case SoundId.ShootLauncher: return 0.06f;
                case SoundId.Explosion:
                case SoundId.EnemyHit:
                case SoundId.EnemyDeath: return 0.1f;
                case SoundId.BossHit:
                case SoundId.DialogueBlip: return 0.08f;
                case SoundId.BossVolley:
                case SoundId.PlayerHurt: return 0.05f;
                default: return NoJitter;
            }
        }

        /// <summary>Minimum seconds between two plays of the same sound, to avoid harsh stacking.</summary>
        public static float MinRepeatSeconds(SoundId id)
        {
            switch (id)
            {
                case SoundId.EnemyHit: return 0.04f;
                case SoundId.BossHit: return 0.06f;
                case SoundId.Shoot:
                case SoundId.ShootSeeker: return 0.05f;
                case SoundId.Explosion: return 0.08f;
                default: return GameConstants.Audio.DefaultMinRepeatSeconds;
            }
        }

        private static ToneLayer L(Waveform wave, float startHz, float endHz, float duration, float volume,
            float delay = 0f, float attack = 0.005f, float decay = 1f, float vibratoHz = 0f, float vibratoDepth = 0f)
        {
            return new ToneLayer(wave, startHz, endHz, duration, volume, delay, attack, decay, vibratoHz, vibratoDepth);
        }
    }
}
