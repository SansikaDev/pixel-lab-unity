using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Builds the hero and the bug characters out of runtime shapes.
    /// Coordinates are in character units (1 = character size).
    /// </summary>
    public static class CharacterVisuals
    {
        private const float LimbShade = 0.55f;

        /// <summary>Builds Dev, the hero: a blue block with headphones, feet and an optional blaster.</summary>
        public static CharacterRig BuildHero(GameObject root, int sortingBase, bool withBlaster)
        {
            var rig = new RigBuilder(root, sortingBase);
            Color feet = GamePalette.Ink600;

            Color arms = Color.Lerp(GamePalette.Blue400, GamePalette.Ink600, 0.25f);
            rig.Limb(root.transform, new Vector2(-0.22f, -0.32f), 0f, new Vector2(0.22f, 0.22f), feet);
            rig.Limb(root.transform, new Vector2(0.22f, -0.32f), 0f, new Vector2(0.22f, 0.22f), feet);
            rig.Limb(rig.Body, new Vector2(-0.42f, -0.05f), 20f, new Vector2(0.12f, 0.28f), arms);
            rig.Limb(rig.Body, new Vector2(0.42f, -0.05f), -20f, new Vector2(0.12f, 0.28f), arms);

            SpriteRenderer body = rig.Part(rig.Body, "Torso", SpriteFactory.Square, GamePalette.Blue400,
                new Vector2(0f, 0.05f), new Vector2(0.9f, 0.9f), RigBuilder.BodyOrder);
            rig.Part(rig.Body, "Headband", SpriteFactory.Square, GamePalette.Blue600, new Vector2(0f, 0.46f), new Vector2(0.96f, 0.12f), RigBuilder.DetailOrder);
            rig.Part(rig.Body, "EarLeft", SpriteFactory.Square, GamePalette.Blue600, new Vector2(-0.47f, 0.2f), new Vector2(0.1f, 0.26f), RigBuilder.DetailOrder);
            rig.Part(rig.Body, "EarRight", SpriteFactory.Square, GamePalette.Blue600, new Vector2(0.47f, 0.2f), new Vector2(0.1f, 0.26f), RigBuilder.DetailOrder);
            rig.Eye(new Vector2(-0.18f, 0.16f), 0.28f, GamePalette.Ink900);
            rig.Eye(new Vector2(0.18f, 0.16f), 0.28f, GamePalette.Ink900);

            CharacterRig result = rig.Finish(body);
            if (withBlaster) result.AimPivot = BuildBlaster(rig, root.transform);
            return result;
        }

        /// <summary>Builds a bug: round body, six legs, antennae and eyes.</summary>
        public static CharacterRig BuildBug(GameObject root, EnemyType type, int sortingBase)
        {
            var rig = new RigBuilder(root, sortingBase);
            Color color = ColorFor(type);
            Color legColor = Color.Lerp(GamePalette.Ink900, color, LimbShade);

            AddBugLegs(rig, root.transform, legColor, legsPerSide: 3);
            rig.Limb(rig.Body, new Vector2(-0.14f, 0.38f), 205f, new Vector2(0.05f, 0.3f), legColor);
            rig.Limb(rig.Body, new Vector2(0.14f, 0.38f), 155f, new Vector2(0.05f, 0.3f), legColor);

            SpriteRenderer body = rig.Part(rig.Body, "Shell", SpriteFactory.Circle, color, Vector2.zero, Vector2.one, RigBuilder.BodyOrder);
            if (type == EnemyType.Tank)
            {
                rig.Part(rig.Body, "Plate", SpriteFactory.Square, GamePalette.Red500, new Vector2(0f, -0.18f), new Vector2(0.55f, 0.08f), RigBuilder.DetailOrder);
            }
            else if (type == EnemyType.Fast)
            {
                rig.Part(rig.Body, "Streak", SpriteFactory.Square, GamePalette.Red700, new Vector2(0f, -0.05f), new Vector2(0.7f, 0.08f), RigBuilder.DetailOrder);
            }
            rig.Eye(new Vector2(-0.17f, 0.12f), 0.3f, GamePalette.Ink900);
            rig.Eye(new Vector2(0.17f, 0.12f), 0.3f, GamePalette.Ink900);

            CharacterRig result = rig.Finish(body);
            ApplyBugMotion(result.Animator, type);
            return result;
        }

        private static void ApplyBugMotion(CharacterAnimator animator, EnemyType type)
        {
            switch (type)
            {
                case EnemyType.Fast:
                    animator.SetMotionStyle(GameConstants.Animation.FastCycleMultiplier, GameConstants.Animation.FastSwingMultiplier);
                    break;
                case EnemyType.Tank:
                    animator.SetMotionStyle(GameConstants.Animation.TankCycleMultiplier, GameConstants.Animation.TankSwingMultiplier);
                    break;
            }
        }

        /// <summary>Body color for each bug type.</summary>
        public static Color ColorFor(EnemyType type)
        {
            switch (type)
            {
                case EnemyType.Fast: return GamePalette.Red300;
                case EnemyType.Tank: return GamePalette.Red700;
                default: return GamePalette.Red500;
            }
        }

        /// <summary>Adds evenly spaced legs on both sides of a round body.</summary>
        internal static void AddBugLegs(RigBuilder rig, Transform parent, Color color, int legsPerSide)
        {
            const float top = 0.2f;
            const float spacing = 0.2f;
            const float sideX = 0.32f;
            const float sideAngle = 90f;
            var legSize = new Vector2(0.06f, 0.36f);

            for (int i = 0; i < legsPerSide; i++)
            {
                float y = top - i * spacing;
                rig.Limb(parent, new Vector2(-sideX, y), -sideAngle, legSize, color);
                rig.Limb(parent, new Vector2(sideX, y), sideAngle, legSize, color);
            }
        }

        private static Transform BuildBlaster(RigBuilder rig, Transform root)
        {
            var pivot = new GameObject("AimPivot").transform;
            pivot.SetParent(root, false);
            rig.Part(pivot, "Barrel", SpriteFactory.Square, GamePalette.Blue200,
                new Vector2(0f, GameConstants.Player.BarrelOffset),
                new Vector2(GameConstants.Player.BarrelWidth, GameConstants.Player.BarrelLength), RigBuilder.TopOrder);
            return pivot;
        }
    }
}
