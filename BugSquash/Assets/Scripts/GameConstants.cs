namespace BugSquash
{
    /// <summary>
    /// Central tuning values for the runtime layer. Enemy stats live in
    /// <see cref="Core.EnemyDefinitions"/> and waves in <see cref="Core.WaveConfig"/>.
    /// </summary>
    public static class GameConstants
    {
        /// <summary>Camera framing.</summary>
        public static class Camera
        {
            public const float OrthographicSize = 6.5f;
            public const float DepthZ = -10f;
        }

        /// <summary>Arena dimensions in world units.</summary>
        public static class Arena
        {
            public const float Width = 18f;
            public const float Height = 10.5f;
            public const float WallThickness = 0.3f;
            public const float GridSpacing = 1.5f;
            public const float GridLineThickness = 0.03f;
        }

        /// <summary>Player movement, health and feedback.</summary>
        public static class Player
        {
            public const float Speed = 6f;
            public const int MaxHealth = 100;
            public const float InvulnerabilitySeconds = 0.5f;
            public const float Size = 0.7f;
            public const float BlinkInterval = 0.08f;
            public const float BarrelOffset = 0.6f;
            public const float BarrelWidth = 0.25f;
            public const float BarrelLength = 0.45f;
        }

        /// <summary>Shooting and projectile behaviour. Per-weapon stats live in <see cref="Core.WeaponCatalog"/>.</summary>
        public static class Shooting
        {
            public const float RapidFireIntervalMultiplier = 0.4f;
            public const float MuzzleOffset = 0.55f;
            public const float HomingSearchRadius = 7f;
            public const float HomingRetargetSeconds = 0.15f;
            public const float ExplosionEffectSeconds = 0.28f;
            public const float ExplosionEffectAlpha = 0.55f;
            public const float ExplosionEffectGrowth = 1.25f;
            public const float ExplosionShakeSeconds = 0.12f;
            public const float ExplosionShakeMagnitude = 0.15f;
        }

        /// <summary>Adaptive difficulty presentation.</summary>
        public static class Difficulty
        {
            public const float ToastSeconds = 3f;
        }

        /// <summary>Enemy spawning and hit feedback.</summary>
        public static class Enemies
        {
            public const float MinSpawnDistanceFromPlayer = 4f;
            public const int SpawnPositionAttempts = 12;
            public const float SpawnEdgeInset = 0.6f;
            public const float HitFlashSeconds = 0.06f;
        }

        /// <summary>Feature pickups.</summary>
        public static class Pickups
        {
            public const float DropChance = 0.25f;
            public const float HealChance = 0.5f;
            public const int HealAmount = 20;
            public const float RapidFireSeconds = 10f;
            public const float LifetimeSeconds = 8f;
            public const float WarningSeconds = 2f;
            public const float BlinkInterval = 0.12f;
            public const float Size = 0.5f;
            public const float PulseSpeed = 4f;
            public const float PulseAmount = 0.08f;
            public const float DiamondRotation = 45f;
        }

        /// <summary>Wave pacing.</summary>
        public static class Waves
        {
            public const float BannerSeconds = 3f;
        }

        /// <summary>Screen shake and pop effect tuning.</summary>
        public static class Juice
        {
            public const float ShakeSeconds = 0.2f;
            public const float ShakeMagnitude = 0.25f;
            public const float PopSeconds = 0.18f;
            public const float PopScaleMultiplier = 1.6f;
        }

        /// <summary>Boss behaviour and attack tuning.</summary>
        public static class Boss
        {
            public const float SpawnHeightFraction = 0.6f;
            public const float DefeatDelaySeconds = 1.2f;
            public const float PopScaleMultiplier = 2.2f;
            public const float PopSeconds = 0.45f;
            public const float TelegraphSeconds = 0.5f;
            public const float WarningRingScale = 1.8f;
            public const float ChargeSeconds = 0.6f;
            public const float ChargeSpeedMultiplier = 7f;
            public const int RadialBurstCount = 12;
            public const int VolleyShots = 3;
            public const int VolleyBursts = 2;
            public const float VolleySpreadDegrees = 14f;
            public const float VolleyBurstGapSeconds = 0.25f;
            public const float TeleportFadeSeconds = 0.3f;
            public const float TeleportMinDistanceFromPlayer = 5f;
            public const int SummonCount = 3;
            public const float SummonRadius = 1.4f;
            public const float RecoverSeconds = 0.3f;
        }

        /// <summary>Projectiles fired by bosses.</summary>
        public static class EnemyProjectiles
        {
            public const float Speed = 6.5f;
            public const float Lifetime = 4f;
            public const float Size = 0.3f;
            public const int Damage = 10;
        }

        /// <summary>Story dialogue presentation.</summary>
        public static class Dialogue
        {
            public const float CharactersPerSecond = 48f;
            public const int BlipEveryCharacters = 2;
        }

        /// <summary>Procedural sound effects.</summary>
        public static class Audio
        {
            public const int SampleRate = 22050;
            public const int VoiceCount = 16;
            public const float MasterVolume = 0.7f;
            public const float DefaultMinRepeatSeconds = 0.03f;
            public const float HeroVoicePitch = 1.15f;
            public const float NarratorVoicePitch = 1.45f;
            public const float BossVoicePitch = 0.75f;
            public const float RapidFirePitch = 1.12f;
            public const float TeleportArrivePitch = 1.35f;

            /// <summary>All sounds are 2D, so the listener sits far off-screen where its editor gizmo can't be seen.</summary>
            public static readonly UnityEngine.Vector3 ListenerPosition = new UnityEngine.Vector3(1000f, 1000f, 0f);
        }

        /// <summary>Gamepad dead zones and thresholds.</summary>
        public static class Gamepad
        {
            public const float MoveDeadzone = 0.2f;
            public const float AimDeadzone = 0.35f;
            public const float AimFireThreshold = 0.6f;
            public const float TriggerPressPoint = 0.4f;
            public const float ActivityThreshold = 0.5f;
            public const float MouseActivityPixels = 2f;
        }

        /// <summary>Level-select map layout and hero movement.</summary>
        public static class Map
        {
            public const float NodeSize = 1.1f;
            public const float NodeRingScale = 1.45f;
            public const float SelectionRingScale = 1.2f;
            public const float PathThickness = 0.14f;
            public const float PathDotSpacing = 0.6f;
            public const float PathDotSize = 0.12f;
            public const float HeroSize = 0.8f;
            public const float HeroSpeed = 7f;
            public const float HeroHoverOffset = 0.3f;
            public const float BossPreviewOffset = 1.3f;
            public const float BossPreviewScale = 0.75f;
            public const float NodeHalfSpan = 7.2f;
            public const float NodeBaseY = -0.5f;
            public const float NodeZigzag = 1.6f;
            public const float NodeHitRadius = 0.75f;
            public const float LockedPreviewAlpha = 0.75f;
            public const float BackdropTintAlpha = 0.45f;
            public const float ParallaxStrength = 0.25f;
            public const float ArrivalDistance = 0.05f;
            public const float RingPulseSpeed = 3f;
            public const float RingPulseAmount = 0.08f;
            public const int DecorationCount = 46;
            public const int DecorationSeed = 2026;
            public const float DecorationMinSize = 0.2f;
            public const float DecorationMaxSize = 0.7f;
            public const float DecorationClearance = 1.2f;
            public const float GroundWidth = 20f;
            public const float GroundHeight = 11f;
        }

        /// <summary>Procedural character animation.</summary>
        public static class Animation
        {
            public const float WalkCycleSpeed = 16f;
            public const float IdleCycleSpeed = 2.4f;
            public const float BobAmount = 0.08f;
            public const float SquashAmount = 0.09f;
            public const float IdleSquashFactor = 0.35f;
            public const float MovingSpeedThreshold = 0.1f;
            public const float MoveBlendSpeed = 10f;
            public const float LegSwingDegrees = 28f;
            public const float LimbWaveSpread = 0.55f;
            public const float LeanDegrees = 12f;
            public const float LeanBlendSpeed = 8f;
            public const float HopAmount = 0.05f;
            public const float BreathAmount = 0.025f;
            public const float BreathSpeed = 2.2f;
            public const float HitRecoilAmount = 0.18f;
            public const float HitRecoilSeconds = 0.14f;
            public const float ShootRecoilAmount = 0.1f;
            public const float ShootRecoilSeconds = 0.08f;
            public const float BlinkMinSeconds = 1.6f;
            public const float BlinkMaxSeconds = 4.2f;
            public const float BlinkDurationSeconds = 0.16f;
            public const float BlinkCloseFraction = 0.35f;
            public const float DoubleBlinkChance = 0.22f;
            public const float PupilMaxOffset = 0.22f;
            public const float PupilSmoothSpeed = 14f;
            public const float PupilWanderAmount = 0.05f;
            public const float PupilWanderSpeed = 1.4f;
            public const float ClosedEyeScale = 0.08f;
            public const float IdleLimbFactor = 0.35f;
            public const float JitterAmount = 0.035f;
            public const float JitterSmooth = 12f;
            public const float FlickerHz = 2.2f;
            public const float FlickerBlendSpeed = 8f;
            public const float SpinnerPulseAmount = 0.08f;
            public const float FastCycleMultiplier = 1.35f;
            public const float TankCycleMultiplier = 0.75f;
            public const float TankSwingMultiplier = 1.2f;
            public const float FastSwingMultiplier = 0.85f;
        }

        /// <summary>Sprite sorting orders (higher draws on top).</summary>
        public static class Sorting
        {
            public const int MapBackdropLayers = -50;
            public const int MapBackdropTint = -31;
            public const int MapGround = -30;
            public const int MapDecor = -28;
            public const int MapPath = -26;
            public const int MapNodes = -24;
            public const int Floor = -10;
            public const int Grid = -9;
            public const int Walls = -5;
            public const int Pickups = 0;
            public const int Enemies = 10;
            public const int BossWarning = 19;
            public const int Boss = 20;
            public const int Player = 30;
            public const int PlayerBarrel = 35;
            public const int Bullets = 40;
            public const int EnemyProjectiles = 42;
        }
    }
}
