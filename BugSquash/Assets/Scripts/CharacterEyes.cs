using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Makes a character's eyes blink with an eased close/open, and its pupils smoothly look at a
    /// target or direction (with a tiny idle wander so the face never freezes).
    /// </summary>
    public sealed class CharacterEyes : MonoBehaviour
    {
        private Transform[] eyes = new Transform[0];
        private Vector3[] eyeBaseScales = new Vector3[0];
        private Transform[] pupils = new Transform[0];
        private Transform lookTarget;
        private Vector2 lookDirection = Vector2.down;
        private Vector2 pupilOffset;
        private float nextBlinkIn;
        private float blinkElapsed = -1f;
        private bool pendingDoubleBlink;
        private float wanderPhase;

        /// <summary>Registers eye and pupil transforms (pupils should be children of eyes).</summary>
        public void Initialize(Transform[] eyeTransforms, Transform[] pupilTransforms)
        {
            eyes = eyeTransforms ?? new Transform[0];
            pupils = pupilTransforms ?? new Transform[0];
            eyeBaseScales = new Vector3[eyes.Length];
            for (int i = 0; i < eyes.Length; i++) eyeBaseScales[i] = eyes[i].localScale;
            wanderPhase = Random.value * Mathf.PI * 2f;
            ScheduleNextBlink();
        }

        /// <summary>Pupils follow this transform (overrides <see cref="SetLookDirection"/>).</summary>
        public void LookAt(Transform target)
        {
            lookTarget = target;
        }

        /// <summary>Pupils point in this world direction when no target is set.</summary>
        public void SetLookDirection(Vector2 direction)
        {
            if (direction.sqrMagnitude > Mathf.Epsilon) lookDirection = direction.normalized;
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f) return;

            UpdateBlink(deltaTime);
            UpdatePupils(deltaTime);
        }

        private void UpdateBlink(float deltaTime)
        {
            if (blinkElapsed >= 0f)
            {
                blinkElapsed += deltaTime;
                float duration = GameConstants.Animation.BlinkDurationSeconds;
                float progress = Mathf.Clamp01(blinkElapsed / duration);
                ApplyBlinkScale(BlinkCurve(progress));

                if (progress < 1f) return;

                blinkElapsed = -1f;
                ApplyBlinkScale(0f);
                if (pendingDoubleBlink)
                {
                    pendingDoubleBlink = false;
                    blinkElapsed = 0f;
                    return;
                }

                ScheduleNextBlink();
                return;
            }

            nextBlinkIn -= deltaTime;
            if (nextBlinkIn > 0f) return;

            blinkElapsed = 0f;
            pendingDoubleBlink = Random.value < GameConstants.Animation.DoubleBlinkChance;
        }

        /// <summary>0 = open, 1 = fully closed. Closes quickly, opens a little slower.</summary>
        private static float BlinkCurve(float progress)
        {
            float closeEnd = GameConstants.Animation.BlinkCloseFraction;
            if (progress <= closeEnd) return progress / closeEnd;
            return 1f - (progress - closeEnd) / (1f - closeEnd);
        }

        private void ApplyBlinkScale(float closedAmount)
        {
            float closedScale = Mathf.Lerp(1f, GameConstants.Animation.ClosedEyeScale, closedAmount);
            for (int i = 0; i < eyes.Length; i++)
            {
                if (eyes[i] == null) continue;
                Vector3 scale = eyeBaseScales[i];
                scale.y *= closedScale;
                eyes[i].localScale = scale;
            }
        }

        private void UpdatePupils(float deltaTime)
        {
            Vector2 direction = lookDirection;
            if (lookTarget != null)
            {
                Vector2 toTarget = lookTarget.position - transform.position;
                if (toTarget.sqrMagnitude > Mathf.Epsilon) direction = toTarget.normalized;
            }

            wanderPhase += deltaTime * GameConstants.Animation.PupilWanderSpeed;
            Vector2 wander = new Vector2(Mathf.Sin(wanderPhase), Mathf.Cos(wanderPhase * 0.7f))
                * GameConstants.Animation.PupilWanderAmount;
            Vector2 targetOffset = direction * GameConstants.Animation.PupilMaxOffset + wander;

            pupilOffset = Vector2.Lerp(pupilOffset, targetOffset, 1f - Mathf.Exp(-GameConstants.Animation.PupilSmoothSpeed * deltaTime));
            Vector3 offset = pupilOffset;
            foreach (Transform pupil in pupils)
            {
                if (pupil != null) pupil.localPosition = offset;
            }
        }

        private void ScheduleNextBlink()
        {
            nextBlinkIn = Random.Range(GameConstants.Animation.BlinkMinSeconds, GameConstants.Animation.BlinkMaxSeconds);
        }
    }
}
