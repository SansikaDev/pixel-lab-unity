using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Moves the hero with keyboard or left-stick input, keeps it inside the arena, and points the
    /// blaster and the hero's eyes toward the mouse or along the right stick.
    /// </summary>
    public sealed class PlayerController : MonoBehaviour
    {
        /// <summary>The blaster's "forward" is +Y, while Atan2 measures from +X.</summary>
        private const float SpriteForwardOffsetDegrees = 90f;

        private Camera viewCamera;
        private Arena arena;
        private float radius;
        private Transform aimPivot;
        private CharacterEyes eyes;
        private CharacterAnimator animator;

        /// <summary>Normalized direction from the player to the mouse cursor.</summary>
        public Vector2 AimDirection { get; private set; } = Vector2.up;

        /// <summary>Injects dependencies. Must be called right after AddComponent.</summary>
        public void Initialize(Camera cameraForAiming, Arena playArena, float bodyRadius, CharacterRig rig)
        {
            viewCamera = cameraForAiming;
            arena = playArena;
            radius = bodyRadius;
            aimPivot = rig.AimPivot;
            eyes = rig.Eyes;
            animator = rig.Animator;
        }

        /// <summary>Plays the shoot-kick animation on the hero.</summary>
        public void NotifyShot()
        {
            if (animator != null) animator.TriggerShoot();
        }

        /// <summary>Plays the hit-recoil animation on the hero.</summary>
        public void NotifyHit()
        {
            if (animator != null) animator.TriggerHit();
        }

        private void Update()
        {
            Move(Time.deltaTime);
            Aim();
        }

        private void Move(float deltaTime)
        {
            Vector2 position = transform.position;
            position += InputReader.Move * (GameConstants.Player.Speed * deltaTime);
            transform.position = arena != null ? arena.Clamp(position, radius) : position;
        }

        private void Aim()
        {
            Vector2 aim = InputReader.UsingGamepad ? GamepadAim() : MouseAim();
            if (aim.sqrMagnitude < Mathf.Epsilon) return;

            AimDirection = aim.normalized;
            if (eyes != null) eyes.SetLookDirection(AimDirection);
            if (aimPivot == null) return;

            float angle = Mathf.Atan2(AimDirection.y, AimDirection.x) * Mathf.Rad2Deg - SpriteForwardOffsetDegrees;
            aimPivot.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        /// <summary>Right stick aims; without it the hero aims where it walks, so left stick + trigger also works.</summary>
        private static Vector2 GamepadAim()
        {
            Vector2 stick = InputReader.AimStick;
            return stick.sqrMagnitude > Mathf.Epsilon ? stick : InputReader.Move;
        }

        private Vector2 MouseAim()
        {
            if (viewCamera == null) return Vector2.zero;

            Vector3 screen = InputReader.PointerScreenPosition;
            screen.z = transform.position.z - viewCamera.transform.position.z;
            return (Vector2)(viewCamera.ScreenToWorldPoint(screen) - transform.position);
        }
    }
}
