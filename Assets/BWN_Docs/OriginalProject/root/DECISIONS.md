# Decision Log

Last updated: 2026-05-20

## D-018: DEF_COEFF 목표 기반 설정 방식 채택

Decision:
`SYSTEM.DEF_COEFF`를 임의 상수가 아닌 **설계 목표에서 역산**하는 방식으로 관리한다.

설계 목표:
- defense=1 (min, scaled def=8) → 피해 감소 25%
- defense=3 (current max, scaled def=24) → 피해 감소 50%

역산 공식: `DEF_COEFF = scaledDef × (1 - target) / target`
- defense=1 기준: 8 × 0.75/0.25 = **24**
- 검증: 24/(24+24) = 50% ✓

현재 값: `DEF_COEFF: 24` (변경 전: 100)

재조정 규칙:
- `STAT_SCALE.defense` 또는 캐릭터 max defense 원시값이 바뀌면 위 공식을 기준으로 재계산한다.
- `data.js` SYSTEM 블록 주석에 목표 감소율과 역산 과정을 함께 기록한다.

Reason:
DEF_COEFF=100은 현재 스탯 범위(scaled def 8~24)에서 감소율을 7~19%로 억제해 방어형 캐릭터의 역할이 전투에서 드러나지 않았다. 챕터 1 "버티기" 서사(B5~B8 압박 구조)를 전투 체감으로 연결하려면 defense 투자의 효과가 실제로 보여야 한다.

## D-017: Official World Terminology — 잔향 구역 and 잔향체

Decision:
- **잔향 구역** is the official term for the trauma-derived anomalous zone.
- **잔향체** is the official classification for entities generated inside a 잔향 구역.

Register rules:
- Official reports, system UI labels, and government-layer text use `잔향 구역` / `잔향체`.
- Scenario, system logs, data, art notes, and field dialogue all use `잔향 구역` / `잔향체`.

Implementation status:
- `data.js` text and monster names should follow `잔향 구역` / `잔향체`.
- When monster designs are finalized, rename enemy `name` and `role` fields to use `잔향체` in system contexts.
- New content going forward uses `잔향 구역` / `잔향체` in official-register contexts.

Reason:
The dual-register system (cold bureaucratic vs. human field language) reinforces the analog-noir tone. Replacing field dialogue wholesale would flatten the contrast between system and human voice.

## D-016: Organization Name Is Eighth Observation Bureau Border Unit

Decision:
The field organization/team name is **제8관측국 경계반**. Do not use `루시드 버지` / `Lucid Verge` as the team name going forward.

Keep **VERGE 전술 터미널** as the player-facing tactical terminal/system name. VERGE is an interface layer, not the organization name.

Reason:
`제8관측국 경계반` better supports the bureaucratic, procedural, analog-noir tone of the setting. It also separates the cold system interface from the human field team.

## D-015: Chapter 1 Favors Stable Story Clear

Decision:
Chapter 1 combat should favor stable story completion over punishing difficulty. It introduces the world, the no-Commander canon, Irin's synchronization role, and Yuna's self-awakening, so combat pressure should support the narrative rather than block it.

Implementation:

- Irin's survivability and healing baseline are raised in `src/js/data.js`.
  - `vitality: 1 -> 2`
  - `int: 1 -> 2`
  - `maxMana: 120 -> 90`
- The Chapter 1 boss summon gimmick is enabled by adding `summonIndex: 101`.
- Soa's chaos skill formula remains unchanged for now. Treat it as part of her irregular "improvisation" identity unless later balance testing proves it disruptive.

Reason:
The story party is fixed to Seoha, Irin, and Soa. The previous baseline made Irin too fragile and slow to heal for a three-person story party, while the boss summon gimmick was defined but inactive. This decision keeps the intended gimmick alive while giving the story party enough stability to carry the chapter's narrative beats.

## D-014: Group Docs By Operating Domain

Decision:
Group project documents by operating domain under `docs/`.

- `docs/project/`: AI collaboration, daily work hub, dispatch, task briefs
- `docs/scenario/`: scenario scripts and scenario glossary
- `docs/world/`: lore and character profiles
- `docs/art/`: art direction and visual generation guidance

Keep top-level operational documents at the repository root: `AI_HANDOFF.md`, `DECISIONS.md`, and `ASSET_MANIFEST.md`.

Reason:
The project now uses multiple AI assistants with different responsibilities. Domain folders reduce path ambiguity and make it easier for each AI to read only the documents relevant to its task.

## D-013: Use A Rolling Daily Work Hub

