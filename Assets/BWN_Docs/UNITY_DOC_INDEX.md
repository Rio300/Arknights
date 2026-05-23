# Boundary White Night Unity Documentation Index

Last updated: 2026-05-23

This Unity project is now the active implementation target. Documents copied from the original React/Web prototype are preserved as source references, but Unity scenes, scripts, ScriptableObjects, and Unity-specific specs are the working source of truth.

The Unity migration also expands the possible genre space. The current playable slice is a line-defense RPG prototype, but the world, scenario, and character art are broader foundation assets that can support other Unity-native structures if Rio changes direction.

## Current Unity-First Docs

Read these first for ongoing Unity work:

- `UnitySpecs/UNITY_PROJECT_STATUS.md` - current Unity implementation state and known risks.
- `UnitySpecs/UNITY_ROLES_AND_TODO.md` - current roles, collaboration rules, and prioritized todo list.
- `UnitySpecs/SPRITE_COMBAT_PROTOTYPE_BRIEF.md` - Claude handoff for the SD sprite combat prototype.
- `UnitySpecs/SPRITE_ASSET_POLICY.md` - SD sprite canvas, prompt, slicing, and Unity import policy.
- `UnitySpecs/SPRITE_ANIMATION_PROMPTS.md` - reusable GPT prompts for operator idle, walk, attack, hit, die, and skill sprite sheets.
- `UnitySpecs/SPRITE_RESOURCE_PRODUCTION_PLAN.md` - first visual-slice resource scope: Seoha, Irin, Soa, one small chapter-1 map, enemy, and minimal VFX.
- `../Art/USED_RESOURCES.md` - art assets currently linked in Unity.
- `../../UNITY_HANDOFF.md` - historical handoff notes. Some Korean text is encoding-damaged, so prefer the UnitySpecs docs when they overlap.

## Original Project References

The following files are copied from the original React/Web project. Use them for intent, lore, data, and design history, but do not treat them as exact Unity implementation specs.

- `OriginalProject/root/AI_HANDOFF.md` - original project roles, canon, and process.
- `OriginalProject/root/DECISIONS.md` - decision history.
- `OriginalProject/root/ASSET_MANIFEST.md` - original asset list and migration history.
- `OriginalProject/docs/world/lore.md` - worldbuilding baseline.
- `OriginalProject/docs/world/character-profiles.md` - character profiles and tone.
- `OriginalProject/docs/scenario/glossary.md` - official terms.
- `OriginalProject/docs/scenario/chapter-01.md` - chapter 1 scenario script.
- `OriginalProject/docs/project/combat-design.md` - original combat and sync design.
- `OriginalProject/docs/project/skill-design.md` - original skill design.
- `OriginalProject/docs/project/line-defense-experiment.md` - closest original reference for the current line-defense direction.
- `OriginalProject/docs/art/art-direction.md` - art direction.
- `OriginalProject/docs/sound/chapter-01-sound.md` - chapter 1 sound direction.

## Interpretation Rule

When documents disagree:

1. Unity project files win for current behavior.
2. UnitySpecs docs win for current planning and role division.
3. OriginalProject docs win only for preserved story, terminology, character context, art direction, and design intent not yet redefined for Unity.
4. If a change affects canon, character voice, or major systems, document it in UnitySpecs before or alongside implementation.

## Mobile Target Note

Final output is mobile. Treat input, UI density, performance, resource loading, safe area, and build settings as mobile-first concerns from this point forward.
