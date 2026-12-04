using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Code-driven character animation: lean, hop, breath, bob, squash-and-stretch, waving limbs,
    /// plus optional spinning orbiters, glitch jitter and two-color flicker.
    /// Walk vs idle blends from how fast the object actually moves; hits and shots can punch the scale.
    /// </summary>
    public sealed class CharacterAnimator : MonoBehaviour
    {
        private Transform body;
        private Vector3 bodyBasePosition;
        private Vector3 bodyBaseScale;
        private Quaternion bodyBaseRotation;
        private Transform[] limbs = new Transform[0];
        private float[] limbBaseAngles = new float[0];
        private Transform spinner;
        private Vector3 spinnerBaseScale = Vector3.one;
        private float spinDegreesPerSecond;
        private bool jitter;
        private SpriteRenderer flickerRenderer;
        private Color flickerColorA;
        private Color flickerColorB;
        private float flickerBlend;
        private Vector3 lastPosition;
        private float phase;
        private float breathPhase;
        private float moveBlend;
        private float lean;
        private Vector2 jitterOffset;
        private float cycleMultiplier = 1f;
        private float swingMultiplier = 1f;
        private float recoil;
        private float recoilDuration;
        private float recoilStrength;

        /// <summary>Sets the body to bob/squash and the limbs to swing. Call once after building the rig.</summary>
        public void Initialize(Transform bodyTransform, Transform[] limbTransforms)
        {
            body = bodyTransform;
            bodyBasePosition = body.localPosition;
            bodyBaseScale = body.localScale;
            bodyBaseRotation = body.localRotation;
            limbs = limbTransforms ?? new Transform[0];
            limbBaseAngles = new float[limbs.Length];
            for (int i = 0; i < limbs.Length; i++) limbBaseAngles[i] = limbs[i].localEulerAngles.z;
            lastPosition = transform.position;
            phase = Random.value * Mathf.PI * 2f;
            breathPhase = Random.value * Mathf.PI * 2f;
        }

        /// <summary>Scales walk/idle timing (e.g. fast bugs hurry, tanks lumber).</summary>
        public void SetMotionStyle(float cycleScale, float swingScale)
        {
            cycleMultiplier = Mathf.Max(0.1f, cycleScale);
            swingMultiplier = Mathf.Max(0.1f, swingScale);
        }

        /// <summary>Continuously rotates <paramref name="target"/> (e.g. orbiting backlog tickets).</summary>
        public void SetSpinner(Transform target, float degreesPerSecond)
        {
            spinner = target;
            spinDegreesPerSecond = degreesPerSecond;
            if (spinner != null) spinnerBaseScale = spinner.localScale;
        }

        /// <summary>Enables a small random "glitch" offset on the body.</summary>
        public void SetJitter(bool enabled)
        {
            jitter = enabled;
            if (!enabled) jitterOffset = Vector2.zero;
        }

        /// <summary>Alternates a renderer between two colors (alpha is preserved). Pass null to clear.</summary>
        public void SetFlicker(SpriteRenderer target, Color colorA, Color colorB)
        {
            flickerRenderer = target;
            flickerColorA = colorA;
            flickerColorB = colorB;
            flickerBlend = 0f;
        }

        /// <summary>Brief squash punch when the character takes a hit.</summary>
        public void TriggerHit()
        {
            StartRecoil(GameConstants.Animation.HitRecoilAmount, GameConstants.Animation.HitRecoilSeconds);
        }

        /// <summary>Tiny kick when the hero fires.</summary>
        public void TriggerShoot()
        {
            StartRecoil(GameConstants.Animation.ShootRecoilAmount, GameConstants.Animation.ShootRecoilSeconds);
        }

        private void StartRecoil(float strength, float duration)
        {
            if (strength <= recoil && recoil > 0f) return;
            recoil = 1f;
            recoilStrength = strength;
            recoilDuration = Mathf.Max(0.01f, duration);
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f || body == null) return;

            Vector2 velocity = MeasureVelocity(deltaTime);
            float speed = velocity.magnitude;
            float targetMove = speed > GameConstants.Animation.MovingSpeedThreshold ? 1f : 0f;
            moveBlend = Mathf.MoveTowards(moveBlend, targetMove, GameConstants.Animation.MoveBlendSpeed * deltaTime);

            float cycle = Mathf.Lerp(GameConstants.Animation.IdleCycleSpeed, GameConstants.Animation.WalkCycleSpeed, moveBlend);
            phase += deltaTime * cycle * cycleMultiplier;
            breathPhase += deltaTime * GameConstants.Animation.BreathSpeed;
            UpdateRecoil(deltaTime);

            float walkIntensity = Mathf.Lerp(GameConstants.Animation.IdleSquashFactor, 1f, moveBlend);
            AnimateLean(velocity, deltaTime);
            AnimateBody(walkIntensity, velocity);
            AnimateLimbs(Mathf.Lerp(GameConstants.Animation.IdleLimbFactor, 1f, moveBlend));
            AnimateSpinner(deltaTime);
            if (flickerRenderer != null) ApplyFlicker(deltaTime);
        }

        private Vector2 MeasureVelocity(float deltaTime)
        {
            Vector3 position = transform.position;
            Vector2 velocity = (position - lastPosition) / deltaTime;
            lastPosition = position;
            return velocity;
        }

        private void UpdateRecoil(float deltaTime)
        {
            if (recoil <= 0f) return;
            recoil = Mathf.Max(0f, recoil - deltaTime / recoilDuration);
        }

        private void AnimateLean(Vector2 velocity, float deltaTime)
        {
            float targetLean = 0f;
            if (moveBlend > 0.05f && velocity.sqrMagnitude > Mathf.Epsilon)
            {
                targetLean = -Mathf.Sign(velocity.x) * GameConstants.Animation.LeanDegrees * moveBlend;
                if (Mathf.Abs(velocity.x) < 0.05f) targetLean = 0f;
            }
            lean = Mathf.Lerp(lean, targetLean, 1f - Mathf.Exp(-GameConstants.Animation.LeanBlendSpeed * deltaTime));
            body.localRotation = bodyBaseRotation * Quaternion.Euler(0f, 0f, lean);
        }

        private void AnimateBody(float intensity, Vector2 velocity)
        {
            float bobWave = Mathf.Abs(Mathf.Sin(phase));
            float bob = bobWave * GameConstants.Animation.BobAmount * intensity;
            float hop = moveBlend * Mathf.Max(0f, Mathf.Sin(phase)) * GameConstants.Animation.HopAmount;
            float squash = Mathf.Sin(phase * 2f) * GameConstants.Animation.SquashAmount * intensity;
            float breath = (1f - moveBlend) * Mathf.Sin(breathPhase) * GameConstants.Animation.BreathAmount;
            float punch = recoil * recoil * recoilStrength;

            if (jitter)
            {
                Vector2 target = Random.insideUnitCircle * GameConstants.Animation.JitterAmount;
                jitterOffset = Vector2.Lerp(jitterOffset, target, 1f - Mathf.Exp(-GameConstants.Animation.JitterSmooth * Time.deltaTime));
            }
            else jitterOffset = Vector2.zero;

            float forwardNudge = moveBlend * 0.02f;
            Vector2 facing = velocity.sqrMagnitude > Mathf.Epsilon ? velocity.normalized : Vector2.zero;

            body.localPosition = bodyBasePosition
                + new Vector3(0f, bob + hop, 0f)
                + (Vector3)jitterOffset
                + (Vector3)(facing * forwardNudge);
            body.localScale = new Vector3(
                bodyBaseScale.x * (1f + squash + breath + punch),
                bodyBaseScale.y * (1f - squash - punch * 0.6f + breath * 0.5f),
                bodyBaseScale.z);
        }

        private void AnimateLimbs(float intensity)
        {
            float swing = GameConstants.Animation.LegSwingDegrees * intensity * swingMultiplier;
            for (int i = 0; i < limbs.Length; i++)
            {
                if (limbs[i] == null) continue;
                float wave = i * GameConstants.Animation.LimbWaveSpread;
                float alternate = (i % 2 == 0 ? 0f : Mathf.PI) + wave;
                float angle = limbBaseAngles[i] + Mathf.Sin(phase + alternate) * swing;
                limbs[i].localRotation = Quaternion.Euler(0f, 0f, angle);
            }
        }

        private void AnimateSpinner(float deltaTime)
        {
            if (spinner == null) return;
            spinner.Rotate(0f, 0f, spinDegreesPerSecond * deltaTime);
            float pulse = 1f + Mathf.Sin(phase) * GameConstants.Animation.SpinnerPulseAmount;
            spinner.localScale = spinnerBaseScale * pulse;
        }

        private void ApplyFlicker(float deltaTime)
        {
            float target = Mathf.Repeat(Time.time * GameConstants.Animation.FlickerHz, 1f) < 0.5f ? 0f : 1f;
            flickerBlend = Mathf.MoveTowards(flickerBlend, target, GameConstants.Animation.FlickerBlendSpeed * deltaTime);
            Color color = Color.Lerp(flickerColorA, flickerColorB, flickerBlend);
            color.a = flickerRenderer.color.a;
            flickerRenderer.color = color;
        }
    }
}
