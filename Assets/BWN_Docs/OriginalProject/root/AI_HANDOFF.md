# AI 인수인계 문서

Last updated: 2026-05-22

새 AI 채팅은 이 문서를 먼저 읽는다. 다른 파일은 현재 작업에 필요한 경우에만 연다.

## 협업 구조

현재 프로젝트는 Rio가 전체 디렉팅을 맡고, Codex와 Claude가 역할을 나누어 함께 개발한다.

- **Rio: 총괄 디렉터**
  - 프로젝트의 최종 방향, 우선순위, 기획 승인, 톤앤매너 최종 판단을 담당한다.
  - Codex와 Claude는 Rio의 결정을 기준으로 작업한다.

- **Codex: PM / 네러티브 / 세계관 관리자**
  - 담당 범위: `docs/scenario/`, `docs/world/`, `docs/project/`, 용어집, 챕터 스크립트, 씬 연출, 캐릭터 말투, 세계관 정합성.
  - PM 범위: 오늘 작업할 내용 정리, 빠진 작업 탐색, 우선순위 제안, 문서/코드/에셋 간 정합성 점검, 프로젝트 안정성 리스크 확인, AI 간 작업 인수인계 정리.
  - 시나리오가 게임에 출력되어야 할 때는 승인된 문서 내용을 기준으로 `src/js/data.js`의 대사/스토리 데이터만 동기화할 수 있다.
  - 코드 구조, 전투 로직, 밸런스 수치, UI 동작, 저장 시스템은 Rio가 명시적으로 요청하지 않는 한 건드리지 않는다.
  - Codex는 단순 작성자가 아니라 프로젝트 관리 보조자다. 작업 시작 전 현재 상태, 누락, 리스크, 다음 우선순위를 짧게 정리하고 필요하면 문서에 반영한다.

- **Claude: 코드 / 밸런스 / 인게임 구현 담당**
  - 담당 범위: `src/`, `server.py`, 전투 메커니즘, 스킬 동작, 적 밸런스, 성장/진행 구조, UI 구현, 데이터 검증, 스모크 테스트, 런타임 디버깅.
  - 시나리오 문장은 보존한다. 이미 승인된 시나리오 변경을 게임 데이터에 반영하는 경우에만 텍스트를 수정한다.
  - 스토리와 맞닿은 기능을 구현할 때는 최신 시나리오 문서를 먼저 확인한다.

- **Gemini Code Assist: 코드 보조 / 탐색 담당**
  - 담당 범위: 코드 리딩, 버그 위치 탐색, 단순 리팩터링 제안, 반복 작업 보조, 테스트 보조.
  - 시나리오, 세계관, 캐릭터 말투, 정사 설정은 임의로 수정하지 않는다.
  - 구현 변경이 세계관이나 시나리오에 영향을 주면 먼저 Rio에게 확인한다.

- **공동 인게임 개발 원칙**
  - Codex는 장면의 의미, 세계관, 인물의 말, 사건의 정서를 정의한다.
  - Claude는 그것이 전투, UI, 데이터 흐름, 밸런스 안에서 어떻게 플레이되는지 구현한다.
  - Gemini는 코드 탐색과 보조 작업으로 Claude/Codex의 판단을 지원한다.
  - 변경이 세계관과 시스템을 모두 건드리면 문서를 먼저 갱신하고, 그다음 코드/데이터에 반영한다.

## Codex PM 운영 원칙

Codex는 새 작업을 시작할 때 다음을 우선 확인한다.

1. 오늘 해야 할 작업이 무엇인지 정리한다.
2. 이전 작업에서 빠진 문서, 코드, 에셋, 검증 항목이 있는지 확인한다.
3. 작업이 시나리오, 세계관, 전투, UI, 밸런스, 에셋 중 어디에 영향을 주는지 분류한다.
4. Claude나 Gemini에게 넘길 수 있는 작업과 Codex가 직접 처리해야 할 작업을 구분한다.
5. 프로젝트 안정성 리스크를 확인한다: 데이터 무결성, 저장 호환성, 스토리 흐름, 에셋 경로, 미검증 변경, 깨진 참조.
6. 작업 후 `AI_HANDOFF.md`, `DECISIONS.md`, `ASSET_MANIFEST.md` 중 갱신이 필요한 문서가 있는지 확인한다.

Codex가 Rio에게 보고할 때는 다음 형식을 기본으로 한다.

- 오늘 우선순위
- 누락/리스크
- 필요한 결정
- Claude/Gemini에게 넘길 작업
- Codex가 직접 처리할 작업

## 새 채팅 사용법

새 채팅에는 `AI_HANDOFF.md`를 먼저 제공한다. 이후 작업에 필요한 파일만 추가한다.

작업별 참고 파일:

