using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// The rectangular play field: draws the floor, grid and walls, and provides
    /// bounds queries used to keep entities inside.
    /// </summary>
    public sealed class Arena : MonoBehaviour
    {
        /// <summary>Half the inner width and height of the arena, in world units.</summary>
        public Vector2 HalfExtents { get; private set; }

        /// <summary>Creates all visual parts of the arena as children of this object.</summary>
        public void Build(float width, float height, float wallThickness)
        {
            HalfExtents = new Vector2(width * 0.5f, height * 0.5f);

            CreateQuad("Floor", Vector2.zero, new Vector2(width, height), GamePalette.Ink800, GameConstants.Sorting.Floor);
            BuildGrid(width, height);
            BuildWalls(width, height, wallThickness);
        }

        /// <summary>Clamps a position so a body of the given radius stays inside the walls.</summary>
        public Vector2 Clamp(Vector2 position, float radius)
        {
            float maxX = Mathf.Max(0f, HalfExtents.x - radius);
            float maxY = Mathf.Max(0f, HalfExtents.y - radius);
            return new Vector2(Mathf.Clamp(position.x, -maxX, maxX), Mathf.Clamp(position.y, -maxY, maxY));
        }

        /// <summary>True if the position lies inside the arena, optionally expanded by <paramref name="margin"/>.</summary>
        public bool Contains(Vector2 position, float margin = 0f)
        {
            return Mathf.Abs(position.x) <= HalfExtents.x + margin && Mathf.Abs(position.y) <= HalfExtents.y + margin;
        }

        /// <summary>Returns a random point along the inner edge of the arena, moved inward by <paramref name="inset"/>.</summary>
        public Vector2 RandomPointOnEdge(float inset)
        {
            float halfX = HalfExtents.x - inset;
            float halfY = HalfExtents.y - inset;
            float perimeter = 4f * (halfX + halfY);
            float t = Random.value * perimeter;

            if (t < 2f * halfX) return new Vector2(-halfX + t, halfY);
            t -= 2f * halfX;
            if (t < 2f * halfY) return new Vector2(halfX, halfY - t);
            t -= 2f * halfY;
            if (t < 2f * halfX) return new Vector2(halfX - t, -halfY);
            t -= 2f * halfX;
            return new Vector2(-halfX, -halfY + t);
        }

        private void BuildGrid(float width, float height)
        {
            float spacing = GameConstants.Arena.GridSpacing;
            float thickness = GameConstants.Arena.GridLineThickness;

            for (float x = -HalfExtents.x + spacing; x < HalfExtents.x; x += spacing)
            {
                CreateQuad("GridV", new Vector2(x, 0f), new Vector2(thickness, height), GamePalette.Ink700, GameConstants.Sorting.Grid);
            }
            for (float y = -HalfExtents.y + spacing; y < HalfExtents.y; y += spacing)
            {
                CreateQuad("GridH", new Vector2(0f, y), new Vector2(width, thickness), GamePalette.Ink700, GameConstants.Sorting.Grid);
            }
        }

        private void BuildWalls(float width, float height, float thickness)
        {
            float outerWidth = width + 2f * thickness;
            float offsetX = HalfExtents.x + thickness * 0.5f;
            float offsetY = HalfExtents.y + thickness * 0.5f;
            Color wallColor = GamePalette.Ink500;
            int order = GameConstants.Sorting.Walls;

            CreateQuad("WallTop", new Vector2(0f, offsetY), new Vector2(outerWidth, thickness), wallColor, order);
            CreateQuad("WallBottom", new Vector2(0f, -offsetY), new Vector2(outerWidth, thickness), wallColor, order);
            CreateQuad("WallLeft", new Vector2(-offsetX, 0f), new Vector2(thickness, height), wallColor, order);
            CreateQuad("WallRight", new Vector2(offsetX, 0f), new Vector2(thickness, height), wallColor, order);
        }

        private void CreateQuad(string objectName, Vector2 position, Vector2 size, Color color, int sortingOrder)
        {
            var quad = new GameObject(objectName);
            quad.transform.SetParent(transform, false);
            quad.transform.localPosition = position;
            quad.transform.localScale = new Vector3(size.x, size.y, 1f);

            var spriteRenderer = quad.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = SpriteFactory.Square;
            spriteRenderer.color = color;
            spriteRenderer.sortingOrder = sortingOrder;
        }
    }
}
