# Unity Project Status

Last updated: 2026-05-23

## Project Direction

Boundary White Night has mostly migrated from the original React/Web prototype into Unity 6. The Unity version is now the active implementation.

The move to Unity expands the possible genre range. The current playable slice is a mobile-targeted line-defense RPG prototype, but this should be treated as the current testbed rather than a permanent genre lock.

Existing foundation assets:

- Worldbuilding
- Scenario / chapter structure
- Character profiles and tone
- Character art direction and current character art
- First Unity combat/data pass

The current Unity playable slice is built around:

- Party setup
- Lane assignment
- Auto battle with tactical intervention
- Portrait/card UI
- Abyss sync state
- Chapter 1 / LD-A7 as the first playable slice

The original React documents remain useful for intent, lore, terminology, scenario, character context, art direction, and balance history. The Unity project is now the implementation source of truth.

## Current Unity Assets

Scenes:

- `Assets/Scenes/PartySetup.unity`
- `Assets/Scenes/BattleScene.unity`

Main runtime scripts:

- `Assets/Scripts/GameManager.cs`
- `Assets/Scripts/Combat/BattleSceneController.cs`
- `Assets/Scripts/Combat/TurnManager.cs`
- `Assets/Scripts/Combat/SyncSystem.cs`
- `Assets/Scripts/Combat/LaneDefenseManager.cs`
- `Assets/Scripts/Combat/AgentRuntime.cs`
- `Assets/Scripts/UI/PartySetupController.cs`
- `Assets/Scripts/UI/LaneHUD.cs`
- `Assets/Scripts/UI/ActionBar.cs`
- `Assets/Scripts/UI/EventSystemInputModuleGuard.cs`

Data:

- `Assets/Data/Agents/` - 1st squad, 7 agents.
- `Assets/Data/Enemies/` - chapter enemies and LD enemies.
- `Assets/Data/Skills/` - skill ScriptableObjects.
- `Assets/Data/Stages/Stage_ld-a7.asset` - current line-defense stage.

Editor setup:

- `Assets/Scripts/Editor/BwnUnitySceneSetupTools.cs`
- Menu: `BWN > Setup > Run Full Unity Scene Setup`
- Menu: `BWN > Setup > Fix Current Scene EventSystem`

## Recent Fixes

- PartySetup and BattleScene EventSystems now use `InputSystemUIInputModule`.
- Legacy `StandaloneInputModule` was removed from the two active scenes.
- Runtime guard added to clean duplicate EventSystems and assign default UI actions.
- Build Settings include PartySetup and BattleScene.

## Current Working Assumptions

- Unity Input System package is the active input backend.
- Mobile/touch UI is the final target, even when testing in the Editor.
- Genre direction is broader than the original web prototype. The line-defense RPG loop is the current prototype, not an irreversible final genre decision.
- World, scenario, and character art are established foundation assets.
- PartySetup should be the first scene.
- BattleScene receives selected party data through `GameManager`.
- Original Web docs may describe behavior that has not been migrated or has changed.

## Known Risks

- Existing historical handoff docs contain encoding-damaged Korean text. Prefer the clean UnitySpecs docs.
- Console/compiler status should be checked inside Unity after reloading externally modified scenes/scripts.
- The current prototype has mostly editor/manual validation. Mobile build validation has not started.
- Some original systems mention S2, deeper story progression, save data, and browser-specific UI that are not yet Unity-ready.
- UI layout exists for prototype use, but mobile safe area, touch ergonomics, and small-screen density still need a dedicated pass.
- Do not let the current line-defense implementation prematurely prevent evaluating other Unity-native genre structures.

## Validation Checklist

Use this as the smoke test after Unity changes:

1. Open `PartySetup`.
2. Confirm exactly one EventSystem exists.
3. Confirm it has `InputSystemUIInputModule`, not `StandaloneInputModule`.
4. Press Play from PartySetup.
5. Select agents.
6. Assign rows/lanes.
7. Start battle.
8. Confirm BattleScene loads.
9. Confirm lane HUD, action bar, resources, and round text update.
10. Confirm AUTO/manual actions do not throw console errors.

Mobile validation, when ready:

1. Confirm Canvas Scaler and safe area behavior.
2. Confirm touch selection and buttons.
3. Confirm readable text at target device resolutions.
4. Confirm no excessive allocations or frame drops during long battles.
5. Confirm Android/iOS build settings.