- 오늘 작업판: `docs/project/daily.md`
- 실시간 AI 작업 지시: `docs/project/ai-dispatch.md`
- AI 작업 브리프: `docs/project/ai-task-briefs.md`
- 시나리오 스크립트: `docs/scenario/chapter-01.md`
- 시나리오 용어집: `docs/scenario/glossary.md`
- 세계관 / 인물 톤: `docs/world/lore.md`, `docs/world/character-profiles.md`
- 게임 대사 동기화: `src/js/data.js`
- 코드 흐름: `src/js/App.js`, `src/js/CombatView.js`, `src/js/StageMapView.js`, `src/js/PartySetupView.js`
- 아트 / 에셋: `docs/art/art-direction.md`, `docs/art/chapter-01-resource-needs.md`, `ASSET_MANIFEST.md`
- 사운드 설계: `docs/sound/chapter-01-sound.md`
- 장기 결정 기록: `DECISIONS.md`

의미 있는 변경 후에는 이 문서를 짧게 갱신한다. 긴 작업 로그는 남기지 않는다.

## 일일 작업판 운영

- `docs/project/daily.md`는 하루마다 현재 작업 기준으로 갱신하는 작업판이다.
- 과거 작업 로그를 길게 쌓지 않는다. 오래된 항목은 정리하거나 오늘 기준으로 덮어쓴다.
- 중요한 장기 결정만 `DECISIONS.md`에 승격해 기록한다.
- Claude와 Gemini에게 작업을 맡길 때는 `AI_HANDOFF.md`와 `docs/project/daily.md`를 함께 제공한다.
- 반복해서 붙여넣을 작업 헤드는 `docs/project/ai-task-briefs.md`를 사용한다.
- 작업 종료 시 Codex가 완료/보류/리스크/다음 우선순위를 `docs/project/daily.md`에 정리한다.

## AI 디스패치 운영

- `docs/project/ai-dispatch.md`는 지금 당장 Claude/Gemini에게 전달할 작업 지시를 담는 실시간 문서다.
- `docs/project/daily.md`는 오늘 전체 작업판이고, `docs/project/ai-dispatch.md`는 현재 전달할 한 건의 지시서다.
- Codex가 디스패치 문서를 갱신하고, Rio는 해당 문서를 다른 AI에게 전달하거나 읽게 한다.
- 디스패치가 완료되면 결과를 `docs/project/daily.md`에 반영하고, `docs/project/ai-dispatch.md`는 다음 지시로 갱신한다.

## 프로젝트 정보

- 제목: Boundary White Night
- 한국어 제목: 경계의 백야
- 스택: React 18 CDN, Babel Standalone, Tailwind CDN, Python `server.py`
- 진입점: `index.html`
- 앱 라우터: `src/js/App.js`
- 메인 게임 데이터: `src/js/data.js`
- 개발 URL: `http://localhost:3010`

## 현재 정사

- 기존 Commander/Anchor 플레이어 대입 캐릭터는 삭제되었다.
- 조직명은 **제8관측국 경계반**이다. `루시드 버지`는 더 이상 팀명으로 사용하지 않는다.
- 플레이어의 위치는 **VERGE 전술 터미널**이다. 게임 안의 인물이 아니라 작전을 관찰/운용하는 인터페이스다.
- 플레이어는 심연에 진입하거나, 생성자를 직접 위로하거나, 대화 주체로 등장하지 않는다.
- 공식 세계관 용어는 **잔향 구역**, **잔향체**로 고정한다.
- 정화는 초능력이 아니다. 현장 전투, 아날로그 신호 동조, 생성자의 자력 각성이 맞물려 발생하는 안정화 현상이다.
- 서린은 기지에서 통신 관제와 심연 신호 해석을 담당한다.
- 이린은 작전 지역에서 전투와 함께하는 현장 지원 요원이다. 회복, 전투 보조, 근거리 신호 감지, 현장음 송출 보조를 맡는다.
- 챕터 1의 중심 인물은 서하, 소아, 이린, 서린, 유나다.
- 챕터 1 하이라이트:
  - B4: 요원들이 주도/동조/방관으로 이루어진 학교 폭력 기억을 목격한다.
  - B5: 서린이 신호만으로는 안정화가 불가능하다고 판단하고, 생성자 위치 확인으로 목표가 전환된다.
  - B6: 침식 중심부에서 기절한 유나를 발견하고 회수하려는 순간 보스급 잔향체가 길을 막는다.
  - 보스전 1차: 현장팀이 유나 회수 경로를 열기 위해 보스를 1차 무력화한다.
  - B7: 서하가 특수 장갑으로 유나와 짧게 접촉 동조하고, 보스가 광폭화한다.
  - 보스전 2차: 광폭화 보스를 다시 제압해 억압 핵을 노출시킨다.
  - B8: 유나가 “그만해.”라고 말하며 자력 각성하고, 보스 막타처럼 억압 구조가 붕괴한다.

정사 기준 문서:

- `docs/world/lore.md`
- `docs/scenario/glossary.md`
- `docs/scenario/chapter-01.md`
- `docs/world/character-profiles.md`
- `docs/art/art-direction.md`

## 현재 상태

