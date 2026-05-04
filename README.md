# Gravity Courier

Gravity Courier is a stylized 3D Unity WebGL movement platformer and time-trial delivery game. You play Bolt-9, a courier robot racing across broken floating sky-city ruins to deliver unstable gravity cores before they overload.

## Features

- 18 campaign levels across four districts: Skyport Ruins, Railworks, Stormline, and The Broken Core.
- Data-driven runtime level generation from C# definitions instead of hand-placing hundreds of scene objects.
- Third-person CharacterController movement with acceleration, coyote time, jump buffering, boost, double jump unlock, recharge rings, gravity pads, wind zones, boost pads, launch pads, and checkpoints.
- Gravity core pickup, delivery timer, active delivery gates, rank calculation, level complete flow, ending text, local achievements, and PlayerPrefs save data.
- Courier Rush replay mode with twelve handcrafted room templates shuffled into a fair semi-random route.
- Low-poly generated visuals, glowing materials, particles, camera shake, synth audio clips, HUD, pause menu, settings, controls, level select, achievements, credits, and assist options.

## Controls

- `W/A/S/D`: move
- `Space`: jump
- `Shift`: boost
- `E`: pick up or deliver core
- `R`: restart from checkpoint
- `Esc`: pause
- `M`: mute
- `Tab`: objective info
- `Mouse`: camera look
- `C`: reset camera
- `Q` / arrow keys: keyboard camera fallback

## Gameplay Loop

Start on a floating platform, reach the orange gravity core, press `E` to pick it up, then race to the teal delivery gate before core stability expires. Optional data chips improve completion, memory logs reveal story fragments, checkpoints preserve safe respawn positions, and each completion saves best time, rank, chips, and unlock progress.

## Campaign

The campaign has 18 levels:

- Levels 1-5: Skyport Ruins, basic movement, boost gaps, checkpoints, simple lasers. Level 5 unlocks double jump.
- Levels 6-10: Railworks, moving platforms, boost pads, launch pads, crushers, spinner hazards. Level 10 unlocks recharge rings.
- Levels 11-14: Stormline, wind zones, storm arcs, falling platforms, gravity pads. Level 14 unlocks stronger boost.
- Levels 15-18: The Broken Core, combined hazards and final stabilization sequence.

## Courier Rush

Courier Rush builds one run from twelve handcrafted room templates: gap chain, boost sprint, moving platform timing, laser hallway, wind jump, falling route, launch staircase, gravity curve, spinner room, chip risk route, vertical climb, and a mixed hard room. Score is based on rooms cleared, time, chips, deaths, and damage. Best score saves locally.

## Opening In Unity

Open this folder as a Unity project:

`/Users/levismith/Documents/Codex/2026-05-04/you-are-codex-acting-as-a-2`

Recommended editor: Unity `6000.3.14f1` or newer Unity 6 with WebGL Build Support installed.

Required modules/packages:

- WebGL Build Support
- Built-in Render Pipeline
- Unity UI / uGUI
- Physics, Audio, Particle System, JSON serialization modules

## Running In Editor

Open `Assets/Scenes/Boot.unity` and press Play. Boot initializes save/audio systems and loads MainMenu. If scenes need regeneration, use:

`Tools/Gravity Courier/Setup Project`

## Building WebGL

Menu:

`Tools/Gravity Courier/Build WebGL`

Script:

`./scripts/build-webgl.sh`

Expected output:

```text
Builds/WebGL/GravityCourier/
  index.html
  Build/
  TemplateData/
```

The build script calls:

```bash
/Applications/Unity/Hub/Editor/6000.3.14f1/Unity.app/Contents/MacOS/Unity -quit -batchmode -nographics -projectPath "$PROJECT_DIR" -executeMethod GravityCourier.EditorTools.WebGLBuild.Build
```

## Uploading To itch.io

After a successful WebGL build:

```bash
butler push Builds/WebGL/GravityCourier squipy411/gravity-courier:html5 --userversion 1.0.0
```

Or run:

`./scripts/upload-itch.sh`

Game page:

https://squipy411.itch.io/gravity-courier

## Save Data

Save data uses `PlayerPrefs`, which is WebGL-safe. It stores unlocked levels, completed levels, best times, best ranks, chips, memory logs, achievements, Courier Rush best score, settings, assist toggles, and hard mode unlock state.

To reset progress in-game, start a New Game from the main menu. Developers can also clear the PlayerPrefs key `GravityCourier.Save.v1`.

## Editing Levels

Campaign levels live in:

`Assets/Scripts/Levels/LevelDatabase.cs`

Each `LevelDefinition` contains:

- ID, name, district, difficulty, delivery time, rank thresholds
- player start, core pickup, delivery gate
- platforms, moving platforms, falling platforms
- checkpoints, data chips, memory logs
- boost pads, launch pads, wind zones, gravity pads, recharge rings
- lasers, crushers, storm arcs, spinning hazards
- tutorial and story text

To add or tune a level, edit the route steps or add definitions directly to the level lists. Runtime spawning happens in `Assets/Scripts/Levels/LevelBuilder.cs`.

Courier Rush rooms live in:

`Assets/Scripts/Modes/CourierRushDatabase.cs`

## Tuning Movement

Movement settings are in:

`Assets/Scripts/Player/PlayerMovement.cs`

Useful fields include `moveSpeed`, `acceleration`, `deceleration`, `airControl`, `jumpHeight`, `gravity`, `maxFallSpeed`, `boostSpeed`, `boostDuration`, and `boostCooldown`.

## WebGL Performance Notes

The game uses Unity primitives, generated materials, small levels, modest particles, one main camera, simple lights, no large textures, no native plugins, no backend, no cloud saves, and no copyrighted assets.

## Troubleshooting

Compile errors:

- Open Unity Console and fix the first C# error first.
- Run `Tools/Gravity Courier/Setup Project` after scripts compile.
- If Unity UI is missing, ensure `com.unity.ugui` is available.

WebGL build errors:

- Confirm WebGL Build Support is installed for the active editor.
- Confirm `Assets/Scenes/Boot.unity`, `MainMenu.unity`, and `Game.unity` are listed in Build Settings.
- Try disabling compression or using decompression fallback through the editor setup.

Butler upload errors:

- Confirm the WebGL build contains `index.html`, `Build/`, and `TemplateData/`.
- Confirm `butler` is logged in.
- Re-run:

```bash
butler push Builds/WebGL/GravityCourier squipy411/gravity-courier:html5 --userversion 1.0.0
```

Unity batch-mode issue observed in this environment:

- Unity `6000.3.14f1` is installed with WebGL support, but batch mode repeatedly failed on the local licensing client with `Unsupported protocol version '1.18.1'`, package entitlement failures, and then an IL post-processor socket loop: `Can't find file /tmp/ilpp.sock-...`.
- Opening Unity Hub and refreshing/signing into the Unity license client should be the first fix before retrying `./scripts/build-webgl.sh`.

## Credits

All code, gameplay systems, level data, generated materials, procedural visuals, and synthesized audio are original/generated for this project. No paid asset packs, copyrighted music, ripped models, trademarked characters, backend services, databases, or cloud saves are used.
