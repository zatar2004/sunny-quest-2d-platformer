# Sunny Platformer — Phase 1 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** One complete, polished, playable Sunny Land level (Level 1) with every core system: Foxy's movement, stomp + dash kills, 4 enemy types, gems/cherries/stars/crates/fire power-up, hearts and checkpoints, HUD, title, pause and level-complete screens, juice and audio.

**Architecture:** Game rules live in plain C# classes (motor, health, stomp rule, patrol, stats, progress, level parser, autotile, animation clock) covered by EditMode tests. Thin MonoBehaviours wire those to Unity physics, rendering and input. Levels are text layouts turned into regular Unity scenes (Tilemap + prefabs) by an editor builder, so the owner can repaint them later. Sprites are grid-sliced by an editor tool from PNGs that the owner edits in Aseprite.

**Tech Stack:** Unity 6000.6.0f1 (URP 2D), Input System, 2D Tilemap, Unity Test Framework, Unity CLI + Pipeline package to drive the live Editor.

**Spec:** `docs/superpowers/specs/2026-12-08-sunny-platformer-design.md`

## Global Constraints

- Art: Sunny Land assets only, copied from `D:\تنزيلات 2\aaa` into `Assets/Art/SunnyLand/...`. No other packs.
- Pixels: 16 pixels per unit, Point filtering, no compression, Pixel Perfect Camera at reference 384×216.
- Owner edits PNGs in Aseprite: slicing is by fixed grid per sheet (frame size recorded in `ArtSheets.cs`), so an edited PNG with the same frame size reimports cleanly.
- Every `MonoBehaviour` alone in a file named after its class.
- No lives: death respawns at the last checkpoint with full hearts.
- Hearts: 3. Invulnerability after a hit: 1.0 s.
- Trophy thresholds by gem ratio: Bronze ≥ 0.5, Silver ≥ 0.8, Gold = 1.0.

## Review Focus

1. Player falls out of the level (below the bottom row) → counts as death, respawn at checkpoint, never an endless fall. Test in Task 4 (`KillPlane_BelowLevel_TriggersRespawn` logic via `LevelBounds.IsBelow`).
2. Stomping two overlapping enemies in one frame, or getting hit on the same frame as a stomp → stomp wins and only one bounce happens. Test in Task 5 (`Stomp_TakesPriorityOverContactDamage`).
3. Dying while invulnerable or while the level-complete screen is up → no damage, no respawn. Test in Task 5 (`Health_IgnoresDamage_WhenLocked`).
4. Collecting the same gem twice (overlapping triggers / respawn) → counted once; collected gems stay collected after respawn. Test in Task 6 (`Stats_CountsEachGemIdOnce`).
5. Pausing during a dash or hit-stop → time resumes to the correct scale after unpause. Test in Task 8 (`TimeScaleStack_RestoresAfterPauseAndHitStop`).

---

### Task 1: Project setup, art import and slicing

**Files:**
- Create: `.gitignore` (Unity standard), `Assets/Game/Scripts/Runtime/Game.Runtime.asmdef`, `Assets/Game/Scripts/Editor/Game.Editor.asmdef`, `Assets/Game/Tests/EditMode/Game.Tests.EditMode.asmdef`
- Create: `Assets/Game/Scripts/Editor/ArtSheets.cs`, `Assets/Game/Scripts/Editor/ArtImporter.cs`
- Create: `Assets/Art/SunnyLand/**` (copied PNGs), `Assets/Audio/Music/*` (copied)
- Test: `Assets/Game/Tests/EditMode/ArtSheetsTests.cs`

**Interfaces:**
- Produces: `ArtSheets.All : IReadOnlyList<SheetSpec>`; `record SheetSpec(string AssetPath, int FrameW, int FrameH)`; menu `Tools/Sunny/Reimport Art` → `ArtImporter.ApplyAll()` sets PPU 16, Point, uncompressed, Multiple sprite mode, grid slices named `<file>_<index>`.
- Sprite naming: `foxy_0..foxy_71` (Foxy sheet 198×384 → 6 cols × 12 rows of 33×32).

- [ ] Step 1: `git init`, add Unity `.gitignore`, `unity pipeline install`, open the Editor (`unity open .`, `unity status --until-ready`).
- [ ] Step 2: Copy art: Foxy, Opossum, Eagle, Frog (idle+jump), Piranha Plant (base) + ball, Gem, Cherry, Star, Carrot, Classic Crates, Classic Spikes, Classic Terrain and Background (tileset/back/middle), Classic Prop Sheet, Enemy Death, Item Feedback, Fireball, Fireball Hit, HUD; music `platformer_level03_loop.ogg` (Phaser demo), `field.wav`, `fanfare_01.wav`.
- [ ] Step 3: Write failing test `ArtSheetsTests.EveryTextureDividesByItsFrameSize` — for each `SheetSpec`, load texture, assert `width % FrameW == 0 && height % FrameH == 0`; and `Foxy_Has72Slices` after `ApplyAll`.
- [ ] Step 4: Implement `ArtSheets` + `ArtImporter` (grid slicing via `ISpriteEditorDataProvider`, skipping fully transparent cells). Run tests → PASS.
- [ ] Step 5: Commit `feat: project setup and Sunny Land art import`.