- 챕터 1 시나리오/세계관 문서는 지휘관 삭제 정사 기준으로 개정되어 있다.
- `docs/scenario/chapter-01.md`는 2026-05-20 기준 새 플로우로 개정되었다. `src/js/data.js`는 새 B5~B8 2페이즈 보스 구조와 재동기화되었다.
- 스토리 모드 챕터 1 파티 편성은 현재 서하, 이린, 소아 3명만 사용한다. 유란/세온/연희/화린은 배틀 모드 전용이다.
- `docs/world/character-profiles.md`, `docs/art/art-direction.md`, `ASSET_MANIFEST.md`는 최신 정사 기준으로 정리되어 있다. 보스전 원점 복도는 나선형 포털 대신 닫힌 교실 문/검은 비/백야 잔향 방향으로 교체 권장.
- `src/js/data.js`, `src/js/StorySceneView.js`, `src/js/CombatView.js`에는 현재 `지휘관`, `지휘관님`, `resources/advisors/지휘관.png` 참조가 없다.
- 챕터 1 스토리 파티 제한은 서하/이린/소아 3명 기준으로 검증되었다.
- 2026-05-21 작업 방향: 챕터 1 새 2페이즈 보스 흐름은 코드/데이터 정합성 확인과 Rio 수동 검증이 끝났다. 기능 흐름은 엔딩까지 연결되지만, 대사/연출/사운드 품질 개선이 필요하다.
- 기존 `src/js/CombatView.js`의 midScene 로직은 보존되어 있지만, 현재 `data.js`에는 챕터 1 보스 midScene 데이터가 없다.
- **데미지/힐 플로팅 텍스트 2회 표시 버그 수정됨**: `UnitCard`가 `CombatView` 내부 const로 선언되어 있어 매 렌더마다 언마운트/리마운트되었고, CSS 애니메이션이 재시작되어 2번 뜨는 현상이 발생했다. `UnitCard`를 최상위 함수로 이동하고 `unitFloats`, `impactKind`, `unitBursts`, `enraged`를 props로 전달하는 방식으로 수정됨. (`CombatView.js`)
- **Claude 구현 완료**: `src/js/data.js` 단독 수정으로 `c1-s5`~`c1-s9` 새 스테이지 흐름이 추가되었다. 기존 B7 `midScenes`/`midSceneHpThreshold`는 `data.js`에서 제거되었고, 광폭화 보스는 `ENEMY_BASE_DATA` index `104`로 추가되었다.
- **브라우저 수동 확인 완료**: Rio가 `c1-s8 -> c1-s9` 전환, `c1-s9` 광폭화 보스 이미지 표시, `c1-s9` 승리 후 엔딩 연결이 정상 작동함을 확인했다.
- **품질 이슈**: 플레이와 엔딩 연결은 작동하지만, 일부 대사가 캐릭터성이 약하고 상황 압력에 충분히 대입되지 않은 느낌이 있다. "이 상황에서 굳이 저 이야기를?"처럼 정보/감정 배치가 어긋나 보이는 지점이 있다.
- **시나리오 폴리싱 진행**: `docs/scenario/chapter-01.md` B5~B9 대사/연출 1차 폴리싱 초안이 반영되었다. 주요 방향은 기능 설명 대사를 줄이고, 서린=신호/판단, 이린=호흡/현장 지원, 소아=현장 감각, 서하=차단/진입 판단으로 말의 역할을 더 분명히 하는 것이다. B9에서 이린이 기지에 있는 것처럼 보이던 위치 오류도 현장 지원으로 정리했다.
- Rio가 남긴 메모성 `//` 주석은 본문에서 제거했고, 의도는 최종 대사/연출로 반영했다. 가해자 형상 대사는 `"다시 말해 봐."`, 유나의 최종 각성 대사는 `"그만해."`로 정리했다. 기억 결정 색상은 `푸른빛`으로 정리했다.
- **B5~B9 data.js 동기화 완료 (2026-05-21)**: `docs/scenario/chapter-01.md` 폴리싱 기준으로 `src/js/data.js` B5~B9 대사 30개소 이상 반영. c1-s5~c1-s9 preScene/postScene/epilogue 포함. 가해자 형상 `"말하지 마."`, 유나 `"그만해."`, 기억 결정 `"푸른빛"` 확정.
- **B5~B9 data.js 추가 보정 완료 (2026-05-21)**: `clearText`의 이전 `"황금빛"` 표현을 `"푸른빛 기억 결정"` 기준으로 정리했고, B8 postScene 말미에 소아 `"유나."` 대사를 보강했다. App/Combat/밸런스/사운드는 변경하지 않았다.
- **Web Audio 품질 고도화 완료 (2026-05-21)**: `src/js/sound.js`에 WaveShaper tanh 포화, BiquadFilter 체인(LPF + 노치), LFO 변조 3기법 적용. `makeSaturator()`, `attachLfo()`, 포화+LFO 옵션이 `toggleAmbient`/`makeNoise`/BGM 모드에 연결됨. story cue `black_rain`, `radio_static`, `fluorescent` 파라미터 갱신. 실제 오디오 파일 없이 합성 품질 상향.
- 사운드 설계/수령/비교 통합 문서: `docs/sound/chapter-01-sound.md`. B5~B9 초안, 믹싱 가이드, 수령 체크리스트, 판정 기준 포함.
- **2026-05-21 Claude 작업 결과**: `src/js/App.js`의 `onStoryCombatComplete()` 에필로그 전환 조건이 `nodeId === 'c1-s9'` 기준으로 수정되었다. 코드와 `src/js/data.js`의 최종 보스전 구조는 정합적으로 확인되었다.
- Playwright가 설치되어 있지 않아 Claude의 브라우저 자동화 검증은 미실시. Rio가 수동 브라우저 검증으로 `c1-s9` 보스전 → B8 postScene → B9 epilogue 연결을 확인했다.
- 현재 저장소에는 `manifest.json`이 없고 `index.html`에도 manifest 링크가 없다. PWA 전용 manifest/icon은 추후 VERGE 앱 아이콘 준비 시 검토한다.
- `server.py`의 `write_data_js()` 아래에 있던 실행 불가능한 죽은 코드 블록은 제거되었다.
- `src/js/PartySetupView.js`에는 기존 수정 사항이 있다. Rio가 명시적으로 요청하지 않는 한 되돌리지 않는다.
- 현재 로컬 셸에서 `node` 명령이 인식되지 않는다. Node가 설치되거나 PATH에 잡히기 전까지 JS 검증 명령은 실패할 수 있다.
- `index.html`에 모바일(iOS) 지원 메타태그가 추가되었다: viewport width=900, apple-mobile-web-app-capable, apple-touch-icon(서하.png). 아이폰 17 가로 모드 기준으로 검증 완료.
- **전투 시스템 부분 개편 완료 (2026-05-20)**:
  - `SYSTEM.DEF_COEFF: 100 → 24`. 목표 기반 역산 방식 채택. defense=1→25% 감소, defense=3→50% 감소. D-018 참조.
  - `CombatView.js` UnitCard ultimateGauge 바 UI 주석 처리. 데이터 추적은 유지.
  - 전투 시스템 설계 문서 신규 작성: `docs/project/combat-design.md`.
  - 소아 `str: 1 → 2`, physical 타입으로 전환. chaos 타입은 현재 파티에서 제거, 추후 활용 예정.
  - 행동력 기본값 통일 완료 (2026-05-21): 모든 아군/적 `speed: 1`. 현재는 전원 동률이라 턴 순서는 여전히 랜덤이지만, 이후 캐릭터 개성 수치 부여가 바로 반영되는 기준선 상태.
  - `DataTableView` 라벨 `SPEED` → `행동력` 변경.
  - 잔여 개선 후보: 행동력 역할군별 분리, ultimateGauge 발동 로직 (Rio 방향 결정 후 진행). 행동력 초안은 `docs/project/combat-design.md` C-2 참조.
