# Dragon Fist Champions

A side-view, first-to-two fighting game. You play **Shen**. **Kaiser** starts as a CPU opponent. Win two rounds to take the match. Each round lasts 60 seconds.

The arena, fighters, and HUD are built when you press Play. This folder is its own Unity project inside the Pixel Lab collection.

**Author:** Henri Jokinen

## Games in this collection

Open one game folder in Unity Hub, not the repo root. Install steps for the whole collection are in the [root README](../README.md).

| Game | Folder | Author |
| --- | --- | --- |
| Bug Squash | [`BugSquash/`](../BugSquash/README.md) | Sansika Kodithuwakku |
| **Dragon Fist Champions** (this folder) | `DragonFistChampions/` | Henri Jokinen |
| Kela Man | [`KelaMan/`](../KelaMan/README.md) | Timi Hyttinen |
| Falling Grove | [`FallingGrove/`](../FallingGrove/README.md) | tut-morimoto |
| Breath of the Maze | [`BreathOfTheMaze/`](../BreathOfTheMaze/README.md) | tut-morimoto |
| Moomin Trail | [`MoominTrail/`](../MoominTrail/README.md) | tut-morimoto |
| Pallojahti | [`FPSGAME/`](../FPSGAME/README.md) | Eetu |

## How to run

1. Open this folder in **Unity 6000.6.8f1** (see `ProjectSettings/ProjectVersion.txt`).
2. Open `Assets/FightingGame/Scenes/FightArena.unity`. Do not press Play on `GetStarted_Scene`.
3. Press **Play**.

Plug a controller in before Play. A second controller is Kaiser. Press **F1** to toggle Kaiser between CPU and human. After the match, **Enter** or **Menu** starts a rematch.

## Controls

Xbox names below. On PlayStation: A is Cross, B is Circle, X is Square, Y is Triangle, LB/RB are L1/R1, Menu is Options.

The first pad is Shen. The second pad is Kaiser.

| Action | Shen (keyboard) | Kaiser (keyboard) | Gamepad |
| --- | --- | --- | --- |
| Walk | `A` / `D` | Left / right arrows | Left stick or D-pad |
| Jump | `W` | Up arrow | Stick up or D-pad up |
| Crouch | `S` (hold) | Down arrow (hold) | Stick down or D-pad down |
| Sidestep | `Q` / `E` | `,` / `.` | LB / RB |
| Light punch | `F` | `H` or numpad 1 | X |
| Heavy punch | `R` | `Y` or numpad 4 | Y |
| Light kick | `G` | `J` or numpad 2 | A |
| Heavy kick | `T` | `U` or numpad 5 | B |
| Toggle Kaiser CPU | `F1` | `F1` | — |
| Rematch | `Enter` | `Enter` | Menu |

Hold the stick away from the opponent to block. Crouch ducks high attacks. Crouch plus a kick is a low. Toward plus heavy punch launches. Double-tap forward to dash.

## Rules

- First fighter to win **two rounds** wins the match.
- A round ends on a knockout or when the **60 second** timer runs out.
- Health bars and round pips are on the HUD. The bottom line of the screen repeats the keyboard layout during the fight.
