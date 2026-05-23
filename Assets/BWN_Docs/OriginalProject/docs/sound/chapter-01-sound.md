# Chapter 01 Sound Design

Last updated: 2026-05-22

챕터 1 사운드 방향, 장면별 맵, 제작 초안, 수령/검수 절차를 통합 관리하는 문서.

---

## 사운드 방향과 목표

챕터 1은 공포 연출보다 "듣지 못했던 목소리를 처음 듣는 과정"이 핵심이다. 사운드는 놀래키는 효과보다 반복, 묻힘, 신호, 숨, 빗소리, 교실 잔향, 무전 잡음을 중심으로 설계한다.

주요 질감:
- 검은 비, 젖은 복도, 형광등 떨림
- 진공관/릴 테이프/브라운관 노이즈
- 먼 교실 웃음소리의 추상화된 잔향
- 문 안쪽에서 두드리는 작은 반복 신호
- 서하의 방패음과 전투 소리
- 유나 자력 각성 순간의 거칠고 밝은 백야 잔향

---

## 현재 상태

- 현재 프로토타입은 별도 오디오 파일을 사용하지 않는다.
- `src/js/sound.js`가 Web Audio API로 UI, BGM, 전투 피드백 톤을 생성한다.
- `App.js`는 `SOUND ON/OFF`, `startBgm('combat')`, `startBgm('lobby')`, `playUi()`를 사용한다.
- `CombatView.js`는 공격/스킬 시 `SoundManager.playAttack()`, `SoundManager.playSkill()`을 호출한다.
- 스토리 비트별 BGM/SFX 전환은 아직 세분화되어 있지 않다.
- Rio 수동 확인 결과 현재 BGM/SFX 체감 품질이 낮다. 배경음악은 노이즈처럼 들리고, 효과음은 질감과 임팩트가 약하다.
- Gemini Code: 사운드 구조/검증 완료. Gemini Web: 사운드 초안 제작 완료.
- 현재 repo에는 아직 오디오 파일이 반입되지 않았다.
- 핵심 API: `SoundManager.playStoryCue(...)`, `SoundManager.toggleAmbient(...)`.

---

## 구현 방향 후보

### 낮은 공수
- `sound.js`에 `startBgm('story')`, `startBgm('combat')`, `startBgm('boss')`, `startBgm('abyss')`, `startBgm('silence')` 정도만 추가한다.
- 장면별 SFX는 `playUi`, `playAttack`, `playSkill` 정도를 유지한다.

### 중간 공수
- `data.js`의 스테이지에 `bgmMode`, `ambientMode`, `enterSfx`, `clearSfx` 같은 메타데이터를 추가한다.
- `App.js` 또는 `StageMapView/StorySceneView`에서 스테이지 진입 시 `SoundManager.startBgm(stage.bgmMode)`를 호출한다.
- `StoryInterceptView`에서 특정 line에 `sfx` 필드가 있으면 `SoundManager.playStoryCue(sfx)`를 호출한다.

### 높은 공수
- 별도 오디오 파일 폴더(`resources/audio/bgm/`, `resources/audio/sfx/`, `resources/audio/ambience/`)를 추가한다.
- `sound.js`에 파일 로딩/캐싱/루프/페이드 시스템을 구현한다.
- 챕터 1 사운드 방향이 확정된 뒤 검토한다.

### 현재 권장

중간 공수 방향은 보류. 이유: 현재 Web Audio 기반 체감 품질이 낮아, 큐 연결을 늘리면 저품질 사운드 노출도 함께 늘어난다.

우선 현재 `sound.js`의 파형, 필터, 볼륨, 엔벨로프 방식을 점검하고, Web Audio만으로 개선이 어렵다면 Gemini Web 산출물/별도 파일 구조 도입을 검토한다.  
데이터 기반 cue 연결은 품질 기준이 정해진 뒤 적용한다.

---

## 장면별 사운드 맵

