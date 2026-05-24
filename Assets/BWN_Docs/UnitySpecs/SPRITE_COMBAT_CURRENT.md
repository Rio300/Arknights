# Sprite Combat Current State

Last updated: 2026-05-25 (세션 10 — 스킬 시스템 완성 + 스킬 스프라이트 파이프라인)

## Purpose

This is the current source-of-truth document for the Unity sprite combat prototype. Older documents such as `SPRITE_COMBAT_PROTOTYPE_BRIEF.md`, `SPRITE_COMBAT_PROTOTYPE_RESULT.md`, and `SPRITE_RESOURCE_PRODUCTION_PLAN.md` are kept as history and planning references, but this file should be read first for the present state.

## Active Prototype

Scene:

```text
Assets/Scenes/SpriteCombatPrototype.unity
```

Core folders:

```text
Assets/Scripts/Prototype/SpriteCombat/
Assets/Scripts/Prototype/SpriteCombat/Editor/
Assets/Data/Prototype/SpriteCombat/
Assets/Art/Characters/
Assets/Art/Enemies/
Assets/Art/Backgrounds/Chapter01/
Table/
```

Current gameplay direction:

- Mobile-first 2D/2.5D tactical defense prototype.
- Small chapter-1 battlefield rather than a large map.
- Operators are deployed onto fixed melee/ranged slots.
- Enemies follow waypoints toward the base.
- Operators search, face, and attack automatically.
- Current focus is proving visual readability, wave pacing, deployment feel, and skill presentation.

## Implemented Systems

Runtime:

- `SpriteCombatPrototypeController.cs` - scene loop, deployment UI, wave spawning, HUD.
- `SpriteAgentController.cs` - operator data injection, search, auto attack, skill calls, facing, gauge hooks.
- `SpriteEnemyController.cs` - waypoint movement, block/combat behavior, data-driven stats.
- `SpriteHealth.cs` - HP, damage, death callbacks.
- `DeploymentSlot.cs` - melee/ranged slot typing and deployment state.
- `WaypointPath.cs` - waypoint route and gizmo path.
- `AgentData.cs`, `EnemyData.cs` - prototype ScriptableObject data.
- `WaveTableLoader.cs` - CSV wave loading.

Editor tools:

- `BWN/Prototype/Setup A-7 Map`
- `BWN/Prototype/Apply Background`
- `BWN/Prototype/Remove White Bg - Seoha/Irin/Soa/ChairFigure`
- `BWN/Prototype/Setup Character - Seoha/Irin/Soa`
- `BWN/Prototype/Setup Enemy - ChairFigure`
- `BWN/Prototype/Wire Prefab - Seoha/Irin/Soa`
- `BWN/Prototype/Wire Enemy - ChairFigure`
- `BWN/Prototype/Rebuild Clip`

## Current Scene Layout

A-7 prototype map:

```text
Spawn (8.5,-2.2) -> BendBottom (0,-2.2)
                         |
                         v
Goal (-8.5,0.8) <- BendTop (0,0.8)

Deployment slots:
A (5.5,-0.9)  Melee
B (2.0,-0.9)  Ranged
C (-2.5,2.1)  Ranged
D (-6.0,2.1)  Melee
```

Scale calibration:

```text
Camera OrthoSize: 5.5
Visible world height: 11.0 units
Normal operator target height: 1.92 world units
Target mobile screen height ratio: 12% to 18%
Validated Seoha ratio: about 17.4%
```

## Current Character Roles

Squad 1 prototype combat roles:

| Character | Spot | Role | Current weapon / action direction |
|---|---|---|---|
| Seoha | Ranged | Attack | Sniper rifle. Basic, S1, S2, and Ultimate are all sniper-based. |
| Irin | Melee/Ranged | Support/Protection | Pistol basic. Protection skill direction. If placed melee, can block; if placed ranged, does not block. |
| Soa | Melee | Attack/Bruiser | Shotgun close-range attacker. Emergency self-sustain and burst cone attacks. |
| Yuran | Melee | Defense | Baton and large tactical shield. Not active in the current 3-unit slice. |
| Seon | Ranged | Support | Drone/support direction. Not active in the current 3-unit slice. |
| Yeonhee | Melee | Attack | Dagger close-range attacker. Not active in the current 3-unit slice. |
| Hwarin | Ranged | Attack | Explosive/RPG/grenade direction. Not active in the current 3-unit slice. |

