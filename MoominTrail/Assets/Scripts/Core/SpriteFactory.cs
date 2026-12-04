using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Draws every sprite from code, so the project needs no image assets.
/// Shapes are anti-aliased signed-distance fills with a soft ink outline for a hand-drawn storybook look.
/// Sprites drawn in white are meant to be tinted by the renderer or UI image.
/// </summary>
public static class SpriteFactory
{
    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static Sprite White { get { return Cached("White", BuildWhite); } }
    public static Sprite Circle { get { return Cached("Circle", BuildCircle); } }
    public static Sprite UiPanel { get { return Cached("UiPanel", BuildUiPanel); } }
    public static Sprite UiFill { get { return Cached("UiFill", BuildUiFill); } }
    public static Sprite Ground { get { return Cached("Ground", BuildGround); } }
    public static Sprite Sky { get { return Cached("Sky", BuildSky); } }
    public static Sprite SunDisc { get { return Cached("Sun", BuildSun); } }
    public static Sprite Cloud { get { return Cached("Cloud", BuildCloud); } }
    public static Sprite HillsFar { get { return Cached("HillsFar", BuildHillsFar); } }
    public static Sprite HillsNear { get { return Cached("HillsNear", BuildHillsNear); } }
    public static Sprite Meadow { get { return Cached("Meadow", BuildMeadow); } }
    public static Sprite Pine { get { return Cached("Pine", BuildPine); } }
    public static Sprite Bush { get { return Cached("Bush", BuildBush); } }
    public static Sprite Boulder { get { return Cached("Boulder", BuildBoulder); } }
    public static Sprite Flower { get { return Cached("Flower", BuildFlower); } }
    public static Sprite House { get { return Cached("House", BuildHouse); } }
    public static Sprite Berry { get { return Cached("Berry", BuildBerry); } }
    public static Sprite Puddle { get { return Cached("Puddle", BuildPuddle); } }
    public static Sprite Creature { get { return Cached("Creature", BuildCreature); } }
    public static Sprite Pointer { get { return Cached("Pointer", BuildPointer); } }
    public static Sprite Petal { get { return Cached("Petal", BuildPetal); } }
    public static Sprite Butterfly { get { return Cached("Butterfly", BuildButterfly); } }
    public static Sprite Mushroom { get { return Cached("Mushroom", BuildMushroom); } }
    public static Sprite MistBand { get { return Cached("Mist", BuildMist); } }
    public static Sprite Sparkle { get { return Cached("Sparkle", BuildSparkle); } }
    public static Sprite Star { get { return Cached("Star", BuildStar); } }

    static Sprite Cached(string key, Func<Sprite> build)
    {
        Sprite sprite;
        if (cache.TryGetValue(key, out sprite) && sprite != null)
            return sprite;
        sprite = build();
        sprite.name = key;
        cache[key] = sprite;
        return sprite;
    }

    static Sprite BuildWhite()
    {
        Sketch s = new Sketch(1, 1);
        s.Draw(p => -1f, Color.white);
        return s.ToSprite(new Vector2(0.5f, 0.5f), 1f, Vector4.zero, FilterMode.Point);
    }

    static Sprite BuildCircle()
    {
        Sketch s = new Sketch(64, 64);
        s.Draw(Sdf.Circle(32f, 32f, 30f), Color.white);
        return s.ToSprite(64f);
    }

    static Sprite BuildUiPanel()
    {
        Sketch s = new Sketch(96, 96);
        s.Outlined(Sdf.RoundRect(48f, 48f, 44f, 44f, 22f), Color.white, 3f);
        return s.ToSprite(new Vector2(0.5f, 0.5f), 100f, new Vector4(30f, 30f, 30f, 30f));
    }

    static Sprite BuildUiFill()
    {
        Sketch s = new Sketch(64, 64);
        s.Draw(Sdf.RoundRect(32f, 32f, 31f, 31f, 16f), Color.white);
        return s.ToSprite(new Vector2(0.5f, 0.5f), 100f, new Vector4(20f, 20f, 20f, 20f));
    }

