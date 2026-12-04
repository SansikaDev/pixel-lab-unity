using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// A boss projectile: flies straight, damages the player on contact and expires
    /// after its lifetime or when it leaves the arena.
    /// </summary>
    public sealed class EnemyProjectile : MonoBehaviour
    {
        private Vector2 velocity;
        private float lifetimeRemaining;
        private int damage;
        private Arena arena;
        private bool consumed;

        /// <summary>Configures the projectile. Must be called right after AddComponent.</summary>
        public void Initialize(Vector2 direction, float speed, float lifetime, int hitDamage, Arena playArena)
        {
            velocity = direction.normalized * speed;
            lifetimeRemaining = lifetime;
            damage = hitDamage;
            arena = playArena;
        }

        private void Update()
        {
            transform.position += (Vector3)(velocity * Time.deltaTime);
            lifetimeRemaining -= Time.deltaTime;

            bool outside = arena != null && !arena.Contains(transform.position);
            if (lifetimeRemaining <= 0f || outside) Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (consumed || other.GetComponent<PlayerController>() == null) return;

            var playerHealth = other.GetComponent<HealthComponent>();
            if (playerHealth == null) return;

            consumed = true;
            playerHealth.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
