# Unity Project Status

Last updated: 2026-05-25

## Project Direction

Boundary White Night is currently being developed in Unity. The active experimental direction is a mobile-first 2D/2.5D sprite combat prototype, using chapter-1 characters and a compact tactical defense map.

The current prototype is not a final genre lock. It is the most active playable testbed for validating:

- Sprite readability at mobile camera distance.
- Deployment slots and waypoint defense flow.
- Auto attack plus tactical skill intervention.
- Small chapter-1 map composition.
- Character skill identity and animation pipeline.

## Source Of Truth

Current implementation source of truth:

- Unity scenes.
- C# scripts.
- ScriptableObjects.
- Art assets under `Assets/Art`.
- UnitySpecs documents.

Current sprite combat source-of-truth document:

```text
Assets/BWN_Docs/UnitySpecs/SPRITE_COMBAT_CURRENT.md
```

Original React/Web documents remain historical references for story, tone, terminology, character context, and earlier combat design.

## Active Scenes

Primary current scene:

```text
Assets/Scenes/SpriteCombatPrototype.unity
```

Older / preserved scenes:

```text
Assets/Scenes/PartySetup.unity
Assets/Scenes/BattleScene.unity
```

## Active Prototype Assets

Scripts:

```text
Assets/Scripts/Prototype/SpriteCombat/
Assets/Scripts/Prototype/SpriteCombat/Editor/
```

Data:

```text
Assets/Data/Prototype/SpriteCombat/
Table/WaveTable_A7.xlsx
Table/convert_to_csv.bat
```

Art:

```text
Assets/Art/Characters/Seoha/SpritePrototype/
Assets/Art/Characters/Irin/
Assets/Art/Characters/Soa/
Assets/Art/Enemies/ChairFigure/
Assets/Art/Backgrounds/Chapter01/
```

## Recent Updates

- Added `SPRITE_COMBAT_CURRENT.md` as the consolidated current-state document.
- Replaced encoding-damaged `UNITY_HANDOFF.md` with a readable current handoff.
- Updated doc index to separate current docs from historical/superseded docs.
- Seoha basic attack direction changed from pistol-like motion to sniper rifle.
- Seoha final prototype sprite sheets created and placed in source and `Transparent/` folders.
- Seoha skill trigger contract added:
  - `Attack`
  - `Skill0`
  - `Skill1`
  - `Ultimate`
- `SpriteCharacterSetup.cs` extended to generate Seoha skill animation clips and Animator states.
- `SpriteAgentController.cs` updated so S1/S2/Ultimate use dedicated animation triggers instead of always using `Attack`.

## Current Known Blocker

Unity batchmode could not run because the project is already open in another Unity instance.

Required manual step inside Unity:

```text
BWN > Prototype > Setup Character - Seoha
```

After that, confirm:

```text
Seoha_Skill0.anim
Seoha_Skill1.anim
Seoha_Ultimate.anim
```

are generated in:

```text
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/
```

## Known Risks

- Some older documents contain encoding-damaged Korean text. Prefer `SPRITE_COMBAT_CURRENT.md` and this status document.
- Seoha sprite files are placed, but the Unity editor must still regenerate metas/clips/controller if it has not refreshed.
- The current sprite sheets are final prototype assets, not a locked mass-production standard.
- Some generated sprite frames touch frame edges. This is acceptable for the prototype but should be corrected in a later polish pass if animation jitter or clipping appears.
- Mobile build validation has not started.
- UI/UX for skill selection, target confirmation, and ultimate timing still needs a dedicated pass.
- Map background should be painted only after waypoint path and deployment spots are fixed.

## Smoke Test

Use this after Unity refresh or sprite setup changes:

1. Open Unity and confirm Console has no compile errors.
2. Run `BWN > Prototype > Setup Character - Seoha`.
3. Open `SpriteCombatPrototype.unity`.
4. Press Play.
5. Deploy Seoha, Irin, and Soa.
6. Confirm enemies spawn and move along the waypoint path.
7. Confirm Seoha basic attack uses the sniper attack sheet.
8. Trigger S1/S2/Ultimate and confirm each uses the correct animation trigger.
9. Confirm no console errors.
10. Check readability at the current camera scale.

## Mobile Validation Later

1. Canvas safe area behavior.
2. Touch target sizes.
3. Text readability at common phone aspect ratios.
4. Performance during long waves.
5. Android/iOS build settings and first development build.
