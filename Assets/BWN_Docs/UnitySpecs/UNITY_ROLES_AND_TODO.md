# Unity Roles And Todo

Last updated: 2026-05-23

## Current Authority

Rio is the director and final decision maker.

Unity project files are the active implementation source of truth:

- Scenes
- C# scripts
- ScriptableObjects
- ProjectSettings
- UnitySpecs documents

Original React/Web documents are reference material. They provide design intent, story, terminology, and historical decisions, but they may not match the Unity version.

## Role Model Going Forward

### Rio

- Final direction and approvals.
- Priority decisions.
- Tone, gameplay feel, mobile target, and scope calls.
- Genre direction decisions now that Unity has widened the possible game structures.

### Codex

- Unity implementation support.
- Debugging and code changes when requested.
- Project management and documentation upkeep.
- Unity-first interpretation of old docs.
- Risk detection across code, data, scenes, UI, and mobile build readiness.
- Help separate fixed foundation assets from changeable genre/system choices.
- Handoff notes after meaningful changes.

Codex should not assume the original React implementation is still correct when Unity files disagree.

### Other AI / Tooling

If another AI is used, give it:

1. `Assets/BWN_Docs/UNITY_DOC_INDEX.md`
2. `Assets/BWN_Docs/UnitySpecs/UNITY_PROJECT_STATUS.md`
3. `Assets/BWN_Docs/UnitySpecs/UNITY_ROLES_AND_TODO.md`
4. Only the original docs needed for the task.

## Work Rules

- Prefer Unity current behavior over old docs.
- Preserve canon terminology unless Rio changes it.
- Treat mobile as the final platform.
- Treat world, scenario, and character art as established foundation assets.
- Treat the current line-defense RPG loop as the active prototype, not as a locked final genre.
- Check scenes and serialized references, not only C#.
- Keep editor setup scripts aligned with manual scene edits.
- Record durable decisions in UnitySpecs.
- Keep original copied docs unchanged unless explicitly migrating or correcting them.

## Priority Todo

### P0 - Stabilize Playable Unity Loop

- Confirm PartySetup to BattleScene flow in Editor.
- Confirm agent selection, row/lane assignment, and battle start.
- Confirm BattleScene HUD and ActionBar references survive scene reload.
- Confirm no `StandaloneInputModule` or old `UnityEngine.Input` usage remains in active scenes.
- Check Console after scene reload for compile errors and missing references.

### P1 - Combat Runtime Health

- Verify TurnManager, LaneDefenseManager, SyncSystem, and AgentRuntime compile cleanly in the current Unity project.
- Confirm current implemented skill slots match Unity data. The original docs mention S1/S2/Ult, while the current Unity runtime appears focused on Basic/S1/Ult.
- Confirm damage formulas, cooldowns, sync zones, shields, heals, buffs, and gauge behavior against the Unity ScriptableObjects.
- Add a small Unity smoke-test path if practical.

### P1 - Mobile UI Pass

- Review Canvas Scaler settings for PartySetup and BattleScene.
- Add safe area handling.
- Check touch target sizes.
- Reduce hover/mouse assumptions.
- Confirm text readability on common phone aspect ratios.
- Keep combat controls reachable with thumbs.

### P1 - Genre Direction Review

- Review what Unity now makes possible beyond the original web prototype.
- Identify which parts are fixed foundation: world, scenario, character art, tone, and first squad identity.
- Identify which parts remain flexible: battle genre, camera style, exploration structure, scene presentation, progression, and mobile interaction model.
- Compare the current line-defense loop against other Unity-native options before investing heavily in final UI/production systems.
- Keep any genre pivot compatible with mobile scope and existing assets.

### P2 - Data And Asset Migration

- Keep `Assets/Art/USED_RESOURCES.md` updated when art is copied or linked.
- Migrate only assets that are actually used by Unity.
- Connect missing portraits/icons/sounds only when they are needed by a Unity scene or ScriptableObject.
- Decide whether story/script data should become ScriptableObjects, JSON, or Timeline/Ink-like assets.

### P2 - Build Readiness

- Confirm Android target settings.
- Confirm package names, icons, orientation, and supported resolutions.
- Check IL2CPP/Mono choice for target builds.
- Check asset compression and texture import settings.
- Make a first Android development build once the Editor loop is stable.

### P3 - Documentation Cleanup

- Gradually migrate still-relevant original docs into UnitySpecs.
- Mark web-only details as historical.
- Keep a concise daily/current-status section instead of long duplicated logs.
- Repair or replace encoding-damaged handoff text when it blocks work.

## Current Next Step

After the EventSystem reload succeeds, run the Editor smoke test:

1. Reload externally modified scenes when Unity asks.
2. Open PartySetup.
3. Press Play.
4. Select agents.
5. Start battle.
6. Check BattleScene for UI, action flow, and console errors.
7. Record the result in `UNITY_PROJECT_STATUS.md` if anything changes.
