using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Builds the five boss characters out of runtime shapes, each with a distinct silhouette
    /// and animation gimmick. Coordinates are in character units (1 = boss size).
    /// </summary>
    public static class BossVisuals
    {
        private const float OrbitDegreesPerSecond = 70f;
        private const int OrbitTickets = 6;
        private const float OrbitRadius = 0.72f;
        private const int NoodleCount = 5;

        /// <summary>Builds the boss matching <paramref name="appearance"/>.</summary>
        public static CharacterRig Build(GameObject root, BossAppearance appearance, int sortingBase)
        {
            var rig = new RigBuilder(root, sortingBase);
            switch (appearance)
            {
                case BossAppearance.ScopeCreep: return BuildScopeCreep(rig, root);
                case BossAppearance.SpaghettiArchitect: return BuildSpaghettiArchitect(rig, root);
                case BossAppearance.NullPointer: return BuildNullPointer(rig, root);
                case BossAppearance.FlakyTest: return BuildFlakyTest(rig, root);
                default: return BuildMergeConflict(rig, root);
            }
        }

        /// <summary>Main color of a boss, used for portraits and UI accents.</summary>
        public static Color ColorFor(BossAppearance appearance)
        {
            switch (appearance)
            {
                case BossAppearance.ScopeCreep: return GamePalette.Orange500;
                case BossAppearance.SpaghettiArchitect: return GamePalette.Violet600;
                case BossAppearance.NullPointer: return GamePalette.Ink600;
                case BossAppearance.FlakyTest: return GamePalette.Green600;
                default: return GamePalette.Blue400;
            }
        }

        private static CharacterRig BuildScopeCreep(RigBuilder rig, GameObject root)
        {
            CharacterVisuals.AddBugLegs(rig, root.transform, GamePalette.Amber600, legsPerSide: 4);
            SpriteRenderer body = rig.Part(rig.Body, "Body", SpriteFactory.Circle, GamePalette.Orange500, Vector2.zero, Vector2.one, RigBuilder.BodyOrder);
            AngryFace(rig, eyeSpacing: 0.2f, eyeSize: 0.26f);

            var orbit = new GameObject("Backlog").transform;
            orbit.SetParent(root.transform, false);
            for (int i = 0; i < OrbitTickets; i++)
            {
                float angle = i * Mathf.PI * 2f / OrbitTickets;
                var position = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * OrbitRadius;
                rig.Part(orbit, "Ticket", SpriteFactory.Square, GamePalette.Amber200, position, new Vector2(0.16f, 0.2f), RigBuilder.TopOrder);
            }

            CharacterRig result = rig.Finish(body);
            result.Animator.SetSpinner(orbit, OrbitDegreesPerSecond);
            result.Animator.SetMotionStyle(0.9f, 1.15f);
            return result;
        }

        private static CharacterRig BuildSpaghettiArchitect(RigBuilder rig, GameObject root)
        {
            for (int i = 0; i < NoodleCount; i++)
            {
                float x = Mathf.Lerp(-0.36f, 0.36f, i / (float)(NoodleCount - 1));
                rig.Limb(rig.Body, new Vector2(x, 0.42f), 180f - (i - NoodleCount / 2) * 12f, new Vector2(0.06f, 0.42f), GamePalette.Amber200);
            }
            rig.Limb(root.transform, new Vector2(-0.22f, -0.4f), 0f, new Vector2(0.14f, 0.2f), GamePalette.Ink600);
            rig.Limb(root.transform, new Vector2(0.22f, -0.4f), 0f, new Vector2(0.14f, 0.2f), GamePalette.Ink600);

            SpriteRenderer body = rig.Part(rig.Body, "Body", SpriteFactory.Square, GamePalette.Violet600, Vector2.zero, new Vector2(0.9f, 0.9f), RigBuilder.BodyOrder);
            rig.Part(rig.Body, "Glasses", SpriteFactory.Square, GamePalette.Ink900, new Vector2(0f, 0.14f), new Vector2(0.62f, 0.05f), RigBuilder.PupilOrder + 1);
            rig.Part(rig.Body, "Tie", SpriteFactory.Square, GamePalette.Violet300, new Vector2(0f, -0.22f), new Vector2(0.1f, 0.3f), RigBuilder.DetailOrder);
            AngryFace(rig, eyeSpacing: 0.18f, eyeSize: 0.24f);
            CharacterRig result = rig.Finish(body);
            result.Animator.SetMotionStyle(0.85f, 1.35f);
            return result;
        }

        private static CharacterRig BuildNullPointer(RigBuilder rig, GameObject root)
        {
            rig.Part(rig.Body, "Outline", SpriteFactory.Circle, GamePalette.Red500, Vector2.zero, new Vector2(1.08f, 1.08f), RigBuilder.BodyOrder - 1);
            SpriteRenderer body = rig.Part(rig.Body, "Body", SpriteFactory.Circle, GamePalette.Ink600, Vector2.zero, Vector2.one, RigBuilder.BodyOrder);
            rig.Part(rig.Body, "Pointer", SpriteFactory.Square, GamePalette.Red500, new Vector2(0f, 0.55f), new Vector2(0.24f, 0.24f), RigBuilder.DetailOrder, 45f);
            rig.Eye(new Vector2(0f, 0.08f), 0.46f, GamePalette.Red500);
            rig.Part(rig.Body, "Brow", SpriteFactory.Square, GamePalette.Ink900, new Vector2(0f, 0.34f), new Vector2(0.5f, 0.07f), RigBuilder.TopOrder);
            rig.Limb(root.transform, new Vector2(-0.2f, -0.42f), 0f, new Vector2(0.08f, 0.24f), GamePalette.Red700);
            rig.Limb(root.transform, new Vector2(0.2f, -0.42f), 0f, new Vector2(0.08f, 0.24f), GamePalette.Red700);

            CharacterRig result = rig.Finish(body);
            result.Animator.SetJitter(true);
            result.Animator.SetMotionStyle(1.2f, 1.1f);
            return result;
        }

        private static CharacterRig BuildFlakyTest(RigBuilder rig, GameObject root)
        {
            rig.Limb(root.transform, new Vector2(-0.24f, -0.42f), 0f, new Vector2(0.12f, 0.22f), GamePalette.Ink600);
            rig.Limb(root.transform, new Vector2(0.24f, -0.42f), 0f, new Vector2(0.12f, 0.22f), GamePalette.Ink600);

            SpriteRenderer body = rig.Part(rig.Body, "Body", SpriteFactory.Square, GamePalette.Green600, Vector2.zero, new Vector2(0.92f, 0.92f), RigBuilder.BodyOrder);
            rig.Part(rig.Body, "CheckShort", SpriteFactory.Square, Color.white, new Vector2(-0.1f, -0.22f), new Vector2(0.07f, 0.18f), RigBuilder.DetailOrder, 40f);
            rig.Part(rig.Body, "CheckLong", SpriteFactory.Square, Color.white, new Vector2(0.06f, -0.17f), new Vector2(0.07f, 0.32f), RigBuilder.DetailOrder, -35f);
            AngryFace(rig, eyeSpacing: 0.2f, eyeSize: 0.26f);

            CharacterRig result = rig.Finish(body);
            result.Animator.SetFlicker(body, GamePalette.Green600, GamePalette.Red500);
            result.Animator.SetMotionStyle(1.1f, 1f);
            return result;
        }

        private static CharacterRig BuildMergeConflict(RigBuilder rig, GameObject root)
        {
            CharacterVisuals.AddBugLegs(rig, root.transform, GamePalette.Ink600, legsPerSide: 3);
            SpriteRenderer left = rig.Part(rig.Body, "Ours", SpriteFactory.Square, GamePalette.Blue400, new Vector2(-0.24f, 0f), new Vector2(0.48f, 0.94f), RigBuilder.BodyOrder);
            rig.Part(rig.Body, "Theirs", SpriteFactory.Square, GamePalette.Red500, new Vector2(0.24f, 0f), new Vector2(0.48f, 0.94f), RigBuilder.BodyOrder);
            rig.Part(rig.Body, "Seam", SpriteFactory.Square, GamePalette.Amber400, Vector2.zero, new Vector2(0.06f, 0.94f), RigBuilder.DetailOrder);
            AngryFace(rig, eyeSpacing: 0.24f, eyeSize: 0.26f);

            CharacterRig result = rig.Finish(left);
            result.Animator.SetJitter(true);
            result.Animator.SetMotionStyle(1f, 1.25f);
            return result;
        }

        private static void AngryFace(RigBuilder rig, float eyeSpacing, float eyeSize)
        {
            const float eyeHeight = 0.1f;
            const float browRise = 0.2f;
            const float browTilt = 18f;
            var browSize = new Vector2(eyeSize * 1.1f, 0.06f);

            rig.Eye(new Vector2(-eyeSpacing, eyeHeight), eyeSize, GamePalette.Ink900);
            rig.Eye(new Vector2(eyeSpacing, eyeHeight), eyeSize, GamePalette.Ink900);
            rig.Part(rig.Body, "BrowLeft", SpriteFactory.Square, GamePalette.Ink900, new Vector2(-eyeSpacing, eyeHeight + browRise), browSize, RigBuilder.TopOrder, -browTilt);
            rig.Part(rig.Body, "BrowRight", SpriteFactory.Square, GamePalette.Ink900, new Vector2(eyeSpacing, eyeHeight + browRise), browSize, RigBuilder.TopOrder, browTilt);
        }
    }
}