    static Sprite BuildGround()
    {
        Sketch s = new Sketch(64, 64);
        Func<Vector2, float> shape = Sdf.RoundRect(32f, 32f, 31f, 31f, 22f);
        s.Draw(shape, new Color(0.82f, 0.82f, 0.82f));
        s.Draw(Sdf.Offset(shape, 3f), Color.white);
        return s.ToSprite(new Vector2(0.5f, 0.5f), 64f, new Vector4(24f, 24f, 24f, 24f));
    }

    static Sprite BuildSky()
    {
        Sketch s = new Sketch(8, 256);
        s.VerticalGradient(GameConfig.SkyBottom, GameConfig.SkyTop);
        return s.ToSprite(256f);
    }

    static Sprite BuildSun()
    {
        Sketch s = new Sketch(128, 128);
        Color sun = GameConfig.Sun;
        s.Draw(Sdf.Circle(64f, 64f, 62f), new Color(sun.r, sun.g, sun.b, 0.18f));
        s.Draw(Sdf.Circle(64f, 64f, 50f), new Color(sun.r, sun.g, sun.b, 0.35f));
        s.Draw(Sdf.Circle(64f, 64f, 36f), sun);
        return s.ToSprite(128f);
    }

    static Sprite BuildCloud()
    {
        Sketch s = new Sketch(256, 128);
        Func<Vector2, float> shape = Sdf.Union(
            Sdf.Circle(68f, 52f, 34f),
            Sdf.Circle(112f, 76f, 46f),
            Sdf.Circle(158f, 70f, 40f),
            Sdf.Circle(198f, 54f, 28f),
            Sdf.Circle(138f, 42f, 30f),
            Sdf.RoundRect(132f, 40f, 100f, 24f, 24f));
        s.Draw(Sdf.Offset(shape, -2.5f), new Color(GameConfig.Ink.r, GameConfig.Ink.g, GameConfig.Ink.b, 0.12f));
        s.Draw(shape, new Color(0.94f, 0.96f, 0.98f));
        s.Draw(Sdf.Translate(Sdf.Offset(shape, 5f), 0f, 6f), Color.white);
        return s.ToSprite(128f);
    }

    static Sprite BuildMist()
    {
        Sketch s = new Sketch(512, 96);
        for (int i = 0; i < 7; i++)
        {
            float x = 40f + i * 68f;
            float y = 36f + (i % 2) * 10f;
            float rx = 58f + (i % 3) * 8f;
            s.Draw(Sdf.Ellipse(x, y, rx, 22f), new Color(1f, 1f, 1f, 0.22f));
        }
        return s.ToSprite(96f);
    }

    static Sprite BuildHillsFar()
    {
        Sketch s = new Sketch(512, 160);
        Func<Vector2, float> hills = p => p.y - (100f + 18f * Mathf.Sin(p.x * 0.018f + 0.5f) + 10f * Mathf.Sin(p.x * 0.041f + 1.7f));
        s.Draw(hills, GameConfig.HillFar);
        Color tree = Color.Lerp(GameConfig.HillFar, GameConfig.Pine, 0.35f);
        float[] xs = { 40f, 58f, 150f, 290f, 306f, 322f, 430f, 470f };
        for (int i = 0; i < xs.Length; i++)
        {
            float x = xs[i];
            float baseY = 96f + 18f * Mathf.Sin(x * 0.018f + 0.5f) + 10f * Mathf.Sin(x * 0.041f + 1.7f);
            float h = 22f + (i % 3) * 6f;
            s.Draw(Sdf.Round(Sdf.Polygon(new Vector2(x - 8f, baseY), new Vector2(x + 8f, baseY), new Vector2(x, baseY + h)), 1.5f), tree);
        }
        return s.ToSprite(128f);
    }

