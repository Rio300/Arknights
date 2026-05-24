# Sprite Combat Prototype Result

Last updated: 2026-05-25

## Status

This older result log has been consolidated into:

```text
Assets/BWN_Docs/UnitySpecs/SPRITE_COMBAT_CURRENT.md
```

Read that file first for the current SpriteCombatPrototype state, Seoha sniper sprite status, Animator trigger contract, validation checklist, and next priorities.

## Historical Summary

The prototype result up to this point:

- `Assets/Scenes/SpriteCombatPrototype.unity` exists as the active sprite combat test scene.
- Prototype scripts live under `Assets/Scripts/Prototype/SpriteCombat/`.
- Prototype editor tools live under `Assets/Scripts/Prototype/SpriteCombat/Editor/`.
- Data lives under `Assets/Data/Prototype/SpriteCombat/`.
- A-7 route, deployment slots, enemy waypoint movement, automatic attacks, wave CSV loading, and basic HUD are implemented.
- Seoha, Irin, Soa, and ChairFigure are the current test units.
- Seoha has been updated to sniper rifle basic attack plus S1/S2/Ultimate sprite sheets.

## Current Required Step

Inside the open Unity Editor, run:

```text
BWN > Prototype > Setup Character - Seoha
```

Then confirm:

```text
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/Seoha_Skill0.anim
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/Seoha_Skill1.anim
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/Seoha_Ultimate.anim
```

## Why This File Is Short Now

This file previously duplicated current status, resource paths, prototype rules, and next steps. To avoid stale or conflicting handoff data, those details now live in `SPRITE_COMBAT_CURRENT.md`.
