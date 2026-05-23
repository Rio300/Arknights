# 경계의 백야 — 아트 디렉션 마스터 문서

Last updated: 2026-05-19

이 문서는 이미지 생성, 에셋 검토, 배경/캐릭터 톤 통일을 위한 기준 문서다. 현재 정사에서는 지휘관/Commander/Anchor 캐릭터가 삭제되었다.

## 1. 프로젝트 기준

- 장르: 다크 SF 판타지 전술 RPG
- 시대감: 1980~1990년대 유럽 아날로그 누아르
- 기술 표현: CRT 모니터, 진공관, 무전기, 릴 테이프, 타자기, 아날로그 계측기
- 금지 요소: 과도한 사이버펑크 네온, 현대 스마트 UI, 중세 갑옷 판타지, 텍스트/로고/워터마크

전체 톤은 감정적이지만 과장된 공포나 액션 스펙터클이 아니다. 고통을 목격하고, 버티고, 기록하는 무게가 중심이다.

## 2. 세계관 시각 기준

### 잔향 구역

인간의 트라우마가 임계점을 넘어 현실에 침식된 변질 공간이다. 생성자가 가장 벗어나지 못한 장소와 시간을 모방한다.

시각 요소:

- 검은 비
- 젖은 바닥과 얕은 검은 물
- 반복되는 복도
- 닫힌 교실 문
- 젖은 종이, 번진 일기, 찢긴 기록
- 낮은 조도, 차가운 청회색, 제한된 청록 신호광

### 백야 현상

잔향 구역 생성 전후 또는 자력 각성 순간에 발생하는 강렬한 백광/신호 스파이크다. 지속 배경색이 아니라 순간적인 과노출, 백색 플래시, 청백색 잔향으로 표현한다.

백야는 신성한 마법이나 판타지 광휘가 아니다. 관측 장비에는 전파 노이즈와 심리 데이터 급상승으로 기록된다.

### 기억 결정

잔향 구역 안정화 이후 남는 감정과 기억의 응축체다. 완전한 안정화가 이루어지면 황금빛을 띤다.

현재 정사에서 기억 결정은 지휘관 개인이 보관하지 않는다. 제8관측국 경계반 분석실, 회수팀, VERGE 작전 기록에 남는 산물로 다룬다.

### 잔향체

잔향 구역 내부에서 자연 발생하는 정체불명의 개체다. 생성자의 고통과 기억이 뒤틀려 나타난다. 평범한 사물과 불안한 인간형 실루엣의 결합을 기본으로 한다.

## 3. 스타일 마스터

### 서하 = 전체 리마스터 기준

기준 이미지: `resources/characters/Remaster/서하.png`

적용 기준:

- 저채도 블랙/차콜/페일 시안 중심
- 차가운 CRT 청록 조명
- 매끈하고 고급스러운 애니메이션 렌더링
- 빗물, 유럽식 창가, 낡은 아날로그 지휘실
- 캐릭터가 중심이고 배경은 서사를 보조

핵심 문장:

> 같은 세계에 존재하지만, 서로 다른 인물로 인식되어야 한다.

## 4. 캐릭터 리마스터 라인업

| 캐릭터 | 역할 | 톤 | 현재 사용 |
|--------|------|----|----------|
| 서하 | 현장팀 분대장 | 블랙/차콜/페일 시안 | 챕터 1 스토리 + 전투 |
| 이린 | 심연 주파수 분석관 | 민트/청록, 과부하와 공감 | 챕터 1 스토리 + 전투 |
| 소아 | 신입 조사원 | 골드 포인트, 기록과 직감 | 챕터 1 스토리 + 전투 |
| 서린 | 본부 전략지원 분석관 | 코발트/바이올렛, 분석실 | 스토리/브리핑 |
| 유란 | 부분대장 | 딥 네이비 | 배틀 모드 |
| 세온 | 통신/감청 분석 | 시안/청록 CRT | 배틀 모드 |
| 연희 | 근접 침투 | muted crimson | 배틀 모드 |
| 화린 | 폭파 전문가 | 붉은 조명 | 배틀 모드 |
| 백야 | 경계자 | 순백/은백/빙청 | 배틀 모드, 이후 스토리 후보 |

## 5. 공통 캐릭터 프롬프트

```text
Anime-style high-detail upper-body cinematic character illustration for a dark sci-fi fantasy tactical RPG. Elite covert organization visual language: black, white, charcoal, and cyan tactical uniform elements, visible ID tag, subtle squad patch. Focus on face, expression, shoulders, hands, and distinctive role gear. Cinematic cold lighting, expressive eyes, clean silhouette, readable at small UI size, no text, no readable logo, no watermark.
```

