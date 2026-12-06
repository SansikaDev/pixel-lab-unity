# Falling Grove

A forest survival score attack. Stay alive, grab coins, and deal with hazards that get meaner as the score climbs. You have **5 HP**.

This folder is its own Unity project inside the Pixel Lab collection.

**Author:** tut-morimoto

## Games in this collection

Open one game folder in Unity Hub, not the repo root. Install steps for the whole collection are in the [root README](../README.md).

| Game | Folder | Author |
| --- | --- | --- |
| Bug Squash | [`BugSquash/`](../BugSquash/README.md) | Sansika Kodithuwakku |
| Dragon Fist Champions | [`DragonFistChampions/`](../DragonFistChampions/README.md) | Henri Jokinen |
| Kela Man | [`KelaMan/`](../KelaMan/README.md) | Timi Hyttinen |
| **Falling Grove** (this folder) | `FallingGrove/` | tut-morimoto |
| Breath of the Maze | [`BreathOfTheMaze/`](../BreathOfTheMaze/README.md) | tut-morimoto |
| Moomin Trail | [`MoominTrail/`](../MoominTrail/README.md) | tut-morimoto |
| Pallojahti | [`FPSGAME/`](../FPSGAME/README.md) | Eetu |

## How to run

1. Open this folder in **Unity 6000.6.7f1** (see `ProjectSettings/ProjectVersion.txt`). Opening it in 6000.6.8 is fine if Unity Hub asks.
2. Open `Assets/Scenes/Survival.unity`. Do not press Play on `SampleScene`.
3. Press **Play**.
4. On the title screen, press **A**, **Menu**, **Space**, or **Enter** to start.

The same confirm buttons restart after a game over.

## Controls

| Action | Keyboard | Gamepad |
| --- | --- | --- |
| Move | `W A S D` or arrow keys | Left stick or D-pad |
| Jump | `Space` | A |
| Start / play again | `Space` or `Enter` | A or Menu |
| Cancel (release the mouse look lock if you clicked) | `Esc` | B or View |

Movement follows the camera, so the stick’s up is “into” the forest, not a flat screen direction.

## What shows up

The title screen states the escalation:

- Hazards aim closer as time passes.
- Bomb acorns blink, then explode.
- Mud appears after score **20** and slows you down.
- Bees arrive after score **70**.
- Mushrooms chase from every side.

Coins add score. Hits cost HP. At 0 HP the run ends and your score stays on the game-over panel.
