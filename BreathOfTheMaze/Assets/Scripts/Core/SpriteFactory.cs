using System;
using System.Collections.Generic;
using UnityEngine;

// Procedural sprites in a moonlit Taisho-era anime style. Each sprite is drawn once and cached.
// Every sprite is 1 world unit wide so colliders sized Vector2.one still match the art.
public static class SpriteFactory
{
    const int Size = 64;

    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
    static readonly Color Clear = new Color(0f, 0f, 0f, 0f);
    static readonly Color Gold = new Color(0.86f, 0.68f, 0.3f);
    static readonly Color Ink = new Color(0.06f, 0.04f, 0.05f);

    public static Sprite White()
    {
        return Get("white", 1, (u, v) => Color.white);
    }

    // Dark engawa wooden planks.
    public static Sprite Floor()
    {
        return Get("floor", Size, (u, v) =>
        {
            float boards = v * 4f;
            int board = Mathf.FloorToInt(boards);
            float local = boards - board;
            float shade = 0.85f + Hash(board, 3f) * 0.3f;
            float grain = Mathf.Sin(u * 18f + board * 2.3f + Mathf.Sin(v * 40f) * 0.6f) * 0.035f;
            Color c = new Color(0.2f * shade + grain, 0.13f * shade + grain * 0.7f, 0.09f * shade + grain * 0.4f);
            float seam = Mathf.Repeat(u + Hash(board, 7f), 1f);
            if (local < 0.07f || seam < 0.03f)
                c *= 0.55f;
            c.a = 1f;
            return c;
        });
    }

    // Castle wall panel: dark wood frame, gold trim, indigo seigaiha waves.
    public static Sprite Wall()
    {
        return Get("wall", Size, (u, v) =>
        {
            float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
            if (edge < 0.07f)
                return new Color(0.09f, 0.06f, 0.05f);
            if (edge < 0.1f)
                return Opaque(Gold * 0.85f);

            Color c = new Color(0.1f, 0.1f, 0.2f);
            float gx = Mathf.Round(u * 3f) / 3f;
            float gy = Mathf.Floor(v * 3f) / 3f;
            float ring = Mathf.Repeat(Vector2.Distance(new Vector2(u, v), new Vector2(gx, gy)) * 18f, 1f);
            if (ring < 0.22f)
                c = Color.Lerp(c, new Color(0.26f, 0.32f, 0.55f), 0.6f);
            return c;
        });
    }

    // Sliding shoji door with paper tinted by its key color.
    public static Sprite Shoji(Color color)
    {
        return Get("shoji" + color, Size, (u, v) =>
        {
            float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
            Color frame = Opaque(color * 0.45f);
            if (edge < 0.08f)
                return frame;

            bool lattice = Mathf.Repeat(u * 3f, 1f) < 0.07f || Mathf.Repeat(v * 4f, 1f) < 0.07f;
            if (lattice)
                return Opaque(color * 0.6f);

            float fiber = (Hash(Mathf.Floor(u * 32f), Mathf.Floor(v * 32f)) - 0.5f) * 0.05f;
            Color paper = Color.Lerp(new Color(0.96f, 0.93f, 0.85f), color, 0.4f);
            return Opaque(paper + new Color(fiber, fiber, fiber));
        });
    }

