# Bug Squash: Sprint Survival

A story-driven, top-down 2D arena shooter built entirely in C# for Unity. You play **Dev**, a developer who has to ship *Project Phoenix* by Friday. Walk across the **sprint map**, enter each of the five phases — **Requirements, Design, Implementation, Testing, Deployment** — survive two waves of bugs, then defeat the phase's **boss bug**. Story dialogue with character portraits plays before each level, before each boss and after each victory.

Everything (camera, arena, map, animated characters, sound effects, UI) is built in code at runtime. There are no required art or audio assets, prefabs, tags, layers or third-party packages. Gamepads are supported, including vibration. An optional forest backdrop can be added for the map (see below).

This folder is its own Unity project inside the Pixel Lab collection. **Author:** Sansika Kodithuwakku.

## Games in this collection

Open one game folder in Unity Hub, not the repo root. Install steps for the whole collection are in the [root README](../README.md).

| Game | Folder | Author |
| --- | --- | --- |
| **Bug Squash** (this folder) | `BugSquash/` | Sansika Kodithuwakku |
| Dragon Fist Champions | [`DragonFistChampions/`](../DragonFistChampions/README.md) | Henri Jokinen |
| Kela Man | [`KelaMan/`](../KelaMan/README.md) | Timi Hyttinen |
| Falling Grove | [`FallingGrove/`](../FallingGrove/README.md) | tut-morimoto |
| Breath of the Maze | [`BreathOfTheMaze/`](../BreathOfTheMaze/README.md) | tut-morimoto |
| Moomin Trail | [`MoominTrail/`](../MoominTrail/README.md) | tut-morimoto |
| Pallojahti | [`FPSGAME/`](../FPSGAME/README.md) | Eetu |

## Controls

Keyboard/mouse and gamepad work everywhere and can be mixed. Button hints on screen switch to whichever device you used last, using Xbox names (A, B, X, Y) or PlayStation names (Cross, Circle, Square, Triangle) for DualShock/DualSense pads.

| Action | Keyboard / mouse | Gamepad |
| --- | --- | --- |
| Move | `W A S D` / arrow keys | Left stick |
| Aim | Mouse | Right stick (without it, the hero aims where it walks) |
| Shoot (hold) | Left mouse button / `Space` | Right trigger, or push the right stick past 60% (twin-stick) |
| Switch weapon (in a level) | `Q` / `E`, `1`–`5`, mouse wheel | LB / RB (L1 / R1) |
| Pause / resume | `Esc` | Menu / Options (or B / Circle to resume) |
| Next dialogue line | `Space` / `Enter` / click | A / Cross |
| Skip dialogue | `Esc` | Menu / Options |
| Choose a level on the map | `A D` / left-right arrows / click a node | D-pad / left stick |
| Start / primary button | `Enter` | A / Cross |
| Back from the map | `Esc` | B / Circle |
| Map / menu (secondary button) | `M` | Y / Triangle |
| Restart level (pause screen) | `R` | X / Square |
| Toggle sound (menu, pause) | `N` | LB / L1 |
| Toggle vibration (menu, pause) | `V` | RB / R1 |

## Sound and vibration

All sound effects are synthesized from code when the game starts, so there are no audio files. `SoundSynth` mixes oscillator layers into samples, and the recipes live in `Assets/Scripts/SoundLibrary.cs`.

- **Combat:** blaster shots (higher-pitched during rapid fire), bug hits and squishes, a heavier crunch for tanks, player hurt and death, pickups, and a wave alarm.
- **Bosses:** each boss roars at its own pitch when the fight starts and again when it enrages. Every attack has a sound: a warning beep before it, then a charge whoosh, a radial-burst boom, volley shots, teleport zips (out and back in) or a summoning warble. Hits on the boss make a metallic clank, and its defeat is a long explosion.
- **Story and UI:** dialogue plays typewriter voice blips (deep for bosses, mid for Dev, high for the narrator), plus sounds for map moves, confirm/back, and jingles for level complete, game over and victory.

