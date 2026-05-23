# Chapter 01 Resource Needs

Last updated: 2026-05-20

이 문서는 챕터 1 새 시나리오 플로우 기준으로 필요한 배경, 중간 컷 이미지, UI 연출 리소스를 정리한다. 실제 에셋을 추가하면 `ASSET_MANIFEST.md`를 갱신한다.

## 현재 상황

챕터 1은 새 구조로 바뀌었다.

1. B4 학교폭력 목격
2. B5 신호 정화 실패
3. B6 유나 발견
4. 보스전 1차
5. B7 서하 접촉/광폭화
6. 보스전 2차
7. B8 유나 자력 각성 막타
8. B9 에필로그

현재 `src/js/data.js`는 새 스테이지 구조를 반영했지만, 일부 배경은 기존 리소스를 재사용한다. 특히 `c1-s7`, `c1-s8`, `c1-s9`가 모두 `resources/ui/chapter-1-boss-corridor-origin-point.png`를 사용하므로, 1차전/접촉/2차전의 시각 구분이 약해질 수 있다.

## 기존 사용 가능 리소스

| 리소스 | 현재 사용성 |
|--------|-------------|
| `resources/ui/base-briefing-room.png` | B0/B9 기지 장면에 적합 |
| `resources/ui/chapter-1-repeating-hallway.png` | B1/B2/B4 복도 전투에 사용 가능 |
| `resources/ui/abyss-school-interior.png` | B3/B4 기억 교실 초반에 적합 |
| `resources/ui/chapter-1-locked-classroom.png` | B6 유나 발견 장면에 임시 사용 가능하지만 침식 중심부 전용 배경이 있으면 좋음 |
| `resources/ui/chapter-1-boss-corridor-origin-point.png` | 보스전 임시 사용 가능. 단, 나선형/포털 인상이 강하면 새 방향으로 교체 권장 |
| `resources/ui/memory-crystal-golden.png` | B9 기억 결정 소품으로 유지 |
| `resources/enemies/boss-abuser-figure.png` | 보스전 1차 |
| `resources/enemies/boss-abuser-figure-enraged.png` | 보스전 2차 |

## 우선순위

### P0. 새 플로우 이해를 위해 거의 필수

| ID | 제안 파일 | 사용 위치 | 목적 |
|----|-----------|-----------|------|
| BG-C1-CLASSROOM-BULLYING | `resources/ui/chapter-1-bullying-classroom-memory.png` | B4 | 주도/동조/방관이 만든 기억 장면을 배경만으로 전달 |
| BG-C1-YUNA-FOUND | `resources/ui/chapter-1-yuna-found-classroom.png` | B6 | 기절한 유나를 발견하는 침식 중심부 교실 |
| CG-C1-SEHA-CONTACT | `resources/ui/chapter-1-seha-contact-sync.png` | B7 | 서하가 특수 장갑으로 유나와 접촉하는 핵심 컷 |
| BG-C1-ENRAGED-CORRIDOR | `resources/ui/chapter-1-enraged-boss-corridor.png` | c1-s9 보스전 2차 | 1차전과 2차전을 시각적으로 분리 |

### P1. 연출 밀도를 올리는 리소스

| ID | 제안 파일 | 사용 위치 | 목적 |
|----|-----------|-----------|------|
| CG-C1-YUNA-SAYS-STOP | `resources/ui/chapter-1-yuna-stop-white-night.png` | B8 | 유나의 "그만해." 자력 각성 막타 장면 |
| BG-C1-STABILIZED-HALLWAY | `resources/ui/chapter-1-stabilized-hallway.png` | B9 | 안정화 이후 검은 비가 멎은 복도 |
| UI-C1-SIGNAL-FAIL | `resources/ui/chapter-1-signal-fail-overlay.png` | B5 | 신호 정화 실패를 보여주는 CRT/릴 테이프 UI 오버레이 |

### P2. 나중 폴리싱

| ID | 제안 파일 | 사용 위치 | 목적 |
|----|-----------|-----------|------|
| CG-C1-DESK-NOTE | `resources/ui/chapter-1-wet-notebook-note.png` | B4 | "누가 한 번만 물어봐 줬으면 좋겠다" 공책 클로즈업 |
| CG-C1-MEMORY-CRYSTAL-CLOSE | `resources/ui/chapter-1-memory-crystal-close.png` | B9 | 기억 결정 회수 클로즈업 |
| UI-C1-VERGE-LOG-BRIEF | `resources/ui/chapter-1-verge-operation-log.png` | B0/B9 | VERGE 작전 로그 배경/오버레이 |