    // Omamori charm with a gold cord and soft glow.
    public static Sprite Charm(Color color)
    {
        return Get("charm" + color, Size, (u, v) =>
        {
            float glow = Mathf.Pow(1f - Mathf.Clamp01(Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f)) / 0.5f), 2f);
            Color c = new Color(color.r, color.g, color.b, glow * 0.45f);

            float cord = Mathf.Abs(Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.8f)) - 0.07f) - 0.018f;
            c = Over(c, Gold, Fill(cord));

            float body = RoundBox(u, v, 0.5f, 0.42f, 0.2f, 0.28f, 0.07f);
            c = Over(c, Ink, Fill(body - 0.02f));
            c = Over(c, color, Fill(body));
            c = Over(c, Gold, Fill(Mathf.Abs(body + 0.045f) - 0.012f));
            c = Over(c, Gold, Fill(Mathf.Abs(u - 0.5f) + Mathf.Abs(v - 0.42f) - 0.08f));
            return c;
        });
    }

    // Wooden crate bound with a shimenawa rope and paper streamers.
    public static Sprite Crate()
    {
        return Get("crate", Size, (u, v) =>
        {
            float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
            Color dark = new Color(0.22f, 0.14f, 0.07f);
            if (edge < 0.09f)
                return dark;

            float grain = Mathf.Sin(v * 50f + Mathf.Sin(u * 9f) * 2f) * 0.04f;
            Color c = new Color(0.5f + grain, 0.33f + grain, 0.17f);
            if (Mathf.Abs(u - v) < 0.07f)
                c = new Color(0.3f, 0.19f, 0.09f);

            if (Mathf.Abs(v - 0.64f) < 0.06f)
            {
                bool twist = Mathf.Repeat((u + v) * 10f, 1f) < 0.35f;
                c = twist ? new Color(0.68f, 0.56f, 0.32f) : new Color(0.88f, 0.78f, 0.52f);
            }

            for (int i = 0; i < 2; i++)
            {
                float cx = i == 0 ? 0.33f : 0.67f;
                float zig = Mathf.Repeat(v * 10f, 1f) < 0.5f ? 0.025f : -0.025f;
                if (v > 0.36f && v < 0.58f && Mathf.Abs(u - cx - zig) < 0.045f)
                    c = new Color(0.97f, 0.96f, 0.92f);
            }

            c.a = 1f;
            return c;
        });
    }

    // Wisteria seal circle used as the pressure plate.
    public static Sprite Seal()
    {
        return Get("seal", Size, (u, v) =>
        {
            float x = u - 0.5f;
            float y = v - 0.5f;
            float r = Mathf.Sqrt(x * x + y * y);
            float angle = Mathf.Atan2(y, x);
            Color ink = new Color(0.85f, 0.75f, 1f);

            Color c = Over(Clear, new Color(ink.r, ink.g, ink.b, 0.18f), Fill(r - 0.46f));
            c = Over(c, ink, Fill(Mathf.Abs(r - 0.43f) - 0.02f));
            c = Over(c, ink, Fill(Mathf.Abs(r - 0.32f) - 0.012f));
            if (r > 0.34f && r < 0.41f && Mathf.Repeat(angle / (Mathf.PI * 2f) * 16f, 1f) < 0.15f)
                c = Over(c, ink, 0.8f);

            float petal = r - (0.1f + 0.12f * Mathf.Abs(Mathf.Cos(angle * 2.5f)));
            c = Over(c, ink, Fill(petal));
            return c;
        });
    }

    // Curtain of hanging wisteria blossoms.
    public static Sprite Wisteria()
    {
        return Get("wisteria", Size, (u, v) =>
        {
            Color c = new Color(0.08f, 0.05f, 0.12f, 0.92f);
            if (v > 0.88f)
                return new Color(0.16f, 0.1f, 0.07f);

            for (int strand = 0; strand < 4; strand++)
            {
                float cx = 0.125f + strand * 0.25f;
                if (v > 0.14f && Mathf.Abs(u - cx) < 0.012f)
                    c = new Color(0.2f, 0.32f, 0.18f);

                for (int k = 0; k < 7; k++)
                {
                    float y = 0.82f - k * 0.1f;
                    float x = cx + (k % 2 == 0 ? -0.03f : 0.03f);
                    float radius = 0.075f - k * 0.007f;
                    Color bloom = Color.Lerp(new Color(0.88f, 0.76f, 1f), new Color(0.45f, 0.2f, 0.7f), k / 6f);
                    c = Over(c, bloom, Circle(u, v, x, y, radius));
                }
            }
            return c;
        });
    }

    // Blood-red thorns of a demon art.
    public static Sprite Thorns()
    {
        return Get("thorns", Size, (u, v) =>
        {
            float glow = Mathf.Pow(1f - Mathf.Clamp01(Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.35f)) / 0.5f), 2f);
            Color c = new Color(0.9f, 0.1f, 0.15f, glow * 0.4f);
            float[] centers = { 0.22f, 0.5f, 0.78f };
            float[] heights = { 0.6f, 0.82f, 0.6f };
            for (int i = 0; i < 3; i++)
            {
                float t = Mathf.Clamp01((v - 0.1f) / heights[i]);
                Color spike = Color.Lerp(new Color(0.3f, 0.02f, 0.05f), new Color(1f, 0.3f, 0.32f), t);
                c = Over(c, Ink, Fill(Triangle(u, v, centers[i], 0.08f, 0.15f, heights[i] + 0.03f)));
                c = Over(c, spike, Fill(Triangle(u, v, centers[i], 0.1f, 0.12f, heights[i])));
            }
            return c;
        });
    }

    // Vermilion torii gate with a golden glow behind it.
    public static Sprite Torii()
    {
        return Get("torii", Size, (u, v) =>
        {
            float glow = Mathf.Pow(1f - Mathf.Clamp01(Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.45f)) / 0.5f), 2f);
            Color c = new Color(1f, 0.85f, 0.4f, glow * 0.7f);
            Color red = new Color(0.86f, 0.2f, 0.1f);

            float lift = 0.06f * Mathf.Pow(Mathf.Abs(u - 0.5f) * 2f, 3f);
            c = Over(c, red, Fill(Box(u, v, 0.5f, 0.6f, 0.36f, 0.03f)));
            c = Over(c, red, Fill(Box(u, v, 0.3f, 0.4f, 0.045f, 0.36f)));
            c = Over(c, red, Fill(Box(u, v, 0.7f, 0.4f, 0.045f, 0.36f)));
            c = Over(c, Ink, Fill(Box(u, v, 0.3f, 0.07f, 0.055f, 0.04f)));
            c = Over(c, Ink, Fill(Box(u, v, 0.7f, 0.07f, 0.055f, 0.04f)));
            c = Over(c, red, Fill(Box(u, v - lift, 0.5f, 0.77f, 0.4f, 0.035f)));
            c = Over(c, Ink, Fill(Box(u, v - lift, 0.5f, 0.84f, 0.46f, 0.035f)));
            return c;
        });
    }

    // Chibi swordsman: black hair, checkered green haori, sword on the back.
    public static Sprite Slayer()
    {
        return Get("slayer", Size, (u, v) =>
        {
            Color c = Over(Clear, new Color(0f, 0f, 0f, 0.35f), Fill(Ellipse(u, v, 0.5f, 0.07f, 0.28f, 0.05f)));

            float sword = Segment(u, v, 0.18f, 0.12f, 0.82f, 0.7f);
            c = Over(c, Ink, Fill(sword - 0.035f));
            c = Over(c, new Color(0.15f, 0.15f, 0.22f), Fill(sword - 0.022f));
            c = Over(c, Gold, Fill(CircleDistance(u, v, 0.74f, 0.63f, 0.045f)));
            float hilt = Segment(u, v, 0.76f, 0.65f, 0.88f, 0.76f);
            c = Over(c, Ink, Fill(hilt - 0.03f));
            bool wrap = Mathf.Repeat((u + v) * 30f, 1f) < 0.5f;
            c = Over(c, wrap ? new Color(0.9f, 0.9f, 0.95f) : new Color(0.2f, 0.3f, 0.55f), Fill(hilt - 0.018f));

            float bodyHalf = 0.17f + (0.5f - v) * 0.3f;
            float body = Mathf.Max(Mathf.Abs(u - 0.5f) - bodyHalf, Mathf.Max(0.1f - v, v - 0.5f));
            c = Over(c, Ink, Fill(body - 0.02f));
            bool check = (Mathf.FloorToInt(u * 10f) + Mathf.FloorToInt(v * 10f)) % 2 == 0;
            c = Over(c, check ? new Color(0.12f, 0.6f, 0.46f) : new Color(0.06f, 0.08f, 0.08f), Fill(body));
            float collar = Mathf.Max(Mathf.Abs(u - 0.5f) - (0.5f - v) * 0.55f, 0.3f - v);
            c = Over(c, new Color(0.1f, 0.1f, 0.18f), Fill(collar));
            c = Over(c, new Color(0.95f, 0.95f, 0.92f), Fill(Box(u, v, 0.5f, 0.25f, bodyHalf, 0.022f)));

            c = Over(c, Ink, Fill(CircleDistance(u, v, 0.5f, 0.66f, 0.215f)));
            c = Over(c, new Color(1f, 0.87f, 0.76f), Fill(CircleDistance(u, v, 0.5f, 0.66f, 0.195f)));

            float angle = Mathf.Atan2(v - 0.66f, u - 0.5f);
            float hairRadius = 0.225f + 0.03f * Mathf.Sin(angle * 9f);
            float bangs = 0.67f + 0.05f * Mathf.Abs(Mathf.Sin((u - 0.5f) * 22f));
            float hair = Mathf.Max(Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.66f)) - hairRadius, bangs - v);
            c = Over(c, new Color(0.12f, 0.05f, 0.06f), Fill(hair));

            for (int i = 0; i < 2; i++)
            {
                float ex = i == 0 ? 0.43f : 0.57f;
                c = Over(c, new Color(0.55f, 0.12f, 0.12f), Fill(Ellipse(u, v, ex, 0.62f, 0.028f, 0.038f)));
                c = Over(c, Color.white, Fill(CircleDistance(u, v, ex + 0.01f, 0.635f, 0.011f)));
            }
            c = Over(c, new Color(1f, 0.6f, 0.6f, 0.5f), Fill(Ellipse(u, v, 0.39f, 0.57f, 0.03f, 0.015f)));
            c = Over(c, new Color(1f, 0.6f, 0.6f, 0.5f), Fill(Ellipse(u, v, 0.61f, 0.57f, 0.03f, 0.015f)));
            return c;
        });
    }

    // Oni: pale violet skin, horns, slit golden eyes, fangs.
    public static Sprite Oni()
    {
        return Get("oni", Size, (u, v) =>
        {
            float glow = Mathf.Pow(1f - Mathf.Clamp01(Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.45f)) / 0.5f), 2f);
            Color c = new Color(0.8f, 0.05f, 0.2f, glow * 0.45f);

            for (int i = 0; i < 2; i++)
            {
                float hx = i == 0 ? 0.3f : 0.7f;
                c = Over(c, Ink, Fill(Triangle(u, v, hx, 0.58f, 0.1f, 0.38f)));
                c = Over(c, Color.Lerp(new Color(0.95f, 0.9f, 0.75f), new Color(0.5f, 0.15f, 0.2f), Mathf.Clamp01((v - 0.6f) / 0.34f)), Fill(Triangle(u, v, hx, 0.6f, 0.08f, 0.34f)));
            }

            c = Over(c, Ink, Fill(CircleDistance(u, v, 0.5f, 0.45f, 0.34f)));
            c = Over(c, new Color(0.64f, 0.52f, 0.7f), Fill(CircleDistance(u, v, 0.5f, 0.45f, 0.32f)));

            Color mark = new Color(0.75f, 0.05f, 0.15f);
            c = Over(c, mark, Fill(Box(u, v, 0.33f, 0.38f, 0.014f, 0.08f)));
            c = Over(c, mark, Fill(Box(u, v, 0.67f, 0.38f, 0.014f, 0.08f)));
            c = Over(c, mark, Fill(CircleDistance(u, v, 0.5f, 0.68f, 0.03f)));

            for (int i = 0; i < 2; i++)
            {
                float ex = i == 0 ? 0.38f : 0.62f;
                c = Over(c, Ink, Fill(Ellipse(u, v, ex, 0.5f, 0.08f, 0.06f)));
                c = Over(c, new Color(1f, 0.85f, 0.2f), Fill(Ellipse(u, v, ex, 0.5f, 0.065f, 0.045f)));
                c = Over(c, Ink, Fill(Box(u, v, ex, 0.5f, 0.01f, 0.04f)));
                float brow = Segment(u, v, ex - 0.08f * (i == 0 ? 1f : -1f), 0.6f, ex + 0.06f * (i == 0 ? 1f : -1f), 0.56f);
                c = Over(c, Ink, Fill(brow - 0.015f));
            }

            c = Over(c, Ink, Fill(Box(u, v, 0.5f, 0.28f, 0.12f, 0.03f)));
            c = Over(c, Color.white, Fill(Triangle(u, v, 0.43f, 0.31f, 0.025f, -0.07f)));
            c = Over(c, Color.white, Fill(Triangle(u, v, 0.57f, 0.31f, 0.025f, -0.07f)));
            return c;
        });
    }

    public static Sprite Petal()
    {
        return Get("petal", 16, (u, v) => Over(Clear, new Color(0.9f, 0.78f, 1f), Fill(Ellipse(u, v, 0.5f, 0.5f, 0.45f, 0.25f), 0.08f)));
    }

    public static Sprite Ring()
    {
        return Get("ring", Size, (u, v) =>
        {
            float r = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f));
            return Over(Clear, Color.white, Fill(Mathf.Abs(r - 0.4f) - 0.05f, 0.04f));
        });
    }

    public static Sprite Sky()
    {
        return Get("sky", Size, (u, v) =>
        {
            Color c = Color.Lerp(new Color(0.2f, 0.07f, 0.2f), new Color(0.03f, 0.03f, 0.1f), Mathf.Pow(v, 0.7f));
            if (Hash(Mathf.Floor(u * Size), Mathf.Floor(v * Size)) > 0.985f)
                c = Color.Lerp(c, Color.white, 0.4f + v * 0.5f);
            c.a = 1f;
            return c;
        });
    }

    public static Sprite Moon()
    {
        return Get("moon", Size, (u, v) =>
        {
            float r = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f));
            float glow = Mathf.Pow(1f - Mathf.Clamp01(r / 0.5f), 2.5f);
            Color c = new Color(1f, 0.92f, 0.75f, glow * 0.5f);
            c = Over(c, new Color(1f, 0.96f, 0.85f), Fill(r - 0.22f, 0.02f));
            c = Over(c, new Color(0.92f, 0.85f, 0.72f), Fill(CircleDistance(u, v, 0.44f, 0.55f, 0.05f)));
            c = Over(c, new Color(0.92f, 0.85f, 0.72f), Fill(CircleDistance(u, v, 0.56f, 0.44f, 0.035f)));
            return c;
        });
    }

    static Sprite Get(string key, int size, Func<float, float, Color> pixel)
    {
        if (cache.TryGetValue(key, out Sprite cached) && cached != null)
            return cached;

        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = size > 1 ? FilterMode.Bilinear : FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.hideFlags = HideFlags.HideAndDontSave;

        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
                pixels[y * size + x] = pixel((x + 0.5f) / size, (y + 0.5f) / size);
        }
        texture.SetPixels(pixels);
        texture.Apply();

        Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        sprite.hideFlags = HideFlags.HideAndDontSave;
        cache[key] = sprite;
        return sprite;
    }

    static float Fill(float distance, float softness = 0.015f)
    {
        return Mathf.Clamp01(0.5f - distance / softness);
    }

    static float CircleDistance(float u, float v, float cx, float cy, float radius)
    {
        return Vector2.Distance(new Vector2(u, v), new Vector2(cx, cy)) - radius;
    }

    static float Circle(float u, float v, float cx, float cy, float radius)
    {
        return Fill(CircleDistance(u, v, cx, cy, radius));
    }

    static float Box(float u, float v, float cx, float cy, float halfWidth, float halfHeight)
    {
        return Mathf.Max(Mathf.Abs(u - cx) - halfWidth, Mathf.Abs(v - cy) - halfHeight);
    }

    static float RoundBox(float u, float v, float cx, float cy, float halfWidth, float halfHeight, float radius)
    {
        float qx = Mathf.Abs(u - cx) - (halfWidth - radius);
        float qy = Mathf.Abs(v - cy) - (halfHeight - radius);
        float outside = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude;
        return outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;
    }

    static float Ellipse(float u, float v, float cx, float cy, float rx, float ry)
    {
        float x = (u - cx) / rx;
        float y = (v - cy) / ry;
        return (Mathf.Sqrt(x * x + y * y) - 1f) * Mathf.Min(rx, ry);
    }

    static float Triangle(float u, float v, float cx, float baseY, float halfWidth, float height)
    {
        float t = (v - baseY) / height;
        return Mathf.Max(Mathf.Abs(u - cx) - halfWidth * (1f - t), Mathf.Max(-t, t - 1f) * Mathf.Abs(height));
    }

    static float Segment(float u, float v, float ax, float ay, float bx, float by)
    {
        Vector2 p = new Vector2(u - ax, v - ay);
        Vector2 ab = new Vector2(bx - ax, by - ay);
        float t = Mathf.Clamp01(Vector2.Dot(p, ab) / ab.sqrMagnitude);
        return (p - ab * t).magnitude;
    }

    static Color Over(Color under, Color top, float amount)
    {
        float a = Mathf.Clamp01(amount * top.a);
        float outA = a + under.a * (1f - a);
        if (outA <= 0f)
            return Clear;

        Color c = (top * a + under * under.a * (1f - a)) / outA;
        c.a = outA;
        return c;
    }

    static Color Opaque(Color c)
    {
        c.a = 1f;
        return c;
    }

    static float Hash(float x, float y)
    {
        float h = Mathf.Sin(x * 127.1f + y * 311.7f) * 43758.5453f;
        return h - Mathf.Floor(h);
    }
}
