# Unity Roles And Todo

Last updated: 2026-05-25

## Current Authority

Rio is the director and final decision maker.

Unity project files are the active implementation source of truth:

- Scenes
- C# scripts
- ScriptableObjects
- Art assets
- ProjectSettings
- UnitySpecs documents

For the current sprite combat prototype, read `SPRITE_COMBAT_CURRENT.md` first.

## Role Model

### Rio

- Final direction and approvals.
- Priority decisions.
- Tone, gameplay feel, mobile target, and scope calls.
- Character role and skill identity decisions.
- Genre and presentation direction decisions.

### Codex

- Unity implementation support.
- Debugging and code changes when requested.
- Documentation upkeep and handoff cleanup.
- Unity-first interpretation of old docs.
- Risk detection across code, data, scenes, UI, art pipeline, and mobile readiness.
- Handoff notes after meaningful changes.

### Claude / Other AI

When assigning work to another AI, provide:

1. `Assets/BWN_Docs/UNITY_DOC_INDEX.md`
2. `Assets/BWN_Docs/UnitySpecs/SPRITE_COMBAT_CURRENT.md`
3. `Assets/BWN_Docs/UnitySpecs/UNITY_PROJECT_STATUS.md`
4. The specific source files or Unity paths needed for the task.
5. OriginalProject docs only when story/canon/background context is needed.

## Work Rules

- Prefer Unity current behavior over old React/Web docs.
- Preserve canon terminology unless Rio changes it.
- Treat mobile as the final platform.
- Treat the current sprite combat scene as the active prototype.
- Keep original copied docs unchanged unless explicitly migrating or correcting them.
- Record durable decisions in UnitySpecs.
- Separate character animation sheets from VFX assets.
- Lock waypoint and deployment spot layout before painting final background.
- When Unity is already open, do not rely on batchmode for asset generation; run the relevant `BWN/Prototype` menu from the Editor.

## Priority Todo

### P0 - Finish Seoha Sprite Connection

- Run `BWN > Prototype > Setup Character - Seoha` inside Unity.
- Confirm `Seoha_Skill0.anim`, `Seoha_Skill1.anim`, and `Seoha_Ultimate.anim` are generated.
- Confirm `SeohaAnimator.controller` contains `Skill0`, `Skill1`, and `Ultimate` parameters/states.
- Play `SpriteCombatPrototype.unity` and verify basic/S1/S2/Ultimate animation triggers.
- Remove or keep `SpriteCharacterAutoSetupOnce.cs` only after confirming whether the one-shot setup marker has been consumed.

### P0 - Validate Current Prototype Loop

- Deploy Seoha, Irin, and Soa.
- Confirm melee/ranged slot restrictions.
- Confirm enemies spawn, move, get blocked, attack, and die.
- Confirm wave progression continues.
- Confirm no console errors.
- Confirm the current camera scale still reads well with final Seoha sniper sprites.

### P1 - Skill UI/UX Pass

- Decide skill card/button layout for Basic, S1, S2, Ultimate.
- Decide target selection flow for single-target, line, cone, and support skills.
- Decide how to show cooldown and ultimate gauge.
- Decide AUTO behavior for skill usage versus manual intervention.
- Keep controls mobile-thumb friendly.

### P1 - Map / Spot Layout Lock

- Finalize waypoint route before painting final background.
- Finalize melee/ranged deployment spot positions.
- Decide visual language for path, base, spawn, block point, and range indicators.
- After layout lock, create final chapter-1 small school defense background.

### P1 - Character Skill Pipeline

- Use Seoha as the pipeline reference.
- After Seoha validation, produce/clean Irin and Soa skill sprites.
- Keep all muzzle flashes, hit sparks, aim lines, and explosions as separate VFX assets.
- Do not mass-produce the rest of Squad 1 until Seoha/Irin/Soa feel good in-game.

### P2 - Combat Runtime Health

- Verify cooldowns, target search, hit delay, and damage timing against animation frames.
- Add skill data fields only when the current hard-coded prototype behavior is accepted.
- Decide how Abyss Sync/Resonance/Erosion should appear in the sprite prototype.
- Add a small repeatable smoke test path if practical.

### P2 - Mobile Readiness

- Review Canvas Scaler and safe area.
- Check touch target sizes.
- Reduce mouse/keyboard assumptions.
- Confirm performance during long waves.
- Prepare first Android development build after the Editor loop is stable.

### P3 - Documentation Cleanup

- Keep `SPRITE_COMBAT_CURRENT.md` current after every meaningful prototype change.
- Leave older prototype brief/result/resource-plan docs as historical unless there is a reason to delete them.
- Update `UNITY_HANDOFF.md` only with high-signal handoff status.
- Do not use encoding-damaged historical docs as the current source of truth.

## Current Next Step

Open Unity and run:

```text
BWN > Prototype > Setup Character - Seoha
```

Then test Seoha basic/S1/S2/Ultimate in `SpriteCombatPrototype.unity`.