| 구간 | 목적 | 사운드 방향 |
|------|------|-------------|
| B0 프롤로그 | 작전 시작, 기지 관제 | 낮은 전기음, 진공관 허밍, 약한 무전 잡음 |
| B1 진입 | 잔향 구역 진입 | 검은 비, 젖은 발소리, 멀리 긁히는 의자 소리 |
| B2 신호 | 반복 신호 첫 감지 | 빗소리 아래 작은 두드림, 릴 테이프 역회전 |
| B3 유나 | 심연 신호 포착 | 얇은 형광등 고주파, 멀리서 닫힌 문 너머 웃음 |
| B4 목격 | 학교 폭력 기억 목격 | 교실 공기, 책/필통 낙하음, 웃음의 잔향, 순간적인 무음 |
| B5 신호 정화 실패 | 신호만으로 불가 판정 | 신호가 맞다가 끊기는 느낌, 노이즈 게이트 닫힘 |
| B6 유나 발견 | 생성자 현실 발견 | 물방울, 얕은 숨, 심장처럼 느린 저음 펄스 |
| 보스전 1차 | 회수 경로 확보 | 기존 combat보다 절제된 타격음, 방패음 강조 |
| B7 접촉과 광폭화 | 서하 접촉, 보스 재점화 | 장갑 접촉 전기음, 기억 역류, 검은 비 역류, "말하지 마" 잔향 |
| 보스전 2차 | 광폭화 보스 압박 | 더 빠른 저음 펄스, 찢어진 노이즈, 상향 낙하하는 빗소리 |
| B8 자력 각성 | 유나의 "그만해" | 순간 무음 후 백야 잔향, 고음이 아니라 거친 백색 플래시 사운드 |
| B9 에필로그 | 안정화와 기록 | 비가 멎은 뒤의 공간음, 낮은 기지 허밍, 부드러운 릴 테이프 정지 |

---

## B5~B9 상세 사운드 초안

아래는 Gemini Web에서 제작 방향으로 정리한 초안이다. 파일을 수령하면 아래 수령 절차에 따라 처리한다.

### B5 신호 정화 실패

| 구분 | 내용 | 제안 cue id |
|------|------|-------------|
| Ambience | 낡은 무전 잡음, 진공관의 낮은 웅웅거림 | `radio-tube-hum-loop` |
| SFX | 신호가 강제로 끊기는 둔탁한 아날로그 차단음 | `analog-signal-cut` |
| SFX | 멀리서 아주 작게 문을 두드리는 소리 | `distant-door-knock` |

### B6 유나 발견

| 구분 | 내용 | 제안 cue id |
|------|------|-------------|
| Ambience | 고장 난 천장 형광등이 깜빡이며 떠는 소리 | `broken-fluorescent-flicker` |
| Ambience | 심장 박동처럼 느리고 무거운 저음 펄스 | `slow-heart-pulse-loop` |
| SFX | 유나의 얕고 불안한 호흡음 | `yuna-shallow-breath` |
| SFX | 기괴하게 겹쳐 들리는 다중 웃음소리 | `layered-classroom-laughter` |
| SFX | 검은 빗방울이 고인 물에 떨어지는 소리 | `black-rain-water-drop` |

### 보스전 1차

| 구분 | 내용 | 제안 cue id |
|------|------|-------------|
| BGM | 억눌린 긴장감의 무거운 베이스 라인 | `boss-phase1-heavy-bass-loop` |
| SFX | 금속이 무겁게 부딪히는 절제된 방패 타격음 | `shield-heavy-impact` |

### B7 접촉과 광폭화

| 구분 | 내용 | 제안 cue id |
|------|------|-------------|
| Ambience | 검은 비가 천장으로 거꾸로 솟구치는 기괴한 빗소리 | `black-rain-reverse-rise-loop` |
| SFX | 장갑이 닿는 순간 튀는 거친 전기 스파크 | `glove-electric-spark` |
| SFX | 젖은 일기장이 찢어지는 소리 | `wet-diary-tear` |
| SFX | "말하지 마"가 뭉개지며 퍼지는 기괴한 잔향 | `dont-speak-distorted-echo` |

### 보스전 2차

| 구분 | 내용 | 제안 cue id |
|------|------|-------------|
| BGM | 박자가 빨라진 저음 펄스, 거칠게 찢어지는 노이즈 텍스처 | `boss-phase2-torn-pulse-loop` |
| SFX/Ambience | 공간 전체를 때리는 솟구치는 검은 비 환경음 | `black-rain-surge-hit` |

### B8 자력 각성

| 구분 | 내용 | 제안 cue id |
|------|------|-------------|
| Ambience | 각성 직전 모든 소리가 심연으로 빨려 들어가는 완전한 무음 | `abyss-silence-drop` |
| SFX | 무음을 깨고 터지는 폭발적이고 거친 백야 잔향 사운드 | `white-night-burst` |
| SFX | 억압 핵이 붕괴하며 내는 찢어지는 비명 | `oppression-core-collapse-scream` |

### B9 에필로그

| 구분 | 내용 | 제안 cue id |
|------|------|-------------|
| Ambience | 비가 멎고 남은 텅 빈 복도의 공허한 공간음 | `empty-corridor-after-rain-loop` |
| Ambience | 기지 내부의 고요한 백그라운드 노이즈 | `quiet-base-room-tone-loop` |
| SFX | 릴 테이프가 마찰을 일으키며 완전히 멈추는 아날로그 기계음 | `reel-tape-stop` |

---

## 우선 필요 목록