## 6. 챕터 1 핵심 인물 프롬프트 방향

### 서하

```text
Short dark blue-black hair, cold pale cyan accent lighting, black and charcoal tactical field coat, analogue command room or rain-streaked European window background, controlled unreadable expression, composure masking past loss, high-detail anime cinematic portrait, no text, no logo, no watermark.
```

### 이린

이린은 단순 힐러보다 "심연 주파수 분석관" 이미지가 우선이다. 의료 도구보다 진공관 무전기, 릴 테이프, 헤드셋, 신경 링크 장치, CRT 파형이 중요하다.

```text
Mint and teal accent hair, gentle but exhausted abyss-frequency analyst in a dark tactical coat, connected to vacuum tube radio equipment, reel-to-reel tape recorder, CRT waveform monitors, neural-link cables. Warm empathy under physical overload, listening to someone else's pain through analog noise. Dark 1980s-1990s European noir lab, pale cyan and mint light, no text, no logo, no watermark.
```

### 소아

```text
Short black bob hair with gold accent, bright but tense rookie investigator holding an open notebook, archive documents and investigation files in the background, warm gold accent against dark charcoal tones, curious expression with sharp observant eyes, high-detail anime cinematic portrait, no text, no logo, no watermark.
```

### 서린

```text
Cobalt blue and violet hair, composed headquarters strategy analyst, CRT monitors and paper dossiers, white rose accessory, cold intelligence support room, calm analytical expression, trustworthy but distant, high-detail anime cinematic portrait, no text, no logo, no watermark.
```

### 유나 / 백야

유나는 보스형 성녀 이미지가 아니다. 챕터 1에서는 잔향 구역 생성자이며, 이후 잔향을 지닌 경계자 후보가 된다.

```text
Sixteen-year-old girl in a dark European school uniform, long black hair, quiet inward expression, carrying pain she cannot explain, pale window light, subdued black and gray palette. Subtle white and ice-blue residue only as faint White Night afterglow, not divine, not magical girl, no text, no logo, no watermark.
```

## 7. 배경 리소스 기준

배경은 UI와 캐릭터를 방해하지 않아야 한다. 좌우 가장자리와 하단은 대사창/패널을 위해 어둡게 유지한다.

공통 배경 프롬프트:

```text
Wide cinematic UI background for a dark sci-fi fantasy tactical RPG set in a 1980s-1990s European analog noir world. Low saturation black, charcoal, cold blue-gray, pale cyan CRT-like light. Atmospheric but readable, strong environmental storytelling, darker edges for UI panels and text overlays. Analog equipment, rain, wet paper, old wood, worn stone, rusted metal, CRT scanline mood when appropriate. No cyberpunk neon excess, no fantasy magic circle unless specifically requested, no characters in the foreground, no text, no logo, no watermark.
```

## 8. 현재 배경 평가

| 파일 | 평가 | 유지/수정 방향 |
|------|------|----------------|
| `resources/ui/base-briefing-room.png` | 스타일 마스터와 잘 맞음. CRT, 진공관, 비 오는 창, 아날로그 작전실 분위기가 좋다. | 유지. B0/B9 기지 배경으로 적합. |
| `resources/ui/story-map-background.png` | 검은 비와 젖은 복도 표현이 챕터 1에 적합하다. UI 배경으로도 충분히 어둡다. | 유지. |
| `resources/ui/chapter-1-repeating-hallway.png` | 반복 복도, 젖은 바닥, 차가운 청백색 광원이 잘 맞는다. | 유지. 검은 비/젖은 종이 요소를 더해도 좋음. |
| `resources/ui/abyss-school-interior.png` | 심연 초반의 평범한 기억 공간 대비용으로 좋다. 따뜻한 햇빛이 이후 침식 장면과 대비를 만든다. | 유지. B3~B4 초반 심연에 적합. |
| `resources/ui/chapter-1-locked-classroom.png` | 파괴와 부유 파편이 강해 초반 잠긴 교실보다는 중후반 오염 교실처럼 보인다. | 초반 흔적 발견용보다는 침식 심화 장면에 사용 권장. 새 초반 교실 배경 필요. |
| `resources/ui/chapter-1-stairwell-safe-pocket.png` | 휴식 지점으로 적합하다. 중앙 빛은 아날로그 표식/장비광으로 해석해야 한다. | 유지 가능. |
| `resources/ui/chapter-1-boss-corridor-origin-point.png` | 분위기는 좋지만 복도 끝의 나선형 포털이 차원문/던전 보스방처럼 보일 수 있다. | 재생성 1순위. 나선 대신 닫힌 교실 문/검은 비/백야 잔향으로 교체 권장. |

