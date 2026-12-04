using System;
using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// A bug that chases its target, damages the player on contact and pops when its health runs out.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public sealed class Enemy : MonoBehaviour, IHittable
    {
        private EnemyDefinition definition;
        private float speed;
        private Transform target;
        private Arena arena;
        private HealthComponent health;
        private Collider2D bodyCollider;
        private SpriteRenderer bodyRenderer;
        private CharacterAnimator animator;
        private Color baseColor;
        private float hitFlashRemaining;

        /// <summary>Raised once when the enemy is killed by damage (not when dismissed).</summary>
        public event Action<Enemy> Killed;

        /// <summary>The enemy's type.</summary>
        public EnemyType Type => definition.Type;

        /// <summary>False once the enemy has died (it may still be playing its pop effect).</summary>
        public bool IsAlive { get; private set; }

        /// <summary>Configures the enemy. Must be called right after the required components are added.</summary>
        public void Initialize(EnemyDefinition stats, float speedMultiplier, Transform chaseTarget, Arena playArena, CharacterRig rig)
        {
            definition = stats;
            speed = stats.Speed * speedMultiplier;
            target = chaseTarget;
            arena = playArena;
            bodyCollider = GetComponent<Collider2D>();
            bodyRenderer = rig.BodyRenderer;
            animator = rig.Animator;
            baseColor = bodyRenderer.color;
            rig.Eyes.LookAt(chaseTarget);

            health = GetComponent<HealthComponent>();
            health.Initialize(stats.MaxHealth, 0f);
            health.Model.Damaged += HandleDamaged;
            health.Model.Died += HandleDied;
            IsAlive = true;
        }

        /// <summary>Applies bullet damage.</summary>
        public void TakeHit(int damage)
        {
            if (IsAlive) health.TakeDamage(damage);
        }

        /// <summary>Removes the enemy with a pop, without counting it as a kill.</summary>
        public void Dismiss()
        {
            if (!IsAlive) return;
            BeginDeath();
        }

        private void Update()
        {
            if (!IsAlive) return;
            UpdateHitFlash(Time.deltaTime);
            ChaseTarget(Time.deltaTime);
        }

        private void ChaseTarget(float deltaTime)
        {
            if (target == null) return;

            Vector2 position = transform.position;
            Vector2 next = Vector2.MoveTowards(position, target.position, speed * deltaTime);
            transform.position = arena != null ? arena.Clamp(next, definition.Size * 0.5f) : next;
        }

        private void UpdateHitFlash(float deltaTime)
        {
            if (hitFlashRemaining <= 0f) return;
            hitFlashRemaining -= deltaTime;
            if (hitFlashRemaining <= 0f) bodyRenderer.color = baseColor;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!IsAlive || other.GetComponent<PlayerController>() == null) return;

            var playerHealth = other.GetComponent<HealthComponent>();
            if (playerHealth != null) playerHealth.TakeDamage(definition.ContactDamage);
        }

        private void HandleDamaged(int amount)
        {
            bodyRenderer.color = Color.white;
            hitFlashRemaining = GameConstants.Enemies.HitFlashSeconds;
            if (animator != null) animator.TriggerHit();
            if (!health.Model.IsDead) GameFeedback.Play(SoundId.EnemyHit, RumblePresets.EnemyHit);
        }

        private void HandleDied()
        {
            BeginDeath();
            if (Type == EnemyType.Tank) GameFeedback.Play(SoundId.TankDeath, RumblePresets.TankKill);
            else GameFeedback.Play(SoundId.EnemyDeath, RumblePresets.EnemyKill);
            Killed?.Invoke(this);
        }

        private void BeginDeath()
        {
            IsAlive = false;
            if (bodyCollider != null) bodyCollider.enabled = false;
            bodyRenderer.color = baseColor;
            PopEffect.Play(gameObject, GameConstants.Juice.PopSeconds, GameConstants.Juice.PopScaleMultiplier);
        }
    }
}
