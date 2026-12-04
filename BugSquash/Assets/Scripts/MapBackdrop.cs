using System;
using System.Collections.Generic;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Builds the level-select map background. If sprites exist in
    /// <c>Assets/Resources/Backdrops/Forest</c> (e.g. the free "Pixel Art Forest" layers) they are stacked
    /// as parallax layers in name order (back to front); otherwise a procedural ground with trees and rocks is drawn.
    /// </summary>
    public static class MapBackdrop
    {
        /// <summary>Resources path searched for optional backdrop layer sprites.</summary>
        public const string ForestResourcePath = "Backdrops/Forest";

        private const float TreeTint = 0.35f;
        private const double TreeProbability = 0.6;
        private const float RockAspect = 0.7f;
        private const int AttemptsPerDecoration = 4;

        /// <summary>Builds the backdrop under <paramref name="parent"/>, keeping decorations away from <paramref name="keepClear"/>.</summary>
        /// <returns>The parallax layers created (empty for the procedural fallback).</returns>
        public static ParallaxLayer[] Build(Transform parent, IReadOnlyList<Vector2> keepClear)
        {
            Sprite[] layers = Resources.LoadAll<Sprite>(ForestResourcePath);
            if (layers != null && layers.Length > 0) return BuildSpriteLayers(parent, layers);

            BuildProceduralGround(parent, keepClear);
            return new ParallaxLayer[0];
        }

        private static ParallaxLayer[] BuildSpriteLayers(Transform parent, Sprite[] sprites)
        {
            Array.Sort(sprites, (a, b) => string.CompareOrdinal(a.name, b.name));
            var result = new ParallaxLayer[sprites.Length];
            float width = GameConstants.Map.GroundWidth;
            float height = GameConstants.Map.GroundHeight;

            for (int i = 0; i < sprites.Length; i++)
            {
                Vector2 spriteSize = sprites[i].bounds.size;
                float scale = Mathf.Max(width / spriteSize.x, height / spriteSize.y) * (1f + GameConstants.Map.ParallaxStrength);
                SpriteRenderer layer = Quad(parent, $"Backdrop_{sprites[i].name}", sprites[i], Color.white, Vector2.zero,
                    new Vector2(scale, scale), GameConstants.Sorting.MapBackdropLayers + i);

                result[i] = layer.gameObject.AddComponent<ParallaxLayer>();
                float depth = sprites.Length > 1 ? i / (float)(sprites.Length - 1) : 0f;
                result[i].Initialize(null, depth * GameConstants.Map.ParallaxStrength);
            }

            Color tint = GamePalette.Ink900;
            tint.a = GameConstants.Map.BackdropTintAlpha;
            Quad(parent, "BackdropTint", SpriteFactory.Square, tint, Vector2.zero, new Vector2(width * 2f, height * 2f),
                GameConstants.Sorting.MapBackdropTint);
            return result;
        }

        private static void BuildProceduralGround(Transform parent, IReadOnlyList<Vector2> keepClear)
        {
            float width = GameConstants.Map.GroundWidth;
            float height = GameConstants.Map.GroundHeight;
            Quad(parent, "Ground", SpriteFactory.Square, GamePalette.Ink800, Vector2.zero, new Vector2(width, height), GameConstants.Sorting.MapGround);

            var random = new System.Random(GameConstants.Map.DecorationSeed);
            Color tree = Color.Lerp(GamePalette.Ink700, GamePalette.Green600, TreeTint);
            Color rock = GamePalette.Ink600;
            int maxAttempts = GameConstants.Map.DecorationCount * AttemptsPerDecoration;

            for (int placed = 0, attempts = 0; placed < GameConstants.Map.DecorationCount && attempts < maxAttempts; attempts++)
            {
                var position = new Vector2(((float)random.NextDouble() - 0.5f) * width, ((float)random.NextDouble() - 0.5f) * height);
                if (IsNear(position, keepClear, GameConstants.Map.DecorationClearance)) continue;

                float size = Mathf.Lerp(GameConstants.Map.DecorationMinSize, GameConstants.Map.DecorationMaxSize, (float)random.NextDouble());
                bool isTree = random.NextDouble() < TreeProbability;
                Quad(parent, isTree ? "Tree" : "Rock", isTree ? SpriteFactory.Circle : SpriteFactory.Square, isTree ? tree : rock,
                    position, new Vector2(size, isTree ? size : size * RockAspect), GameConstants.Sorting.MapDecor);
                placed++;
            }
        }

        private static bool IsNear(Vector2 position, IReadOnlyList<Vector2> points, float distance)
        {
            float sqr = distance * distance;
            for (int i = 0; i < points.Count; i++)
            {
                if ((points[i] - position).sqrMagnitude < sqr) return true;
            }
            return false;
        }

        private static SpriteRenderer Quad(Transform parent, string name, Sprite sprite, Color color, Vector2 position, Vector2 scale, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = new Vector3(scale.x, scale.y, 1f);

            var spriteRenderer = go.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = color;
            spriteRenderer.sortingOrder = order;
            return spriteRenderer;
        }
    }
}
