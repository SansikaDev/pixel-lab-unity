# Moomin Trail

A learn-to-code puzzle. Ten valley levels. You do not steer the explorer directly. You build a short program — Forward, Turn, Repeat, If — and run it so they get home and collect berries.

This folder is its own Unity project inside the Pixel Lab collection.

**Author:** tut-morimoto

## Games in this collection

Open one game folder in Unity Hub, not the repo root. Install steps for the whole collection are in the [root README](../README.md).

| Game | Folder | Author |
| --- | --- | --- |
| Bug Squash | [`BugSquash/`](../BugSquash/README.md) | Sansika Kodithuwakku |
| Dragon Fist Champions | [`DragonFistChampions/`](../DragonFistChampions/README.md) | Henri Jokinen |
| Kela Man | [`KelaMan/`](../KelaMan/README.md) | Timi Hyttinen |
| Falling Grove | [`FallingGrove/`](../FallingGrove/README.md) | tut-morimoto |
| Breath of the Maze | [`BreathOfTheMaze/`](../BreathOfTheMaze/README.md) | tut-morimoto |
| **Moomin Trail** (this folder) | `MoominTrail/` | tut-morimoto |
| Pallojahti | [`FPSGAME/`](../FPSGAME/README.md) | Eetu |

## How to run

1. Open this folder in **Unity 6000.6.7f1** (see `ProjectSettings/ProjectVersion.txt`). Opening it in 6000.6.8 is fine if Unity Hub asks.
2. Open `Assets/Scenes/Game.unity`. Do not press Play on `SampleScene`.
3. Press **Play**. The level select screen opens first.

Plug a controller in before Play. The on-screen “How to play” card uses Xbox names.

## Controls

| Action | Mouse | Gamepad |
| --- | --- | --- |
| Choose a button or a level | Click | Left stick or D-pad moves the cursor, A confirms |
| Add Forward | Forward | LB |
| Add Turn Right | Turn Right | RB |
| Add Turn Left | Turn Left | Move the cursor onto Turn Left and press A |
| Run, or next level | Run / Next level | A |
| Stop a running program, or open Levels | Stop / Levels | B |
| Step one command | Step | X |
| Undo | Undo | Y |
| Back from results | — | A or B |
| Resume from level select | Resume | B |

Repeat, If Wall Ahead, Else, End, Clear, and Speed are buttons on the play screen. Highlight one and press **A**, or click it.

## How a level works

Maps and limits are in `Assets/Scripts/LevelData.cs`.

| Mark | Meaning |
| --- | --- |
| `#` | Wall |
| `S` | Start |
| `G` | The blue house (goal) |
| `o` | Berry |
| `^` | Puddle |

Commands run from top to bottom.

- **Forward** moves one cell.
- **Turn Left** and **Turn Right** change facing.
- **Repeat** / **End** loops a block. **Else** and **End** do not count toward the command limit.
- **If Wall Ahead** skips or takes the next branch when a wall is in front.

A command limit is on each level. Forward, Turn, Repeat, and If count. The house only counts as a win once you have the berries that level requires. Stars for the session stay in memory until you stop Play mode.

The ten levels go from plain sequences, to loops, to conditions, then to levels that need both.
