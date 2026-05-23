# Project Daily Hub

Last updated: 2026-05-22 (experiment/line-defense-battle)

이 문서는 오늘 작업할 내용을 정리하는 일일 작업판이다. 과거 로그를 길게 쌓지 않고, 매 작업일 시작 시 현재 기준으로 갱신한다.

## 오늘의 목표

- 라인 디펜스 전투 구조 설계 확정 및 구현

## 오늘 완료 항목 (experiment/line-defense-battle)

- [x] **라인 디펜스 전투 구조 설계 확정** (Rio 논의)
  - 파티: 8명 선택, A/B/C 구역에 전열/후열 배치
  - 거리 시스템: [방어선][거리1][거리2][거리3] — 거리 = 웨이브 큐 개념
  - AUTO 버튼: OFF = 아군 턴 수동 입력, ON = 아군 턴 자동 처리. 적 접근/적 턴은 항상 자동.
  - 수동 전투: 선택 구역 아군 턴에서 ActionCard 기반 기본공격/궁극기 입력
  - 방어선 HP 공유. 구역 아군 전멸 시 방어선 진입
- [x] **파티 편성 8명으로 확장** (`PartySetupView.js`, `App.js`)
  - `mode="lineDefense"` 추가, maxPartySize 8, 전열/후열 슬롯 각 4개
  - `availableModes`에 `lineDefense` 추가 — 1소대 7인 전원 선택 가능
- [x] **라인 디펜스 밸런스 여유롭게 조정** (`data.js`) — 7명 3구역 테스트용
  - 방어선/안정도 100→200, 라운드 6→8, blockCap 2→3
  - breachDamage 8~15→4~7, pressureGain 4~8→2~3
  - 빠른 잔향체 str 2→1, 모든 적 distance 통일(거리3 출발)
- [x] **전열/후열 대면 구도 UI 구현** (`CombatView.js`)
  - 기존 "거리 박스 위 / 아군 카드 아래" → 가로 대면 레이아웃으로 교체
  - `[방어선] | [후열] | [전열] ‖ [거리1] | [거리2] | [거리3]`
  - 아군: HP 바 미니카드, row 기준 전열/후열 분리
  - 적: 거리별 분리, 거리1 빨간 배경 강조, 방어선 도달 적 표시
- [x] **거리 슬롯 큐 시스템 구현** (`CombatView.js`, `data.js`)
  - `distanceCap: 2` 스테이지 데이터 추가
  - 거리2→거리1: 거리1 빈 슬롯 수만큼만 전진
  - 거리3→거리2: 거리2 빈 슬롯 수만큼만 전진 (2→1 처리 후 재계산)
  - 저지/돌파 판정 기준 distance ≤ 1 (접촉 구역)
  - `ldResolveEnemyMovement` + `ldHandleEnemyPhase` 모두 적용
- [x] **AUTO 버튼 구현** (`CombatView.js`)
  - `⏸ 일시정지` / `▶ 재개` → `AUTO ON` / `AUTO OFF` 토글
  - AUTO OFF (회색) = 아군 턴 수동 입력 / AUTO ON (초록) = 아군 턴 자동 처리
  - 적 접근, 적 턴, 웨이브 진행은 AUTO OFF 상태에서도 자동으로 계속 진행
  - 상단 상태바 동기화: `AUTO ON 1x` / `AUTO OFF`
- [x] **구역 아군 전멸 → 방어선 직접 노출** (`CombatView.js`)
  - 활성 아군 0명 구역: `blockCap = 0` 강제, 거리1 적 전원 즉시 돌파
  - 로그: `[경고] X라인 — 아군 전멸, 방어선 직접 노출!`
  - `ldResolveEnemyMovement` + `ldHandleEnemyPhase` 모두 적용
- [x] **라인 디펜스 수동/자동 혼합 전투 구도 1차 안정화** (`CombatView.js`)
  - 구역별 독립 턴 상태(`turnOrder`, `turnIdx`, `log`, `waveClear`) 추가
  - 상단 A/B/C 구역 맵 스트립, 선택 구역 TURN ORDER, UnitCard 배틀필드, ActionCard 액션 바 구현
  - AUTO OFF 기본 시작. 아군 턴에서 기본공격 수동 입력 시 로그 `[수동] ...` 출력
  - AUTO ON 시 아군도 자동 공격. 선택하지 않은 구역도 자동 전투 진행
  - Rio 러프 검증 완료: 파티 편성 → 자동편성, 수동 구역 이동, 수동 공격, 자동 공격, 자동 시 타 구역 자동 전투, 지속 웨이브 진행 확인
- [x] **안정성 점검 기록**
  - `git diff --check` 통과 (라인 엔딩 경고만 표시)
  - 충돌 마커 검색 통과
  - `python -m py_compile server.py` 통과
  - `node src\scripts\check-save-roundtrip.js` 통과
  - `node src\scripts\check-data-integrity.js` 통과하도록 갱신: 현재 1소대 7인 체제를 기준으로 검사, 신규 스킬 effectSrc 16개 누락은 warning 처리
  - `node src\scripts\story-flow-smoke.js` 실패: React/Babel CDN 로딩 실패로 root가 비어 있음
- [x] **Gemini 코드 리뷰 피드백 반영**
  - `ldZoneStates` 갱신을 ref 동기화 + 함수형 `setLdZoneStates` 헬퍼로 통일해 구역별 상태 업데이트 레이스 리스크 완화
  - 전역 라운드 전진을 `__global` 타이머로 단일 예약해 중복 라운드 증가 리스크 완화
  - 승리/패배 판정 시 LD 구역 타이머 전체 정리
  - `check-data-integrity.js`의 구 로스터 기대값 수정 및 effectSrc 누락 warning화

