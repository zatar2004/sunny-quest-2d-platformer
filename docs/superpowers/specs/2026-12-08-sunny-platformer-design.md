# Sunny Platformer — Design (approved 2026-12-08)

## Intent
A simple, polished 2D side-scrolling platformer built in stages (levels). The player walks/runs,
kills monsters, and collects items. It should have the *feel* of Rayman Legends (fluid,
responsive movement, collectibles everywhere, hidden secrets, end-of-level trophy) while being
an original game built entirely from the **Sunny Land** pixel-art assets.

The owner will keep editing the sprite images in **Aseprite** later, so the art pipeline must
keep working when PNGs are edited in place.

## Goals
- Tight, forgiving movement that feels good (acceleration, variable jump, coyote time, jump buffer).
- Kill enemies by stomping and by a dash attack; a fireball power-up.
- Collectibles: gems (score + trophy), cherries (heal), 3 hidden stars per level (unlock), crates.
- 3 hearts, checkpoints, no lives (respawn at last checkpoint).
- Title menu, pause menu, level-complete screen with gem trophy, HUD.
- Juice: screen shake, hit-stop, squash & stretch, particles, parallax backgrounds.
- Pixel-perfect camera.

## Non-goals (for now)
- Copying Rayman Legends' characters, names, levels or art.
- Online features, mobile controls, localization.

## Anti-goals
- Mixing other asset packs into the game so the art style clashes.
- An art pipeline that breaks when the owner edits PNGs in Aseprite.

## Constraints
- Engine: the existing Unity project at `D:\my projects\2d game jihad` (Unity 6, URP 2D,
  Input System, 2D Tilemap, Aseprite importer installed).
- Art: Sunny Land assets from `D:\تنزيلات 2\aaa` copied to `Assets/Art/SunnyLand/...`.
- Sprite edits must keep the same frame size so sheet slicing stays valid.
- Audio: only 8 background/jingle WAVs exist; SFX are missing (placeholder/generated for now).

## Approaches considered
1. **Code-built levels from text layouts + generated Tilemaps (chosen).** Levels are authored as
   text maps; an editor tool turns them into normal Unity scenes with Tilemaps and prefabs.
   Fast for the builder to author, and the result is a regular scene the owner can repaint
   in the Tile Palette.
2. Hand-painting every level in the Unity editor. Best control, but very slow to do without a
   human at the editor.
3. Pure runtime generation (no scenes). Fast, but the owner could not edit levels visually.

## Decided by the owner
- Sunny Land assets only; hero is Foxy.
- Stomp + dash attack + fireball power-up; gems/cherries/stars/crates; 3 hearts, checkpoints.
- Levels: Forest (tutorial), Jungle, Mushroom Forest, Winter, Lava, Dragon boss.
- Phase 1 = one complete, polished level with all systems; then the remaining levels.

## Left to the builder
- Exact tuning numbers, enemy behaviours, level layouts, UI layout, SFX sources.