- **Gemini 사운드 조사 결과**: `src/js/sound.js`에는 챕터 1에 필요한 핵심 엔진(`playStoryCue`, `toggleAmbient`)이 이미 갖춰져 있다. 다만 Rio 수동 확인 결과 현재 BGM/SFX 체감 품질이 낮고, Gemini Web 사운드 초안은 아직 repo에 반입되지 않았으므로, 우선순위는 단순 cue 연결이 아니라 사운드 산출물 정리와 품질 방향 재설정이다.
- **2026-05-21 세션 완료 작업 요약**:
  - `App.js` `onStoryCombatComplete()` 에필로그 전환 조건 `c1-s6 → c1-s9` 수정
  - 모든 아군/적 `speed: 1` 기준선 통일, `DataTableView` 라벨 `SPEED → 행동력` 변경
  - `sound.js` Web Audio 3기법 고도화 (WaveShaper/BiquadFilter/LFO)
  - B5~B9 대사 `data.js` 동기화 (chapter-01.md 폴리싱 기준)
  - B5~B9 추가 보정: B8 소아 대사 보강, `clearText` 푸른빛 기억 결정 정리
  - 브라우저 수동 검증: Rio가 c1-s9 보스전 → B8 postScene → B9 epilogue 흐름 확인
- **미결**: `clearText`에서 `"황금빛 기억 결정"` 표현이 폴리싱 기준(`"푸른빛"`)과 불일치. Rio 결정 필요.
- **쿨타임 기반 스킬 시스템 구현 완료 (2026-05-21) — 1소대 전원**:
  - `docs/project/skill-design.md` 신규 작성 — 1소대 스킬 설계 문서, 게이지 상수, 소아 확률 판정 시스템 포함.
  - `data.js` SYSTEM: `GAUGE_ON_BASIC:25`, `GAUGE_ON_SKILL1:35`, `GAUGE_ON_SKILL2:45` (테스트용 상향, 추후 10/15/20 복원 예정). `MANA_GAIN_ON_ATTACK`은 레거시/적 유닛 호환성 유지.
  - `data.js` SKILL_DATA 인덱스 15~33 추가: 1소대 7인 전용 스킬 19개.
  - `data.js` CHARACTER_MEMORY_IMPRINTS 키를 `skill0` 기준 → `character.index` 기준으로 재매핑. `CombatView.js` 조회도 `unit.skill0 → unit.index`.
  - `data.js` 서하/이린/소아: `mana/maxMana` 제거, `skill0Cd/skill1/skill1Cd/skillUlt` 추가. 소아 `basicHits:2`, 3연타 판정 시스템(`rollSoa()`) 구현.
  - `data.js` 유란/세온/연희/화린: `mana/maxMana` 제거, `skill0Cd/skill1/skill1Cd/skillUlt` 추가. `availableModes:['battle']` 유지.
  - `CombatView.js` 신규 시스템 전체 구현: `rollSoa()`, `executeBasicAttack` 신/구 분기, `executeNewSkill()` (케이스 0,2,15~33), CD 틱/초기화, 오토모드 우선순위, 4버튼 UI, 게이지/CD 패널, `turn-start-flash` 애니메이션.
  - `src/css/main.css` `turn-start-flash` 키프레임 추가.
