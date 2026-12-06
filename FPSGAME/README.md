# Pallojahti

A first-person arena. Walk up to the switch and press **E** to start. Orbs spawn around you. Shoot them with the AK-47 or cut them with the knife. The HUD counts how many you have collected (`Terroristit`). Press **E** at the switch again to stop and see the total.

The arena, weapons, and HUD are built in code when you press Play. This folder is its own Unity project inside the Pixel Lab collection.

**Author:** Eetu

## Games in this collection

Open one game folder in Unity Hub, not the repo root. Install steps for the whole collection are in the [root README](../README.md).

| Game | Folder | Author |
| --- | --- | --- |
| Bug Squash | [`BugSquash/`](../BugSquash/README.md) | Sansika Kodithuwakku |
| Dragon Fist Champions | [`DragonFistChampions/`](../DragonFistChampions/README.md) | Henri Jokinen |
| Kela Man | [`KelaMan/`](../KelaMan/README.md) | Timi Hyttinen |
| Falling Grove | [`FallingGrove/`](../FallingGrove/README.md) | tut-morimoto |
| Breath of the Maze | [`BreathOfTheMaze/`](../BreathOfTheMaze/README.md) | tut-morimoto |
| Moomin Trail | [`MoominTrail/`](../MoominTrail/README.md) | tut-morimoto |
| **Pallojahti** (this folder) | `FPSGAME/` | Eetu |

## How to run

1. Open this folder in **Unity 6000.6.8f1** (see `ProjectSettings/ProjectVersion.txt`).
2. Open `Assets/Scenes/SampleScene.unity`.
3. Press **Play**. `GameBootstrap` builds the arena if the scene does not already contain a player.

The cursor locks when the game starts. Press **Esc** to free it, and **Esc** again to lock it. You have to be locked on to look, shoot, and swing the knife.

This game reads the keyboard and mouse only. A controller is not wired up.

## Controls

| Action | Keyboard / mouse |
| --- | --- |
| Move | `W A S D` or arrow keys |
| Look | Mouse |
| Jump | `Space` |
| Unlock or lock the cursor | `Esc` |
| AK-47 | `1` |
| Knife | `3` |
| Fire the rifle | Hold the left mouse button |
| Slash | Left mouse button, with the knife out |
| Stab | Right mouse button, with the knife out |
| Reload | `R` |
| Start or stop the round | `E`, while standing at the switch |

The rifle holds a magazine and reloads on `R`, or by itself when the magazine is empty. The on-screen line `1 AK-47, 3 puukko. R lataa lippaan.` is the same layout.

## How a round goes

- Before you press **E** at the switch, the round is stopped.
- Starting spawns a first set of orbs, then more appear until 18 are alive.
- Hitting an orb with the rifle or the knife collects it and adds one to the count.
- Stopping the round clears the remaining orbs and shows the total. **E** at the switch starts again.