## 장면별 리소스 설계

### B4 학교폭력 목격

현재 시나리오 포인트:

- 주도 학생이 유나의 가방을 집어 든다.
- 따라 웃는 학생이 책상 위 물건을 떨어뜨린다.
- 방관 학생은 "엮이기 싫어"라고 말한다.
- 유나의 공책에 "누가 한 번만 물어봐 줬으면 좋겠다"가 보인다.

필요 이미지:

- 교실 전체 배경 1장
- 선택: 젖은 공책 클로즈업 1장

프롬프트:

```text
Wide cinematic UI background for a dark sci-fi fantasy tactical RPG, memory scene inside an old European classroom. Afternoon light outside the windows but the classroom floor is covered with a thin layer of black water. Desks are slightly displaced, wet notebooks and pencil case fallen on the floor, a blurred name tag on a desk, red pen marks on open notebook pages. The scene implies bullying, group pressure, and bystander silence without showing explicit violence. Low saturation charcoal, cold blue-gray, muted daylight, unsettling stillness, darker edges for UI text. No foreground characters, no readable text, no logo, no watermark.
```

### B6 유나 발견

현재 시나리오 포인트:

- 3층 동쪽 교실.
- 책상 아래에 기절한 유나.
- 검은 물이 발목 아래까지 차 있다.
- 서하가 유나를 데리고 나가기로 결정.

필요 이미지:

- 침식 중심부 교실 배경 1장
- 유나가 전경에 직접 보이는 CG를 만들 경우, 스토리 임팩트는 강하지만 UI 재사용성은 낮다.

권장:

- 배경은 캐릭터 없는 버전으로 만든다.
- 유나 발견은 대사와 유나 초상/화면 연출로 처리한다.
- 별도 CG는 P1 이후 검토한다.

프롬프트:

```text
Wide cinematic UI background for a dark sci-fi fantasy tactical RPG, corrupted old European classroom at the center of an anomaly. Desks and chairs pushed toward the walls, shallow black water covering the floor, wet school papers drifting, rain streaks on high windows, one collapsed desk area in the back of the room suggested as the place where someone was found, but no visible character. Cold blue-gray and charcoal palette, faint pale cyan signal glow, oppressive quiet, darker edges for dialogue UI, no text, no logo, no watermark.
```

### B7 서하 접촉/광폭화

현재 시나리오 포인트:

- 보스 1차 무력화 후 유나 신호가 다시 닫힌다.
- 서하가 특수 장갑으로 유나와 짧게 접촉 동조한다.
- 서하가 "없으면 말하십시오. 막는 건 제가 합니다."라고 말한다.
- 보스가 광폭화한다.

필요 이미지:

- 핵심 CG 1장: 서하의 특수 장갑과 유나의 손이 닿는 장면.
- 선택: 광폭화 전환용 복도 배경.

프롬프트:

```text
Cinematic story CG for a dark sci-fi fantasy tactical RPG. Close-up of a black tactical glove with analog metal contact rings gently gripping the cold hand of a unconscious teenage girl in a wet school uniform. The scene is inside a rain-soaked corrupted European school corridor, shallow black water below, pale cyan signal arcs around the glove, subtle White Night residue, tense but protective mood. Focus on hands, no romantic framing, no text, no logo, no watermark.
```

### 보스전 2차

현재 시나리오 포인트:

- 광폭화 보스.
- 검은 비가 위로 솟는다.
- 공책 조각들이 보스의 발목으로 모인다.
- 억압 반응이 전면으로 올라온다.

필요 이미지:

- 2차전 전용 배경 1장.
- 이미 광폭화 보스 적 이미지는 존재한다.

프롬프트:

```text
Wide cinematic combat background for a dark sci-fi fantasy tactical RPG, enraged boss phase inside a corrupted old European school corridor. Black rain flows upward toward the ceiling, wet notebook pages and torn school papers spiral along the floor toward the center, shallow black water reflecting pale white and cyan signal cracks. The corridor walls are covered with torn paper and dark water stains, the far classroom door is distorted but not a fantasy portal. Oppressive, high tension, low saturation black and blue-gray, harsh pale White Night highlights, darker UI-safe edges, no characters, no text, no logo, no watermark.
```

