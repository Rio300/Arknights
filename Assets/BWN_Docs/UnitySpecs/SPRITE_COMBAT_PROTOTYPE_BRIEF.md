# Sprite Combat Prototype Brief

> Superseded Note - 2026-05-25
>
> This was the first-pass prototype brief. For the current implementation state, read `SPRITE_COMBAT_CURRENT.md` first. Keep this file only for original intent and initial scope.

Last updated: 2026-05-23

## Purpose

Build a separate Unity prototype to test the new sprite-based combat direction.

This is not a replacement for the current PartySetup/BattleScene flow yet. It is a fast validation scene for:

- SD character sprite readability
- Sprite animation workflow
- 2.5D battlefield feel
- Search range / auto attack loop
- Mobile-friendly tactical defense potential

## Current Direction

The project may move away from full 3D models. Current resource reality strongly favors sprite/portrait-based presentation.

Confirmed art experiment:

- Seoha SD sprite sheets are being generated externally.
- Available or planned states:
  - idle
  - walk
  - attack
  - die
  - next recommended: hit

The visual direction is:

- SD 2D sprite character
- 3/4 front view
- Chroma-key green background or transparent PNG
- 2.5D battlefield
- Characters move on Unity world coordinates
- Sprite animation handles visual state

## Important Constraint

Do not overwrite or heavily refactor the existing `PartySetup` / `BattleScene` prototype.

Create a separate test scene:

```text
Assets/Scenes/SpriteCombatPrototype.unity
```

Use isolated prototype scripts if needed:

```text
Assets/Scripts/Prototype/SpriteCombat/
```

## First Prototype Goal

One playable test loop:

1. Seoha starts at a deployment anchor.
2. Enemy dummy spawns at the right side.
3. Enemy walks along a simple path toward the left/base.
4. Seoha detects enemy inside search range.
5. Seoha attacks automatically.
6. Attack animation plays.
7. Enemy HP decreases.
8. Enemy dies or reaches base.
9. Seoha returns to idle.

## Minimum Scene Elements

- Orthographic camera.
- Simple 2D/2.5D floor plane or flat background.
- Seoha sprite object.
- Enemy dummy sprite/object.
- Enemy path start and end points.
- Deployment anchor for Seoha.
- Search range gizmo or visible circle.
- Very simple HP display or debug text.

## Sprite Import Workflow

Expected input assets:

```text
Assets/Art/Characters/Seoha/SpritePrototype/
```

Suggested filenames:

```text
seoha_idle_4f.png
seoha_walk_4f.png
seoha_attack_4f.png
seoha_die_4f.png
seoha_hit_4f.png
```

If images still have green chroma-key backgrounds:

- Prefer converting them to transparent PNGs before final import.
- For fast testing, Unity sprite alpha cleanup can be done later.

Unity setup:

- Texture Type: Sprite (2D and UI)
- Sprite Mode: Multiple
- Slice each sheet into 4 frames.
- Pivot: Bottom Center
- Filter Mode: Bilinear or Point depending visual test result.
- Compression: None for prototype clarity.

## Suggested Animator States

- `Idle` - loop
- `Walk` - loop
- `Attack` - non-loop, returns to Idle/Walk
- `Die` - non-loop
- Optional: `Hit` - non-loop

Suggested parameters:

```text
bool IsMoving
trigger Attack
trigger Hit
trigger Die
```

## Prototype Scripts

Suggested scripts:

```text
SpriteCombatPrototypeController.cs
SpriteAgentController.cs
SpriteEnemyController.cs
SpriteHealth.cs
```

Keep code simple and local to the prototype.

### SpriteAgentController

Responsibilities:

- Hold references to Animator.
- Track search range.
- Find nearest living enemy.
- Trigger attack when enemy is in range and attack cooldown is ready.
- Play attack animation.
- Apply damage at attack timing.
- Return to idle.

### SpriteEnemyController

Responsibilities:

- Move from path start to path end.
- Expose HP/living state.
- Die when HP reaches 0.
- Notify prototype controller if it reaches base.

## Combat Rules For Test

Keep numbers temporary:

```text
Seoha attack range: 4
Seoha attack cooldown: 1.2 sec
Seoha damage: 25
Enemy HP: 100
Enemy move speed: 1.2
Base HP: 3
```

No skill system, no PartySetup integration, no full LaneDefenseManager integration for the first pass.

## Validation Checklist

The prototype is successful if:

1. Seoha idle anim loops.
2. Enemy walks toward base.
3. Seoha detects enemy in range.
4. Seoha attack anim plays.
5. Damage is applied once per attack.
6. Enemy dies after repeated attacks.
7. Seoha returns to idle.
8. Console has no errors.
9. The sprite remains readable at mobile-like camera distance.

## Out Of Scope For First Pass

- Full 3D models.
- Final combat balance.
- Existing BattleScene rewrite.
- PartySetup integration.
- Multiple agents.
- Multiple lanes.
- Final UI.
- Resource/addressable pipeline.
- Polished effects.

## Recommended Next Step After First Pass

If the loop feels good:

1. Add a hit animation.
2. Add one enemy sprite sheet.
3. Add deployment drag/tap.
4. Add a simple wave spawner.
5. Add a small mobile UI layer.
6. Decide whether this direction replaces or merges with the current line-defense prototype.

## Implementation Result - 2026-05-23 (?몄뀡 1)

Completed in the first map/combat prototype pass:

- Waypoint path and enemy movement.
- Click-to-deploy and remove Seoha across 4 deployment slots.
- Automatic attack loop against the nearest enemy inside range.
- Basic HUD: Base HP, Kill count, Spawn count.

## Scale Calibration Result - 2026-05-23 (?몄뀡 2)

Completed scale validation at 1920횞1080:

- Camera OrthoSize: **5.5**
- Seoha at 1.92 world units = **17.4% of screen height** (target 12??8%) ??- Map: ~10.2 횞 5.7 character tiles, comparable to Arknights standard maps
- Enemy traversal time: 16.7 seconds at speed 1.2
- All scene elements now use `WS(worldUnits)` helper for sprite-PPU-independent sizing
- Actual Seoha sprite confirmed working in Play mode at correct scale

Current prototype value:

- Scale and map layout are validated for Arknights-style mobile TD.
- The next focus is art quality: chroma key removal and enemy sprites.

Recommended next milestone:

1. Remove green chroma-key background from all Seoha sprite sheets (re-export as transparent PNG).
2. Add one enemy sprite set to replace the red placeholder box.
3. Add Seoha hit animation (`seoha_hit_4f.png` + Hit trigger parameter).
4. Improve path/slot/range visual indicators for mobile readability.
5. Re-evaluate OrthoSize after real sprites are in (transparent margins reduce apparent character size).

