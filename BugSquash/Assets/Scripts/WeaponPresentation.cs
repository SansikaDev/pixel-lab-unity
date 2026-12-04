using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>How each weapon looks, sounds and feels. Stats live in <see cref="WeaponCatalog"/>.</summary>
    public static class WeaponPresentation
    {
        /// <summary>Projectile and HUD accent colour.</summary>
        public static Color ColorFor(WeaponType type)
        {
            switch (type)
            {
                case WeaponType.Refactor: return GamePalette.Orange500;
                case WeaponType.StackTrace: return GamePalette.Blue200;
                case WeaponType.UnitTest: return GamePalette.Green200;
                case WeaponType.Rollback: return GamePalette.Violet300;
                default: return GamePalette.Amber200;
            }
        }

        /// <summary>Firing sound.</summary>
        public static SoundId SoundFor(WeaponType type)
        {
            switch (type)
            {
                case WeaponType.Refactor: return SoundId.ShootSpread;
                case WeaponType.StackTrace: return SoundId.ShootBeam;
                case WeaponType.UnitTest: return SoundId.ShootSeeker;
                case WeaponType.Rollback: return SoundId.ShootLauncher;
                default: return SoundId.Shoot;
            }
        }

        /// <summary>Firing rumble.</summary>
        public static RumbleProfile RumbleFor(WeaponType type)
        {
            switch (type)
            {
                case WeaponType.Refactor: return RumblePresets.ShootSpread;
                case WeaponType.StackTrace: return RumblePresets.ShootBeam;
                case WeaponType.UnitTest: return RumblePresets.ShootSeeker;
                case WeaponType.Rollback: return RumblePresets.ShootLauncher;
                default: return RumblePresets.Shoot;
            }
        }
    }
}