Decision:
Use `docs/project/daily.md` as a rolling daily work hub. The file is updated each workday to reflect today's goals, priorities, AI assignments, risks, and carry-over items.

Do not accumulate long day-by-day logs in the daily hub. Important long-term decisions are promoted into `DECISIONS.md`; asset changes go into `ASSET_MANIFEST.md`; current project state and AI roles go into `AI_HANDOFF.md`.

Reason:
Claude, Gemini Code Assist, and Codex need a single short source for today's work. A rolling hub keeps context small and actionable, while `DECISIONS.md` preserves only durable project decisions.

## D-012: Remove Commander Character And Redefine Purification

Decision:
The old player-avatar "Commander/Anchor" character is removed from the current canon. The player is now the VERGE tactical terminal: an observer/operator interface, not a person who speaks in scenes or enters the abyss.

Purification is no longer a superhuman rescue ability. It is a self-collapse/stabilization event caused by field combat, analog signal synchronization, and the generator recognizing their own voice.

Implementation:

- `docs/world/lore.md` is the current canon for the revised world model.
- `docs/scenario/glossary.md` defines forbidden terms and replacements.
- `docs/scenario/chapter-01.md` has been rewritten around Seoha, Soa, Irin, Seorin, and Yuna.
- Irin handles abyss-frequency synchronization from base using vacuum-tube radios, reel tape, CRT analysis, and neural link equipment.
- Seoha and Soa provide the physical proof of "not passing by" in the field.
- Yuna's Chapter 01 climax is self-awakening: she hears the field team and says "그만해."

Reason:
The old Commander structure made Chapter 01 hinge on a single savior figure. The revised structure makes the world, the organization, and the characters carry the emotional weight together. It also gives Yuna agency: purification happens because she recovers her own voice, not because someone rescues her from outside.

This file records project decisions that should survive chat resets.

## D-001: Files Are The Shared AI Memory

Decision:
Use project files as the durable memory layer instead of relying on chat history.

Reason:
Codex and Claude sessions may run out of context or be restarted. Shared markdown files are easier to inspect, diff, and hand off.

Operational rule:
New AI chats should start from `AI_HANDOFF.md` only. Substantial planning, asset, system, or implementation decisions should update the narrowest durable document:

- `AI_HANDOFF.md` for current resumable state, risks, and next steps
- `DECISIONS.md` for durable design decisions
- `ASSET_MANIFEST.md` for asset additions or moves
- scenario/lore/art docs only when that domain actually changes

Avoid adding broad startup reading lists.

## D-002: Story And Combat Modes Have Separate Rosters

Decision:
Story mode and combat mode can show different party rosters.

Implementation:
`AGENT_BASE_DATA` uses:

- no `availableModes`: available in story and combat
- `availableModes: ["battle"]`: combat mode only
- `isPlayable: false`: hidden everywhere

Reason:
Some characters are planned for later story introduction but are useful for combat testing and roguelite variety now.

## D-003: Squad 2 Is Combat Mode Only For Now

Decision:
Squad 2 is available only in combat mode until story mode introduces them.

Current Squad 2:

- Noa
- Rio
- Miha
- Karin
- Doyun
- Yuma
- Sayun

Reason:
They expand combat roster and testing options without disrupting Chapter 1 story continuity.

## D-004: White Night Is Combat Mode Only For Now

Decision:
White Night is selectable in combat mode, but hidden from story party setup for now.

Reason:
White Night is narratively important and should not casually appear in story party composition before the story supports it. Combat mode can use her as a special unit.

## D-005: Memory Imprints Use Common + Character-Specific Pools

Decision:
Combat mode memory imprints should draw from both:

- common imprints
- character-specific imprints

Reason:
Common imprints create build direction. Character-specific imprints preserve character identity.

## D-006: Random Combat Is A White Night Resonance Mode

Decision:
Random combat should be framed as entry into unstable White Night memory layers.

Preferred fiction terms:

- Random battlefield: White Night Resonance, memory layer, memory fault
- Buff/upgrade: memory imprint, resonance imprint
- Battlefield rule: distortion rule, resonance rule
- Reward: memory crystal, stabilization reward

Reason:
This keeps roguelite randomness tied to the world rather than feeling like a disconnected game mode.

## D-007: Squad 2 Visual Direction

Decision:
Squad 2 should share organization identity while having distinct silhouettes.

Shared visual language:

- black, white, charcoal, cyan
- tactical coats/jackets
- ID tags and squad patches
- luminous data lines
- memory corruption effects

