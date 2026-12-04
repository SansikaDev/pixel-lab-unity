using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Builds every gameplay entity in code (visuals, trigger collider, kinematic body and behaviours).
    /// All entities are parented under one level root so a restart can destroy them in one call.
    /// </summary>
    public sealed class EntityFactory
    {
        private const float HeroColliderSize = 0.9f;
        private const float SquareColliderSize = 1f;
        private const float CircleColliderRadius = 0.5f;
        private const float WarningRingAlpha = 0.35f;

        private readonly Transform root;
        private readonly Arena arena;

        /// <summary>Creates a factory that spawns into <paramref name="levelRoot"/>.</summary>
        public EntityFactory(Transform levelRoot, Arena playArena)
        {
            root = levelRoot;
            arena = playArena;
        }

        /// <summary>The level root all entities are parented to.</summary>
        public Transform Root => root;

        /// <summary>Scales boss projectile speed (set by adaptive difficulty).</summary>
        public float EnemyProjectileSpeedMultiplier { get; set; } = 1f;

        /// <summary>Raised for every player projectile created.</summary>
        public event System.Action ProjectileFired;

        /// <summary>Raised the first time each player projectile damages something.</summary>
        public event System.Action ProjectileLanded;

        /// <summary>Raised when an explosive projectile blows up.</summary>
        public event System.Action Exploded;

        /// <summary>Creates Dev, the hero, with movement, shooting, health and blink feedback.</summary>
        public PlayerController CreatePlayer(Camera viewCamera, WeaponLoadout loadout)
        {
            float size = GameConstants.Player.Size;
            GameObject player = CreateRoot("Player", Vector2.zero, size);
            CharacterRig rig = CharacterVisuals.BuildHero(player, GameConstants.Sorting.Player, withBlaster: true);
            AddTriggerBody(player, isCircle: false, HeroColliderSize);

            var health = player.AddComponent<HealthComponent>();
            health.Initialize(GameConstants.Player.MaxHealth, GameConstants.Player.InvulnerabilitySeconds);

            var controller = player.AddComponent<PlayerController>();
            controller.Initialize(viewCamera, arena, size * 0.5f, rig);

            player.AddComponent<PlayerShooting>().Initialize(controller, this, loadout);
            player.AddComponent<BlinkEffect>().Initialize(GameConstants.Player.BlinkInterval);
            return controller;
        }

        /// <summary>Creates a bug of the given definition at <paramref name="position"/>.</summary>
        public Enemy CreateEnemy(EnemyDefinition definition, float speedMultiplier, Vector2 position, Transform target)
        {
            GameObject bug = CreateRoot($"Bug_{definition.Type}", position, definition.Size);
            CharacterRig rig = CharacterVisuals.BuildBug(bug, definition.Type, GameConstants.Sorting.Enemies);
            AddTriggerBody(bug, isCircle: true, CircleColliderRadius);
            bug.AddComponent<HealthComponent>();

            var enemy = bug.AddComponent<Enemy>();
            enemy.Initialize(definition, speedMultiplier, target, arena, rig);
            return enemy;
        }

        /// <summary>Creates a dormant boss; call <see cref="Boss.Activate"/> to start the fight.</summary>
        public Boss CreateBoss(BossDefinition definition, Vector2 position, Transform target, EnemySpawner spawner)
        {
            GameObject bossObject = CreateRoot($"Boss_{definition.Appearance}", position, definition.Size);
            CharacterRig rig = BossVisuals.Build(bossObject, definition.Appearance, GameConstants.Sorting.Boss);
            Transform warningRing = CreateWarningRing(bossObject.transform);
            AddTriggerBody(bossObject, isCircle: true, CircleColliderRadius);
            bossObject.AddComponent<HealthComponent>();

            var executor = bossObject.AddComponent<BossAttackExecutor>();
            executor.Initialize(definition, target, arena, this, spawner, warningRing);

            var boss = bossObject.AddComponent<Boss>();
            boss.Initialize(definition, target, arena, rig, executor);
            return boss;
        }

        /// <summary>Creates a player projectile of <paramref name="weapon"/> travelling along <paramref name="direction"/>.</summary>
        public Bullet CreateBullet(Vector2 position, Vector2 direction, WeaponDefinition weapon)
        {
            GameObject bulletObject = CreateSpriteObject($"Bullet_{weapon.Type}", SpriteFactory.Bullet, WeaponPresentation.ColorFor(weapon.Type),
                GameConstants.Sorting.Bullets, position, weapon.Size);
            bulletObject.transform.localScale = new Vector3(weapon.Size * weapon.Stretch, weapon.Size, 1f);
            bool isBeam = weapon.Stretch > 1f;
            AddTriggerBody(bulletObject, isCircle: !isBeam, isBeam ? SquareColliderSize : CircleColliderRadius);

            var bullet = bulletObject.AddComponent<Bullet>();
            bullet.Initialize(weapon, direction, arena, this);
            ProjectileFired?.Invoke();
            return bullet;
        }

        /// <summary>Spawns the expanding blast ring of an explosive projectile.</summary>
        public void CreateExplosion(Vector2 position, float radius, Color color)
        {
            color.a = GameConstants.Shooting.ExplosionEffectAlpha;
            GameObject blast = CreateSpriteObject("Explosion", SpriteFactory.Circle, color, GameConstants.Sorting.Bullets, position, radius * 2f);
            PopEffect.Play(blast, GameConstants.Shooting.ExplosionEffectSeconds, GameConstants.Shooting.ExplosionEffectGrowth);
            GameFeedback.Play(SoundId.Explosion, RumblePresets.Explosion);
            Exploded?.Invoke();
        }

        /// <summary>Called by a <see cref="Bullet"/> the first time it damages something.</summary>
        public void ReportProjectileLanded() => ProjectileLanded?.Invoke();

        /// <summary>Creates a boss projectile travelling along <paramref name="direction"/>.</summary>
        public EnemyProjectile CreateEnemyProjectile(Vector2 position, Vector2 direction)
        {
            GameObject projectileObject = CreateSpriteObject("EnemyProjectile", SpriteFactory.Bullet, GamePalette.Red300,
                GameConstants.Sorting.EnemyProjectiles, position, GameConstants.EnemyProjectiles.Size);
            AddTriggerBody(projectileObject, isCircle: true, CircleColliderRadius);

            var projectile = projectileObject.AddComponent<EnemyProjectile>();
            projectile.Initialize(direction, GameConstants.EnemyProjectiles.Speed * EnemyProjectileSpeedMultiplier,
                GameConstants.EnemyProjectiles.Lifetime, GameConstants.EnemyProjectiles.Damage, arena);
            return projectile;
        }

        /// <summary>Creates a green feature pickup. Heal is a circle, rapid fire is a diamond.</summary>
        public Pickup CreatePickup(PickupType type, Vector2 position)
        {
            bool isHeal = type == PickupType.Heal;
            Sprite sprite = isHeal ? SpriteFactory.Circle : SpriteFactory.Square;
            Color color = isHeal ? GamePalette.Green400 : GamePalette.Green200;

            GameObject pickupObject = CreateSpriteObject($"Pickup_{type}", sprite, color,
                GameConstants.Sorting.Pickups, position, GameConstants.Pickups.Size);
            if (!isHeal) pickupObject.transform.rotation = Quaternion.Euler(0f, 0f, GameConstants.Pickups.DiamondRotation);
            AddTriggerBody(pickupObject, isCircle: isHeal, isHeal ? CircleColliderRadius : SquareColliderSize);

            pickupObject.AddComponent<BlinkEffect>().Initialize(GameConstants.Pickups.BlinkInterval);
            var pickup = pickupObject.AddComponent<Pickup>();
            pickup.Initialize(type, GameConstants.Pickups.LifetimeSeconds);
            return pickup;
        }

        private static Transform CreateWarningRing(Transform boss)
        {
            var ring = new GameObject("WarningRing");
            ring.transform.SetParent(boss, false);

            var spriteRenderer = ring.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = SpriteFactory.Circle;
            Color color = GamePalette.Red500;
            color.a = WarningRingAlpha;
            spriteRenderer.color = color;
            spriteRenderer.sortingOrder = GameConstants.Sorting.BossWarning;

            ring.SetActive(false);
            return ring.transform;
        }

        private GameObject CreateRoot(string objectName, Vector2 position, float size)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(root, false);
            go.transform.position = position;
            go.transform.localScale = new Vector3(size, size, 1f);
            return go;
        }

        private GameObject CreateSpriteObject(string objectName, Sprite sprite, Color color, int sortingOrder,
            Vector2 position, float size)
        {
            GameObject go = CreateRoot(objectName, position, size);
            var spriteRenderer = go.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = color;
            spriteRenderer.sortingOrder = sortingOrder;
            return go;
        }

        private static void AddTriggerBody(GameObject go, bool isCircle, float colliderSize)
        {
            if (isCircle)
            {
                var circle = go.AddComponent<CircleCollider2D>();
                circle.radius = colliderSize;
                circle.isTrigger = true;
            }
            else
            {
                var box = go.AddComponent<BoxCollider2D>();
                box.size = new Vector2(colliderSize, colliderSize);
                box.isTrigger = true;
            }

            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        }
    }
}