On a gamepad, **vibration** pulses for shooting (a light tick), hitting and squashing bugs, tank kills, getting hurt, dying, pickups, boss roars, charges, radial bursts, boss hits, enrage and boss defeat. It stops whenever you pause, enter dialogue or leave the level.

### Vibration on macOS (native plugin)

Unity's Input System only supports Xbox controller rumble on Windows. On a Mac, vibration goes through a small native plugin, `Assets/Plugins/macOS/BugSquashHaptics.bundle`, which uses Apple's GameController and CoreHaptics frameworks (Xbox One/Series over Bluetooth, DualSense, DualShock 4 and others, macOS 11+). If the plugin is missing or the controller has no haptics, the game falls back to the Input System without errors.

The plugin's source and build script are in `Assets/Plugins/macOS/Source~` (Unity ignores folders ending in `~`). To rebuild it after changing the source, you need Xcode:

1. Run `bash "Assets/Plugins/macOS/Source~/build.sh"`.
2. Restart Unity, because the Editor keeps a loaded native plugin in memory.

Sound and vibration can each be turned off on the main menu or pause screen. The choice is saved.

## Story and levels

Each level is two waves of bugs followed by a boss. Levels unlock in order, and progress is saved.

| # | Phase | Waves | Boss | Boss attacks |
| --- | --- | --- | --- | --- |
| 1 | Requirements | Kickoff, Stakeholder Feedback | Scope Creep (24 HP) | Summon bugs, radial burst |
| 2 | Design | Whiteboard, Bikeshedding | Spaghetti Architect (34 HP) | Aimed volley, radial burst, charge |
| 3 | Implementation | Sprint Start, Crunch | Null Pointer (44 HP) | Teleport, aimed volley, charge |
| 4 | Testing | Regression, Edge Cases | Flaky Test (54 HP) | Teleport, radial burst, summon bugs |
| 5 | Deployment | Release Candidate, Friday Deploy | Merge Conflict (70 HP) | Charge, radial burst, aimed volley, summon bugs |

Bosses cycle through their attacks in order. They flash a red warning ring before each attack and are invulnerable while teleporting. Below half health they **enrage**, and the time between attacks drops to 60%. The exact attack lists and dialogue are in `Assets/Scripts/Core/LevelCatalog.cs`.

## Weapons

Dev starts with the Debugger. Each completed level unlocks the next weapon, so the final level can be played with all five. The weapon bar at the bottom of the HUD shows every slot, the selected weapon, and which level unlocks each locked one. The level-complete screen announces a new weapon. Your last chosen weapon is kept between levels.

| Slot | Weapon | Unlocked by | How it plays |
| --- | --- | --- | --- |
| 1 | Debugger | Start | Reliable single shots, 4 per second. |
| 2 | Refactor | Level 1 | Shotgun: 5 pellets in a 40° fan, short range. Best up close against swarms. |
| 3 | Stack Trace | Level 2 | Fast piercing beam, 2 damage, passes through up to 5 bugs in a line. |
| 4 | Unit Test | Level 3 | Two homing seekers that steer toward the nearest bug. |
| 5 | Rollback | Level 4 | Slow charge that explodes on impact or at the end of its range: 3 damage to everything within 1.6 units. |

Each weapon has its own colour, firing sound and rumble. The rapid-fire pickup speeds up whichever weapon is selected. Stats are in `WeaponCatalog` (`Assets/Scripts/Core/Weapons.cs`).

## Adaptive difficulty (threat level)

The game measures how well you play and adjusts itself. After every wave and boss fight it scores your performance from 0 to 1:

- **Accuracy** (30%): share of projectiles that hit something. 75% or better counts as full marks.
- **Damage avoided** (40%): how much of your 100 HP you kept.
- **Pace** (30%): clear time compared with a par time (wave: spawn time + 6 s; boss: 0.3 s per HP + 8 s).

A **skill rating** (0 to 1) then moves by `0.5 × (performance − 0.6)`, plus a small bonus for taking no damage, and drops by 0.15 when you die. It's a feedback loop: if you are cruising, the game gets harder until your performance settles around 60%; if you are struggling, it eases off.

