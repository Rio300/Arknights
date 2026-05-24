# Boundary White Night Unity Documentation Index

Last updated: 2026-05-25

This Unity project is the active implementation target. Documents copied from the original React/Web prototype are preserved as historical references, but Unity scenes, scripts, ScriptableObjects, art assets, and Unity-specific docs are the current source of truth.

## Read First

- `UNITY_HANDOFF.md` - current handoff summary for Unity work.
- `UnitySpecs/SPRITE_COMBAT_CURRENT.md` - current sprite combat prototype state, Seoha sniper sprite status, validation checklist, and next priorities.
- `UnitySpecs/UNITY_PROJECT_STATUS.md` - current Unity implementation state and known risks.
- `UnitySpecs/UNITY_ROLES_AND_TODO.md` - collaboration rules and active todo list.

## Production References

- `UnitySpecs/SPRITE_ASSET_POLICY.md` - sprite canvas, cleanup, slicing, import, and VFX separation policy.
- `UnitySpecs/SPRITE_ANIMATION_PROMPTS.md` - reusable prompts for operator sprite sheets.
- `../Art/USED_RESOURCES.md` - art assets currently linked in Unity, when present.

## Historical / Superseded Unity Notes

These are kept for context, but do not read them before `SPRITE_COMBAT_CURRENT.md`:

- `UnitySpecs/SPRITE_COMBAT_PROTOTYPE_BRIEF.md` - original first-pass prototype request.
- `UnitySpecs/SPRITE_COMBAT_PROTOTYPE_RESULT.md` - older implementation log; some Korean text is encoding-damaged.
- `UnitySpecs/SPRITE_RESOURCE_PRODUCTION_PLAN.md` - older first visual-slice plan, now folded into `SPRITE_COMBAT_CURRENT.md` and `SPRITE_ASSET_POLICY.md`.

## Original Project References

The following files are copied from the original React/Web project. Use them for intent, lore, terminology, scenario, character context, art direction, and design history only.

- `OriginalProject/root/AI_HANDOFF.md`
- `OriginalProject/root/DECISIONS.md`
- `OriginalProject/root/ASSET_MANIFEST.md`
- `OriginalProject/root/CLAUDE.md`
- `OriginalProject/docs/world/lore.md`
- `OriginalProject/docs/world/character-profiles.md`
- `OriginalProject/docs/scenario/glossary.md`
- `OriginalProject/docs/scenario/chapter-01.md`
- `OriginalProject/docs/project/combat-design.md`
- `OriginalProject/docs/project/skill-design.md`
- `OriginalProject/docs/project/line-defense-experiment.md`
- `OriginalProject/docs/art/art-direction.md`
- `OriginalProject/docs/sound/chapter-01-sound.md`

## Interpretation Rule

When documents disagree:

1. Unity project files win for current behavior.
2. `UnitySpecs/SPRITE_COMBAT_CURRENT.md` wins for the active sprite combat prototype.
3. Other UnitySpecs docs win for current planning and role division.
4. OriginalProject docs win only for preserved story, terminology, character context, art direction, and historical design intent not yet redefined for Unity.
5. If a change affects canon, character voice, major systems, or production rules, document it in UnitySpecs before or alongside implementation.

## Mobile Target Note

Final output is mobile. Treat input, UI density, performance, resource loading, safe area, and build settings as mobile-first concerns.