- **현재 게이지 상수**: 테스트용 상향값 (BASIC:25/S1:35/S2:45). Rio 밸런스 검증 후 최종값 확정 필요.
- **안정성 검사 완료 (2026-05-21)**: 핵심 게임플레이 이상 없음. 비크리티컬 이슈: 신규 스킬 `effectSrc` 이미지 16개 누락(시각 이펙트만, 크래시 없음), `spirit-flower-fox` 중복(미연결 드래프트 에셋).
- **신규 메카닉 논의 완료 (2026-05-21)**: 설계안은 `docs/project/combat-design.md` Section 7 참조.
- **로이아드 / 직속 심판관 아트 드래프트 정리 (2026-05-21)**: 신규 상층부 캐릭터 컨셉 이미지는 `resources/characters/Remastr(4)/`에 있다. 상세 판단 메모는 `docs/art/royard-and-inquisitorial-adjudicator-concepts.md`. 아직 정사/인게임 데이터에는 반영하지 않았다.
- **심연 감응 시스템 설계 확정 (2026-05-22)**:
  - 명칭: **심연 감응** (잔향 구역 감정 장 노출 수준). 모든 모드/챕터 공통 적용.
  - 구간: 냉정(0~33) / 공명(34~66) / 침식 경고(67~99) / 폭발 트리거(100 → 25 초기화)
  - 전투 시작값: 25. 100 도달 시 패시브 폭발 2턴 후 25 초기화.
  - 증가: 턴 경과(자동 소량) + 잔향체 피해 수령(중간). 자연 감소 없음.
  - 감소: 차단 스킬 사용(중간) + 이린 회복 시 대상 소량 + 적 처치 시 소량.
  - 스테이지 클리어 후 25 수렴(완전 리셋 아님).
  - 캐릭터별 개별 게이지.
  - 시스템 구조: `docs/project/combat-design.md` Section 8.
  - 캐릭터 패시브: `docs/project/skill-design.md` Section 6.
  - **서하 패시브**: 냉정=공격력+50%/받는힐-40% / 공명=아군 공격력+25% / 폭발=공격력+80% 2턴.
  - **이린 패시브**: 냉정=힐-30%/마법피해+30% / 공명=힐+30%/힐 시 대상감응-5 / 폭발=힐불가+마법피해+100% 2턴.
  - **소아 패시브**: 냉정=약점+10%/빗나감-10% / 공명=연타 첫타 확정명중 / 폭발=빗나감/약점 각50% 2턴.
  - 특수 증감(보스 추가, midScene, 이벤트 구역 등)은 베이스 검증 후 추가.
- **심연 감응 베이스 구현 완료 (2026-05-22)**:
  - `data.js` SYSTEM에 SYNC 상수 8개 추가 (SYNC_START:25 / TURN_GAIN:3 / DAMAGE_GAIN:8 / KILL_REDUCE:5 / HEAL_REDUCE:3 / BLOCK_REDUCE:12 / RESET:25 / EXPLODE_DURATION:2).
  - `data.js` 서하/이린/소아 `syncPassive` 데이터 추가 (냉정/공명/폭발 구간 효과 정의).
  - `CombatView.js` 모듈 레벨에 `getSyncZone()`, `rollSoaForUnit()` 추가.
  - `CombatView.js` UnitCard에 심연 감응 바 추가 (냉정=blue/공명=cyan/침식=orange/폭발=white pulse, 6px 라벨 + 얇은 바).
  - `CombatView.js` 내부에 `syncGain()`, `applyKillSync()`, `withSyncAtk()`, `getSyncHealMult()`, `getSyncReceivedHealMult()` 헬퍼 추가.
  - `startBattle`: 모든 아군 유닛에 `syncLevel: 25, syncExplodeTurnsLeft: 0` 초기화.
  - `advanceTurn` 턴 시작 처리: 해당 행동자 아군 syncLevel +3, syncExplodeTurnsLeft 카운트다운.
  - 적 AI 피해 → 아군 syncLevel +8, 100 도달 시 폭발 트리거 + 25 초기화 + 로그.
  - `executeBasicAttack`: `withSyncAtk` 적용, 소아 `rollSoaForUnit`, 적 처치 시 `applyKillSync`.
  - `executeNewSkill`: 서하/소아 damage case에 `casterWithSync` 적용, 이린 heal case에 `syncHealMult`/`getSyncReceivedHealMult`/공명 힐 감응 감소 적용, 이린 폭발 시 힐 불가 처리, killSync 적용.
  - **브라우저 확인 완료 (2026-05-22)**: 배틀 모드에서 감응 바 표시 동작 확인. 기능은 정상.
  - **UI 개선 필요 (전투 UI 개편 시 함께 처리)**: 현재 감응 바는 색상+라벨로만 구간을 표시함. 0 / 50 / 100 기준점을 시각적으로 구분하는 마커(눈금, 구분선, 수치 표시 등)가 필요하다는 피드백. 전투 UI 전반 개선 작업 시 함께 처리할 것.
