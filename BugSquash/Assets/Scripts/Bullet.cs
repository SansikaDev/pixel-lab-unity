using System.Collections.Generic;
using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// A player projectile driven by a <see cref="WeaponDefinition"/>: travels (optionally homing on the nearest bug),
    /// damages each <see cref="IHittable"/> it touches once, passes through up to <see cref="WeaponDefinition.Pierce"/>
    /// extra targets, and is spent on its last hit, on timeout or when leaving the arena, exploding if the weapon does.
    /// </summary>
    public sealed class Bullet : MonoBehaviour
    {
        private static readonly List<Collider2D> Overlaps = new List<Collider2D>();
        private static readonly ContactFilter2D TriggerFilter = new ContactFilter2D { useTriggers = true };

        private readonly HashSet<Collider2D> alreadyHit = new HashSet<Collider2D>();
        private WeaponDefinition weapon;
        private EntityFactory factory;
        private Arena arena;
        private Vector2 velocity;
        private float lifetimeRemaining;
        private int pierceRemaining;
        private Collider2D homingTarget;
        private float retargetTimer;
        private bool landed;
        private bool spent;

        /// <summary>Configures the bullet. Must be called right after AddComponent.</summary>
        public void Initialize(WeaponDefinition stats, Vector2 direction, Arena playArena, EntityFactory owner)
        {
            weapon = stats;
            factory = owner;
            arena = playArena;
            velocity = direction.normalized * stats.Speed;
            lifetimeRemaining = stats.Lifetime;
            pierceRemaining = stats.Pierce;
            FaceVelocity();
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            if (weapon.IsHoming) SteerTowardTarget(deltaTime);

            transform.position += (Vector3)(velocity * deltaTime);
            lifetimeRemaining -= deltaTime;

            bool outside = arena != null && !arena.Contains(transform.position);
            if (lifetimeRemaining <= 0f || outside) Spend();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (spent || !alreadyHit.Add(other)) return;

            var target = other.GetComponent<IHittable>();
            if (target == null || !target.IsAlive) return;

            target.TakeHit(weapon.Damage);
            ReportLanded();
            if (pierceRemaining > 0) pierceRemaining--;
            else Spend();
        }

        private void Spend()
        {
            if (spent) return;
            spent = true;
            if (weapon.IsExplosive) Explode();
            Destroy(gameObject);
        }

        private void Explode()
        {
            Vector2 center = transform.position;
            Physics2D.OverlapCircle(center, weapon.ExplosionRadius, TriggerFilter, Overlaps);
            foreach (Collider2D hit in Overlaps)
            {
                var target = hit.GetComponent<IHittable>();
                if (target == null || !target.IsAlive) continue;
                target.TakeHit(weapon.ExplosionDamage);
                ReportLanded();
            }
            factory?.CreateExplosion(center, weapon.ExplosionRadius, WeaponPresentation.ColorFor(weapon.Type));
        }

        private void SteerTowardTarget(float deltaTime)
        {
            retargetTimer -= deltaTime;
            if (retargetTimer <= 0f || homingTarget == null || !homingTarget.enabled)
            {
                homingTarget = FindNearestTarget();
                retargetTimer = GameConstants.Shooting.HomingRetargetSeconds;
            }
            if (homingTarget == null) return;

            Vector2 desired = ((Vector2)homingTarget.transform.position - (Vector2)transform.position).normalized;
            float maxRadians = weapon.HomingDegreesPerSecond * Mathf.Deg2Rad * deltaTime;
            Vector3 turned = Vector3.RotateTowards(velocity.normalized, desired, maxRadians, 0f);
            velocity = (Vector2)turned * weapon.Speed;
            FaceVelocity();
        }

        private Collider2D FindNearestTarget()
        {
            Vector2 origin = transform.position;
            Physics2D.OverlapCircle(origin, GameConstants.Shooting.HomingSearchRadius, TriggerFilter, Overlaps);

            Collider2D nearest = null;
            float nearestDistance = float.MaxValue;
            foreach (Collider2D candidate in Overlaps)
            {
                if (alreadyHit.Contains(candidate)) continue;
                var target = candidate.GetComponent<IHittable>();
                if (target == null || !target.IsAlive) continue;

                float distance = ((Vector2)candidate.transform.position - origin).sqrMagnitude;
                if (distance >= nearestDistance) continue;
                nearestDistance = distance;
                nearest = candidate;
            }
            return nearest;
        }

        private void ReportLanded()
        {
            if (landed) return;
            landed = true;
            factory?.ReportProjectileLanded();
        }

        private void FaceVelocity()
        {
            float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
