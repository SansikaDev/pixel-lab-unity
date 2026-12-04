// ASCII levels. Every row in a level must be the same length.
// Legend:
//   # wall
//   . floor
//   P player start
//   E exit (torii)
//   k red key      K blue key
//   d red door     D blue door
//   B pushable block (push only; never pull)
//   _ pressure plate (must stay weighted to keep its gate open)
//   G gate (linked to plates in reading order)
//   X demon patrols right    x demon patrols left
//   Y demon patrols up       y demon patrols down
//   (each walks patrolDistance tiles that way, then returns)
//
// Design rules:
//   - Compact maps; enter chambers from the top gap.
//   - Every gimmick is required; exit sits only under the final door/gate.
//   - No decorative spikes. Demons sit on required routes.
//   - Blocks start in open floor with free tiles on all four sides (not against walls).
public static class LevelData
{
    public static readonly string[][] Levels =
    {
        // Night 1 — red key, red door. Exit only under the door.
        new[]
        {
            "#########",
            "#P......#",
            "#^####.##",
            "#^#.k..^#",
            "#^####.##",
            "######d##",
            "######E##",
            "#########",
        },

        // Night 2 — push centered B down onto _; walk to G; exit only under G.
        new[] {
            "#########",
            "#P._....#",
            "#.......#",
            "#...^.B.#",
            "#.......#",
            "#.#######",
            "#.....GE#",
            "#########",
        },

        // Night 3 — demon in the key room; red door; exit only under the door.
        new[]
        {
            "#############",
            "#P.Y.X......#",
            "#.###.#.###.#",
            "#.#k#.d.#K#.#",
            "#.#.#.#.#.#.#",
            "#...#^#...#.#",
            "###########D#",
            "####^.......#",
            "#####E#######",
            "#############",
        },

        // Night 4 — blue key, centered block/plate/gate, blue door, exit.
        new[]
        {
            "###########",
            "#P.B....._#",
            "#.#########",
            "#.....B.._#",
            "#G#########",
            "#....X....#",
            "######.#.##",
            "########.##",
            "########G##",
            "########E##",
            "###########",
        },

        // Night 5 — red key past demon, red door, then centered block/plate/gate to exit.
        new[]
        {
            "#########",
            "#P......#",
            "#.....B.#",
            "#..X....#",
            "#.._....#",
            "#######G#",
            "#k..x...#",
            "##..#.#.#",
            "#######d#",
            "#######E#",
            "#########",
        },

        // Night 6 — red key/door -> blue key past demon -> centered block/plate/gate -> blue door -> exit.
        new[]
        {
            "###############",
            "#P............#",
            "#......B......#",
            "#.........^...#",
            "#..._.........#",
            "#############G#",
            "#k...x..x.....#",
            "###.....#####.#",
            "#############d#",
            "#.........X...#",
            "#....Y..B.....#",
            "#.............#",
            "#..B......._..#",
            "#....X........#",
            "#......._.^...#",
            "###G#######G###",
            "###K#######.###",
            "###########D###",
            "#^......x.....#",
            "##E.#..##.#####",
            "###############",
        },
    };
}
