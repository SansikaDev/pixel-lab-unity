using System;
using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Fires the selected weapon toward the aim direction while the fire input is held, respecting its fire rate,
    /// and switches weapons (Q / E, 1-5, mouse wheel, LB / RB). Supports a temporary rapid-fire buff granted by pickups.
    /// </summary>
    public sealed class PlayerShooting : MonoBehaviour
    {
        private PlayerController controller;
        private EntityFactory factory;
        private float cooldown;

        /// <summary>Raised when the selected weapon changes.</summary>
        public event Action<WeaponDefinition> WeaponChanged;

        /// <summary>Unlocked weapons and the current selection.</summary>
        public WeaponLoadout Loadout { get; private set; }

        /// <summary>The selected weapon.</summary>
        public WeaponDefinition CurrentWeapon => Loadout.Current;

        /// <summary>Seconds of rapid fire left (0 when inactive).</summary>
        public float RapidFireRemaining { get; private set; }

        /// <summary>True while the rapid-fire buff is active.</summary>
        public bool HasRapidFire => RapidFireRemaining > 0f;

        private float CurrentInterval =>
            CurrentWeapon.FireInterval * (HasRapidFire ? GameConstants.Shooting.RapidFireIntervalMultiplier : 1f);

        /// <summary>Injects dependencies. Must be called right after AddComponent.</summary>
        public void Initialize(PlayerController aimSource, EntityFactory bulletFactory, WeaponLoadout loadout)
        {
            controller = aimSource;
            factory = bulletFactory;
            Loadout = loadout ?? throw new ArgumentNullException(nameof(loadout));
        }

        /// <summary>Grants rapid fire for <paramref name="seconds"/>, never shortening an active buff.</summary>
        public void ActivateRapidFire(float seconds)
        {
            RapidFireRemaining = Mathf.Max(RapidFireRemaining, seconds);
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            cooldown -= deltaTime;
            if (RapidFireRemaining > 0f) RapidFireRemaining = Mathf.Max(0f, RapidFireRemaining - deltaTime);

            HandleWeaponSwitch();
            if (InputReader.FireHeld && cooldown <= 0f)
            {
                Fire();
                cooldown = CurrentInterval;
            }
        }

        private void HandleWeaponSwitch()
        {
            int slot = InputReader.WeaponSlotPressed;
            bool changed = slot >= 0 ? Loadout.Select(slot) : Loadout.Cycle(InputReader.WeaponCycle);
            if (!changed) return;

            cooldown = Mathf.Min(cooldown, 0f);
            GameFeedback.Play(SoundId.WeaponSwitch, RumblePresets.WeaponSwitch);
            WeaponChanged?.Invoke(CurrentWeapon);
        }

        private void Fire()
        {
            if (controller == null || factory == null) return;

            WeaponDefinition weapon = CurrentWeapon;
            Vector2 aim = controller.AimDirection;
            Vector2 muzzle = (Vector2)transform.position + aim * GameConstants.Shooting.MuzzleOffset;
            for (int i = 0; i < weapon.ProjectileCount; i++)
            {
                Vector2 direction = Quaternion.Euler(0f, 0f, weapon.AngleOffset(i)) * aim;
                factory.CreateBullet(muzzle, direction, weapon);
            }

            controller.NotifyShot();
            float pitch = HasRapidFire ? GameConstants.Audio.RapidFirePitch : 1f;
            GameFeedback.Play(WeaponPresentation.SoundFor(weapon.Type), WeaponPresentation.RumbleFor(weapon.Type), pitch);
        }
    }
}