- **2026-05-22 캐릭터/각인 정리**: `AGENT_BASE_DATA`에서 squad2 7인(노아/리오/미하/카린/도윤/유마/사윤) + special(백야) 제거. 1소대 7인만 남음. `COMMON_MEMORY_IMPRINTS = []`, `CHARACTER_MEMORY_IMPRINTS = {}` 비움. 각인 시스템은 스킬 설계 완료 후 재설계 예정. 각인 없을 때 attunement 화면 자동 스킵 처리.
- **심연 감응 패시브 1소대 전원 완료 (2026-05-22)**: 유란/세온/연희/화린 syncPassive 추가 + CombatView.js에 신규 prop 3종 구현.
  - 유란: `shieldMult` (냉정×1.3/공명×1.5/폭발×2.2+selfAtk1.35) — 보호막 스킬(22/23/24) 배율 연동
  - 세온: `selfAtkMult` + `atkUpMult` (냉정 자신강화/공명 팀버프배율/폭발 둘다폭발) — ATK UP 스킬(25/27) 배율 스케일
  - 연희: `selfAtkMult` + `killGaugeBonus:20` (냉정 집중딜/공명 처치시 게이지+20/폭발 최대딜) — applyKillSync에 killerId 파라미터 추가
  - 화린: `selfAtkMult` + `aoeDamageMult` (냉정 소폭/공명 광역×1.35/폭발 atk+광역 둘다) — 광역 스킬(31/32/33) 배율 연동
  - withSyncAtk에 shieldMult/atkUpMult/aoeDamageMult 전파 추가. 케이스 22~33 전부 casterWithSync 기준으로 통일.
- **챕터1 배경 이미지 교체 완료 (2026-05-22)**: `data.js` c1-s2~s9 `backgroundSrc` 전부 신규 이미지로 교체. 구형(포털/마법진/디지털 붕괴 느낌) → 신규(아날로그 잔향/현장 장비/백야 잔광 중심). 기존 파일은 legacy 보관.
  - s2/s4: `chapter-1-repeating-hallway-remake.png`
  - s3: `chapter-1-abyss-signal-classroom.png`
  - s5: `chapter-1-signal-fail-stairwell.png`
  - s6: `chapter-1-yuna-found-classroom.png`
  - s7: `chapter-1-boss-corridor-first-contact.png`
  - s8: `chapter-1-seha-contact-sync.png`
  - s9: `chapter-1-enraged-boss-corridor.png`
  - `chapter-1-stabilized-hallway.png`는 epilogue 후보로 보관 중 (미연결)
