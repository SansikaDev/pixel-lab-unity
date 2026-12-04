using UnityEngine;

/// <summary>
/// Tunable presentation values. Change these to resize the grid, recolor the soft valley, or slow the explorer.
/// Palette aims for a Moominvalley-like storybook feel (pastels, cream paper, round shapes).
/// Command limits and optimal counts live on each level in LevelData.
/// </summary>
public static class GameConfig
{
    public const float CellSize = 1f;
    public const float SlowDelay = 0.65f;
    public const float NormalDelay = 0.32f;
    public const float FastDelay = 0.12f;

    /// <summary>Share of the screen width the grid is framed into; the program card covers the rest.</summary>
    public const float WorldViewportWidth = 0.58f;

    // Moominvalley-inspired soft pastels (storybook Nordic valley, not branded characters)
    public static readonly Color SkyTop = new Color(0.72f, 0.86f, 0.94f);
    public static readonly Color SkyBottom = new Color(1.00f, 0.96f, 0.88f);
    public static readonly Color Mist = new Color(0.92f, 0.96f, 0.98f, 0.35f);
    public static readonly Color Sun = new Color(1.00f, 0.94f, 0.72f);
    public static readonly Color HillFar = new Color(0.70f, 0.84f, 0.78f);
    public static readonly Color HillNear = new Color(0.58f, 0.76f, 0.62f);
    public static readonly Color Ground = new Color(0.52f, 0.70f, 0.52f);
    public static readonly Color Floor = new Color(0.88f, 0.93f, 0.74f);
    public static readonly Color FloorAlt = new Color(0.82f, 0.90f, 0.70f);
    public static readonly Color StartFloor = new Color(1.00f, 0.90f, 0.84f);
    public static readonly Color ForestFloor = new Color(0.46f, 0.64f, 0.48f);
    public static readonly Color Pine = new Color(0.32f, 0.54f, 0.44f);
    public static readonly Color PineLight = new Color(0.42f, 0.64f, 0.52f);
    public static readonly Color Bush = new Color(0.50f, 0.70f, 0.50f);
    public static readonly Color Stone = new Color(0.80f, 0.78f, 0.74f);
    public static readonly Color Moss = new Color(0.60f, 0.76f, 0.50f);
    public static readonly Color Bark = new Color(0.62f, 0.46f, 0.36f);
    public static readonly Color HouseBlue = new Color(0.52f, 0.72f, 0.90f);
    public static readonly Color HouseBlueDeep = new Color(0.40f, 0.60f, 0.82f);
    public static readonly Color Roof = new Color(0.90f, 0.42f, 0.38f);
    public static readonly Color Window = new Color(1.00f, 0.94f, 0.68f);
    public static readonly Color Berry = new Color(0.90f, 0.32f, 0.42f);
    public static readonly Color Leaf = new Color(0.48f, 0.72f, 0.46f);
    public static readonly Color Puddle = new Color(0.48f, 0.68f, 0.82f);
    public static readonly Color PuddleLight = new Color(0.78f, 0.90f, 0.96f);
    public static readonly Color MushroomCap = new Color(0.92f, 0.46f, 0.48f);
    public static readonly Color MushroomStem = new Color(0.98f, 0.94f, 0.86f);
    public static readonly Color Butterfly = new Color(0.98f, 0.78f, 0.88f);
    public static readonly Color Lantern = new Color(1.00f, 0.88f, 0.55f);

    // Soft round valley explorer
    public static readonly Color Creature = new Color(1.00f, 0.99f, 0.96f);
    public static readonly Color Cheek = new Color(1.00f, 0.72f, 0.72f, 0.70f);
    public static readonly Color Scarf = new Color(0.92f, 0.48f, 0.42f);
    public static readonly Color Snout = new Color(0.98f, 0.94f, 0.90f);

    // Cream storybook paper UI
    public static readonly Color Ink = new Color(0.28f, 0.24f, 0.22f);
    public static readonly Color Paper = new Color(1.00f, 0.97f, 0.90f);
    public static readonly Color PaperDeep = new Color(0.96f, 0.92f, 0.82f);
    public static readonly Color ButtonMove = new Color(0.78f, 0.90f, 0.74f);
    public static readonly Color ButtonLoop = new Color(0.74f, 0.88f, 0.96f);
    public static readonly Color ButtonCondition = new Color(0.98f, 0.80f, 0.80f);
    public static readonly Color ButtonEdit = new Color(0.96f, 0.90f, 0.76f);
    public static readonly Color ButtonRun = new Color(1.00f, 0.88f, 0.58f);
    public static readonly Color ButtonNeutral = new Color(0.93f, 0.91f, 0.86f);
    public static readonly Color Line = new Color(1.00f, 0.99f, 0.96f);
    public static readonly Color LineHighlight = new Color(1.00f, 0.88f, 0.52f);
    public static readonly Color StarOn = new Color(1.00f, 0.82f, 0.36f);
    public static readonly Color StarOff = new Color(0.88f, 0.85f, 0.78f);
    public static readonly Color Warning = new Color(0.82f, 0.40f, 0.30f);
    public static readonly Color Text = Ink;
}