### B8 유나 자력 각성 막타

현재 시나리오 포인트:

- 유나가 "싫어.", "그만해."라고 말한다.
- 백야 잔향이 유나 내부에서 자력으로 올라온다.
- 보스의 억압 핵이 붕괴한다.

필요 이미지:

- 컷신 CG 1장.
- 유나의 정면 영웅화보다, 작고 떨리지만 처음으로 서는 장면이 맞다.

프롬프트:

```text
Cinematic story CG for a dark sci-fi fantasy tactical RPG. A sixteen-year-old girl in a dark European school uniform stands inside a corrupted classroom memory, small and trembling but upright for the first time. Black water recedes from her feet, wet papers lie on the floor, a closed classroom door behind her begins to open slightly. Rough white and pale cyan White Night afterglow bursts from behind her, not holy, not magical girl, more like a harsh signal flare. Emotional, restrained, dark charcoal and cold blue-gray palette, no text, no logo, no watermark.
```

### B9 에필로그

현재 시나리오 포인트:

- 검은 비가 멎는다.
- 작은 황금빛 기억 결정이 남는다.
- 모든 것이 해결된 것이 아니라, 반복이 멈춘다.

필요 이미지:

- 안정화 후 복도 배경.
- 기존 `memory-crystal-golden.png` 소품 유지.

프롬프트:

```text
Wide cinematic UI background for a dark sci-fi fantasy tactical RPG, aftermath of anomaly stabilization inside an old European school hallway. The black rain has stopped, shallow dark water is receding, wet papers have fallen from the walls, gray overcast windows, no monsters. The corridor feels exhausted and quiet rather than happy. A small warm golden memory crystal glow may be visible near the center but very subtle. Cold charcoal, blue-gray, pale cyan residue, restrained golden accent, darker edges for UI readability, no characters, no text, no logo, no watermark.
```

## 데이터 적용 후보

현재 `src/js/data.js` 배경 사용 후보:

| Stage | 현재 배경 | 교체 후보 |
|-------|-----------|-----------|
| c1-s4 | `chapter-1-repeating-hallway.png` | 유지 가능. B4 postScene만 `chapter-1-bullying-classroom-memory.png`로 별도 표시 가능하면 더 좋음 |
| c1-s5 | `chapter-1-stairwell-safe-pocket.png` | 유지 가능. 신호 실패 UI 오버레이 있으면 추가 |
| c1-s6 | `chapter-1-locked-classroom.png` | `chapter-1-yuna-found-classroom.png` 권장 |
| c1-s7 | `chapter-1-boss-corridor-origin-point.png` | 새 보스 1차 복도 또는 기존 유지 |
| c1-s8 | `chapter-1-boss-corridor-origin-point.png` | `chapter-1-seha-contact-sync.png` 또는 접촉 CG 권장 |
| c1-s9 | `chapter-1-boss-corridor-origin-point.png` | `chapter-1-enraged-boss-corridor.png` 권장 |
| epilogue | `base-briefing-room.png` | 기지는 유지, 현장 후일담이 있으면 `chapter-1-stabilized-hallway.png` 추가 |

## 생성/작업 지시용 요약

```md
챕터 1 새 플로우 기준으로 배경/컷신 리소스를 만든다.

우선순위:
1. B6 유나 발견 교실 배경
2. B7 서하 특수 장갑 접촉 CG
3. 보스전 2차 광폭화 복도 배경
4. B8 유나 자력 각성 CG
5. B9 안정화 후 복도 배경
6. B4 학교폭력 기억 교실 배경

공통 톤:
- 1980~1990년대 유럽 아날로그 누아르
- 검은 비, 젖은 종이, 낡은 교실, CRT/신호 잔향
- 과한 판타지 마법진/포털 금지
- UI 대사창을 위해 가장자리와 하단은 어둡게
- 텍스트, 로고, 워터마크 금지
```

## 갱신 규칙

- 실제 파일이 추가되면 `ASSET_MANIFEST.md`에 경로와 사용 위치를 기록한다.
- `src/js/data.js`에 연결하기 전, 브라우저에서 모바일/데스크톱 대사창 가림 여부를 확인한다.
- CG는 재사용성이 낮으므로 P0/P1 중 정말 중요한 장면에만 우선 적용한다.
