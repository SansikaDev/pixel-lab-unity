using UnityEngine;

namespace BugSquash
{
    /// <summary>The effect a feature pickup grants.</summary>
    public enum PickupType
    {
        Heal,
        RapidFire
    }

    /// <summary>
    /// A "feature" dropped by bugs. Applies its effect when the player touches it and
    /// expires after a fixed lifetime, blinking shortly before it disappears.
    /// </summary>
    public sealed class Pickup : MonoBehaviour
    {
        private PickupType type;
        private float remaining;
        private BlinkEffect blink;
        private Vector3 baseScale;
        private bool warningShown;
        private bool collected;

        /// <summary>Configures the pickup. Must be called after the BlinkEffect component is added.</summary>
        public void Initialize(PickupType pickupType, float lifetimeSeconds)
        {
            type = pickupType;
            remaining = lifetimeSeconds;
            baseScale = transform.localScale;
            blink = GetComponent<BlinkEffect>();
        }

        private void Update()
        {
            remaining -= Time.deltaTime;
            Pulse();

            if (!warningShown && remaining <= GameConstants.Pickups.WarningSeconds)
            {
                warningShown = true;
                if (blink != null) blink.Blink(remaining);
            }

            if (remaining <= 0f) Destroy(gameObject);
        }

        private void Pulse()
        {
            float wave = Mathf.Sin(Time.time * GameConstants.Pickups.PulseSpeed);
            transform.localScale = baseScale * (1f + wave * GameConstants.Pickups.PulseAmount);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (collected) return;

            var player = other.GetComponent<PlayerController>();
            if (player == null) return;

            collected = true;
            Apply(player.gameObject);
            GameFeedback.Play(type == PickupType.Heal ? SoundId.PickupHeal : SoundId.PickupRapidFire, RumblePresets.Pickup);
            Destroy(gameObject);
        }

        private void Apply(GameObject player)
        {
            switch (type)
            {
                case PickupType.Heal:
                    var health = player.GetComponent<HealthComponent>();
                    if (health != null) health.Heal(GameConstants.Pickups.HealAmount);
                    break;
                case PickupType.RapidFire:
                    var shooting = player.GetComponent<PlayerShooting>();
                    if (shooting != null) shooting.ActivateRapidFire(GameConstants.Pickups.RapidFireSeconds);
                    break;
            }
        }
    }
}
