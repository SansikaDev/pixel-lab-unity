using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// MonoBehaviour adapter around the pure <see cref="Health"/> model.
    /// Advances the model's invulnerability timer with game time.
    /// </summary>
    public sealed class HealthComponent : MonoBehaviour
    {
        /// <summary>The underlying health model; subscribe to its events for damage/death reactions.</summary>
        public Health Model { get; private set; }

        /// <summary>Creates the health model. Must be called right after AddComponent.</summary>
        public void Initialize(int maxHealth, float invulnerabilitySeconds)
        {
            Model = new Health(maxHealth, invulnerabilitySeconds);
        }

        /// <summary>Applies damage through the model.</summary>
        /// <returns>True if damage was applied.</returns>
        public bool TakeDamage(int amount)
        {
            return Model != null && Model.TakeDamage(amount);
        }

        /// <summary>Heals through the model.</summary>
        /// <returns>The amount actually restored.</returns>
        public int Heal(int amount)
        {
            return Model != null ? Model.Heal(amount) : 0;
        }

        private void Update()
        {
            Model?.Tick(Time.deltaTime);
        }
    }
}