**Each level has its own rating**, because a player can be strong in one level and weak in another. The first time you play a level, its rating starts from your **overall rating**. Every encounter then moves that level's rating by the full amount and the overall rating by half. Replaying a level uses the rating you earned there. The sprint map card shows each level's threat before you start it. All ratings are saved.

The level's rating scales the authored data. A new player starts at 0.35, which is exactly the authored difficulty:

| | Easiest (0) | Authored (0.35) | Hardest (1) |
| --- | --- | --- | --- |
| Number of bugs per wave | ×0.7 | ×1 | ×2 |
| Bug speed | ×0.8 | ×1 | ×1.45 |
| Time between spawns | ×1.3 | ×1 | ×0.6 |
| Boss HP / speed | ×0.75 / ×0.85 | ×1 | ×1.7 / ×1.3 |
| Time between boss attacks | ×1.25 | ×1 | ×0.6 |
| Boss attack power (burst projectiles, volley shots and bursts, summoned bugs) | ×0.8 | ×1 | ×1.6 |
| Boss enrage threshold (50% HP authored) | ×0.8 | ×1 | ×1.4 (enrages at 70% HP) |
| Boss projectile speed | ×0.85 | ×1 | ×1.4 |
| Pickup drop chance | ×1.5 | ×1 | ×0.6 |
| Points | ×0.8 | ×1 | ×1.75 |

**Bosses learn new attacks** as the threat rises: none up to Steady, +1 at Focused, +2 at Crunch, +3 at Hotfix Hell. They are added from attacks the boss doesn't already have, in this order: aimed volley, radial burst, summon, charge, teleport. The boss bar shows "ADAPTED +N".

**The final boss (Merge Conflict) is always tougher:** it learns one extra attack on top of that (teleport, at the authored difficulty). For players above the authored level it also gets up to 30% more HP and attack power.

The HUD shows the current level's **threat level**: Chill, Steady, Focused, Crunch or Hotfix Hell. When it changes, a toast and a short jingle tell you. Wave 2 already uses the rating updated after wave 1. **Reset** on the main menu resets all ratings. The logic is in `AdaptiveDifficulty` (`Assets/Scripts/Core/AdaptiveDifficulty.cs`).

## How to run

1. Open this folder in **Unity 6000.6.8f1** (see `ProjectSettings/ProjectVersion.txt`). It was developed against Unity 6 (6000.6).
2. Open any scene (e.g. `Assets/Scenes/SampleScene`) — an empty scene works too.
3. Press **Play**. `GameBootstrap` builds the game automatically.

To start over, choose **Reset** on the main menu (it appears once a level is completed). This clears level progress, weapon unlocks and the threat rating, but keeps the high score.

### Optional: forest backdrop for the sprint map

The map draws a procedural ground with trees and rocks. A copy of the free **Free Pixel Art Forest** pack is already in this project at `Assets/Free Pixel Art Forest`. The game does not use those files until they are placed in the Resources folder below.

1. Create the folder `Assets/Resources/Backdrops/Forest`.
2. Copy the pack's parallax layer sprites into that folder. Layers are drawn back to front in file-name order, so keep the pack's numbered names.
3. Make sure each texture's *Texture Type* is *Sprite (2D and UI)*.

`MapBackdrop` loads every sprite in that folder (`Backdrops/Forest`), scales the layers to fill the map, adds a parallax effect and a dark tint so labels stay readable. If the folder is empty or missing, the game falls back to the procedural ground.

> The Asset Store EULA does not allow redistributing the pack, so don't commit `Assets/Resources/Backdrops` to a public repository. The copy under `Assets/Free Pixel Art Forest` has the same limit.

### Running the tests

`Window > General > Test Runner > EditMode > Run All`. The tests live in `Assets/Tests/EditMode` and cover the pure game logic: health, scoring, wave progression, state transitions, the level catalog, level unlocking, dialogue sequencing, the typewriter effect, the boss attack scheduler, the sound synthesizer, adaptive difficulty and the weapon catalog and loadout.

## Gameplay rules