- **신규 캐릭터 리소스 추가 (2026-05-22)**: `resources/characters/bystander-student-memory.png`, `follower-student-memory.png` + 대응 프롬프트 `docs/prompts/`에 기록.
- **.gitignore 추가 (2026-05-22)**: `__pycache__/`, `*.pyc`, `.claude/settings.local.json` 제외 처리.
- **lineDefense 실험 세팅 (2026-05-22)**: `docs/project/combat-design.md` Section 9에 장르 실험 기준을 추가했다. 방향은 명일방주식 방어선 압박을 포트레이트 카드 + 오토 전투 + VERGE 전술 지휘 개입으로 변환하는 것이다. 전투 흐름은 파티 편성 → 구역 배치 → 오토 라인 전투 → 지휘 개입 → 결과 정산이다. 기존 자동 전열/후열 대신 플레이어가 캐릭터별 배치 라인을 선택한다. 현재 실험 브랜치는 `experiment/line-defense-battle`, 기준 시작 커밋은 `61acef2`다. 집 PC/다른 세션에서 이어갈 때는 `docs/project/line-defense-experiment.md`를 먼저 읽는다. 기존 스토리 전투를 즉시 교체하지 않고, 배틀 모드 실험 룰로 먼저 검증한다.
- **라인 디펜스 MVP 1차 구현 상태 (2026-05-22)**: 브랜치 `experiment/line-defense-battle`에서 작업. 기존 스토리/일반 전투 코드는 보존되어 있다. 다만 Rio의 최신 방향은 수동 라인 공격형이 아니라 **오토 전투 + 지휘 개입형**이므로, 다음 Claude 작업은 기존 MVP를 기반으로 배치 단계/오토 전투/후퇴·재배치·궁극기 개입 중심으로 개편하는 것이다.
  - 2026-05-22 Codex가 오토 지휘형 1차 루프를 `CombatView.js`에 반영했다. 배치 단계, 자동 배치, 방어 개시, 라운드 단위 자동 교전, 후퇴, 재배치, 궁극기 수동 발동이 포함된다.
  - 검증: `python -m py_compile server.py` 통과. Node 검증은 현재 셸에서 `node` 미인식으로 미실행. Headless Chrome으로 앱 첫 화면 렌더링 확인. LD 스테이지 전체 플레이는 추가 수동 검증 필요.
  - 다음 Claude 작업: `자동 교전 처리` 버튼 중심을 반실시간 자동 진행으로 바꾸고, A/B/C 구역 탭/상세 화면에서 선택 구역에 배치된 캐릭터 카드 일러스트가 크게 보이도록 UI를 개편한다.
  - 2026-05-22 Claude 완료 보고: 반실시간 자동 진행, A/B/C 구역 탭, 선택 구역 상세, 다른 구역 요약, 일시정지/재개, 1x/2x, 후퇴/재배치/궁극기 컨트롤 구현. `server.py` py_compile 통과, Node 검증은 `node` 미인식으로 미실행. 다음 단계는 Gemini 코드 리스크 점검과 Rio 수동 플레이 검증이다.
  - 2026-05-22 추가 개입 UI 완료: 선택 구역 상세에 작전 명령 바가 추가되었다. 방어선 보강(+15/4턴), 긴급 지원(구역 요원 HP 20%/5턴), 생성자 안정화(침식도 -20·안정도 +10/6턴), 재배치 2턴 쿨다운, 후퇴, 궁극기 100% 금색 강조/펄스, HP 30% 이하 위험 배너, 하단 전체 요원 칩/귀환/`궁!` 빠른 발동이 포함된다. 당시 커밋은 `49e19f7`.
  - `data.js`: `LD_ENEMY_DATA` (index 111~113: 일반/빠른/무거운 잔향체) + `LINE_DEFENSE_STAGES` (`ld-a7`, 6라운드, 4웨이브) 추가.
  - `CombatView.js`: `isLD` 분기, `initLD()`, `ldSpawnWave()`, `ldHandleAttackLane()`, `ldHandleSkip()`, `ldHandleEnemyPhase()`, LD 전용 렌더 추가. 인트로 없이 80ms 후 즉시 LD 화면 시작.
  - `App.js`: `rollBattleStages()`에 `LINE_DEFENSE_STAGES` 포함.
  - `StageMapView.js`: `lineDefense` 타입을 `NODE_META`에 추가, `handleNodeAction`/교전 버튼 조건에 포함.
  - `main.css`: LD UI 스타일 추가.
  - **미검증**: 브라우저 수동 플레이 아직 완료 안 됨. Rio가 진입은 확인했으나 LD 화면 자체 동작(라인 공격 → 적 이동 → 다음 라운드 흐름)은 검증 필요.