    static Sprite BuildHillsNear()
    {
        Sketch s = new Sketch(512, 128);
        Func<Vector2, float> hills = p => p.y - (66f + 16f * Mathf.Sin(p.x * 0.013f + 2f) + 8f * Mathf.Sin(p.x * 0.037f));
        s.Draw(Sdf.Offset(hills, -2f), new Color(GameConfig.Ink.r, GameConfig.Ink.g, GameConfig.Ink.b, 0.35f));
        s.Draw(hills, GameConfig.HillNear);
        System.Random rng = new System.Random(7);
        for (int i = 0; i < 40; i++)
        {
            float x = (float)rng.NextDouble() * 512f;
            float top = 66f + 16f * Mathf.Sin(x * 0.013f + 2f) + 8f * Mathf.Sin(x * 0.037f);
            float y = (float)rng.NextDouble() * (top - 12f) + 4f;
            Color c = i % 3 == 0 ? new Color(1f, 0.85f, 0.88f) : (i % 3 == 1 ? Color.white : new Color(1f, 0.95f, 0.70f));
            s.Draw(Sdf.Circle(x, y, 2.2f), c);
        }
        return s.ToSprite(128f);
    }

    static Sprite BuildMeadow()
    {
        Sketch s = new Sketch(128, 128);
        Func<Vector2, float> tile = Sdf.RoundRect(64f, 64f, 62f, 62f, 18f);
        s.Draw(tile, new Color(0.84f, 0.84f, 0.84f));
        s.Draw(Sdf.Offset(tile, 3f), Color.white);
        System.Random rng = new System.Random(3);
        for (int i = 0; i < 16; i++)
        {
            float x = 16f + (float)rng.NextDouble() * 96f;
            float y = 16f + (float)rng.NextDouble() * 96f;
            float angle = ((float)rng.NextDouble() - 0.5f) * 40f;
            s.Draw(Sdf.Ellipse(x, y, 1.4f, 4.5f, angle), new Color(0.86f, 0.86f, 0.86f));
            s.Draw(Sdf.Ellipse(x + 3f, y - 1f, 1.2f, 3.5f, angle - 25f), new Color(0.88f, 0.88f, 0.88f));
        }
        return s.ToSprite(128f);
    }

    static Sprite BuildPine()
    {
        // 1.25 units tall; the pivot puts the trunk base at the bottom edge of its cell.
        Sketch s = new Sketch(128, 160);
        s.Draw(Sdf.Ellipse(64f, 14f, 40f, 8f), new Color(0f, 0f, 0f, 0.16f));
        s.Outlined(Sdf.RoundRect(64f, 26f, 7f, 14f, 3f), GameConfig.Bark, 3f);
        s.Outlined(Sdf.Round(Sdf.Polygon(new Vector2(20f, 40f), new Vector2(108f, 40f), new Vector2(64f, 98f)), 4f), GameConfig.Pine, 3f);
        s.Outlined(Sdf.Round(Sdf.Polygon(new Vector2(28f, 72f), new Vector2(100f, 72f), new Vector2(64f, 124f)), 4f), GameConfig.Pine, 3f);
        s.Outlined(Sdf.Round(Sdf.Polygon(new Vector2(38f, 102f), new Vector2(90f, 102f), new Vector2(64f, 146f)), 4f), GameConfig.Pine, 3f);
        s.Draw(Sdf.Round(Sdf.Polygon(new Vector2(34f, 46f), new Vector2(52f, 46f), new Vector2(58f, 84f)), 2f), GameConfig.PineLight);
        s.Draw(Sdf.Round(Sdf.Polygon(new Vector2(40f, 78f), new Vector2(56f, 78f), new Vector2(60f, 112f)), 2f), GameConfig.PineLight);
        return s.ToSprite(new Vector2(0.5f, 0.4f), 128f, Vector4.zero);
    }

