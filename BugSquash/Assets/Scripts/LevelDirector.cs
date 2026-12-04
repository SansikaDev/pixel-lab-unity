using System;
using System.Collections;
using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>Where a level currently is in its flow.</summary>
    public enum LevelPhase
    {
        None,
        WaveBanner,
        Waves,
        BossIntro,
        BossFight,
        Cleared,
        Failed
    }

    /// <summary>
    /// Runs one level: builds its world, plays the waves with banners, spawns the boss,
    /// and reports milestones (waves cleared, boss defeated, player died) to the <see cref="GameManager"/>.
    /// </summary>
    public sealed class LevelDirector : MonoBehaviour
    {
        private const string LevelRootName = "Level";

        private Camera gameCamera;
        private ScreenShake screenShake;
        private Arena arena;
        private EnemySpawner spawner;
        private ScoreService score;
        private readonly CombatTracker tracker = new CombatTracker();

        private GameObject levelRoot;
        private EntityFactory factory;
        private PlayerController player;
        private float bannerRemaining;
        private int preferredWeaponIndex;

        /// <summary>Raised when the last wave is cleared and the dormant boss has appeared.</summary>
        public event Action WavesCleared;

        /// <summary>Raised shortly after the boss is defeated (once its pop has played).</summary>
        public event Action BossDefeated;

        /// <summary>Raised when the player dies.</summary>
        public event Action PlayerDied;

        /// <summary>Raised when adaptive difficulty moves to another threat tier (previous, next).</summary>
        public event Action<DifficultyTier, DifficultyTier> DifficultyTierChanged;

        /// <summary>The adaptive difficulty that scales waves and bosses to the player's skill.</summary>
        public AdaptiveDifficulty Difficulty { get; private set; }

        /// <summary>The level being played, or null.</summary>
        public LevelConfig Level { get; private set; }

        /// <summary>Current phase of the level.</summary>
        public LevelPhase Phase { get; private set; }

        /// <summary>Wave progression of the current level.</summary>
        public WaveProgression Waves { get; private set; }

        /// <summary>The level's boss once spawned, otherwise null.</summary>
        public Boss Boss { get; private set; }

        /// <summary>The player's health, or null when no player exists.</summary>
        public HealthComponent PlayerHealth { get; private set; }

        /// <summary>The player's shooting component, or null when no player exists.</summary>
        public PlayerShooting PlayerShooting { get; private set; }

        /// <summary>True while the "Wave X: Name" banner is shown.</summary>
        public bool IsBannerVisible => Phase == LevelPhase.WaveBanner;

        /// <summary>0..1 progress of the wave banner countdown.</summary>
        public float BannerProgress => 1f - Mathf.Clamp01(bannerRemaining / GameConstants.Waves.BannerSeconds);

        /// <summary>Injects scene dependencies. Called once by <see cref="GameBootstrap"/>.</summary>
        public void Initialize(Camera viewCamera, ScreenShake shake, Arena playArena, EnemySpawner enemySpawner, ScoreService scoreService,
            AdaptiveDifficulty adaptiveDifficulty)
        {
            gameCamera = viewCamera;
            screenShake = shake;
            arena = playArena;
            spawner = enemySpawner;
            score = scoreService;
            Difficulty = adaptiveDifficulty ?? throw new ArgumentNullException(nameof(adaptiveDifficulty));
            spawner.EnemyKilled += HandleEnemyKilled;
        }

        /// <summary>True when the level being played is the last one (its boss gets extra abilities).</summary>
        public bool IsFinalLevel { get; private set; }

        /// <summary>
        /// Tears down any previous level and starts <paramref name="level"/> (at <paramref name="levelIndex"/>) from its
        /// first wave, rated by that level's own skill rating, with the first <paramref name="unlockedWeapons"/> weapons available.
        /// </summary>
        public void BeginLevel(LevelConfig level, int levelIndex, bool isFinalLevel, int unlockedWeapons)
        {
            Teardown();
            Level = level ?? throw new ArgumentNullException(nameof(level));
            IsFinalLevel = isFinalLevel;
            Difficulty.BeginLevel(levelIndex);
            BuildWorld(unlockedWeapons);
            score.StartNewRun();
            Waves = new WaveProgression(level.Waves, Difficulty.Adjust);
            BeginNextWaveIntro();
        }

        /// <summary>Wakes the boss after its intro dialogue.</summary>
        public void BeginBossFight()
        {
            if (Phase != LevelPhase.BossIntro || Boss == null) return;
            Phase = LevelPhase.BossFight;
            tracker.Reset();
            Boss.Activate();
        }

        /// <summary>Enables or disables player movement and shooting.</summary>
        public void SetPlayerControl(bool active)
        {
            if (player == null) return;
            player.enabled = active;
            if (PlayerShooting != null) PlayerShooting.enabled = active;
        }

        /// <summary>Destroys the level world and resets all level state.</summary>
        public void Teardown()
        {
            StopAllCoroutines();
            spawner.Clear();
            if (PlayerHealth != null && PlayerHealth.Model != null)
            {
                PlayerHealth.Model.Damaged -= HandlePlayerDamaged;
                PlayerHealth.Model.Died -= HandlePlayerDied;
            }
            if (Boss != null) Boss.Defeated -= HandleBossDefeated;
            if (PlayerShooting != null) PlayerShooting.WeaponChanged -= RememberWeapon;
            UnsubscribeFactory();
            if (levelRoot != null) Destroy(levelRoot);

            levelRoot = null;
            factory = null;
            player = null;
            PlayerHealth = null;
            PlayerShooting = null;
            Boss = null;
            Level = null;
            Phase = LevelPhase.None;
            bannerRemaining = 0f;
            screenShake.Stop();
        }

        private void OnDestroy()
        {
            if (spawner != null) spawner.EnemyKilled -= HandleEnemyKilled;
        }

        private void Update()
        {
            if (Phase == LevelPhase.WaveBanner) TickWaveBanner(Time.deltaTime);
            else if (Phase == LevelPhase.Waves || Phase == LevelPhase.BossFight) tracker.Tick(Time.deltaTime);
        }

        private void BuildWorld(int unlockedWeapons)
        {
            levelRoot = new GameObject(LevelRootName);
            factory = new EntityFactory(levelRoot.transform, arena);
            factory.ProjectileFired += tracker.RecordShot;
            factory.ProjectileLanded += tracker.RecordLanded;
            factory.Exploded += HandleExplosion;

            player = factory.CreatePlayer(gameCamera, new WeaponLoadout(unlockedWeapons, preferredWeaponIndex));
            PlayerShooting = player.GetComponent<PlayerShooting>();
            PlayerShooting.WeaponChanged += RememberWeapon;
            PlayerHealth = player.GetComponent<HealthComponent>();
            PlayerHealth.Model.Damaged += HandlePlayerDamaged;
            PlayerHealth.Model.Died += HandlePlayerDied;

            spawner.Configure(factory, arena, player.transform);
        }

        private void UnsubscribeFactory()
        {
            if (factory == null) return;
            factory.ProjectileFired -= tracker.RecordShot;
            factory.ProjectileLanded -= tracker.RecordLanded;
            factory.Exploded -= HandleExplosion;
        }

        private void RememberWeapon(WeaponDefinition weapon)
        {
            preferredWeaponIndex = PlayerShooting.Loadout.CurrentIndex;
        }

        private void HandleExplosion()
        {
            screenShake.Shake(GameConstants.Shooting.ExplosionShakeSeconds, GameConstants.Shooting.ExplosionShakeMagnitude);
        }

        private void RecordEncounter(float parSeconds)
        {
            DifficultyTier previous = Difficulty.Tier;
            bool changed = Difficulty.RecordEncounter(tracker.Snapshot(GameConstants.Player.MaxHealth, parSeconds));
            if (changed) DifficultyTierChanged?.Invoke(previous, Difficulty.Tier);
        }

        private void BeginNextWaveIntro()
        {
            Waves.AdvanceToNextWave();
            bannerRemaining = GameConstants.Waves.BannerSeconds;
            Phase = LevelPhase.WaveBanner;
        }

        private void TickWaveBanner(float deltaTime)
        {
            if (deltaTime <= 0f) return;
            if (bannerRemaining >= GameConstants.Waves.BannerSeconds) GameFeedback.Play(SoundId.WaveStart);
            bannerRemaining -= deltaTime;
            if (bannerRemaining > 0f) return;

            bannerRemaining = 0f;
            Phase = LevelPhase.Waves;
            tracker.Reset();
            spawner.BeginWave(Waves.CurrentWave);
        }

        private void HandleEnemyKilled(Enemy enemy)
        {
            if (Phase != LevelPhase.Waves && Phase != LevelPhase.BossFight) return;

            score.AddPoints(Difficulty.ScalePoints(ScoreService.PointsFor(enemy.Type)));
            TryDropPickup(enemy.transform.position);
            if (Phase != LevelPhase.Waves) return;

            Waves.RecordEnemyKilled();
            if (!Waves.IsCurrentWaveCleared) return;

            RecordEncounter(CombatStats.ParForWave(Waves.CurrentWave));
            if (Waves.HasNextWave) BeginNextWaveIntro();
            else SpawnBoss();
        }

        private void SpawnBoss()
        {
            Phase = LevelPhase.BossIntro;
            var position = new Vector2(0f, arena.HalfExtents.y * GameConstants.Boss.SpawnHeightFraction);
            factory.EnemyProjectileSpeedMultiplier = Difficulty.Modifiers.ProjectileSpeed;
            Boss = factory.CreateBoss(Difficulty.Adjust(Level.Boss, IsFinalLevel), position, player != null ? player.transform : null, spawner);
            Boss.Defeated += HandleBossDefeated;
            WavesCleared?.Invoke();
        }

        private void HandleBossDefeated(Boss boss)
        {
            boss.Defeated -= HandleBossDefeated;
            Phase = LevelPhase.Cleared;
            score.AddPoints(Difficulty.ScalePoints(boss.Definition.Points));
            RecordEncounter(CombatStats.ParForBoss(boss.Definition));
            spawner.DismissAll();
            DestroyEnemyProjectiles();
            screenShake.Shake(GameConstants.Juice.ShakeSeconds * 2f, GameConstants.Juice.ShakeMagnitude * 2f);
            StartCoroutine(RaiseBossDefeatedAfterDelay());
        }

        private IEnumerator RaiseBossDefeatedAfterDelay()
        {
            yield return new WaitForSeconds(GameConstants.Boss.DefeatDelaySeconds);
            BossDefeated?.Invoke();
        }

        private void DestroyEnemyProjectiles()
        {
            foreach (EnemyProjectile projectile in levelRoot.GetComponentsInChildren<EnemyProjectile>())
            {
                Destroy(projectile.gameObject);
            }
        }

        private void TryDropPickup(Vector2 position)
        {
            float dropChance = GameConstants.Pickups.DropChance * Difficulty.Modifiers.DropChance;
            if (factory == null || UnityEngine.Random.value >= dropChance) return;

            bool heal = UnityEngine.Random.value < GameConstants.Pickups.HealChance;
            factory.CreatePickup(heal ? PickupType.Heal : PickupType.RapidFire, position);
        }

        private void HandlePlayerDamaged(int amount)
        {
            tracker.RecordDamage(amount);
            screenShake.Shake(GameConstants.Juice.ShakeSeconds, GameConstants.Juice.ShakeMagnitude);
            if (player != null) player.NotifyHit();
            if (PlayerHealth != null && !PlayerHealth.Model.IsDead) GameFeedback.Play(SoundId.PlayerHurt, RumblePresets.PlayerHurt);
            var blink = player != null ? player.GetComponent<BlinkEffect>() : null;
            if (blink != null) blink.Blink(GameConstants.Player.InvulnerabilitySeconds);
        }

        private void HandlePlayerDied()
        {
            if (Phase == LevelPhase.Cleared) return;

            Phase = LevelPhase.Failed;
            DifficultyTier previous = Difficulty.Tier;
            if (Difficulty.RecordDeath()) DifficultyTierChanged?.Invoke(previous, Difficulty.Tier);
            GameFeedback.Play(SoundId.PlayerDeath, RumblePresets.PlayerDeath);
            spawner.Clear();
            if (Boss != null) Boss.enabled = false;
            if (player != null)
            {
                var blink = player.GetComponent<BlinkEffect>();
                if (blink != null) blink.enabled = false;
                PopEffect.Play(player.gameObject, GameConstants.Juice.PopSeconds, GameConstants.Juice.PopScaleMultiplier);
            }
            PlayerDied?.Invoke();
        }
    }
}
