using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Particle-free death effect: scales the object up with an ease-out curve while
    /// fading its sprites, then destroys the object.
    /// </summary>
    public sealed class PopEffect : MonoBehaviour
    {
        private SpriteRenderer[] renderers;
        private Color[] startColors;
        private Vector3 startScale;
        private float duration;
        private float scaleMultiplier;
        private float elapsed;

        /// <summary>Adds a pop effect to <paramref name="target"/> that destroys it when finished.</summary>
        public static void Play(GameObject target, float seconds, float scaleMultiplier)
        {
            if (target == null || target.GetComponent<PopEffect>() != null) return;
            target.AddComponent<PopEffect>().Begin(seconds, scaleMultiplier);
        }

        private void Begin(float seconds, float multiplier)
        {
            duration = Mathf.Max(seconds, Mathf.Epsilon);
            scaleMultiplier = multiplier;
            startScale = transform.localScale;
            renderers = GetComponentsInChildren<SpriteRenderer>();
            startColors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].enabled = true;
                startColors[i] = renderers[i].color;
            }
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float easeOut = 1f - (1f - t) * (1f - t);

            transform.localScale = Vector3.LerpUnclamped(startScale, startScale * scaleMultiplier, easeOut);
            for (int i = 0; i < renderers.Length; i++)
            {
                Color color = startColors[i];
                color.a *= 1f - t;
                renderers[i].color = color;
            }

            if (t >= 1f) Destroy(gameObject);
        }
    }
}