- **Player:** speed 6, 100 HP, 0.5 s of blinking invulnerability after a hit. Fire rate depends on the weapon (see Weapons).
- **Bugs:** chase the player and deal contact damage.

  | Type | Speed | HP | Size | Points | Contact damage |
  | --- | --- | --- | --- | --- | --- |
  | Normal | 2.0 | 1 | medium | 10 | 10 |
  | Fast | 3.5 | 1 | small | 15 | 8 |
  | Tank | 1.2 | 4 | large | 30 | 20 |

- **Feature pickups (green):** 25% drop chance per kill at the authored difficulty (scaled by the threat level). Circle = +20 HP; diamond = 10 s of rapid fire. They blink during their last 2 s and vanish after 8 s.
- **Waves:** a wave ends when all its bugs are dead; a 3 s "Wave X: Name" banner precedes each wave. After the last wave, the boss appears.
- **Bosses:** worth 200–800 points. Bugs a boss summons score points but don't count toward any wave. When a boss dies, the remaining bugs and enemy projectiles are cleared.
- **Score:** resets at the start of every level attempt. **High score:** stored with `PlayerPrefs` and saved when a level ends, when returning to the map or menu, and on quit.
- **Progress:** the number of completed levels is stored with `PlayerPrefs`. Completed levels can be replayed.

### Tweaking balance

- Levels, waves, bosses and dialogue: `LevelCatalog.CreateDefaultLevels()` in `Assets/Scripts/Core/LevelCatalog.cs`.
- Enemy stats and points: `EnemyDefinitions` in `Assets/Scripts/Core/EnemyDefinition.cs`.
- Everything else (player, bullets, pickups, boss attacks, map layout, animation, juice, sorting): `Assets/Scripts/GameConstants.cs`.

## Architecture

The code is split into two assemblies:

- **`BugSquash.Core`** (`Assets/Scripts/Core`, `noEngineReferences: true`) — plain C# rules with no Unity dependency, so they are unit-testable.
- **Assembly-CSharp** (`Assets/Scripts`) — MonoBehaviours and Unity glue that use Core.

```
GameBootstrap ──creates──> Camera + ScreenShake, Arena, WorldMap, GameManager, LevelDirector,
                           EnemySpawner, DialogueController, UI components
GameManager ──owns──> GameStateMachine, LevelProgress; drives the story flow:
    map ─► intro dialogue ─► waves ─► boss dialogue ─► boss fight ─► outro dialogue ─► result
LevelDirector ──owns per level──> EntityFactory, player, WaveProgression, Boss
    raises WavesCleared / BossDefeated / PlayerDied ──► GameManager
```

### Class overview

