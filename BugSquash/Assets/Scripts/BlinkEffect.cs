using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Toggles the visibility of all child sprite renderers for a period of time.
    /// Used for player invulnerability and expiring pickups.
    /// </summary>
    public sealed class BlinkEffect : MonoBehaviour
    {
        private SpriteRenderer[] renderers;
        private float interval;
        private float remaining;
        private float elapsed;

        /// <summary>True while blinking.</summary>
        public bool IsBlinking => remaining > 0f;

        /// <summary>Caches renderers and sets the on/off interval. Call after all child renderers exist.</summary>
        public void Initialize(float blinkInterval)
        {
            interval = Mathf.Max(blinkInterval, Mathf.Epsilon);
            renderers = GetComponentsInChildren<SpriteRenderer>();
        }

        /// <summary>Blinks for the given number of seconds (restarts if already blinking).</summary>
        public void Blink(float seconds)
        {
            remaining = seconds;
            elapsed = 0f;
        }

        private void Update()
        {
            if (remaining <= 0f) return;

            remaining -= Time.deltaTime;
            elapsed += Time.deltaTime;

            bool visible = remaining <= 0f || Mathf.FloorToInt(elapsed / interval) % 2 == 0;
            SetVisible(visible);
        }

        private void SetVisible(bool visible)
        {
            if (renderers == null) return;
            foreach (SpriteRenderer spriteRenderer in renderers)
            {
                if (spriteRenderer != null) spriteRenderer.enabled = visible;
            }
        }
    }
}