    static Sprite BuildBush()
    {
        Sketch s = new Sketch(128, 128);
        s.Draw(Sdf.Ellipse(64f, 22f, 46f, 9f), new Color(0f, 0f, 0f, 0.16f));
        Func<Vector2, float> bush = Sdf.Union(
            Sdf.Circle(42f, 50f, 28f),
            Sdf.Circle(86f, 50f, 28f),
            Sdf.Circle(64f, 74f, 32f),
            Sdf.RoundRect(64f, 40f, 40f, 18f, 14f));
        s.Outlined(bush, GameConfig.Bush, 3f);
        s.Draw(Sdf.Circle(54f, 84f, 10f), Color.Lerp(GameConfig.Bush, Color.white, 0.25f));
        Color pink = new Color(0.98f, 0.70f, 0.76f);
        s.Draw(Sdf.Circle(40f, 58f, 4f), pink);
        s.Draw(Sdf.Circle(78f, 76f, 4f), pink);
        s.Draw(Sdf.Circle(90f, 46f, 4f), Color.white);
        s.Draw(Sdf.Circle(60f, 44f, 3.5f), Color.white);
        return s.ToSprite(128f);
    }

    static Sprite BuildBoulder()
    {
        Sketch s = new Sketch(128, 128);
        s.Draw(Sdf.Ellipse(64f, 26f, 50f, 10f), new Color(0f, 0f, 0f, 0.16f));
        s.Outlined(Sdf.Ellipse(64f, 54f, 48f, 34f), GameConfig.Stone, 3f);
        s.Draw(Sdf.Ellipse(50f, 66f, 16f, 8f, 15f), Color.Lerp(GameConfig.Stone, Color.white, 0.4f));
        s.Outlined(Sdf.Ellipse(72f, 82f, 28f, 9f, -8f), GameConfig.Moss, 2f);
        s.Draw(Sdf.Circle(96f, 40f, 4f), Color.Lerp(GameConfig.Stone, GameConfig.Ink, 0.25f));
        return s.ToSprite(128f);
    }

