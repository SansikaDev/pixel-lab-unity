using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Generates and caches all sprites and textures at runtime so the project needs no art assets.
    /// Every sprite is white and exactly one world unit wide; tint with SpriteRenderer.color and size with scale.
    /// </summary>
    public static class SpriteFactory
    {
        private const int SquareResolution = 32;
        private const int CircleResolution = 64;
        private const int BulletResolution = 16;
        private const float EdgeSoftnessPixels = 1.5f;
        private static readonly Vector2 CenterPivot = new Vector2(0.5f, 0.5f);

        private static Sprite square;
        private static Sprite circle;
        private static Sprite bullet;
        private static Texture2D white;

        /// <summary>A solid white 1x1-unit square.</summary>
        public static Sprite Square => square != null ? square : (square = CreateSquareSprite());

        /// <summary>A white anti-aliased circle, 1 unit in diameter.</summary>
        public static Sprite Circle => circle != null ? circle : (circle = CreateCircleSprite(CircleResolution, "Circle"));

        /// <summary>A small low-resolution circle used for bullets.</summary>
        public static Sprite Bullet => bullet != null ? bullet : (bullet = CreateCircleSprite(BulletResolution, "Bullet"));

        /// <summary>A white 1x1 texture for drawing UI rectangles and bars.</summary>
        public static Texture2D WhiteTexture => white != null ? white : (white = CreateSolidTexture(Color.white));

        /// <summary>Creates a new 1x1 texture filled with <paramref name="color"/>.</summary>
        public static Texture2D CreateSolidTexture(Color color)
        {
            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                name = "Solid",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Point
            };
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }

        private static Sprite CreateSquareSprite()
        {
            Texture2D texture = CreateTexture(SquareResolution, "Square");
            var pixels = new Color32[SquareResolution * SquareResolution];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255);
            texture.SetPixels32(pixels);
            texture.Apply();
            return ToSprite(texture);
        }

        private static Sprite CreateCircleSprite(int resolution, string name)
        {
            Texture2D texture = CreateTexture(resolution, name);
            var pixels = new Color32[resolution * resolution];
            float radius = resolution * 0.5f;

            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float dx = x + 0.5f - radius;
                    float dy = y + 0.5f - radius;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01((radius - distance) / EdgeSoftnessPixels);
                    pixels[y * resolution + x] = new Color32(255, 255, 255, (byte)(alpha * byte.MaxValue));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return ToSprite(texture);
        }

        private static Texture2D CreateTexture(int resolution, string name)
        {
            return new Texture2D(resolution, resolution, TextureFormat.RGBA32, false)
            {
                name = name,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
        }

        private static Sprite ToSprite(Texture2D texture)
        {
            var rect = new Rect(0f, 0f, texture.width, texture.height);
            Sprite sprite = Sprite.Create(texture, rect, CenterPivot, texture.width);
            sprite.name = texture.name;
            return sprite;
        }
    }
}
