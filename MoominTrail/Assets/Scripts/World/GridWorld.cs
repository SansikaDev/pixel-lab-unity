using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds the grid from a level map and answers the runner's questions.
/// The logical explorer moves immediately. RobotView animates toward that pose,
/// and picked berries stay visible until FlushPickups runs after the animation.
/// </summary>
public sealed class GridWorld : MonoBehaviour, IWorld
{
    enum CellKind
    {
        Floor,
        Wall,
        Goal,
        Coin,
        Trap,
    }

    sealed class Cell
    {
        public CellKind kind;
        public bool taken;
        public SpriteRenderer marker;
    }

    static readonly Color[] FlowerColors =
    {
        Color.white,
        new Color(1f, 0.80f, 0.86f),
        new Color(1f, 0.94f, 0.68f),
        new Color(0.80f, 0.86f, 1f),
    };

    readonly List<Cell> pendingPickups = new List<Cell>();
    GameObject cellsRoot;
    Cell[] cells;
    int width;
    int height;
    int robotX;
    int robotY;
    int startX;
    int startY;
    int berryTotal;
    int berriesCollected;
    int berriesRequired;
    Direction facing;
    Direction startFacing;

    public int BerriesCollected { get { return berriesCollected; } }
    public int BerriesRequired { get { return berriesRequired; } }
    public int BerryTotal { get { return berryTotal; } }

    public Vector3 RobotPosition
    {
        get { return CellCenter(robotX, robotY); }
    }

    public float RobotAngle
    {
        get { return Directions.Angle(facing); }
    }

    public void Load(LevelDefinition level)
    {
        if (cellsRoot != null)
            DestroyImmediate(cellsRoot);

        cellsRoot = new GameObject("Cells");
        cellsRoot.transform.SetParent(transform, false);

        height = level.rows.Length;
        width = level.rows[0].Length;
        cells = new Cell[width * height];
        berryTotal = 0;
        startFacing = Directions.FromChar(level.startFacing);
        CreateGround();

        for (int row = 0; row < height; row++)
        {
            string line = level.rows[row];
            int y = height - 1 - row;
            for (int x = 0; x < width; x++)
            {
                char symbol = x < line.Length ? line[x] : '#';
                Cell cell = new Cell();
                cell.kind = KindOf(symbol);
                cells[Index(x, y)] = cell;

                if (symbol == 'S')
                {
                    startX = x;
                    startY = y;
                }

                if (cell.kind == CellKind.Wall)
                {
                    CreateSprite(x, y, SpriteFactory.Meadow, GameConfig.ForestFloor, 0.98f, 0);
                    CreateWallDecoration(x, y);
                    continue;
                }

                bool start = symbol == 'S';
                Color floor = start ? GameConfig.StartFloor : ((x + y) % 2 == 0 ? GameConfig.Floor : GameConfig.FloorAlt);
                CreateSprite(x, y, SpriteFactory.Meadow, floor, 0.94f, 0);

                if (cell.kind == CellKind.Goal)
                {
                    // Keep the house inside its cell so it does not cover the row above.
                    cell.marker = CreateSprite(x, y, SpriteFactory.House, Color.white, 0.42f, DepthOrder(y));
                }
                else if (cell.kind == CellKind.Coin)
                {
                    cell.marker = CreateSprite(x, y, SpriteFactory.Berry, Color.white, 0.5f, 60);
                    cell.marker.gameObject.AddComponent<Bobber>();
                    berryTotal++;
                }
                else if (cell.kind == CellKind.Trap)
                    cell.marker = CreateSprite(x, y, SpriteFactory.Puddle, Color.white, 0.84f, 1);
                else if (!start)
                    ScatterFlowers(x, y);
            }
        }

        // 0 means "all berries on the map". Extra berries can exist as optional decoys.
        berriesRequired = level.berriesRequired <= 0 ? berryTotal : Mathf.Min(level.berriesRequired, berryTotal);
        ResetRun();
    }

    public void ResetRun()
    {
        if (cells == null)
            return;

        robotX = startX;
        robotY = startY;
        facing = startFacing;
        berriesCollected = 0;
        pendingPickups.Clear();
        for (int i = 0; i < cells.Length; i++)
        {
            Cell cell = cells[i];
            if (cell.kind != CellKind.Coin)
                continue;
            cell.taken = false;
            if (cell.marker != null)
                cell.marker.enabled = true;
        }
    }

    /// <summary>Hides berries picked since the last call and sparkles them. Returns true if any were picked.</summary>
    public bool FlushPickups()
    {
        if (pendingPickups.Count == 0)
            return false;

        for (int i = 0; i < pendingPickups.Count; i++)
        {
            SpriteRenderer marker = pendingPickups[i].marker;
            if (marker == null)
                continue;
            marker.enabled = false;
            Sparkles.Burst(marker.transform.position, GameConfig.StarOn, 10);
        }
        pendingPickups.Clear();
        return true;
    }

    /// <summary>Frames the grid inside the left part of the screen; the program card covers the rest.</summary>
    public void Frame(Camera cam)
    {
        float fullAspect = cam.aspect;
        if (fullAspect < 0.01f)
            fullAspect = 16f / 9f;
        float aspect = fullAspect * GameConfig.WorldViewportWidth;

        float worldW = width * GameConfig.CellSize;
        float worldH = height * GameConfig.CellSize;
        float pad = GameConfig.CellSize * 0.8f;
        float size = worldH * 0.5f + pad;
        float sizeForWidth = (worldW * 0.5f + pad) / aspect;
        cam.orthographicSize = Mathf.Max(size, sizeForWidth);

        float viewW = cam.orthographicSize * 2f * fullAspect;
        float shift = viewW * (1f - GameConfig.WorldViewportWidth) * 0.5f;
        cam.transform.position = new Vector3(
            (width - 1) * GameConfig.CellSize * 0.5f + shift,
            (height - 1) * GameConfig.CellSize * 0.5f,
            -10f);
    }