### Task 2: Sprite animation

**Files:**
- Create: `Runtime/Animation/AnimationClock.cs`, `Runtime/Animation/SpriteClip.cs` (ScriptableObject: `Sprite[] frames; float fps; bool loop`), `Runtime/Animation/SpriteAnimator.cs`
- Test: `Tests/EditMode/AnimationClockTests.cs`

**Interfaces:**
- Produces: `static int AnimationClock.FrameAt(float elapsed, float fps, int count, bool loop)`; `SpriteAnimator.Play(SpriteClip clip, bool restart = false)`, `bool SpriteAnimator.IsFinished`.

- [ ] Step 1: Tests: `FrameAt(0,10,4,true)==0`, `FrameAt(0.25f,10,4,true)==2`, `FrameAt(0.45f,10,4,true)==0` (wrap), `FrameAt(1f,10,4,false)==3` (clamp).
- [ ] Step 2: Implement, run → PASS. Editor menu `Tools/Sunny/Build Clips` creates clips under `Assets/Game/Clips/` from slice ranges listed in `ArtSheets` (Foxy rows: idle, run, climb, crouch, jump(up=frame 0, fall=frame 1), hurt; enemies; VFX).
- [ ] Step 3: Commit `feat: sprite animation`.

### Task 3: Player motor (movement feel)

