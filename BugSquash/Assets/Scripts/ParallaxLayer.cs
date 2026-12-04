using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Shifts a backdrop layer horizontally opposite to a followed transform, scaled by depth.
    /// </summary>
    public sealed class ParallaxLayer : MonoBehaviour
    {
        private Transform follow;
        private float factor;
        private Vector3 basePosition;

        /// <summary>Sets the transform to react to and the layer's parallax factor (0 = static).</summary>
        public void Initialize(Transform followTarget, float parallaxFactor)
        {
            follow = followTarget;
            factor = parallaxFactor;
            basePosition = transform.localPosition;
        }

        /// <summary>Changes the transform the layer reacts to.</summary>
        public void SetFollow(Transform followTarget)
        {
            follow = followTarget;
        }

        private void LateUpdate()
        {
            if (follow == null) return;
            transform.localPosition = basePosition + new Vector3(-follow.localPosition.x * factor, 0f, 0f);
        }
    }
}
