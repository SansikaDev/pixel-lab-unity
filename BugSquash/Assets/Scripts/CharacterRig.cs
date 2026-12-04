using System.Collections.Generic;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Handles to the important parts of a procedurally built character.
    /// </summary>
    public sealed class CharacterRig
    {
        /// <summary>Container that bobs and squashes; holds the body sprites and face.</summary>
        public Transform Body { get; }

        /// <summary>Main body sprite (used for hit flashes and flicker).</summary>
        public SpriteRenderer BodyRenderer { get; }

        /// <summary>Optional pivot rotated toward the aim direction (hero blaster).</summary>
        public Transform AimPivot { get; internal set; }

        /// <summary>The character's animator component.</summary>
        public CharacterAnimator Animator { get; }

        /// <summary>The character's eye controller component.</summary>
        public CharacterEyes Eyes { get; }

        internal CharacterRig(Transform body, SpriteRenderer bodyRenderer, CharacterAnimator animator, CharacterEyes eyes)
        {
            Body = body;
            BodyRenderer = bodyRenderer;
            Animator = animator;
            Eyes = eyes;
        }
    }

    /// <summary>
    /// Helper that assembles character parts from runtime sprites. All coordinates are in
    /// character units: the root is scaled so that 1 unit equals the character's size.
    /// </summary>
    internal sealed class RigBuilder
    {
        public const int LimbOrder = -1;
        public const int BodyOrder = 0;
        public const int DetailOrder = 1;
        public const int EyeOrder = 2;
        public const int PupilOrder = 3;
        public const int TopOrder = 4;

        private const float PupilScale = 0.45f;

        private readonly GameObject root;
        private readonly int baseOrder;
        private readonly List<Transform> limbs = new List<Transform>();
        private readonly List<Transform> eyes = new List<Transform>();
        private readonly List<Transform> pupils = new List<Transform>();

        /// <summary>The bobbing body container.</summary>
        public Transform Body { get; }

        public RigBuilder(GameObject characterRoot, int sortingBase)
        {
            root = characterRoot;
            baseOrder = sortingBase;
            Body = new GameObject("Body").transform;
            Body.SetParent(root.transform, false);
        }

        /// <summary>Adds a sprite part under <paramref name="parent"/>.</summary>
        public SpriteRenderer Part(Transform parent, string name, Sprite sprite, Color color, Vector2 position, Vector2 scale,
            int orderOffset, float rotationDegrees = 0f)
        {
            var part = new GameObject(name);
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localRotation = Quaternion.Euler(0f, 0f, rotationDegrees);
            part.transform.localScale = new Vector3(scale.x, scale.y, 1f);

            var spriteRenderer = part.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = color;
            spriteRenderer.sortingOrder = baseOrder + orderOffset;
            return spriteRenderer;
        }

        /// <summary>Adds a swinging limb that pivots at <paramref name="anchor"/> and extends along its local -Y.</summary>
        public Transform Limb(Transform parent, Vector2 anchor, float angleDegrees, Vector2 size, Color color, int orderOffset = LimbOrder)
        {
            var pivot = new GameObject("Limb").transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = anchor;
            pivot.localRotation = Quaternion.Euler(0f, 0f, angleDegrees);
            Part(pivot, "LimbSprite", SpriteFactory.Square, color, new Vector2(0f, -size.y * 0.5f), size, orderOffset);
            limbs.Add(pivot);
            return pivot;
        }

        /// <summary>Adds an eye (white with a pupil) on the body.</summary>
        public void Eye(Vector2 position, float size, Color pupilColor)
        {
            SpriteRenderer white = Part(Body, "Eye", SpriteFactory.Circle, Color.white, position, new Vector2(size, size), EyeOrder);
            SpriteRenderer pupil = Part(white.transform, "Pupil", SpriteFactory.Circle, pupilColor, Vector2.zero,
                new Vector2(PupilScale, PupilScale), PupilOrder);
            eyes.Add(white.transform);
            pupils.Add(pupil.transform);
        }

        /// <summary>Adds the animation components and returns the finished rig.</summary>
        public CharacterRig Finish(SpriteRenderer bodyRenderer)
        {
            var animator = root.AddComponent<CharacterAnimator>();
            animator.Initialize(Body, limbs.ToArray());
            var eyeController = root.AddComponent<CharacterEyes>();
            eyeController.Initialize(eyes.ToArray(), pupils.ToArray());
            return new CharacterRig(Body, bodyRenderer, animator, eyeController);
        }
    }
}