## 9. 챕터 1 배경 재생성 우선순위

### 1. 보스전 원점 복도 배경 교체

대상 경로: `resources/ui/chapter-1-boss-corridor-origin-point.png`

```text
Wide cinematic UI background for a dark sci-fi fantasy tactical RPG, 1980s-1990s European noir school corridor corrupted by a memory swamp. A long rain-soaked third-floor school hallway, black rain falling from the ceiling in thin threads, shallow black water on the floor, wet papers stuck to the walls and scattered across the tiles. At the far end stands one closed classroom door, unnaturally still, with pale white and cold cyan White Night residue leaking through the door seams and burned-looking doorframe. The corridor subtly repeats into itself, oppressive and quiet, no portal, no magic circle, no characters. Low saturation black, charcoal, cold blue-gray, pale cyan highlights, analog horror mood, darker edges for UI readability, no text, no logo, no watermark.
```

### 2. 초반 잠긴 교실/흔적 발견 배경

대상 경로 제안: `resources/ui/chapter-1-locked-classroom-early.png`

```text
Wide cinematic UI background for a dark sci-fi fantasy tactical RPG, early Chapter 1 memory-swamp school scene. An old 1980s-1990s European classroom or the front of a locked classroom door, quiet and abandoned rather than destroyed. Rain-streaked windows, a locked wooden classroom door, wet notebooks and diary pages on the floor, a few papers stuck to the wall, shallow black water only in small patches. Cold gray daylight, faint pale cyan signal noise from an unseen analog observation device, low saturation black and charcoal palette. The space should feel neglected, trapped, and repeatedly revisited, not explosive. No floating debris, no portal, no characters, no text, no logo, no watermark.
```

### 3. 잔향 구역 안정화 후 복도

대상 경로 제안: `resources/ui/chapter-1-stabilized-hallway.png`

```text
Wide cinematic UI background for a dark sci-fi fantasy tactical RPG, aftermath of a memory swamp stabilization inside an old European school hallway. The black rain has stopped, shallow dark water is receding from the floor, wet papers have fallen from the walls, and the repeating corridor finally feels still. The windows are gray and overcast, not bright. In the middle of the corridor, a very small warm golden memory crystal glows softly, the only warm color in the scene. Cold black, charcoal, blue-gray, pale cyan residue, restrained golden light. Quiet, exhausted, humane, no characters, no text, no logo, no watermark.
```

## 10. 현재 에셋 목록

### 캐릭터

- `resources/characters/Remaster/서하.png`
- `resources/characters/Remaster/이린.png`
- `resources/characters/Remaster/소아.png`
- `resources/characters/Remaster/서린.png`
- `resources/characters/Remaster/유란.png`
- `resources/characters/Remaster/세온.png`
- `resources/characters/Remaster/연희.png`
- `resources/characters/Remaster/화린.png`
- `resources/characters/Remaster/백야.png`
- `resources/characters/유나.png`
- `resources/characters/폭행학생.png`

### 적

- `resources/enemies/chair-figure.png`
- `resources/enemies/black-rain-afterimage.png`
- `resources/enemies/closed-corridor.png`
- `resources/enemies/boss-abuser-figure.png`
- `resources/enemies/boss-abuser-figure-enraged.png`

### UI 배경/소품

- `resources/ui/lobby-command-vehicle.png`
- `resources/ui/combat-mind-swamp.png`
- `resources/ui/codex-archive.png`
- `resources/ui/story-map-background.png`
- `resources/ui/abyss-school-interior.png`
- `resources/ui/chapter-1-repeating-hallway.png`
- `resources/ui/chapter-1-locked-classroom.png`
- `resources/ui/chapter-1-stairwell-safe-pocket.png`
- `resources/ui/chapter-1-boss-corridor-origin-point.png`
- `resources/ui/base-briefing-room.png`
- `resources/ui/memory-crystal-golden.png`

## 11. 금지/폐기 에셋

- `resources/advisors/지휘관.png`는 현재 정사에서 사용하지 않는다.
- 지휘관 초상화, 지휘관의 손, 지휘관이 기억 결정을 들고 있는 이미지, 지휘관이 콘솔 앞에 앉아 있는 이미지는 새 작업에 사용하지 않는다.

## 12. 에셋 관리 규칙

- 파일명은 가능하면 기존 게임 데이터와 맞춘다.
- 새 에셋을 추가하면 `ASSET_MANIFEST.md`를 갱신한다.
- 텍스트, 로고, 워터마크가 보이면 최종 배포 전 제거 버전이 필요하다.
- 최종 라인업 비교 시 얼굴 크기, 채도, 조명 통일성을 점검한다.