    public bool WallAhead()
    {
        Vector2Int step = Directions.Step(facing);
        int x = robotX + step.x;
        int y = robotY + step.y;
        if (!InBounds(x, y))
            return true;
        return cells[Index(x, y)].kind == CellKind.Wall;
    }

    public bool TryMoveForward()
    {
        if (WallAhead())
            return false;

        Vector2Int step = Directions.Step(facing);
        robotX += step.x;
        robotY += step.y;

        Cell cell = cells[Index(robotX, robotY)];
        if (cell.kind == CellKind.Coin && !cell.taken)
        {
            cell.taken = true;
            berriesCollected++;
            pendingPickups.Add(cell);
        }
        return true;
    }

    public void TurnLeft()
    {
        facing = Directions.TurnLeft(facing);
    }

    public void TurnRight()
    {
        facing = Directions.TurnRight(facing);
    }

    public bool IsOnGoal()
    {
        return cells[Index(robotX, robotY)].kind == CellKind.Goal;
    }

    public bool IsOnTrap()
    {
        return cells[Index(robotX, robotY)].kind == CellKind.Trap;
    }

    public bool HasEnoughBerries()
    {
        return berriesCollected >= berriesRequired;
    }

    static CellKind KindOf(char symbol)
    {
        switch (symbol)
        {
            case '#':
                return CellKind.Wall;
            case 'G':
                return CellKind.Goal;
            case 'o':
                return CellKind.Coin;
            case '^':
                return CellKind.Trap;
            default:
                return CellKind.Floor;
        }
    }

    void CreateGround()
    {
        GameObject ground = new GameObject("Ground");
        ground.transform.SetParent(cellsRoot.transform, false);
        ground.transform.position = new Vector3((width - 1) * GameConfig.CellSize * 0.5f, (height - 1) * GameConfig.CellSize * 0.5f, 0f);
        SpriteRenderer sprite = ground.AddComponent<SpriteRenderer>();
        sprite.sprite = SpriteFactory.Ground;
        sprite.drawMode = SpriteDrawMode.Sliced;
        sprite.size = new Vector2(width * GameConfig.CellSize + 0.3f, height * GameConfig.CellSize + 0.3f);
        sprite.color = GameConfig.Ground;
        sprite.sortingOrder = -1;
    }

    void CreateWallDecoration(int x, int y)
    {
        float roll = Hash(x, y, 0);
        SpriteRenderer decoration;
        if (roll < 0.48f)
            decoration = CreateSprite(x, y, SpriteFactory.Pine, Color.white, 0.95f + Hash(x, y, 1) * 0.12f, DepthOrder(y));
        else if (roll < 0.70f)
            decoration = CreateSprite(x, y, SpriteFactory.Bush, Color.white, 0.9f, DepthOrder(y));
        else if (roll < 0.88f)
            decoration = CreateSprite(x, y, SpriteFactory.Mushroom, Color.white, 0.55f + Hash(x, y, 1) * 0.15f, DepthOrder(y));
        else
            decoration = CreateSprite(x, y, SpriteFactory.Boulder, Color.white, 0.8f, DepthOrder(y));
        decoration.flipX = Hash(x, y, 2) < 0.5f;
    }

    void ScatterFlowers(int x, int y)
    {
        if (Hash(x, y, 3) > 0.42f)
            return;
        int count = Hash(x, y, 4) < 0.45f ? 2 : 1;
        for (int i = 0; i < count; i++)
        {
            SpriteRenderer flower = CreateSprite(x, y, SpriteFactory.Flower, FlowerColors[(int)(Hash(x, y, 5 + i) * FlowerColors.Length) % FlowerColors.Length], 0.2f, 1);
            flower.transform.position += new Vector3((Hash(x, y, 7 + i) - 0.5f) * 0.6f, (Hash(x, y, 9 + i) - 0.5f) * 0.6f, 0f) * GameConfig.CellSize;
        }

        if (Hash(x, y, 11) < 0.18f)
        {
            SpriteRenderer mushroom = CreateSprite(x, y, SpriteFactory.Mushroom, Color.white, 0.28f, 2);
            mushroom.transform.position += new Vector3((Hash(x, y, 12) - 0.5f) * 0.5f, -0.18f * GameConfig.CellSize, 0f);
        }
    }

    SpriteRenderer CreateSprite(int x, int y, Sprite art, Color color, float scale, int order)
    {
        GameObject tile = new GameObject("Cell " + x + "," + y);
        tile.transform.SetParent(cellsRoot.transform, false);
        tile.transform.position = CellCenter(x, y);
        tile.transform.localScale = Vector3.one * (GameConfig.CellSize * scale);
        SpriteRenderer sprite = tile.AddComponent<SpriteRenderer>();
        sprite.sprite = art;
        sprite.color = color;
        sprite.sortingOrder = order;
        return sprite;
    }

    /// <summary>Tall props in lower rows draw in front of the rows above them.</summary>
    int DepthOrder(int y)
    {
        return 10 + (height - y) * 2;
    }

    static float Hash(int x, int y, int salt)
    {
        unchecked
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + salt * 982451653);
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }

    static Vector3 CellCenter(int x, int y)
    {
        return new Vector3(x * GameConfig.CellSize, y * GameConfig.CellSize, 0f);
    }

    int Index(int x, int y)
    {
        return y * width + x;
    }

    bool InBounds(int x, int y)
    {
        return x >= 0 && y >= 0 && x < width && y < height;
    }
}