**Core (pure C#)**

| Class | Responsibility |
| --- | --- |
| `Health` | Hit points, damage, healing, death and invulnerability timer (time advanced via `Tick`). |
| `ScoreService` | Run score, points per enemy, live high score, saving through `IHighScoreStore`. |
| `IHighScoreStore` | Persistence abstraction (faked in tests). |
| `WaveConfig` | Data for one wave (enemy counts, spawn interval, speed multiplier). |
| `WaveProgression` | Active wave, enemies remaining, cleared/complete checks; optional hook that adjusts each wave as it starts. |
| `AdaptiveDifficulty` / `ISkillStore` | Skill rating, performance scoring, threat tiers, and scaled copies of waves and bosses. |
| `CombatStats` / `CombatTracker` | Shots, hits, damage taken and time for one encounter; par times. |
| `WeaponDefinition` / `WeaponCatalog` / `WeaponLoadout` | Weapon stats, the five weapons and their unlock order, the selected weapon and switching. |
| `GameStateMachine` / `GameState` | Allowed transitions between MainMenu, LevelSelect, Dialogue, Playing, Paused, LevelComplete, GameOver, Victory. |
| `EnemyType` / `EnemyDefinition(s)` | Per-type stats (speed, HP, size, points, contact damage). |
| `LevelConfig` / `LevelCatalog` | One level's waves, boss and dialogue; the five built-in levels. |
| `LevelProgress` / `ILevelProgressStore` | In-order unlocking and completion, saved through a store (faked in tests). |
| `BossDefinition` / `BossAttackScheduler` | Boss stats, look and attack list; when and which attack fires, plus enrage. |
| `DialogueLine` / `DialogueSequence` | A speaker and a line of text; stepping through and skipping a conversation. |
| `TypewriterText` | Reveals dialogue text character by character. |

**Runtime (Unity)**

| Class | Responsibility |
| --- | --- |
| `GameBootstrap` | `[RuntimeInitializeOnLoadMethod]` entry point; builds camera, arena, map, managers and UI. |
| `GameManager` | State machine host; story flow between map, dialogue and levels; progress and saving. |
| `LevelDirector` | Runs one level: player setup, wave flow, boss spawn, scoring, drops, teardown. |
| `DialogueController` | Plays a dialogue sequence with the typewriter effect; advance and skip input. |
| `WorldMap` / `WorldMapView` / `MapBackdrop` / `ParallaxLayer` | Sprint map: level nodes and path, walking hero, boss previews, optional forest backdrop. |
| `EntityFactory` | Constructs player, bugs, bosses, bullets, enemy projectiles and pickups (rig + trigger collider + kinematic body). |
| `CharacterRig` / `CharacterVisuals` / `BossVisuals` | Builds the hero, bugs and five bosses out of shape sprites. |
| `CharacterAnimator` / `CharacterEyes` | Procedural walk/idle bob, squash, limb swing, spin, jitter, flicker; blinking eyes that track a target. |
| `PlayerController` | Movement, arena clamping, aiming at the mouse. |
| `PlayerShooting` | Weapon switching, fire rate, multi-projectile spawning, rapid-fire buff. |
| `Bullet` | Weapon-driven projectile: straight or homing, damages each `IHittable` once, pierces, explodes; reports hits for accuracy. |
| `WeaponPresentation` / `DifficultyPresentation` | Colours, sounds and rumble per weapon; names, colours and messages per threat tier. |
| `PlayerPrefsSkillStore` | Saves the adaptive skill rating in `PlayerPrefs`. |
| `Enemy` | Chases the player, contact damage, hit flash, death pop. |
| `Boss` / `BossAttackExecutor` | Boss chase, health and defeat; telegraphed charge, radial burst, aimed volley, teleport and summon attacks. |
| `EnemyProjectile` | Boss bullets that damage the player. |
| `EnemySpawner` | Spawns a wave's bugs over time at the arena edge, away from the player; boss summons. |
| `Pickup` | Heal / rapid-fire effect, lifetime and expiry blink. |
| `HealthComponent` | MonoBehaviour adapter that ticks a `Health` model. |
| `Arena` | Draws floor/grid/walls; clamping and edge-spawn queries. |
| `SpriteFactory` | Runtime square, circle and bullet sprites, plus a white texture for UI. |
| `InputReader` | Single input access point with semantic actions (Confirm, Back, Pause, ...) for keyboard, mouse and gamepad; tracks the last used device. |
| `GamepadReader` | Gamepad sticks, buttons and rumble via the Input System (legacy joystick-button fallback). |
| `InputPrompts` | Keyboard / Xbox / PlayStation button names for on-screen hints. |
| `GameAudio` / `SoundLibrary` | Renders every sound into an `AudioClip` at startup and plays them through a voice pool; the synthesis recipes. |
| `Haptics` / `RumblePresets` | Fading gamepad vibration pulses; per-event strengths. |
| `MacNativeHaptics` | macOS bridge to the `BugSquashHaptics` native plugin (GameController + CoreHaptics rumble). |
| `GameFeedback` | One-line static access to sound and vibration for gameplay code. |
| `FeedbackSettings` | Sound / vibration on-off preferences saved in `PlayerPrefs`. |
| `ScreenShake`, `BlinkEffect`, `PopEffect` | Juice: camera shake, invulnerability blink, scale-tween death pop. |
| `UIHud` | IMGUI HUD: HP, score, best, level and wave, bugs remaining, threat meter, weapon bar, rapid fire, boss health bar, wave banner, threat toast. |
| `UIMenus` | IMGUI main menu and pause screen. |
| `UIResultScreens` | IMGUI game over, level complete and victory screens. |
| `UILevelSelect` | IMGUI overlay on the sprint map: node labels, progress and the selected level card. |
| `UIDialogue` / `UIPortrait` | IMGUI dialogue box with speaker name and animated portrait. |
| `UIStyles`, `GamePalette`, `GameConstants` | Type/spacing scale and drawing helpers, color system, tuning values. |
| `PlayerPrefsHighScoreStore` / `PlayerPrefsLevelProgressStore` | Store implementations using `PlayerPrefs`. |

### Design decisions

- **No tags/layers:** objects are identified with `GetComponent<T>()` (e.g. a bullet only reacts to an `IHittable`).
- **Version-safe physics:** all bodies are kinematic `Rigidbody2D` with trigger colliders, moved via `transform.position`; no `velocity`/`linearVelocity`.
- **Clean restarts:** each level's entities are parented under a single `Level` object that is destroyed when the level ends; the spawner, score and wave state are reset explicitly.
- **Frozen time for dialogue:** `Time.timeScale` is 0 while paused or in dialogue, so the arena freezes behind the dialogue box. Dialogue animates with unscaled time.

## Known issues

- **Input handling:** the spec asks for the legacy `Input` class, but this project (Unity 6 2D template) has *Active Input Handling* set to *Input System Package (New)*, where the legacy API throws. `InputReader` uses the legacy `Input` class whenever it is enabled (*Both* or *Input Manager (Old)*) and automatically falls back to the Input System package otherwise, so no editor change is needed. To force the legacy path, set *Project Settings > Player > Active Input Handling* to *Both*.
- **IMGUI accessibility:** IMGUI buttons are not reachable with Tab or the d-pad, so every menu action also has a keyboard and gamepad shortcut (shown in the button label). There are no screen-reader semantics, and hover states change instantly (no transitions).
- **Sound is the only cue for some events** (for example the boss attack warning beep also has a visual warning ring, but the wave alarm and enrage roar rely on the banner and HUD). There are no subtitles for sound effects.
- **Vibration depends on the platform and controller.** On Windows it needs the Input System package (enabled in this project). On macOS it needs the native plugin, which is only built for macOS 11+ and is ad-hoc signed: a distributed Mac build must be signed and notarized with your own Developer ID. Linux rumble is untested. With only the legacy Input Manager there is no right-stick aiming, and face-button numbers vary by platform.
- **Mac rumble takes a moment to start** after the game launches, while macOS discovers the controller. It retries automatically every pulse.
- **Fonts:** UI fonts are loaded from the OS (`JetBrains Mono`/`Menlo`/`Consolas` for headings, `Avenir Next`/`Segoe UI` for body). If none are installed (e.g. WebGL), Unity's default font is used.
- **Enemies can overlap** each other; there is no separation/steering between bugs.
- **No object pooling:** bullets and bugs are instantiated/destroyed, which is fine at this scale but creates GC churn.
- **Very fast objects** could tunnel through small colliders at extremely low frame rates, since movement is transform-based without continuous collision detection.
- **High score, level progress and the threat rating are stored in plaintext** in `PlayerPrefs` and can be edited by the player.
- **The AudioListener is not on the camera.** It sits on the off-screen `Feedback` object so its speaker gizmo doesn't appear in the middle of the Game view. All sounds are 2D, so this doesn't change how anything sounds. If you add 3D positional audio later, move the listener back to the camera and turn off Gizmos in the Game view instead.
- **Adaptive difficulty can be gamed** (for example by playing badly on purpose to lower the threat level). It's tuned for fun, not fairness; score multipliers reward higher threat levels so the high score still reflects skill.
- **Accuracy counts projectiles**, so the shotgun's outer pellets and seekers that expire lower your accuracy a little more than single shots do.
- **No music**, only sound effects; there is no volume slider, only on/off.
- **Forest backdrop:** the map can't check the pack's layer order beyond file names. If the layers look wrong, rename them so they sort back to front.
- **Quit** in the main menu stops Play Mode in the editor and calls `Application.Quit()` in builds (no effect in WebGL).
- The UI targets desktop landscape resolutions; on very narrow windows the HUD panels can overlap and the main menu switches to a compact layout.