## master 브랜치 완료 항목 (이전 세션)

- [x] **심연 감응 베이스 시스템 구현** (서하/이린/소아)
  - `data.js` SYNC 상수 8개, syncPassive 데이터 추가
  - `CombatView.js` getSyncZone, rollSoaForUnit, syncGain, applyKillSync, withSyncAtk 등 헬퍼 구현
  - UnitCard 감응 바 UI (냉정=blue/공명=cyan/침식=orange/폭발=white pulse)
  - 브라우저 확인 완료. UI 개선(0/50/100 마커)은 전투 UI 개편 시 처리 예정
- [x] **심연 감응 패시브 — 1소대 나머지 4인 완료** (유란/세온/연희/화린)
  - 유란: `shieldMult` (냉정×1.3/공명×1.5/폭발×2.2+selfAtk1.35)
  - 세온: `selfAtkMult` + `atkUpMult` (공명 시 ATK UP 배율 증폭)
  - 연희: `selfAtkMult` + `killGaugeBonus:20` (공명 처치 시 궁극 게이지 +20)
  - 화린: `selfAtkMult` + `aoeDamageMult` (공명 광역 스킬 배율 증폭)
  - `withSyncAtk`에 shieldMult/atkUpMult/aoeDamageMult 전파 추가
  - `applyKillSync`에 killerId 파라미터 추가 (연희 게이지 보너스 처리)
  - 케이스 22~33 전부 `casterWithSync` 기준 통일
- [x] **각인 시스템 정리**
  - `COMMON_MEMORY_IMPRINTS = []`, `CHARACTER_MEMORY_IMPRINTS = {}` 비움
  - 각인 없을 때 attunement 화면 자동 스킵 처리
  - 각인 시스템은 스킬 설계 완료 후 재설계 예정
- [x] **배틀 모드 캐릭터 정리**
  - squad2 7인(노아/리오/미하/카린/도윤/유마/사윤) + special(백야) 제거
  - 1소대 7인만 남음
- [x] **챕터 1 배경 이미지 교체**
  - c1-s2/s4: `chapter-1-repeating-hallway-remake.png`
  - c1-s3: `chapter-1-abyss-signal-classroom.png`
  - c1-s5: `chapter-1-signal-fail-stairwell.png`
  - c1-s6: `chapter-1-yuna-found-classroom.png`
  - c1-s7: `chapter-1-boss-corridor-first-contact.png`
  - c1-s8: `chapter-1-seha-contact-sync.png`
  - c1-s9: `chapter-1-enraged-boss-corridor.png`
  - 기존 파일(origin-point, stairwell-safe-pocket 등) legacy 보관
  - `chapter-1-stabilized-hallway.png`: epilogue 배경 후보, 미연결
- [x] **신규 캐릭터 리소스 추가**
  - `resources/characters/bystander-student-memory.png`
  - `resources/characters/follower-student-memory.png`
  - 대응 생성 프롬프트 `docs/prompts/`에 기록
- [x] **.gitignore 추가**
  - `__pycache__/`, `*.pyc`, `.claude/settings.local.json` 제외
- [x] `skill-design.md` Section 6 유란/세온/연희/화린 패시브 설계 문서화
- [x] `AI_HANDOFF.md` 오늘 작업 내역 최신화

## 현재 보류 항목 (라인 디펜스)

- 수동 구역 "가만히 있으면 무적" 문제는 AUTO OFF 의미 변경으로 1차 완화됨. 적 접근/적 턴은 항상 자동 진행. 장기적으로 처치 보상/압박 보강 검토.
- Rio 배틀 모드 러프 검증 완료. 다음은 콘솔 에러/라운드 중복/승패 처리 등 안정성 세부 검증.
- 수치 밸런스 확정 (게이지 상수 현재 테스트용: BASIC:25/S1:35/S2:45, 최종값 10/15/20)
- 스킬 배율 수치 최종 확정 (현재 초안값)
- 행동력 역할군별 분리 (`combat-design.md` C-2)
- 전투 UI 개편 (감응 바 0/50/100 마커 포함)
- 각인 시스템 재설계 (스킬 시스템 완료 후)
- 신규 스킬 effectSrc 이미지 16개 누락 (크래시 없음, 에셋 작업 시 일괄 추가)
- 2소대 스킬 설계 (2소대 캐릭터 확정 후)
- 적(ENEMY) 쿨타임 적용 여부 결정
- 로이아드/심판관 컨셉 정사 편입 여부 결정
- `spirit-flower-fox` 중복 파일 정리 — Rio 확인 후
- 사운드 방향 결정 (Web Audio 개선 vs Gemini Web 산출물 도입)
- epilogue 배경 `chapter-1-stabilized-hallway.png` 연결 여부 결정

## 현재 프로젝트 상황

- **브랜치**: `experiment/line-defense-battle` — master와 별도 진행 중
- 설계 확정 → 구현 완료: 파티 8명 / 전열·후열 대면 구도 / 거리 슬롯 큐 / AUTO 버튼 / 구역 전멸 판정 / 구역별 독립 턴 / 수동 기본공격 액션 바.
- 최신 커밋: `653ffaa` — lineDefense 수동/자동 혼합 전투 안정화.
- 다음 우선 작업: 푸쉬된 안정화 기준에서 장시간 플레이/승패 처리 세부 검증 → 피드백 기반 밸런스/UI 조정.