    static Sprite BuildFlower()
    {
        Sketch s = new Sketch(32, 32);
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.PI * 2f / 5f + 0.3f;
            s.Outlined(Sdf.Circle(16f + Mathf.Cos(a) * 7.5f, 16f + Mathf.Sin(a) * 7.5f, 5f), Color.white, 1.2f);
        }
        s.Draw(Sdf.Circle(16f, 16f, 4.2f), new Color(1f, 0.82f, 0.32f));
        return s.ToSprite(32f);
    }

    static Sprite BuildHouse()
    {
        // Tall blue storybook tower-house; pivot keeps the door on the cell.
        Sketch s = new Sketch(144, 224);
        s.Draw(Sdf.Ellipse(72f, 18f, 52f, 9f), new Color(0f, 0f, 0f, 0.14f));
        // Side wing
        s.Outlined(Sdf.RoundRect(30f, 70f, 22f, 42f, 10f), GameConfig.HouseBlue, 3f);
        s.Outlined(Sdf.Round(Sdf.Polygon(new Vector2(8f, 108f), new Vector2(52f, 108f), new Vector2(30f, 138f)), 4f), GameConfig.Roof, 3f);
        // Main tower
        s.Outlined(Sdf.RoundRect(78f, 96f, 36f, 78f, 14f), GameConfig.HouseBlue, 3f);
        s.Draw(Sdf.RoundRect(58f, 96f, 8f, 68f, 6f), Color.Lerp(GameConfig.HouseBlue, Color.white, 0.28f));
        s.Draw(Sdf.RoundRect(78f, 70f, 34f, 8f, 4f), GameConfig.HouseBlueDeep);
        s.Draw(Sdf.RoundRect(78f, 120f, 34f, 8f, 4f), GameConfig.HouseBlueDeep);
        // Pointed roof + chimney
        s.Outlined(Sdf.Round(Sdf.Polygon(new Vector2(34f, 168f), new Vector2(122f, 168f), new Vector2(78f, 214f)), 5f), GameConfig.Roof, 3f);
        s.Outlined(Sdf.RoundRect(102f, 186f, 7f, 18f, 2f), GameConfig.Roof, 2.5f);
        s.Outlined(Sdf.Circle(78f, 206f, 4.5f), GameConfig.Window, 2f);
        // Door and round windows
        s.Outlined(Sdf.RoundRect(78f, 42f, 14f, 24f, 12f), GameConfig.Bark, 3f);
        s.Draw(Sdf.Circle(86f, 40f, 2.2f), GameConfig.Window);
        s.Outlined(Sdf.Circle(58f, 100f, 9f), GameConfig.Window, 2.5f);
        s.Outlined(Sdf.Circle(98f, 100f, 9f), GameConfig.Window, 2.5f);
        s.Outlined(Sdf.Circle(78f, 142f, 8f), GameConfig.Window, 2.5f);
        s.Outlined(Sdf.Circle(22f, 78f, 7f), GameConfig.Window, 2f);
        return s.ToSprite(new Vector2(0.5f, 0.28f), 128f, Vector4.zero);
    }

    static Sprite BuildMushroom()
    {
        Sketch s = new Sketch(96, 112);
        s.Draw(Sdf.Ellipse(48f, 14f, 28f, 7f), new Color(0f, 0f, 0f, 0.14f));
        s.Outlined(Sdf.RoundRect(48f, 34f, 10f, 22f, 8f), GameConfig.MushroomStem, 2.5f);
        Func<Vector2, float> cap = Sdf.Union(
            Sdf.Ellipse(48f, 68f, 36f, 24f),
            Sdf.RoundRect(48f, 58f, 36f, 12f, 10f));
        s.Outlined(cap, GameConfig.MushroomCap, 3f);
        s.Draw(Sdf.Ellipse(36f, 76f, 8f, 6f), Color.white);
        s.Draw(Sdf.Ellipse(58f, 80f, 6f, 5f), Color.white);
        s.Draw(Sdf.Ellipse(48f, 62f, 5f, 4f), Color.white);
        return s.ToSprite(new Vector2(0.5f, 0.2f), 96f, Vector4.zero);
    }

    static Sprite BuildButterfly()
    {
        Sketch s = new Sketch(48, 40);
        Color wing = GameConfig.Butterfly;
        s.Outlined(Sdf.Ellipse(14f, 22f, 12f, 16f, 18f), wing, 1.5f);
        s.Outlined(Sdf.Ellipse(34f, 22f, 12f, 16f, -18f), wing, 1.5f);
        s.Draw(Sdf.Ellipse(14f, 22f, 6f, 8f, 18f), Color.Lerp(wing, Color.white, 0.45f));
        s.Draw(Sdf.Ellipse(34f, 22f, 6f, 8f, -18f), Color.Lerp(wing, Color.white, 0.45f));
        s.Outlined(Sdf.Ellipse(24f, 20f, 3f, 10f), GameConfig.Ink, 1.2f);
        return s.ToSprite(40f);
    }

    static Sprite BuildBerry()
    {
        Sketch s = new Sketch(64, 64);
        s.Outlined(Sdf.Ellipse(24f, 52f, 11f, 5f, 25f), GameConfig.Leaf, 2f);
        s.Outlined(Sdf.Ellipse(40f, 52f, 11f, 5f, -25f), GameConfig.Leaf, 2f);
        Func<Vector2, float> cluster = Sdf.Union(
            Sdf.Circle(23f, 26f, 12f),
            Sdf.Circle(41f, 26f, 12f),
            Sdf.Circle(32f, 40f, 12f));
        s.Outlined(cluster, GameConfig.Berry, 2.5f);
        Color shine = new Color(1f, 1f, 1f, 0.75f);
        s.Draw(Sdf.Circle(19f, 30f, 3.2f), shine);
        s.Draw(Sdf.Circle(37f, 30f, 3.2f), shine);
        s.Draw(Sdf.Circle(28f, 44f, 3.2f), shine);
        return s.ToSprite(64f);
    }

    static Sprite BuildPuddle()
    {
        Sketch s = new Sketch(128, 128);
        Color ink = new Color(GameConfig.Ink.r, GameConfig.Ink.g, GameConfig.Ink.b, 0.6f);
        Func<Vector2, float> puddle = Sdf.Union(Sdf.Ellipse(60f, 62f, 50f, 32f), Sdf.Ellipse(86f, 54f, 30f, 22f));
        s.Draw(Sdf.Offset(puddle, -2.5f), ink);
        s.Draw(puddle, GameConfig.Puddle);
        s.Draw(Sdf.Ellipse(52f, 70f, 30f, 14f), Color.Lerp(GameConfig.Puddle, GameConfig.PuddleLight, 0.55f));
        Color ring = new Color(1f, 1f, 1f, 0.6f);
        s.Draw(Sdf.Ring(Sdf.Ellipse(84f, 54f, 14f, 8f), 1.4f), ring);
        s.Draw(Sdf.Ring(Sdf.Ellipse(84f, 54f, 6f, 3.5f), 1.2f), ring);
        s.Draw(Sdf.Ellipse(40f, 74f, 8f, 3f, 10f), new Color(1f, 1f, 1f, 0.7f));
        return s.ToSprite(128f);
    }

    static Sprite BuildCreature()
    {
        // Soft round valley friend: big snout, round ears, peach cheeks, little scarf.
        Sketch s = new Sketch(144, 144);
        Color body = GameConfig.Creature;
        // Feet
        s.Outlined(Sdf.Ellipse(50f, 16f, 14f, 8f), body, 3f);
        s.Outlined(Sdf.Ellipse(94f, 16f, 14f, 8f), body, 3f);
        // Round ears
        s.Outlined(Sdf.Ellipse(42f, 112f, 14f, 18f, 8f), body, 3f);
        s.Outlined(Sdf.Ellipse(102f, 112f, 14f, 18f, -8f), body, 3f);
        s.Draw(Sdf.Ellipse(42f, 110f, 6f, 8f, 8f), GameConfig.Cheek);
        s.Draw(Sdf.Ellipse(102f, 110f, 6f, 8f, -8f), GameConfig.Cheek);
        // Body + snout
        s.Outlined(Sdf.Ellipse(72f, 62f, 44f, 48f), body, 3.2f);
        s.Outlined(Sdf.Ellipse(72f, 48f, 28f, 22f), GameConfig.Snout, 2.8f);
        s.Draw(Sdf.Ellipse(72f, 52f, 18f, 12f), Color.Lerp(GameConfig.Snout, Color.white, 0.35f));
        // Eyes and cheeks
        s.Draw(Sdf.Circle(56f, 78f, 5.5f), GameConfig.Ink);
        s.Draw(Sdf.Circle(88f, 78f, 5.5f), GameConfig.Ink);
        s.Draw(Sdf.Circle(57.8f, 80f, 2f), Color.white);
        s.Draw(Sdf.Circle(89.8f, 80f, 2f), Color.white);
        s.Draw(Sdf.Ellipse(44f, 62f, 9f, 5f), GameConfig.Cheek);
        s.Draw(Sdf.Ellipse(100f, 62f, 9f, 5f), GameConfig.Cheek);
        // Soft smile and tiny nose
        s.Draw(Sdf.Ellipse(72f, 54f, 3.2f, 2.4f), GameConfig.Ink);
        s.Draw(Sdf.Ring(Sdf.Circle(72f, 46f, 8f), 1.3f, 0f, 44f), GameConfig.Ink);
        // Scarf
        s.Outlined(Sdf.RoundRect(72f, 28f, 36f, 7f, 7f), GameConfig.Scarf, 2.5f);
        s.Outlined(Sdf.RoundRect(98f, 18f, 6f, 12f, 5f, -14f), GameConfig.Scarf, 2.5f);
        return s.ToSprite(new Vector2(0.5f, 0.42f), 144f, Vector4.zero);
    }

    static Sprite BuildPointer()
    {
        Sketch s = new Sketch(64, 64);
        s.Outlined(Sdf.Round(Sdf.Polygon(new Vector2(14f, 16f), new Vector2(50f, 16f), new Vector2(32f, 50f)), 5f), GameConfig.Scarf, 2.5f);
        return s.ToSprite(64f);
    }

    static Sprite BuildPetal()
    {
        Sketch s = new Sketch(32, 32);
        s.Draw(Sdf.Ellipse(16f, 16f, 12f, 7f, 25f), Color.white);
        s.Draw(Sdf.Ellipse(16f, 16f, 5f, 3f, 25f), new Color(1f, 0.92f, 0.94f, 0.7f));
        return s.ToSprite(32f);
    }

    static Sprite BuildSparkle()
    {
        Sketch s = new Sketch(64, 64);
        s.Draw(Sdf.Polygon(
            new Vector2(32f, 62f), new Vector2(37f, 37f), new Vector2(62f, 32f), new Vector2(37f, 27f),
            new Vector2(32f, 2f), new Vector2(27f, 27f), new Vector2(2f, 32f), new Vector2(27f, 37f)), Color.white);
        return s.ToSprite(64f);
    }

    static Sprite BuildStar()
    {
        Sketch s = new Sketch(64, 64);
        Vector2[] points = new Vector2[10];
        for (int i = 0; i < 10; i++)
        {
            float a = Mathf.PI * 0.5f + i * Mathf.PI / 5f;
            float r = i % 2 == 0 ? 26f : 11f;
            points[i] = new Vector2(32f + Mathf.Cos(a) * r, 30f + Mathf.Sin(a) * r);
        }
        s.Outlined(Sdf.Round(Sdf.Polygon(points), 2f), Color.white, 2.5f);
        return s.ToSprite(64f);
    }

    /// <summary>A small RGBA canvas that composites signed-distance shapes with straight alpha.</summary>
    sealed class Sketch
    {
        readonly int width;
        readonly int height;
        readonly Color[] pixels;

        public Sketch(int width, int height)
        {
            this.width = width;
            this.height = height;
            pixels = new Color[width * height];
        }

        public void Draw(Func<Vector2, float> sdf, Color color)
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float coverage = Mathf.Clamp01(0.5f - sdf(new Vector2(x + 0.5f, y + 0.5f)));
                    if (coverage > 0f)
                        Blend(y * width + x, color, coverage);
                }
            }
        }

        public void Outlined(Func<Vector2, float> sdf, Color fill, float inkWidth)
        {
            Draw(Sdf.Offset(sdf, -inkWidth), GameConfig.Ink);
            Draw(sdf, fill);
        }

        public void VerticalGradient(Color bottom, Color top)
        {
            for (int y = 0; y < height; y++)
            {
                float t = Mathf.SmoothStep(0f, 1f, y / (float)(height - 1));
                Color c = Color.Lerp(bottom, top, t);
                for (int x = 0; x < width; x++)
                    pixels[y * width + x] = c;
            }
        }

        void Blend(int index, Color color, float coverage)
        {
            float a = color.a * coverage;
            Color dst = pixels[index];
            float outA = a + dst.a * (1f - a);
            if (outA <= 0f)
                return;
            float k = dst.a * (1f - a);
            Color result = new Color(
                (color.r * a + dst.r * k) / outA,
                (color.g * a + dst.g * k) / outA,
                (color.b * a + dst.b * k) / outA,
                outA);
            pixels[index] = result;
        }

        /// <summary>Copies edge colors into neighbouring transparent pixels so bilinear filtering has no dark fringe.</summary>
        void BleedEdges()
        {
            for (int pass = 0; pass < 2; pass++)
            {
                Color[] source = (Color[])pixels.Clone();
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        int i = y * width + x;
                        if (source[i].a > 0f)
                            continue;
                        for (int n = 0; n < 4; n++)
                        {
                            int nx = x + (n == 0 ? 1 : n == 1 ? -1 : 0);
                            int ny = y + (n == 2 ? 1 : n == 3 ? -1 : 0);
                            if (nx < 0 || ny < 0 || nx >= width || ny >= height)
                                continue;
                            Color c = source[ny * width + nx];
                            if (c.a <= 0f)
                                continue;
                            pixels[i] = new Color(c.r, c.g, c.b, 0f);
                            break;
                        }
                    }
                }
            }
        }

        public Sprite ToSprite(float pixelsPerUnit)
        {
            return ToSprite(new Vector2(0.5f, 0.5f), pixelsPerUnit, Vector4.zero);
        }

        public Sprite ToSprite(Vector2 pivot, float pixelsPerUnit, Vector4 border, FilterMode filter = FilterMode.Bilinear)
        {
            BleedEdges();
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = filter;
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            texture.hideFlags = HideFlags.HideAndDontSave;

            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), pivot, pixelsPerUnit, 0, SpriteMeshType.FullRect, border);
            sprite.hideFlags = HideFlags.HideAndDontSave;
            return sprite;
        }
    }

    /// <summary>Signed distance functions in pixel space. Negative inside, positive outside.</summary>
    static class Sdf
    {
        public static Func<Vector2, float> Circle(float cx, float cy, float r)
        {
            Vector2 c = new Vector2(cx, cy);
            return p => Vector2.Distance(p, c) - r;
        }

        public static Func<Vector2, float> Ellipse(float cx, float cy, float rx, float ry, float angle = 0f)
        {
            Vector2 c = new Vector2(cx, cy);
            float rad = -angle * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            return p =>
            {
                Vector2 d = p - c;
                Vector2 q = new Vector2(d.x * cos - d.y * sin, d.x * sin + d.y * cos);
                float k0 = new Vector2(q.x / rx, q.y / ry).magnitude;
                float k1 = new Vector2(q.x / (rx * rx), q.y / (ry * ry)).magnitude;
                if (k1 < 1e-5f)
                    return -Mathf.Min(rx, ry);
                return k0 * (k0 - 1f) / k1;
            };
        }

        public static Func<Vector2, float> RoundRect(float cx, float cy, float halfW, float halfH, float radius, float angle = 0f)
        {
            Vector2 c = new Vector2(cx, cy);
            float rad = -angle * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            return p =>
            {
                Vector2 d = p - c;
                Vector2 r = new Vector2(d.x * cos - d.y * sin, d.x * sin + d.y * cos);
                Vector2 q = new Vector2(Mathf.Abs(r.x) - (halfW - radius), Mathf.Abs(r.y) - (halfH - radius));
                Vector2 outside = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f));
                return outside.magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - radius;
            };
        }

        public static Func<Vector2, float> Polygon(params Vector2[] v)
        {
            return p =>
            {
                float d = Vector2.Dot(p - v[0], p - v[0]);
                float sign = 1f;
                for (int i = 0, j = v.Length - 1; i < v.Length; j = i, i++)
                {
                    Vector2 e = v[j] - v[i];
                    Vector2 w = p - v[i];
                    Vector2 b = w - e * Mathf.Clamp01(Vector2.Dot(w, e) / Vector2.Dot(e, e));
                    d = Mathf.Min(d, Vector2.Dot(b, b));
                    bool c1 = p.y >= v[i].y;
                    bool c2 = p.y < v[j].y;
                    bool c3 = e.x * w.y > e.y * w.x;
                    if ((c1 && c2 && c3) || (!c1 && !c2 && !c3))
                        sign = -sign;
                }
                return sign * Mathf.Sqrt(d);
            };
        }

        public static Func<Vector2, float> Union(params Func<Vector2, float>[] shapes)
        {
            return p =>
            {
                float d = float.MaxValue;
                for (int i = 0; i < shapes.Length; i++)
                    d = Mathf.Min(d, shapes[i](p));
                return d;
            };
        }

        /// <summary>Positive amount shrinks the shape; negative grows it.</summary>
        public static Func<Vector2, float> Offset(Func<Vector2, float> shape, float amount)
        {
            return p => shape(p) + amount;
        }

        public static Func<Vector2, float> Round(Func<Vector2, float> shape, float radius)
        {
            return p => shape(p) - radius;
        }

        public static Func<Vector2, float> Translate(Func<Vector2, float> shape, float dx, float dy)
        {
            Vector2 d = new Vector2(dx, dy);
            return p => shape(p - d);
        }

        /// <summary>The outline of a shape. With maxY set, only the part below that height is kept (a smile).</summary>
        public static Func<Vector2, float> Ring(Func<Vector2, float> shape, float halfWidth, float minY = float.MinValue, float maxY = float.MaxValue)
        {
            return p =>
            {
                float d = Mathf.Abs(shape(p)) - halfWidth;
                float clip = Mathf.Max(minY - p.y, p.y - maxY);
                return Mathf.Max(d, clip);
            };
        }
    }
}
