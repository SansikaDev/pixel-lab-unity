# Kela Man

A two-stage side-scrolling platformer. Reach the **KELA** sign before the timer runs out. Spikes and falls send you back to the last safe ground. Clearing stage 1 starts stage 2 in the same scene.

The level, camera, and HUD are built in code when the scene loads. This folder is its own Unity project inside the Pixel Lab collection.

**Author:** Timi Hyttinen

## Games in this collection

Open one game folder in Unity Hub, not the repo root. Install steps for the whole collection are in the [root README](../README.md).

| Game | Folder | Author |
| --- | --- | --- |
| Bug Squash | [`BugSquash/`](../BugSquash/README.md) | Sansika Kodithuwakku |
| Dragon Fist Champions | [`DragonFistChampions/`](../DragonFistChampions/README.md) | Henri Jokinen |
| **Kela Man** (this folder) | `KelaMan/` | Timi Hyttinen |
| Falling Grove | [`FallingGrove/`](../FallingGrove/README.md) | tut-morimoto |
| Breath of the Maze | [`BreathOfTheMaze/`](../BreathOfTheMaze/README.md) | tut-morimoto |
| Moomin Trail | [`MoominTrail/`](../MoominTrail/README.md) | tut-morimoto |
| Pallojahti | [`FPSGAME/`](../FPSGAME/README.md) | Eetu |

## How to run

1. Open this folder in **Unity 6000.6.8f1** (see `ProjectSettings/ProjectVersion.txt`).
2. Open `Assets/Scenes/SampleScene.unity`.
3. Press **Play**. `PlatformerGame` builds the stage automatically.

The on-screen objective is in Finnish: get to the KELA sign. The timer starts at **120 seconds**.

## Controls

| Action | Keyboard | Gamepad |
| --- | --- | --- |
| Move | `A` / `D` or left / right arrows | Left stick or D-pad |
| Jump | `Space`, `W`, or up arrow (hold for a higher jump) | A (hold) |
| Restart from stage 1 after a win, or reload | `R` | — |

`R` is keyboard only. Move and jump work on a controller. Plug the pad in before you press Play.

## How a run goes

- Stage 1 is a run with gaps, then the sign.
- Touching the sign with time left loads stage 2.
- Reaching the sign on stage 2 wins. The screen shows the time you had left.
- If the timer hits zero, the run ends. Press `R` to try again.
- After a win, `R` returns to stage 1.
