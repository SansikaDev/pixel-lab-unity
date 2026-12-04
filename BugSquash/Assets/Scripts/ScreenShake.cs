using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Offsets the camera randomly for a short time, decaying linearly to zero.
    /// </summary>
    public sealed class ScreenShake : MonoBehaviour
    {
        private Vector3 restPosition;
        private float duration;
        private float remaining;
        private float magnitude;

        /// <summary>Sets the camera position that the shake oscillates around.</summary>
        public void SetRestPosition(Vector3 position)
        {
            restPosition = position;
            transform.localPosition = position;
        }

        /// <summary>Starts (or strengthens) a shake.</summary>
        /// <param name="seconds">How long the shake lasts.</param>
        /// <param name="strength">Maximum offset in world units.</param>
        public void Shake(float seconds, float strength)
        {
            bool active = remaining > 0f;
            magnitude = active ? Mathf.Max(magnitude, strength) : strength;
            duration = Mathf.Max(seconds, Mathf.Epsilon);
            remaining = duration;
        }

        /// <summary>Stops any shake and restores the rest position.</summary>
        public void Stop()
        {
            remaining = 0f;
            transform.localPosition = restPosition;
        }

        private void LateUpdate()
        {
            if (remaining <= 0f) return;

            remaining -= Time.deltaTime;
            if (remaining <= 0f)
            {
                Stop();
                return;
            }

            float falloff = remaining / duration;
            Vector2 offset = Random.insideUnitCircle * (magnitude * falloff);
            transform.localPosition = restPosition + new Vector3(offset.x, offset.y, 0f);
        }
    }
}
