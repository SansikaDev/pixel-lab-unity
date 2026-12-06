# Pixel Lab Unity

Seven Unity games. Each folder is its own project. Six of them can be played with a controller (Xbox, PlayStation, or any gamepad Unity recognizes). Pallojahti is keyboard and mouse. A keyboard still works in every game.

Plug the controller in **before** you press Play. These instructions use Xbox names. On a PlayStation pad they map like this:

| Xbox | PlayStation |
| --- | --- |
| A | Cross |
| B | Circle |
| X | Square |
| Y | Triangle |
| LB / RB | L1 / R1 |
| View | Create / Share |
| Menu | Options |

## Authors

| Game | Author |
| --- | --- |
| Bug Squash | Sansika Kodithuwakku |
| Dragon Fist Champions | Henri Jokinen |
| Kela Man | Timi Hyttinen |
| Falling Grove | tut-morimoto |
| Breath of the Maze | tut-morimoto |
| Moomin Trail | tut-morimoto |
| Pallojahti | Eetu |

## Install

1. Install [Unity Hub](https://unity.com/download).
2. In Unity Hub, install **Unity 6000.6**.
   - `BugSquash`, `DragonFistChampions`, `KelaMan`, and `FPSGAME` were saved with **6000.6.8f1**.
   - `FallingGrove`, `BreathOfTheMaze`, and `MoominTrail` were saved with **6000.6.7f1**.
   - If Hub offers to open a 6000.6.7 project in 6000.6.8, that is fine.
3. Clone this repo (or download the `main` branch):

   ```bash
   git clone https://github.com/SansikaDev/pixel-lab-unity.git
   ```

4. In Unity Hub choose **Open** and select **one game folder**, not the repo root. The root is not a Unity project.
5. Wait until the import bar finishes.
6. Open the scene named in that game’s section below, then press the **Play** button at the top of the editor. Each game folder also has its own `README.md`.
7. To leave play mode, press Play again.

Do not build a player unless you want a standalone app. Pressing Play inside the editor is enough to play.

## Games

| Game | Folder | Author | README |
| --- | --- | --- | --- |
| Bug Squash | `BugSquash/` | Sansika Kodithuwakku | [BugSquash/README.md](BugSquash/README.md) |
| Dragon Fist Champions | `DragonFistChampions/` | Henri Jokinen | [DragonFistChampions/README.md](DragonFistChampions/README.md) |
| Kela Man | `KelaMan/` | Timi Hyttinen | [KelaMan/README.md](KelaMan/README.md) |
| Falling Grove | `FallingGrove/` | tut-morimoto | [FallingGrove/README.md](FallingGrove/README.md) |
| Breath of the Maze | `BreathOfTheMaze/` | tut-morimoto | [BreathOfTheMaze/README.md](BreathOfTheMaze/README.md) |
| Moomin Trail | `MoominTrail/` | tut-morimoto | [MoominTrail/README.md](MoominTrail/README.md) |
| Pallojahti | `FPSGAME/` | Eetu | [FPSGAME/README.md](FPSGAME/README.md) |

## Bug Squash

Author: Sansika Kodithuwakku  
Folder: `BugSquash/`  
Scene: `Assets/Scenes/SampleScene.unity`

Story-driven top-down arena shooter. Five campaign levels (Requirements, Design, Implementation, Testing, Deployment). Clear the waves, then beat the boss. Dialogue plays between fights.

**Controller**

| Input | Action |
| --- | --- |
| Left stick | Move |
| Right stick | Aim. Push it to shoot |
| Right trigger | Shoot |
| LB / RB | Previous / next weapon (during a fight) |
| A | Confirm, next dialogue line, open level select |
| B | Back |
| X | Restart (while paused) |
| Y | Level select (while paused) |
| Menu | Pause, or skip dialogue |
| LB / RB on the menu | Toggle sound / vibration |

**Keyboard:** WASD or arrows move, mouse aims, click or Space shoots, Q / E or 1–5 switch weapons, Esc pauses.

## Dragon Fist Champions

Author: Henri Jokinen  
Folder: `DragonFistChampions/`  
Scene: `Assets/FightingGame/Scenes/FightArena.unity`

Side-view fighter. First to win two rounds takes the match. You are **Shen**. **Kaiser** is a CPU opponent until you turn that off.

One controller plays Shen against the CPU. A second controller is Kaiser. Press **F1** to toggle Kaiser between CPU and human. After the match, **Menu** (or Enter) starts a rematch.

**Controller** (first pad is Shen, second pad is Kaiser)

| Input | Action |
| --- | --- |
| Left stick or D-pad left / right | Walk |
| Left stick up or D-pad up | Jump |
| Left stick down or D-pad down | Crouch |
| LB / RB | Sidestep |
| X | Light punch |
| Y | Heavy punch |
| A | Light kick |
| B | Heavy kick |
| Menu | Rematch |

Hold the stick away from the opponent to block. Crouch ducks high attacks. Crouch plus a kick is a low. Toward plus heavy punch launches. Double-tap forward to dash.

**Keyboard, Shen:** A / D move, W jump, S crouch, Q / E sidestep, F light punch, R heavy punch, G light kick, T heavy kick.  
**Keyboard, Kaiser:** arrow keys, comma / period sidestep, H punch, Y heavy punch, J kick, U heavy kick.

## Kela Man

Author: Timi Hyttinen  
Folder: `KelaMan/`  
Scene: `Assets/Scenes/SampleScene.unity`

Two-stage side-scrolling platformer. Reach the KELA sign before the timer runs out. Spikes and gaps send you back. Clearing stage 1 starts stage 2.

**Controller**

| Input | Action |
| --- | --- |
| Left stick or D-pad | Move |
| A | Jump (hold for a higher jump) |

**Keyboard:** A / D or arrows move, Space / W / Up jump, R restarts from stage 1.

## Falling Grove

Author: tut-morimoto  
Folder: `FallingGrove/`  
Scene: `Assets/Scenes/Survival.unity`

Forest survival score attack. Stay alive, grab coins, and watch the hazards get meaner: bomb acorns, mud after score 20, bees after score 70, and mushrooms that chase you. You have 5 HP.

On the title screen press **A** or **Menu** (or Space / Enter) to start. The same buttons restart after a game over.

**Controller**

| Input | Action |
| --- | --- |
| Left stick or D-pad | Move |
| A | Jump, and start / play again |
| Menu | Start / play again |
| B or View | Cancel |

**Keyboard:** WASD or arrows move, Space jumps, Enter starts.

## Breath of the Maze

Author: tut-morimoto  
Folder: `BreathOfTheMaze/`  
Scene: `Assets/Scenes/Game.unity`

Top-down puzzle maze with a timer. Six Night levels. Reach the torii exit. Pick up keys to open matching doors, push blocks onto pressure plates, and avoid the patrolling demons. Your best level time and best full run are saved.

Press **Y** any time to show the control card for a few seconds.

**Controller**

| Input | Action |
| --- | --- |
| Left stick or D-pad | Move, and push blocks |
| A or Menu | Next level after you clear one |
| B or View | Restart the level |
| Y | Show controls |

**Keyboard:** WASD or arrows move, Space goes to the next level, R restarts, H or Tab shows controls.

## Moomin Trail

Author: tut-morimoto  
Folder: `MoominTrail/`  
Scene: `Assets/Scenes/Game.unity`

Learn-to-code puzzle. Ten valley levels. You do not steer the character directly. You build a short program (Forward, Turn Left, Turn Right, Repeat, If Wall Ahead) and then run it so the explorer gets home and collects berries.

**Controller**

| Input | Action |
| --- | --- |
| Left stick or D-pad | Move the cursor between buttons |
| A | Confirm the highlighted button, Run, or Next level |
| B | Stop a running program, or open Levels |
| X | Step one command |
| Y | Undo |
| LB | Add Forward |
| RB | Add Turn Right |
| A or B on the results screen | Back to level select |
| B on level select | Resume the current level |

Turn Left, Repeat, If, and Clear are on screen. Move the cursor onto that button and press **A**.

**Mouse:** click the same buttons. On level select, click a level or move the cursor with the stick and confirm with **A**.

## Pallojahti

Author: Eetu  
Folder: `FPSGAME/`  
Scene: `Assets/Scenes/SampleScene.unity`

First-person arena. Walk up to the switch and press **E** to start. Orbs spawn in the arena. Shoot them with the AK-47 or cut them with the knife. The HUD counts how many you have collected. Press **E** at the switch again to stop and see the total.

This game reads the keyboard and mouse only. It does not read a controller.

**Keyboard and mouse**

| Action | Input |
| --- | --- |
| Move | `W A S D` or arrow keys |
| Look | Mouse |
| Jump | `Space` |
| Unlock or lock the cursor | `Esc` |
| AK-47 | `1` |
| Knife | `3` |
| Fire or slash | Left mouse button (hold to fire the rifle) |
| Stab | Right mouse button, with the knife out |
| Reload | `R` |
| Start or stop the round | `E`, while standing at the switch |