| 우선순위 | 제안 파일명 | 구분 | 대상 장면 | 목적 |
|---------|------------|------|----------|------|
| P0 | `black-rain-corridor-loop` | ambience | B1~B4 복도 | 검은 비와 젖은 복도 분위기 |
| P0 | `boss-enraged-loop` | bgm/ambience | 보스전 2차 | 광폭화 압박, 저음 펄스 |
| P0 | `white-night-burst` | sfx | B8 "그만해." | 백야 잔향 방출 |
| P1 | `signal-fail` | sfx | B5 신호 정화 실패 | 맞던 신호가 끊기는 느낌 |
| P1 | `glove-contact` | sfx | B7 서하 접촉 동조 | 장갑 접촉, 짧은 전기음 |
| P1 | `radio-base-hum-loop` | ambience | B0/B9 기지/에필로그 | 기지 관제, 안정화 후 기록 |
| P2 | `distant-classroom-laughter` | ambience/sfx | B3~B4 | 닫힌 교실 너머 웃음 잔향 |
| P2 | `shallow-breath` | sfx | B6 유나 발견 | 얕은 생존 신호 |

확장자는 반입 시 실제 포맷에 맞춰 붙인다. 예: `white-night-burst.wav`.

---

## 오디오 파일 수령 절차

### 권장 폴더 구조

```
resources/audio/
  bgm/
  ambience/
  sfx/
```

### 수령 체크리스트

- [ ] 파일 원본 위치 확인
- [ ] 파일명 임시/최종 여부 확인
- [ ] 포맷 확인 (`wav`, `mp3`, `ogg` 등)
- [ ] 길이 확인
- [ ] 루프 가능 여부 확인
- [ ] 볼륨 과다/과소 여부 확인
- [ ] 노이즈가 의도된 질감인지 저품질 artifact인지 판단
- [ ] 실제 게임 장면에 맞는지 확인
- [ ] 사용할 파일만 `resources/audio/`로 반입
- [ ] 반입 후 `ASSET_MANIFEST.md` 갱신

### Gemini Web 산출물 정리표

| 임시 파일명 | 제안 최종 파일명 | 구분 | 대상 장면 | 길이 | 포맷 | 루프 | 품질 판단 | 사용 여부 | 비고 |
|------------|----------------|------|----------|------|------|------|----------|----------|------|
|  |  | bgm/ambience/sfx |  |  |  |  |  |  |  |

---

## 믹싱 가이드

- 깜짝 놀라게 하는 공포 사운드 연출은 배제한다.
- 1980~1990년대 아날로그 장비의 낡은 기계음 텍스처를 우선한다.
- 무겁고 습한 공간의 질감을 살린다.
- 노이즈는 의도된 질감으로만 사용한다. 저품질 artifact처럼 들리면 `Revise` 또는 `Reject`로 판정한다.
- 대사를 덮는 BGM/SFX는 사용하지 않는다.
- 반복 재생되는 ambience/BGM은 피로도가 낮아야 한다.

---

## Web Audio 비교 기준 및 판정

각 후보 사운드는 현재 `src/js/sound.js` 생성음과 비교한다.

| 비교 항목 | 판단 기준 |
|----------|----------|
| 장면 적합성 | 장면 목적과 감정선을 강화하는가 |
| 캐릭터/세계관 적합성 | 점프스케어보다 반복 신호, 무전 잡음, 검은 비, 백야 잔향에 가까운가 |
| 노이즈 품질 | 의도된 질감인가, 저품질 artifact처럼 들리는가 |
| 반복 청취 피로도 | 루프되거나 자주 재생되어도 피곤하지 않은가 |
| 믹스 여유 | 대사와 UI를 덮지 않는가 |
| 구현 난이도 | 기존 `SoundManager`에 무리 없이 연결 가능한가 |

판정 규칙:
- `Use`: Gemini Web 산출물을 사용한다.
- `Revise`: 방향은 맞지만 재생성/수정이 필요하다.
- `Reject`: 장면 또는 품질 기준에 맞지 않아 사용하지 않는다.
- `WebAudio`: 파일 대신 기존 Web Audio를 개선해 사용한다.

---

## 다음 구현 메모

품질 통과 후에만 진행한다.

1. 파일을 `resources/audio/bgm/`, `resources/audio/ambience/`, `resources/audio/sfx/`에 배치한다.
2. `ASSET_MANIFEST.md`에 오디오 섹션을 추가하거나 갱신한다.
3. `src/js/sound.js`에 파일 로딩/캐싱/재생 방식을 추가할지 결정한다.
4. `src/js/data.js`에 `bgmMode`, `ambient`, `triggerSfx`, line 단위 `sfx`를 연결한다.
5. `App.js`, `StorySceneView.js`, `StoryInterceptView.js`에서 필요한 타이밍에 호출한다.