Chapter 1 story combat cast remains Seoha, Irin, and Soa, with Seorin/Yuna as non-combat scenario characters. Extra playable units can exist for game systems, but they should not override chapter 1 scenario focus.

## Seoha Skill Direction

Seoha is now a sniper rifle operator.

| Slot | Name direction | Targeting | Implementation / art note |
|---|---|---|---|
| Basic | Sniper Shot | Single target | Uses `seoha_attack_4f.png`. Replaces the old pistol-like basic attack direction. |
| S1 | Precision Snipe | Single target damage | Uses `seoha_skill_s1_precision_snipe_4f.png`, Animator trigger `Skill0`. |
| S2 | Linear Pierce | Straight-line piercing / line targeting | Uses `seoha_skill_s2_linear_pierce_4f.png`, Animator trigger `Skill1`. |
| Ultimate | White Night Aimline | Single target high damage | Uses `seoha_skill_ult_white_night_aimline_4f.png`, Animator trigger `Ultimate`. |

Passive direction:

- Calm state: attack power +50%, healing received reduced.
- Resonance: party attack power +25%.
- Erosion: self attack power +80%.

## Seoha Sprite Asset Status

Current prototype sprite sheets are placed here:

```text
Assets/Art/Characters/Seoha/SpritePrototype/seoha_attack_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/seoha_skill_s1_precision_snipe_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/seoha_skill_s2_linear_pierce_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/seoha_skill_ult_white_night_aimline_4f.png
```

Transparent runtime copies are placed here:

```text
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/seoha_attack_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/seoha_skill_s1_precision_snipe_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/seoha_skill_s2_linear_pierce_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/seoha_skill_ult_white_night_aimline_4f.png
```

Backup before the sniper replacement:

```text
Assets/Art/Characters/Seoha/SpritePrototype/Backup_20260525_before_sniper_final/
```

Important current limitation:

- These files are prototype-only and should not be treated as final production art.
- The current Seoha `Transparent/` folder has visible style and color inconsistency across states.
- `idle`, `walk`, `hit`, and `die` do not fully match the sharper sniper-style `attack`, `s1`, `s2`, and `ultimate` sheets.
- The current white-background removal pass can damage pale face pixels, eye highlights, and bright anti-aliased details, making faces look broken or dirty.
- Files and code are prepared for the current prototype pipeline.
- Unity batch regeneration could not run because this project was already open in another Unity instance.
- Run `BWN/Prototype/Setup Character - Seoha` once inside the open Unity Editor to regenerate `Seoha_Skill0.anim`, `Seoha_Skill1.anim`, `Seoha_Ultimate.anim`, sprite metas, and the updated `SeohaAnimator.controller`.
- A one-shot marker/helper was added to try auto setup on editor refresh, but the reliable final step is the menu command above.

Current art decision status:

```text
Not locked.
Review again before producing replacement Seoha/Irin/Soa sheets.
```

Open art questions:

- Keep 4-frame sheets for all states, or move to state-based 4/5/6-frame sheets.
- Keep the current high-resolution prototype runtime path, or normalize to 192 x 192 runtime frames.
- Use Seoha `attack/s1/s2/ultimate` as the visual reference, or regenerate a new full Seoha reference set.
- Replace the current white-background cleanup workflow with transparent or flat #00ff00 chroma-key cleanup.

## Animator Contract

Common base parameters:

```text
IsMoving bool
Attack trigger
Hit trigger
Die trigger
```

Seoha skill parameters added:

```text
Skill0 trigger
Skill1 trigger
Ultimate trigger
```

Expected Seoha Animator states after setup:

```text
Idle
Walk
Attack
Skill0
Skill1
Ultimate
Hit
Die
```

Runtime trigger mapping:

```text
Basic attack -> Attack
UseSkill0    -> Skill0
UseSkill1    -> Skill1
UseUltimate  -> Ultimate
Die          -> Die
```

## Current Data / Wave Setup

Prototype data:

```text
Assets/Data/Prototype/SpriteCombat/Seoha.asset
Assets/Data/Prototype/SpriteCombat/Irin.asset
Assets/Data/Prototype/SpriteCombat/Soa.asset
Assets/Data/Prototype/SpriteCombat/ChairFigure.asset
Assets/Data/Prototype/SpriteCombat/WaveTable_A7.csv
Table/WaveTable_A7.xlsx
Table/convert_to_csv.bat
```

