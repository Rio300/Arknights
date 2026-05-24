# Unity 인수인계 문서

Last updated: 2026-05-25

## 현재 기준

현재 개발 기준 프로젝트:

```text
F:\UnityProject\My project\
```

Unity 프로젝트가 현재 구현의 기준이다. 과거 React/Web 프로젝트 문서는 스토리, 용어, 캐릭터, 과거 설계 의도를 확인하는 참고 자료로만 사용한다.

가장 먼저 읽을 문서:

1. `Assets/BWN_Docs/UNITY_DOC_INDEX.md`
2. `Assets/BWN_Docs/UnitySpecs/SPRITE_COMBAT_CURRENT.md`
3. `Assets/BWN_Docs/UnitySpecs/UNITY_PROJECT_STATUS.md`
4. `Assets/BWN_Docs/UnitySpecs/UNITY_ROLES_AND_TODO.md`

## 현재 개발 방향

- 모바일 우선 2D/2.5D 스프라이트 전투 프로토타입.
- 현재 씬은 `SpriteCombatPrototype.unity`가 중심.
- 기존 PartySetup/BattleScene 계열은 보존된 구현이지만, 현재 실험 축은 스프라이트 기반 전투다.
- 챕터 1 전투 핵심 인원은 서하, 이린, 소아.
- 서린과 유나는 챕터 1 시나리오상 비전투 인원.
- 추가 플레이어블 유닛은 시스템/게임플레이 보강용으로 둘 수 있으나, 챕터 1 시나리오 초점과 충돌하면 안 된다.

## 최근 완료/반영된 일

### 스프라이트 전투 프로토타입

- `Assets/Scenes/SpriteCombatPrototype.unity` 기준 A-7 테스트 전투 구성.
- 웨이포인트 경로, 적 이동, 배치 슬롯, 자동 공격, CSV 웨이브 로딩, 기초 HUD 구성.
- `Assets/Scripts/Prototype/SpriteCombat/` 아래에 독립 프로토타입 스크립트 구성.
- `Assets/Data/Prototype/SpriteCombat/` 아래에 Seoha/Irin/Soa/ChairFigure 데이터 및 WaveTable 배치.

### 1소대 역할 방향

- 서하: 원거리/공격, 저격총 기반.
- 이린: 근거리/원거리 겸용 보호형. 근거리 배치 시 블록, 원거리 배치 시 비블록.
- 소아: 근거리/공격 브루저, 샷건 기반.
- 유란: 근거리/방어, 곤봉과 대형 방패.
- 세온: 원거리/지원, 드론 방향.
- 연희: 근거리/공격, 단검류.
- 화린: 원거리/공격, 유탄/RPG/폭발물 방향.

### 서하 최신 스킬/스프라이트

서하는 권총 기본 공격에서 저격총 기본 공격으로 전환했다.

현재 배치된 최종 프로토타입 파일:

```text
Assets/Art/Characters/Seoha/SpritePrototype/seoha_attack_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/seoha_skill_s1_precision_snipe_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/seoha_skill_s2_linear_pierce_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/seoha_skill_ult_white_night_aimline_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/seoha_attack_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/seoha_skill_s1_precision_snipe_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/seoha_skill_s2_linear_pierce_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/seoha_skill_ult_white_night_aimline_4f.png
```

백업:

```text
Assets/Art/Characters/Seoha/SpritePrototype/Backup_20260525_before_sniper_final/
```

코드 연결:

- `SpriteAgentController.cs`
  - 기본 공격: `Attack`
  - S1: `Skill0`
  - S2: `Skill1`
  - 궁극기: `Ultimate`
- `SpriteCharacterSetup.cs`
  - 서하 스킬 시트 3종을 슬라이스/클립/AnimatorController로 생성하도록 확장.
  - `SetupSeoha()`는 배치 실행과 자동 훅 호출이 가능하도록 `public static`으로 공개.
- `SpriteCharacterAutoSetupOnce.cs`
  - Unity 에디터 리프레시 시 서하 설정을 한 번 자동 실행하려는 보조 훅.

중요: Unity 프로젝트가 열려 있어서 batchmode 실행은 막혔다. 최종 에셋 연결을 확정하려면 Unity 에디터에서 아래 메뉴를 한 번 실행한다.

```text
BWN > Prototype > Setup Character - Seoha
```

실행 후 확인할 파일:

```text
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/Seoha_Skill0.anim
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/Seoha_Skill1.anim
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/Seoha_Ultimate.anim
```

## 현재 열려 있는 우선순위

1. Unity 에디터에서 `BWN > Prototype > Setup Character - Seoha` 실행.
2. `SeohaAnimator.controller`에 `Skill0`, `Skill1`, `Ultimate` 파라미터와 상태가 생겼는지 확인.
3. `SpriteCombatPrototype.unity` Play Mode에서 서하 기본 공격/S1/S2/궁극기 애니메이션 확인.
4. 스킬 UI/UX 타이밍과 별도 VFX 분리 규칙 확정.
5. 챕터 1 소형 맵의 웨이포인트와 배치 슬롯 위치 확정.
6. 배경을 그리기 전에 경로/스팟 위치를 먼저 고정.
7. 서하 파이프라인이 통과하면 이린/소아 스킬 스프라이트 제작으로 확장.

## 문서 정리 상태

- 현재 SpriteCombat 기준 문서는 `UnitySpecs/SPRITE_COMBAT_CURRENT.md`로 통합했다.
- `SPRITE_COMBAT_PROTOTYPE_BRIEF.md`, `SPRITE_COMBAT_PROTOTYPE_RESULT.md`, `SPRITE_RESOURCE_PRODUCTION_PLAN.md`는 히스토리/보관 문서다.
- 인코딩이 깨진 과거 문서는 새 작업의 기준으로 쓰지 않는다.

## 검증 체크리스트

1. Unity Console 컴파일 에러 확인.
2. `BWN > Prototype > Setup Character - Seoha` 실행.
3. `Seoha_Skill0/Skill1/Ultimate.anim` 생성 확인.
4. `SpriteCombatPrototype.unity` 열기.
5. Play Mode 진입.
6. 서하/이린/소아 배치.
7. 적 웨이브 진행 확인.
8. 서하 기본 공격이 저격총 모션으로 보이는지 확인.
9. S1/S2/궁극기 트리거가 각각 다른 애니메이션으로 재생되는지 확인.
10. 콘솔 에러 여부 확인.
