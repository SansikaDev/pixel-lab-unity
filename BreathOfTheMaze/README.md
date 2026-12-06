# Breath of the Maze

A top-down puzzle maze with a timer. Six **Night** levels. Reach the torii exit. Best level time and best full run are saved.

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
| **Breath of the Maze** (this folder) | `BreathOfTheMaze/` | tut-morimoto |
| Moomin Trail | [`MoominTrail/`](../MoominTrail/README.md) | tut-morimoto |
| Pallojahti | [`FPSGAME/`](../FPSGAME/README.md) | Eetu |

## How to run

1. Open this folder in **Unity 6000.6.7f1** (see `ProjectSettings/ProjectVersion.txt`). Opening it in 6000.6.8 is fine if Unity Hub asks.
2. Open `Assets/Scenes/Game.unity`. Do not press Play on `SampleScene`.
3. Press **Play**.

Press **Y** (or `H` / `Tab`) any time to show the control card for a few seconds.

## Controls

| Action | Keyboard | Gamepad |
| --- | --- | --- |
| Move, and push blocks | `W A S D` or arrow keys | Left stick or D-pad |
| Next level, after a clear | `Space` | A or Menu |
| Restart the level | `R` | B or View |
| Show controls | `H` or `Tab` | Y |

## How a night works

Maps are the ASCII layouts in `Assets/Scripts/Core/LevelData.cs`.

| Mark | Meaning |
| --- | --- |
| `#` | Wall |
| `P` | Start |
| `E` | Torii exit |
| `k` / `K` | Red key / blue key |
| `d` / `D` | Red door / blue door |
| `B` | Block you can push, not pull |
| `_` | Pressure plate |
| `G` | Gate that stays open while its plate is weighted |
| `X` `x` `Y` `y` | Demon patrol (right, left, up, down) |

Walk into a block to push it. Keys open the matching door. Demons patrol a few tiles and turn around. Touching one restarts the night. The exit only counts once the last door or gate in front of it is open.

| Night | Idea |
| --- | --- |
| 1 | Red key, red door, exit under the door |
| 2 | Push a block onto a plate to open the gate |
| 3 | Demon in the key room, then a red door |
| 4 | Blue key, block, plate, gate, blue door |
| 5 | Red key past a demon, then a block puzzle |
| 6 | Red route, blue route, then the block and the exit |

The HUD shows the night name and the timer. Clearing a night records the time. Clearing night 6 records the full run.