- **라인 디펜스 구조 확정 및 추가 구현 (2026-05-22, experiment/line-defense-battle)**:
  - 전투 설계 확정: 파티 8명 / 전열·후열 대면 구도 / 거리 슬롯 큐(웨이브 큐 개념) / AUTO 버튼(OFF=아군 턴 수동 입력·ON=아군 턴 자동 처리) / 적 접근과 적 턴은 항상 자동 / 방어선 HP 공유 / 구역 전멸 시 방어선 진입.
  - `PartySetupView.js`: mode="lineDefense" 추가, maxPartySize 8, 전열/후열 슬롯 각 4개.
  - `App.js`: battle-party에 mode="lineDefense" 전달.
  - `data.js`: availableModes에 lineDefense 추가(1소대 7인 전원 선택 가능), 밸런스 여유화(방어선/안정도 200, breachDamage 4~7, blockCap 3, 라운드 8, 빠른 잔향체 str 1).
  - `CombatView.js`: 선택 구역 전열/후열 대면 구도 UI — `[방어선]|[후열]|[전열]‖[거리1]|[거리2]|[거리3]` 가로 레이아웃. row 기준 전열/후열 분리, 아군 미니 HP 카드, 거리별 적 카드.
  - **추가 구현 완료 (2026-05-22)**:
    - 거리 슬롯 큐: `distanceCap:2`, 거리2→1·3→2 빈 슬롯 채우기. `ldResolveEnemyMovement` + `ldHandleEnemyPhase` 양쪽 적용.
    - AUTO 버튼: `AUTO ON/OFF` 토글. OFF=아군 턴 수동 입력, ON=아군 턴 자동 처리. 적 접근/적 턴/웨이브 진행은 AUTO OFF에서도 자동으로 계속 진행.
    - 구역 아군 전멸 판정: 활성 아군 0명 → `blockCap=0` 강제, 거리1 적 전원 즉시 돌파, 경고 로그 출력.
  - **구역별 독립 턴제 UI/로직 추가 (2026-05-22)**: `CombatView.js`에 구역별 `turnOrder`/`turnIdx`/`log`/`waveClear` 상태 추가. 상단 A/B/C 구역 맵 스트립, 선택 구역 `TURN ORDER`, UnitCard 배틀필드, ActionCard 액션 바를 구현했다. AUTO OFF 상태에서 아군 턴은 수동 `기본공격`/궁극기 입력을 기다리고, 입력 로그는 `[수동] ...` 형식으로 표시된다. AUTO ON 상태에서는 아군 턴도 자동 처리된다.
  - **Rio 러프 검증 완료 (2026-05-22)**: 파티 편성 → 자동편성, 수동 구역 이동, 수동 공격, 자동 공격, AUTO ON 시 다른 구역 자동 전투, 지속 웨이브 진행까지 전투 구도는 대체로 정상 확인.
  - **안정성 점검 (2026-05-22)**: `git diff --check`, 충돌 마커 검색, `python -m py_compile server.py`, `node src\scripts\check-save-roundtrip.js`, `node src\scripts\check-data-integrity.js` 통과. `check-data-integrity.js`는 현재 1소대 7인 체제를 기준으로 갱신했고, 신규 스킬 effectSrc 16개 누락은 warning 처리한다. `story-flow-smoke.js`는 React/Babel CDN 로딩 실패로 root가 비어 실패.
  - **Gemini 코드 리뷰 반영 (2026-05-22)**: `ldZoneStates` 갱신을 ref 동기화 + 함수형 setState 헬퍼로 통일, 전역 라운드 전진을 `__global` 타이머 단일 예약으로 중복 방지, 승리/패배 시 LD 타이머 전체 정리.
  - 최신 커밋: `653ffaa` — lineDefense 수동/자동 혼합 전투 안정화.
- **다음 작업 우선순위**: 푸쉬된 안정화 기준에서 콘솔 에러/라운드 중복/승패 처리/장시간 진행 세부 검증 → 피드백 기반 밸런스/UI 조정 → 수치 밸런스 확정(master).

## 소유권 규칙

- 시나리오 변경은 먼저 마크다운 문서에서 시작한다. 게임 데이터부터 직접 바꾸지 않는다.
- `src/js/data.js` 대사 동기화는 승인된 시나리오 문서를 기준으로 한다.
- 코드/밸런스 변경은 승인된 시나리오 문장을 보존한다.
- Claude가 세계관에 영향을 주는 게임플레이를 바꾸면 Codex가 문서에 반영할 수 있도록 변경 의도를 남긴다.
- Codex가 게임플레이에 영향을 주는 정사를 바꾸면 Claude가 구현할 수 있도록 구현 영향을 남긴다.
- `DECISIONS.md`는 장기 결정 기록용이다. 세션 로그를 쌓지 않는다.

## 유용한 검색

```powershell
rg -n "지휘관|지휘관님|Anchor|VERGE|정화|심연|그만해" docs src\js
rg -n "STORY_CHAPTERS|CHAPTER_1_STAGES|preScene|postScene|midScenes|epilogue" src\js\data.js src\js\App.js
rg -n "executeSkill|midScenes|currentHp|maxHp|battleRules|imprint" src\js\CombatView.js src\js\data.js
rg -n "AGENT_BASE_DATA|availableModes|squad|skill0" src\js server.py
```

## 검증

Node 사용 가능 시, 데이터/전투/저장/스토리 흐름 변경 후 실행:

```powershell
node src\scripts\check-data-integrity.js
node src\scripts\check-save-roundtrip.js
node src\scripts\story-flow-smoke.js
```

서버 또는 Python 변경 후 실행:

```powershell
python -m py_compile server.py
```

브라우저 스모크 테스트는 React/Babel/Tailwind CDN 접근이 필요할 수 있다.

## 작업 가드레일

- 기존 사용자/AI 수정 사항을 보존한다. 관련 없는 변경을 되돌리지 않는다.
- `src/js/CombatView.js`, `src/js/data.js`, `src/css/main.css`처럼 큰 파일은 먼저 검색해서 필요한 부분만 연다.
- 에셋을 추가하거나 이동하면 `ASSET_MANIFEST.md`를 갱신한다.
- `AGENT_BASE_DATA` 마커가 바뀌면 Data Table 저장을 다시 검증한다.
- 과거 일부 한글 텍스트는 인코딩 이력 때문에 깨져 있을 수 있다. 최신 문서와 최신 소스 데이터를 우선한다.

## 인수인계 정책

- 역할, 현재 정사, 리스크, 라우트, 데이터 계약, 검증 명령이 바뀌면 이 문서를 갱신한다.
- 짧고 현재 상태 중심으로 유지한다.
- 긴 세션 로그를 추가하지 않는다.
