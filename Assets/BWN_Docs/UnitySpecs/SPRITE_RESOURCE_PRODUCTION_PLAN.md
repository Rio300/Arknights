# Sprite Resource Production Plan

Last updated: 2026-05-23

## Purpose

This document defines the first art production target for turning `SpriteCombatPrototype` from a functional prototype into a visually convincing combat mockup.

The goal is not full content production. The goal is to prove that SD sprite combat, a compact tactical defense map, and mobile camera scale can look good together.

## Current Target

Build one small chapter-1 combat scene using:

- 3 playable operators: Seoha, Irin, Soa
- 1 small chapter-1 map
- 1 basic enemy type
- Minimal combat effects and UI polish

This should be treated as the first "visual slice".

## Map Size Direction

Use a **small map**, not the current standard medium map.

Reason:

- The current prototype screenshot is a good medium-map scale test.
- For the first polished slice, a smaller map will make the screen feel denser and more finished with fewer assets.
- Mobile readability is easier to validate when units, paths, slots, and effects are close enough to inspect.

Recommended small map baseline:

```text
Resolution target: 1920 x 1080 landscape
Camera: Orthographic
OrthoSize: 5.0 to 5.5
Visible world height: 10.0 to 11.0 units
Normal operator height: 1.92 world units
Path count: 1 main route
Path length: 6 to 8 character tiles
Deployment slots: 3 to 5
Combat duration: 20 to 40 seconds
Camera movement: none for first slice
```

Small map layout should feel like a focused ambush point, not a full stage.

## Resource Scope

### Operators

Create the same minimum state set for each operator:

```text
idle_4f
walk_4f
attack_4f
hit_4f
die_4f
```

Recommended order:

1. Seoha cleanup and final import
2. Irin idle / attack / walk
3. Soa idle / attack / walk
4. Hit and die for Irin / Soa after scale validation

Seoha already has prototype sheets, so she should become the import and cleanup reference.

### Enemy

Create one chapter-1 enemy type:

```text
enemy_idle_4f
enemy_walk_4f
enemy_hit_4f
enemy_die_4f
```

Attack animation is optional unless the enemy can directly attack operators in this slice.

### Map

Create one small chapter-1 battlefield background:

```text
Map type: 2D/2.5D painted board
View: slightly top-down tactical view
Path: clearly readable from spawn to base
Deployment slots: visually distinct but not UI-heavy
Important props: billboard or simple foreground props only where needed
```

The map should not require 3D modeling. It can be a painted ground plate with a few separate prop sprites layered above it.

### Effects

Minimum effects:

```text
pistol_muzzle_flash_4f
hit_spark_4f
deploy_ring
range_circle
```

These can be simple and reused across operators for the first slice.

## Production Standard

Follow `SPRITE_ASSET_POLICY.md`.

Use AI generation master sheets first:

```text
2048 x 1024 px
4 horizontal frames
512 x 1024 px per frame
flat #00ff00 chroma-key or transparent background
fixed foot anchor
```

Runtime export can use either:

```text
Normal operator: 192 x 192 frame / 768 x 192 sheet
```

or a higher-resolution runtime sheet if the 192 px version loses too much detail.

World height is more important than pixel size:

```text
Normal operator target height: 1.92 world units
```

## Visual Slice Checklist

The first slice is successful when:

```text
[ ] Seoha, Irin, and Soa can be deployed together.
[ ] All three operators read clearly at mobile camera distance.
[ ] At least one enemy sprite replaces the red placeholder.
[ ] Chapter-1 small map replaces the grey prototype blocks.
[ ] Green chroma-key is removed or hidden in-game.
[ ] Operators attack enemies with readable muzzle / hit feedback.
[ ] Path, base, deployment slots, and range indicators are understandable.
[ ] The scene still runs with no console errors.
```

## Recommended Next Work Order

1. Finish Seoha as the quality bar.
2. Build the small map placeholder with final scale.
3. Add one real enemy sprite.
4. Produce Irin and Soa using Seoha's proven prompt and import settings.
5. Add minimal VFX.
6. Test the whole scene on the fixed mobile camera scale.

Do not produce many characters before this slice is validated.