Wave CSV format:

```text
enemyId,count,spawnInterval
ChairFigure,5,5.0
ChairFigure,8,4.0
ChairFigure,12,3.0
```

Known wave limitation:

- Inter-wave delay is currently simple prototype logic.
- Add more columns only after the visual slice feels good.

## Validation Checklist

After sprite import/setup changes:

1. Open Unity and confirm Console has no compile errors.
2. Run `BWN/Prototype/Setup Character - Seoha`.
3. Confirm `Seoha_Skill0.anim`, `Seoha_Skill1.anim`, and `Seoha_Ultimate.anim` exist in `Transparent/`.
4. Confirm `SeohaAnimator.controller` contains `Skill0`, `Skill1`, and `Ultimate` parameters/states.
5. Open `SpriteCombatPrototype.unity`.
6. Press Play.
7. Deploy Seoha, Irin, and Soa.
8. Confirm enemies spawn and follow the waypoint path.
9. Confirm Seoha basic attack uses the sniper attack sheet.
10. Trigger S1/S2/Ultimate and confirm each uses the expected animation trigger.
11. Confirm no console errors.
12. Check mobile-like readability at the current camera scale.

Art QA checklist before approving any new final operator sheet:

1. Compare source and transparent output side by side.
2. Confirm face, eyes, skin highlights, and hair highlights are not damaged by cleanup.
3. Confirm all states share the same face, head size, body proportions, line quality, color tone, and lighting.
4. Confirm all frames use the same per-frame canvas size and foot baseline.
5. Confirm no baked effects are included in character sheets.

## 세션 10 변경 사항 (2026-05-25)

### 턴제 전투 스킬 시스템 완성

| 항목 | 내용 |
|---|---|
| S2 슬롯 추가 | `ActionType.Skill2`, `skill2Data`/`skill2CdLeft` AllyRuntime 추가 |
| AgentData 인덱스 버그 수정 | 서하·이린·소아 skill0·skill1·skillUlt +1 교정 (설계서 0-indexed → 에셋 1-indexed) |
| BattleSceneController 버그 수정 | `FindSkill(data.skill1)` → skill0(S1)/skill1(S2) 올바르게 분리 |
| ULT 게이지 리셋 | ULT 사용 후 skillGauge = 0 (기존 매 턴 ULT 반복 버그 수정) |
| 소아 판정 시스템 | cold 존 고정 → 현재 존 패시브 사용, 빗나감 배율 0→0.5, 폭발 구간 강제 확률 적용 |
| DoHeal/DoShield 로그 | 회복·보호막 수량 로그 추가 |
| FanShape TargetType | 레인별 최전선 1체 선택. 소아 S2(무차별 사격)·ULT(각성의 순간)에 적용 |
| ActionBar S2 버튼 | skill2Button, skill2CdOverlay 필드 추가 (Inspector 연결 필요) |

### 스킬 스프라이트 파이프라인

- 서하·이린·소아 스킬 PNG 9종 추가 (Unity 오픈 시 자동 임포트)
- `BWN > Assign Skill Sprites (서하·이린·소아)` — SkillData effectSprite 자동 할당
- `BWN > Fix Alpha Bleeding (Character PNGs)` — Transparent PNG alphaIsTransparency 일괄 수정

### SkillData 에셋 변경

| 스킬 | 변경 내용 |
|---|---|
| 집중 사격 (index 20) | `hitCount: 3` 추가 |
| 무차별 사격 (index 21) | targetType AllEnemies → **FanShape** |
| 각성의 순간 (index 22) | targetType SingleEnemy → **FanShape** |

## Next Priority

1. Unity에서 `BWN > Assign Skill Sprites (서하·이린·소아)` 실행 — 스킬 스프라이트 할당
2. ActionBar에 S2 버튼 UI 오브젝트 Inspector 연결
3. 소아 판정 로그 색상 — TMP rich text (빗나감 회색/명중 주황/약점 노랑)
4. 서하 S2 Linear Pierce — FrontRowEnemies 재검토 또는 PierceLine TargetType 추가
5. 이린·소아 스킬 Animator 트리거 연결 (Skill0/Skill1/Ultimate)
6. 전체 유닛 스킬 흐름 플레이테스트 (AUTO 모드)
