/// <summary>
/// Every level is an ASCII map plus the numbers the game needs.
/// Row 0 is the top of the grid. The robot's cell is y = (rows - 1 - row).
///
/// Legend:
///   # wall
///   . floor
///   S start
///   G goal (the blue house)
///   o coin (a berry)
///   ^ trap (a puddle)
///
/// startFacing is N, E, S, or W.
/// berriesRequired: how many berries are needed before the house counts as a win.
///   0 means every berry on the map. Extra berries can stay as optional decoys.
/// A command is counted for Forward, Turn, Repeat, and If. Else and End are free.
///
/// Progression:
///   1 sequence → 2–4 loops → 5–6 conditions → 7–10 combined challenges.
/// </summary>
public static class LevelData
{
    public static int Count
    {
        get { return Levels.Length; }
    }

    public static LevelDefinition Get(int index)
    {
        return Levels[index];
    }

    static readonly LevelDefinition[] Levels =
    {
        // 1 — Sequence: Forward and Turn
        new LevelDefinition
        {
            hint = "Commands run from top to bottom. Forward moves one cell. Turn Left and Turn Right change facing. Walk home to the tall blue house.",
            startFacing = 'E',
            commandLimit = 8,
            optimalCommands = 4,
            allowRepeat = false,
            allowIf = false,
            rows = new[]
            {
                "######",
                "#S..##",
                "#..G##",
                "######",
            },
        },

        // 2 — Introduce Repeat on a long straight path
        new LevelDefinition
        {
            hint = "Repeat runs the same commands many times. One Forward inside Repeat can walk this whole path.",
            startFacing = 'E',
            commandLimit = 6,
            optimalCommands = 2,
            allowRepeat = true,
            allowIf = false,
            rows = new[]
            {
                "############",
                "#S........G#",
                "############",
            },
        },

        // 3 — Repeat plus Turns (L-bend). Distinct from level 2.
        new LevelDefinition
        {
            hint = "Mix Repeat with turns. Walk east, then turn and go south to the house.",
            startFacing = 'E',
            commandLimit = 10,
            optimalCommands = 5,
            allowRepeat = true,
            allowIf = false,
            rows = new[]
            {
                "#########",
                "#S......#",
                "#######.#",
                "######G.#",
                "#########",
            },
        },

        // 4 — Nested Repeat (staircase)
        new LevelDefinition
        {
            hint = "A Repeat inside a Repeat draws this staircase with very few commands.",
            startFacing = 'N',
            commandLimit = 8,
            optimalCommands = 6,
            allowRepeat = true,
            allowIf = false,
            rows = new[]
            {
                "##.G####",
                "##.#####",
                "##.#####",
                "#..#####",
                "#.######",
                "#.######",
                "#S######",
                "########",
            },
        },

        // 5 — Introduce If Wall Ahead
        new LevelDefinition
        {
            hint = "If Wall Ahead runs the first commands when a wall is in front, and the Else commands when the way is clear.",
            startFacing = 'E',
            commandLimit = 6,
            optimalCommands = 4,
            allowRepeat = true,
            allowIf = true,
            rows = new[]
            {
                "#####",
                "#S..#",
                "###.#",
                "#G..#",
                "#####",
            },
        },

        // 6 — Berries + puddle trap
        new LevelDefinition
        {
            hint = "Pick both berries, then walk home. A puddle sends the explorer back to the start. A loop plus If Wall Ahead can follow the path.",
            startFacing = 'E',
            commandLimit = 6,
            optimalCommands = 4,
            allowRepeat = true,
            allowIf = true,
            rows = new[]
            {
                "######",
                "#S.o##",
                "###.^#",
                "#Go.##",
                "######",
            },
        },

        // 7 — Long detour with one berry (Repeat + Turns)
        new LevelDefinition
        {
            hint = "Pick the berry on the way, then go around the long wall to the house. Repeat helps with the straight stretches.",
            startFacing = 'E',
            commandLimit = 14,
            optimalCommands = 8,
            allowRepeat = true,
            allowIf = false,
            rows = new[]
            {
                "##########",
                "#S....o..#",
                "########.#",
                "#G.......#",
                "##########",
            },
        },

        // 8 — Serpentine corridor; wall-follower with If
        new LevelDefinition
        {
            hint = "The path bends back and forth. Use Repeat with If Wall Ahead so one short program can follow every corner.",
            startFacing = 'E',
            commandLimit = 8,
            optimalCommands = 4,
            allowRepeat = true,
            allowIf = true,
            rows = new[]
            {
                "##########",
                "#S.......#",
                "#######.##",
                "#........#",
                "##.#######",
                "#.......G#",
                "##########",
            },
        },

        // 9 — Two berries; puddle is a decoy off the safe path
        new LevelDefinition
        {
            hint = "Gather both berries and stay off the puddle. Plan the path; the command limit is tight.",
            startFacing = 'E',
            commandLimit = 12,
            optimalCommands = 8,
            allowRepeat = true,
            allowIf = true,
            rows = new[]
            {
                "##########",
                "#S.o.....#",
                "###..#####",
                "#..^.o...#",
                "#.####.###",
                "#G.......#",
                "##########",
            },
        },

        // 10 — Final maze: several berries; only some are required
        new LevelDefinition
        {
            hint = "Final walk: pick any 2 berries, then reach the house. Extra berries are optional — you do not need every one.",
            startFacing = 'E',
            commandLimit = 10,
            optimalCommands = 4,
            allowRepeat = true,
            allowIf = true,
            berriesRequired = 2,
            rows = new[]
            {
                "##########",
                "#S..o....#",
                "#.######.#",
                "#.#.o..#.#",
                "#.#.####.#",
                "#.#..o...#",
                "#.####.#.#",
                "#o.....o.#",
                "######.G##",
                "##########",
            },
        },
    };
}

public sealed class LevelDefinition
{
    public string hint;
    public char startFacing;
    public int commandLimit;
    public int optimalCommands;
    public bool allowRepeat;
    public bool allowIf;
    /// <summary>Berries needed to clear. 0 = all berries on the map.</summary>
    public int berriesRequired;
    public string[] rows;
}
