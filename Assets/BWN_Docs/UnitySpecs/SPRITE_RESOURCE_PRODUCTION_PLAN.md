# Sprite Resource Production Plan

Last updated: 2026-05-25

## Status

This planning document has been consolidated into:

```text
Assets/BWN_Docs/UnitySpecs/SPRITE_COMBAT_CURRENT.md
Assets/BWN_Docs/UnitySpecs/SPRITE_ASSET_POLICY.md
Assets/BWN_Docs/UnitySpecs/SPRITE_ANIMATION_PROMPTS.md
```

Read `SPRITE_COMBAT_CURRENT.md` first for the active resource scope and next priorities.

## Current Visual Slice Scope

The current visual slice remains:

- Seoha, Irin, and Soa as the active chapter-1 combat operators.
- One small chapter-1 school defense map.
- One basic enemy type: ChairFigure.
- Minimal separate VFX for attacks, hits, deploy feedback, range feedback, and line/cone targeting.

## Current Production Order

1. Review Seoha Transparent quality issues before locking the sprite pipeline.
2. Decide whether production remains fixed 4-frame sheets or moves to state-based 4/5/6-frame sheets.
3. Decide whether to keep high-resolution runtime sheets or normalize operators to 192 x 192 runtime frames.
4. Replace or retire the current white-background removal workflow for final operator sprites.
5. Finish Seoha sniper import and animation connection in Unity as prototype validation only.
6. Validate Seoha Basic/S1/S2/Ultimate in Play Mode.
7. Lock waypoint route and melee/ranged deployment spot positions.
8. Paint or generate the final small chapter-1 battlefield background.
9. Produce/clean Irin and Soa skill sprites only after the Seoha pipeline is accepted.
10. Add separate VFX assets.
11. Test mobile readability.

## Current Seoha Asset Status

Prototype sheets exist in:

```text
Assets/Art/Characters/Seoha/SpritePrototype/
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/
```

Files:

```text
seoha_attack_4f.png
seoha_skill_s1_precision_snipe_4f.png
seoha_skill_s2_linear_pierce_4f.png
seoha_skill_ult_white_night_aimline_4f.png
```

Required Unity step:

```text
BWN > Prototype > Setup Character - Seoha
```

Important:

- Current Seoha sheets are prototype-only.
- Current Seoha `Transparent/` sheets have visible style/color inconsistency across states.
- The current white-background removal pass can damage pale face pixels and bright highlights.
- Do not use the current Seoha Transparent output as the final quality bar for Seoha, Irin, or Soa.

## Historical Note

Older details below this point were superseded by the active documents listed above. Keep this file as a short planning pointer instead of duplicating the full current state.