**Files:**
- Create: `Runtime/Player/MotorSettings.cs` (ScriptableObject), `Runtime/Player/PlatformerMotor.cs` (plain C#), `Runtime/Player/PlayerController.cs`, `Runtime/Input/GameInput.cs`
- Test: `Tests/EditMode/PlatformerMotorTests.cs`

**Interfaces:**
- Produces: `struct MotorInput { float MoveX; bool JumpPressed; bool JumpHeld; bool DashPressed; }`; `class PlatformerMotor(MotorSettings s)` with `Vector2 Tick(MotorInput input, bool grounded, float dt)`, `Vector2 Velocity`, `int Facing`, `bool IsDashing`, `void Bounce(float vy)`, `void Reset()`.
- Default `MotorSettings`: maxRun 9, groundAccel 90, groundDecel 110, airAccel 60, jumpHeight 4.2, timeToApex 0.38 (→ gravity 58.2, jumpVelocity 22.1), fallGravityMul 1.6, maxFall 22, jumpCutMul 0.5, coyote 0.10, jumpBuffer 0.12, dashSpeed 18, dashTime 0.15, dashCooldown 0.40, airDashes 1, stompBounce 14.

- [ ] Step 1: Tests: `Jump_WithinCoyoteTime_Succeeds` (0.08 s after leaving ground), `Jump_AfterCoyoteTime_Fails` (0.12 s), `BufferedJump_FiresOnLanding` (pressed 0.1 s before grounded), `ReleasingJump_CutsUpwardVelocity`, `Run_ReachesMaxSpeedWithoutOvershoot`, `Dash_OncePerAirTime_RechargesOnGround`, `Fall_ClampedToMaxFall`.
- [ ] Step 2: Implement motor; run → PASS.
- [ ] Step 3: `PlayerController`: Rigidbody2D (kinematic-free dynamic, gravityScale 0, interpolate), CapsuleCollider2D ~ 0.9×1.4 units, ground check by `Physics2D.BoxCast` on Ground layer, one-way platforms via `PlatformEffector2D`, picks clips from motor state, squash/stretch on jump/land, dust puff. Ladder: inside a `Ladder` trigger, Up/Down climbs at 5 u/s with gravity off and the climb clip; Jump leaves the ladder. `GameInput` wraps the project's `InputSystem_Actions` (Move, Jump=Space/A, Attack→Dash=Shift/X/B, Pause=Esc/Start).
- [ ] Step 4: Commit `feat: player motor and controller`.

### Task 4: Level layout, autotiling and scene builder

**Files:**
- Create: `Runtime/Level/LevelLayout.cs`, `Runtime/Level/AutoTile.cs`, `Runtime/Level/LevelBounds.cs`, `Editor/LevelSceneBuilder.cs`, `Assets/Game/Levels/level01.txt`, `Assets/Game/Themes/ClassicTheme.asset` (`LevelTheme`: 3×3 ground block origin, one-way tile, background layers)
- Test: `Tests/EditMode/LevelLayoutTests.cs`, `AutoTileTests.cs`

**Interfaces:**
- Produces: `LevelLayout LevelLayout.Parse(string text)` → `int Width, Height; bool IsSolid(int x,int y); bool IsOneWay(int x,int y); IReadOnlyList<Spawn> Spawns` (`record Spawn(char Kind, int X, int Y, int Id)`; y=0 is the bottom row). Legend: `#` ground, `=` one-way, `^` spikes, `H` ladder, `P` player, `G` gem, `C` cherry, `S` star, `F` fire power-up, `B` crate, `K` checkpoint, `E` goal, `o` opossum, `e` eagle, `f` frog, `p` piranha plant, `.`/space empty.
- `TileSlot AutoTile.Pick(bool up, bool down, bool left, bool right)` → one of 9 slots (TopLeft, Top, TopRight, Left, Fill, Right, BottomLeft, Bottom, BottomRight) from which sides are open.
- `bool LevelBounds.IsBelow(float y)` (kill plane = bottom − 2).
- Menu `Tools/Sunny/Build Level 01` → `Assets/Scenes/Level01.unity`.

- [ ] Step 1: Tests: `Parse_ReadsSizeAndFlipsY`, `Parse_AssignsUniqueIdsPerSpawn`, `Parse_RejectsMissingPlayerStart` (throws `FormatException`), `AutoTile_SurfaceIsTop`, `AutoTile_IsolatedColumnEdges`, `KillPlane_BelowLevel_TriggersRespawn`.
- [ ] Step 2: Implement; run → PASS.
- [ ] Step 3: Pick the 3×3 grass block and one-way tile indices in the Classic tileset by inspection; record in `ClassicTheme`.
- [ ] Step 4: Author `level01.txt` (~220×20 cells): tutorial beats in order — run, jump, one-way platforms, first opossum (stomp), gems trail, dash gap, checkpoint, eagle, crate with gems, frog, spikes, hidden star ×3 (one above, one behind a dash gap, one off a secret ledge), piranha plant, fire power-up, checkpoint, final run to goal. 150+ gems.
- [ ] Step 5: Builder creates Grid/Tilemaps (Ground with `TilemapCollider2D`+`CompositeCollider2D`, OneWay with effector, Decor), places prefabs, parallax layers, camera bounds. Build scene; open it; screenshot. Commit `feat: level layout and Level 01`.

### Task 5: Health, damage, stomp, dash attack, fire power-up, enemies

**Files:**
- Create: `Runtime/Combat/Health.cs` (plain C#), `Runtime/Combat/StompRule.cs`, `Runtime/Combat/PlayerHealth.cs`, `Runtime/Combat/Hazard.cs`, `Runtime/Combat/Fireball.cs`, `Runtime/Enemies/PatrolLogic.cs`, `Runtime/Enemies/Enemy.cs`, `Walker.cs` (opossum), `Flyer.cs` (eagle, sine hover + swoop when player within 6 units), `Hopper.cs` (frog, hop every 1.5 s toward player), `Shooter.cs` (piranha, shoots ball every 2 s when player within 9 units), `EnemyProjectile.cs`
- Test: `Tests/EditMode/CombatTests.cs`, `PatrolLogicTests.cs`

**Interfaces:**
- Produces: `class Health(int max, float invulnSeconds)`: `bool TryDamage(int amount, float now)`, `void Heal(int n)`, `void Refill()`, `int Current`, `int Max`, `bool IsDead`, `bool Locked`; event `Action<int> Changed`.
- `static bool StompRule.IsStomp(float playerVelY, float playerBottom, float enemyTop)` → true when falling (`velY < 0.1`) and `playerBottom >= enemyTop - 0.25`.
- `static int PatrolLogic.NextDir(int dir, bool wallAhead, bool groundAhead)`.
- `Enemy.Kill(Vector2 hitDir)` plays death VFX, hit-stop, +score; dash contact or fireball kills; stomp kills and calls `motor.Bounce(stompBounce)`.

- [ ] Step 1: Tests: `Health_InvulnerableAfterHit`, `Health_HealClampsToMax`, `Health_IgnoresDamage_WhenLocked`, `Stomp_OnlyWhenFallingFromAbove`, `Stomp_TakesPriorityOverContactDamage` (resolver `ContactResolver.Resolve(...)` returns `Stomp` when both apply), `Patrol_TurnsAtWallOrLedge`.
- [ ] Step 2: Implement; run → PASS.
- [ ] Step 3: Wire enemies, spikes, fire power-up (10 s, Dash button throws fireball instead, max 2 on screen). Play-mode check in Level 01. Commit `feat: combat and enemies`.

### Task 6: Collectibles, checkpoints, goal, progress

**Files:**
- Create: `Runtime/Items/LevelStats.cs`, `Runtime/Items/Collectible.cs` (gem/cherry/star/power-up kinds), `Runtime/Items/Crate.cs` (break by dash/stomp → 5 gems burst), `Runtime/Level/Checkpoint.cs`, `Runtime/Level/Goal.cs`, `Runtime/Core/ProgressStore.cs`, `Runtime/Core/IKeyValueStore.cs`, `Runtime/Core/PlayerPrefsStore.cs`
- Test: `Tests/EditMode/LevelStatsTests.cs`, `ProgressStoreTests.cs`

**Interfaces:**
- Produces: `class LevelStats(int totalGems)`: `bool CollectGem(int id)`, `void CollectStar(int index)` (0..2), `int Gems`, `int Stars`, `Trophy Trophy` (`enum Trophy { None, Bronze, Silver, Gold }`).
- `class ProgressStore(IKeyValueStore store)`: `LevelRecord Get(string levelId)`, `void Submit(string levelId, Trophy t, int stars)` keeps the best; `int TotalStars`.

- [ ] Step 1: Tests: `Stats_CountsEachGemIdOnce`, `Trophy_Thresholds` (49%→None, 50%→Bronze, 80%→Silver, 100%→Gold), `Progress_KeepsBestResult`, `Progress_RoundTripsThroughStore`.
- [ ] Step 2: Implement; run → PASS.
- [ ] Step 3: Wire pickups (item-feedback VFX, bob animation, magnet pull within 1.2 units), checkpoints (flag VFX, saves respawn point), goal (locks health, shows results). Commit `feat: collectibles and progress`.

### Task 7: Camera, parallax and juice

**Files:**
- Create: `Runtime/FX/CameraRig.cs` (follow with 2.5-unit look-ahead, vertical dead-zone, clamp to level bounds, PixelPerfectCamera 384×216 PPU 16), `Runtime/FX/Parallax.cs`, `Runtime/FX/ScreenShake.cs`, `Runtime/FX/HitStop.cs`, `Runtime/Core/TimeScaleStack.cs`
- Test: `Tests/EditMode/TimeScaleStackTests.cs`

**Interfaces:**
- Produces: `class TimeScaleStack`: `int Push(float scale)`, `void Pop(int handle)`, `float Current` (minimum of active entries, 1 when empty). `HitStop.Do(float seconds = 0.06f)`, `ScreenShake.Shake(float amplitude, float seconds)`.

- [ ] Step 1: Test `TimeScaleStack_RestoresAfterPauseAndHitStop` (push pause 0, push hitstop 0.05, pop hitstop → 0, pop pause → 1).
- [ ] Step 2: Implement; run → PASS. Shake on hurt (0.25, 0.2 s) and stomp (0.1, 0.1 s); hit-stop on kills. Commit `feat: camera and juice`.

### Task 8: UI, menus, audio, game flow

**Files:**
- Create: `Runtime/UI/Hud.cs` (hearts, gem counter, 3 star slots, fire timer), `Runtime/UI/PauseMenu.cs`, `Runtime/UI/ResultsScreen.cs` (gem count tally, trophy, stars, Continue/Retry), `Runtime/UI/TitleScreen.cs`, `Runtime/Core/GameFlow.cs` (scene loading, fade), `Runtime/Audio/AudioManager.cs`, `Editor/SfxSynth.cs` (generates jump, gem, stomp, hurt, dash, checkpoint, crate, fireball WAVs into `Assets/Audio/Sfx/`), `Editor/TitleSceneBuilder.cs`
- Test: `Tests/EditMode/SfxSynthTests.cs` (`Generate_ProducesNonSilentClip_OfExpectedLength`)

**Interfaces:**
- Consumes: `Health.Changed`, `LevelStats`, `ProgressStore`, `TimeScaleStack`.
- Produces: `AudioManager.PlaySfx(SfxId id)`, `AudioManager.PlayMusic(AudioClip clip)`; scenes `Title.unity` → `Level01.unity`, both in Build Settings.

- [ ] Step 1: Write test; implement `SfxSynth`; generate clips; run → PASS.
- [ ] Step 2: Build HUD/menus with uGUI on a pixel font-free layout using HUD sprite + numbers (TextMeshPro default font), Title with Classic background and "Press any button". Music: Level = `platformer_level03_loop`, Title = `field`, Results = `fanfare_01`.
- [ ] Step 3: Commit `feat: UI, audio and game flow`.

### Task 9: Verify

- [ ] Step 1: Run all EditMode tests via `unity test` (Editor closed) or Test Runner command → all PASS.
- [ ] Step 2: Enter Play mode from `Title.unity`, play through Level 01 with scripted input checks (player moves, gem count rises, enemy dies on stomp, respawn works, results screen shows), capture screenshots, read console: zero errors.
- [ ] Step 3: Commit `chore: phase 1 verified`.
