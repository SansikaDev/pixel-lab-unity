using System;
using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// A level boss: chases the player between attacks, asks its <see cref="BossAttackScheduler"/>
    /// when to attack, and delegates the attack itself to <see cref="BossAttackExecutor"/>.
    /// Stays dormant until <see cref="Activate"/> is called after its intro dialogue.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public sealed class Boss : MonoBehaviour, IHittable
    {
        private BossDefinition definition;
        private BossAttackScheduler scheduler;
        private BossAttackExecutor attacks;
        private HealthComponent health;
        private Transform target;
        private Arena arena;
        private Collider2D bodyCollider;
        private SpriteRenderer bodyRenderer;
        private CharacterAnimator animator;
        private Color baseColor;
        private float hitFlashRemaining;
        private bool active;

        /// <summary>Raised once when the boss is defeated.</summary>
        public event Action<Boss> Defeated;

        /// <summary>The boss's data.</summary>
        public BossDefinition Definition => definition;

        /// <summary>The boss's health model.</summary>
        public Health Health => health.Model;

        /// <summary>True while the boss is alive.</summary>
        public bool IsAlive { get; private set; }

        /// <summary>True once low health has made the boss attack faster.</summary>
        public bool IsEnraged => scheduler != null && scheduler.IsEnraged;

        /// <summary>Configures the boss. Must be called right after its components are added.</summary>
        public void Initialize(BossDefinition stats, Transform chaseTarget, Arena playArena, CharacterRig rig, BossAttackExecutor executor)
        {
            definition = stats;
            target = chaseTarget;
            arena = playArena;
            attacks = executor;
            scheduler = new BossAttackScheduler(stats);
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

        /// <summary>Starts the fight (movement, attacks and contact damage).</summary>
        public void Activate()
        {
            active = true;
            GameFeedback.Play(SoundId.BossRoar, RumblePresets.BossRoar, GameAudio.RoarPitchFor(definition.Appearance));
        }

        /// <summary>Applies bullet damage unless dormant or phased out.</summary>
        public void TakeHit(int damage)
        {
            if (IsAlive && active && !attacks.IsInvulnerable) health.TakeDamage(damage);
        }

        private void Update()
        {
            if (!IsAlive || !active) return;

            float deltaTime = Time.deltaTime;
            UpdateHitFlash(deltaTime);
            if (attacks.IsBusy) return;

            ChaseTarget(deltaTime);
            bool wasEnraged = scheduler.IsEnraged;
            bool attackDue = scheduler.Tick(deltaTime, health.Model.Fraction, out BossAttackType attack);
            if (!wasEnraged && scheduler.IsEnraged) AnnounceEnrage();
            if (attackDue) attacks.Execute(attack);
        }

        private void AnnounceEnrage()
        {
            GameFeedback.Play(SoundId.BossEnrage, RumblePresets.BossEnrage, GameAudio.RoarPitchFor(definition.Appearance));
        }

        private void ChaseTarget(float deltaTime)
        {
            if (target == null) return;
            Vector2 next = Vector2.MoveTowards(transform.position, target.position, definition.Speed * deltaTime);
            transform.position = arena.Clamp(next, definition.Size * 0.5f);
        }

        private void UpdateHitFlash(float deltaTime)
        {
            if (hitFlashRemaining <= 0f) return;
            hitFlashRemaining -= deltaTime;
            if (hitFlashRemaining <= 0f) bodyRenderer.color = baseColor;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!IsAlive || !active || attacks.IsInvulnerable || other.GetComponent<PlayerController>() == null) return;

            var playerHealth = other.GetComponent<HealthComponent>();
            if (playerHealth != null) playerHealth.TakeDamage(definition.ContactDamage);
        }

        private void HandleDamaged(int amount)
        {
            bodyRenderer.color = Color.white;
            hitFlashRemaining = GameConstants.Enemies.HitFlashSeconds;
            if (animator != null) animator.TriggerHit();
            if (!health.Model.IsDead) GameFeedback.Play(SoundId.BossHit, RumblePresets.BossHit);
        }

        private void HandleDied()
        {
            IsAlive = false;
            GameFeedback.Play(SoundId.BossDefeat, RumblePresets.BossDefeat);
            attacks.StopAll();
            if (bodyCollider != null) bodyCollider.enabled = false;
            bodyRenderer.color = baseColor;

            Defeated?.Invoke(this);
            PopEffect.Play(gameObject, GameConstants.Boss.PopSeconds, GameConstants.Boss.PopScaleMultiplier);
        }
    }
}
