# Resources

This folder stores game-ready assets used by the prototype.

## Folders

| Path | Use |
| --- | --- |
| `characters/` | Playable agent character art |
| `advisors/` | Advisor/NPC portraits |
| `enemies/` | Enemy portraits and combat art |
| `effects/` | Skill effect icons and burst images |
| `ui/` | Lobby, combat, Codex, story, and mode background art |
| `source-sheets/` | Generated originals, transparent-processing backups, or source sheets |

## Intake Workflow

1. Keep generated originals outside `resources/` or under `resources/source-sheets/`.
2. Copy only selected final game-ready images into the target folder.
3. Use kebab-case English filenames for new UI, enemy, and effect assets.
4. Character filenames may use Korean display names when matching `AGENT_BASE_DATA`.
5. Update `ASSET_MANIFEST.md` after adding, moving, or deleting assets.
6. Save reusable prompts under `docs/prompts/`.

## Naming Examples

- `resources/ui/chapter-1-repeating-hallway.png`
- `resources/ui/imprint-selection-memory-layer.png`
- `resources/enemies/black-rain-lurker.png`
- `resources/effects/memory-severance.png`
- `resources/characters/서하.png`

## Code References

- Character paths are referenced through `AGENT_BASE_DATA.imageSrc`.
- Enemy paths are referenced through `ENEMY_BASE_DATA.imageSrc`.
- Skill effect paths are referenced through `SKILL_DATA.effectSrc`.
- Story speaker paths may also appear in `SPEAKER_IMAGES` or story scene data.

## Art Direction

Use these documents before generating or selecting new resources:

- `docs/art/art-direction.md`

## Sound

The current prototype does not use separate audio files. `js/sound.js` generates simple Web Audio tones for UI and combat feedback.