Distinct role silhouettes:

- Rio: headset/sonic scanner/echo tracking
- Sayun: archive tablet/torn records
- Noa: forearm blade-frame/memory cutting
- Yuma: scarf/noise lens/signal rings
- Karin: visor/floating lenses/White Night observation
- Miha: barrier core/protective mantle
- Doyun: repair drone/tools/field engineer posture

## D-008: Low-Context AI Continuation Workflow

Decision:
Future AI sessions should start from `AI_HANDOFF.md` only, then open task-specific files on demand.

Implementation:

- `AI_HANDOFF.md` is the short entry point.
- `docs/ai/README_CODEX.md` and `docs/ai/README_CLAUDE.md` are lightweight role pointers, not required startup reading.
- Task-specific file hints live in `AI_HANDOFF.md` and should remain compact.

Reason:
The project has large global files, especially `src/js/CombatView.js` and `src/js/data.js`. Reading them in full every session consumes unnecessary context and increases the chance of broad accidental edits.

Operational rule:
Use targeted `rg` searches and line-range reads before opening large files in full. Do not recreate broad mandatory reading lists.

## D-009: Agent Squad Is Explicit Metadata

Decision:
Playable agents should carry a `squad` field in `AGENT_BASE_DATA`.

Current values:

- `squad1`
- `squad2`
- `special`

Reason:
Roster UI, Codex labels, and Data Table labels should not depend on agent index ranges to infer grouping. Index-based grouping can remain as a fallback for older or incomplete data, but current UI should prefer the explicit field.

## D-010: Character Voice Guidelines

Decision:
각 캐릭터는 고유한 말투 패턴을 가진다. 씬 집필 및 data.js 스크립트 수정 시 반드시 준수한다.

**서하**
- 완성된 문장으로 말한다 — 단어 하나만 툭 던지는 방식이 아니다.
- 군더더기가 없다. 설명하지 않는다. 감정을 드러내지 않는다.
- 필요한 것만 말하되, 말할 때는 문장을 완성한다.
- 잘못된 예: `"파형 지속."` / 맞는 예: `"파형 지속 기간은요."`

**소아**
- 생각하면서 말한다. 문장이 길어지거나 중간에 끊기기도 한다.
- 침묵을 채우려 하고, 질문하고, 기록한다 (노트).
- 감정 반응이 솔직하게 드러난다.

**서린**
- 분석적이지만 사람을 읽는다. 숫자를 읽다가 잠깐 멈추는 순간이 나쁜 신호다.
- 현장에 없지만 현장에서 무슨 일이 일어나는지 가장 먼저 안다.

**이린**
- 생성자의 고통을 데이터로 축소하지 않는다. 다만 감정에 잠겨 판단을 포기하지도 않는다.
- 몸이 먼저 무너지고, 그 다음에 문장이 나온다.
- 늪의 노이즈 속에서 반복되는 구조 요청을 번역한다.

Reason:
플레이어 대입형 지휘관은 현재 정사에서 삭제되었다. 챕터 1의 감정선은 현장팀 서하·소아, 분석관 이린, 본부의 서린, 생성자 유나가 나누어 짊어진다.
서하는 절차와 방패의 언어로, 소아는 현장의 감각과 질문으로, 이린은 고통의 해석과 신호 동조로, 서린은 작전 전체의 구조화로 장면을 지탱한다.

## D-011: 챕터1 서사 우선순위

Decision:
챕터1이 전달해야 하는 것의 우선순위는 다음과 같다.

1. **세계와 위기** — 백야가 왜 생기는가, 제8관측국 경계반이 무엇을 하는 조직인가, 어떻게 해결하는가
2. **유나 서사** — 이 세계의 피해자가 어떤 사람인지, 공명이 어떻게 고통을 푸는지
3. **캐릭터** — 이 세계에서 일하는 사람들을 자연스럽게 보여주는 것

서하-소아의 감정 교환은 3순위다. 1·2순위를 압도하지 않는 범위에서만 사용한다.

**서하-소아 편제 설정:**
소아가 현실 팀에 합류하는 이유는 선택이 아니라 상황이다 — 나머지 인원이 전부 B구역에 묶여 있어서 어쩔 수 없이 데려간다. 서하가 이에 대해 직접 불만을 표현하지는 않는다. 상황을 수용하고 이동한다.

Reason:
캐릭터 관계 서사를 과하게 넣으면 세계관 소개와 유나 서사가 희석된다. 챕터1은 캐릭터 개인 서사의 챕터가 아니다.
