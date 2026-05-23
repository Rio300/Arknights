# Sprite Combat Prototype — 구현 결과 요약

Last updated: 2026-05-24 (세션 5)

---

## 완료된 작업

### 씬 및 스크립트

- `Assets/Scenes/SpriteCombatPrototype.unity` — A-7 잔향 복도 독립 테스트 씬
- `Assets/Scripts/Prototype/SpriteCombat/` — 기존 PartySetup/BattleScene 미접촉

| 스크립트 | 역할 |
|---|---|
| `SpriteHealth.cs` | HP 컴포넌트, OnDeath / OnDamaged 이벤트 |
| `WaypointPath.cs` | 순서형 Transform 웨이포인트 경로 (Gizmo: 녹색→주황→빨간) |
| `DeploymentSlot.cs` | 배치 슬롯 클릭 감지, 점유/비점유 색 전환, 다이아몬드 Gizmo |
| `SpriteEnemyController.cs` | WaypointPath 순서 이동, localScale.x 방향 전환, HP 라벨, Active 정적 리스트 |
| `SpriteAgentController.cs` | 적 탐지(Active 리스트), 코루틴 공격, 공격 시 적 방향으로 스프라이트 플립, 서치레인지 Gizmo |
| `SpriteCombatPrototypeController.cs` | 웨이브 스폰, 클릭 배치/제거, 기지 HP, OnGUI HUD |

### 에디터 툴 (BWN 커스텀 메뉴 — Editor 전용, 빌드 미포함)

| 메뉴 | 역할 |
|---|---|
| `BWN/Prototype/Setup A-7 Map` | 씬 원클릭 재빌드 — 슬롯 A=Seoha, B=Irin, C=Soa, D=Seoha. 배경 PNG 자동 적용 |
| `BWN/Prototype/Apply Background` | 현재 씬의 Background 오브젝트에 배경 PNG를 즉시 적용 (cover 스케일) |
| `BWN/Prototype/Remove White Bg - Seoha/Irin/Soa/ChairFigure` | 흰 배경 제거 → `Transparent/` 저장 |
| `BWN/Prototype/Setup Character - Seoha/Irin/Soa` | 5종 슬라이싱 + 클립 + AnimatorController + 프리팹 와이어링 |
| `BWN/Prototype/Setup Enemy - ChairFigure` | 적 스프라이트 동일 파이프라인 |
| `BWN/Prototype/Wire Prefab - Seoha/Irin/Soa` | 슬라이싱 없이 프리팹만 재와이어링 |
| `BWN/Prototype/Wire Enemy - ChairFigure` | 적 프리팹 재와이어링 |
| `BWN/Prototype/Rebuild Clip` | 특정 상태의 클립만 FPS 변경하여 재생성 (EditorWindow) |
| `BWN/Prototype/Create Seoha/Irin/Soa Prefab` | 각 프리팹 단독 재생성 (폴백) |

### A-7 맵 레이아웃

```
Spawn (8.5,-2.2) ──── 8.5u ──── BendBottom (0,-2.2)
                                      │ 3.0u
Goal (-8.5, 0.8) ──── 8.5u ──── BendTop    (0, 0.8)

슬롯: A(5.5,-0.9)  B(2.0,-0.9)  C(-2.5,2.1)  D(-6.0,2.1)
```

### 스케일 캘리브레이션 (세션 2 완료)

**목표:** 1920×1080 기준 캐릭터 높이 12~18%

```
UISprite: 32px @ 200PPU = 0.1600 world units / localScale 1
WS(u) 헬퍼: localScale = u / swu (world units → localScale 변환)
```

| 항목 | 값 |
|---|---|
| Camera OrthoSize | 5.5 |
| 화면 표시 월드 높이 | 11.0 units |
| 캐릭터 타겟 크기 | 1.92 world units |
| 화면 비율 | 1.92 / 11.0 = **17.4%** ✓ |
| 현재 스프라이트 PPU | 462 (887px frame → 1.92 world units @ scale 1) |

SceneSetup에서 모든 오브젝트 크기는 `WS(worldUnits)` / `WS2(wX, wY)` 로컬 함수로 지정.
UISprite PPU에 의존하지 않고 월드유닛 기준으로 정확히 계산됨.

**맵 규모 (캐릭터 타일 기준):**

| 항목 | 월드유닛 | 타일 수 (1tile=1.92u) |
|---|---|---|
| 코리더 길이 (각각) | 8.5u | 4.4 tile |
| 수직 연결 | 3.0u | 1.6 tile |
| 전체 경로 | 20.0u | 10.4 tile |
| 화면 전체 | 19.6 × 11u | 10.2 × 5.7 tile |
| 적 이동 시간 | — | 16.7초 (speed 1.2) |

명일방주 표준 맵(8-10열 × 4-6행)과 동급 크기.

### 캐릭터 스프라이트 파이프라인 (세션 3 업데이트)

#### 캐릭터 공통 파이프라인
1. `Remove White Bg - X` → min-channel 흰배경 제거, `Transparent/` 저장
2. `Setup Character - X` → PPU 자동 계산(프레임높이/1.92), 슬라이싱, 클립, AnimatorController, 프리팹 와이어링

| 캐릭터 | 시트 크기 | PPU | Prefab |
|---|---|---|---|
| Seoha | 1774×887, frame 443×887 | 462 | SeohaDummy.prefab |
| Irin | 2048×1024, frame 512×1024 | 533 | IrinDummy.prefab |
| Soa | 1536×1024, frame 384×1024 | 533 | SoaDummy.prefab |
| ChairFigure (적) | 1774×887, frame 443×887 | 462 | EnemyDummy.prefab |

#### AnimatorController 공통 구조
- 파라미터: `IsMoving (bool)`, `Attack (trigger)`, `Hit (trigger)`, `Die (trigger)`
- Idle ↔ Walk (IsMoving), Any → Attack/Hit/Die (trigger), Attack/Hit → Idle (exitTime 1.0)

#### 슬롯 배정
- Slot A, D → SeohaDummy / Slot B → IrinDummy / Slot C → SoaDummy
- `DeploymentSlot._agentPrefab` 필드로 슬롯별 독립 배정

#### 클립 FPS 개별 조정
- `BWN/Prototype/Rebuild Clip` EditorWindow → 캐릭터·상태 선택 + FPS 입력 → 클립만 재생성
- 프리팹/AnimatorController 수정 없이 즉시 반영

#### 적 Hit 반응
- `SpriteEnemyController`: `health.OnDamaged` 구독 → 살아있을 때 `Hit` trigger 발동

#### 에이전트 방향 전환 (세션 5)
- `SpriteAgentController.FaceTarget()` — 공격 시작 시 타겟 x 좌표와 자신 x 좌표를 비교하여 `localScale.x`를 `+1 / -1`로 플립
- 인스펙터 필드 `Sprite Default Facing Right` (bool) — 원본 스프라이트가 오른쪽을 향하면 true(기본값), 왼쪽이면 false
- 적이 통과해서 위치가 바뀌어도 공격마다 자동 갱신

### 배경 (세션 5)

| 항목 | 값 |
|---|---|
| 파일 | `Assets/Art/Backgrounds/Chapter01/chapter01_small_school_defense_bg.png` |
| 적용 방식 | Sprite (Single), PPU 자동, cover 스케일로 카메라 뷰(19.56 × 11 wu) 채움 |
| 정렬 레이어 | sortingOrder **-10** (Floor -5, 캐릭터 0/1 위) |
| 위치 | 카메라 중앙 (0, -0.7, 0) |

`Setup A-7 Map` 실행 시 PNG가 있으면 자동 적용. 별도 적용 시 `BWN/Prototype/Apply Background`.

### 전투 수치

```
서하 탐지 범위: 4u (≈ 2.1 tile)
서하 공격 쿨타임: 1.2s
서하 데미지: 25
적 HP: 100
적 이동속도: 1.2u/s
기지 HP: 3
```

---

## 미완료 / 알려진 이슈

| 항목 | 상태 | 비고 |
|---|---|---|
| 흰 배경 제거 파이프라인 | ✅ 구축 | `SpriteWhiteBgRemoval.cs` 메뉴 준비. 실행 후 결과 확인 필요 |
| 캐릭터 슬라이싱 + Animator | ✅ 구축 | `SpriteCharacterSetup.cs` — Seoha/Irin 5종 자동 처리 |
| Hit 애니메이션 | ✅ 구축 | Hit trigger 파라미터 + EnemyController OnDamaged 연결 완료 |
| 프레임 정렬 (지터) | ⚠️ 임시 처리 | DetectFootPivot 워크어라운드. 근본 해결은 소스 시트 재생산 |
| 적 스프라이트 | ❌ 미완료 | EnemyDummy 빨간 박스 플레이스홀더 사용 중 |
| Irin 프리팹 최종 연결 | ❌ 미완료 | 배경 제거 → Setup 실행 → 프리팹에 Sprite + Animator 수동 할당 필요 |

### Enemy chair-figure 스프라이트 시트 미존재

`Assets/Art/Characters/` 아래 `chair-figure.png` 참고 아트 1장만 존재.
`chair-figure_idle_4f.png` 등 실제 스프라이트 시트는 생성된 적 없음.
EnemyDummy는 계속 빨간 플레이스홀더로 유지. 시트 생성 후 별도 작업 필요.

---

## 발견된 기술 이슈 및 해결

### Unity `?.` null-conditional 문제
- **현상:** `anim?.SetBool(...)` → MissingComponentException
- **원인:** Unity Object 가짜 null은 C# null check 통과
- **해결:** `if (anim)` 패턴 사용

### 적 탐지 실패
- **원인:** `FindObjectsByType` 결과 불안정
- **해결:** `SpriteEnemyController.Active` 정적 리스트

### UISprite localScale vs 월드유닛 불일치
- **원인:** 빌트인 UISprite PPU가 200으로 고정 (32px/200PPU = 0.16 world units)
- **해결:** `swu = sq.rect.height / sq.pixelsPerUnit` 역산 후 WS(u) 헬퍼로 변환

### New Input System 호환
- **오류:** `InvalidOperationException` on `Input.GetMouseButtonDown`
- **해결:** `Mouse.current.leftButton.wasPressedThisFrame` 사용

---

## 다음 우선순위

1. **Unity MCP 연결 후 배경 적용 확인** — `BWN/Prototype/Apply Background` 실행, 씬에서 배경 육안 확인
2. **Play 모드 검증** — Seoha/Irin/Soa 배치, 공격 시 방향 전환, ChairFigure Hit 애니 확인
3. **클립 FPS 튜닝** — `BWN/Prototype/Rebuild Clip`으로 Idle 속도 등 캐릭터별 조정
4. **OrthoSize 확정** — 배경 + 스프라이트 동시 확인 후 5.5 유지 여부 재검토
5. **적 공격 기능** — 현재 적은 이동 + Hit 반응만 있음, 직접 공격 추가 여부 검토

---

## 리소스 경로

```
Assets/Art/Backgrounds/Chapter01/chapter01_small_school_defense_bg.png  ← 게임 배경 (chapter 01)
Assets/Art/Characters/Seoha/SpritePrototype/              ← 원본 흰배경 시트
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/  ← 배경 제거 PNG + 클립 + SeohaAnimator
Assets/Art/Characters/Irin/                               ← Irin 원본
Assets/Art/Characters/Irin/Transparent/                   ← 배경 제거 PNG + 클립 + IrinAnimator
Assets/Art/Characters/Soa/                                ← Soa 원본
Assets/Art/Characters/Soa/Transparent/                    ← 배경 제거 PNG + 클립 + SoaAnimator
Assets/Art/Enemies/ChairFigure/SpritePrototype/           ← ChairFigure 원본
Assets/Art/Enemies/ChairFigure/SpritePrototype/Transparent/ ← 배경 제거 PNG + 클립 + ChairFigureAnimator
Assets/Prefabs/Prototype/SeohaDummy.prefab                ← 슬롯 A,D (scale 1, PPU 462)
Assets/Prefabs/Prototype/IrinDummy.prefab                 ← 슬롯 B (scale 1, PPU 533)
Assets/Prefabs/Prototype/SoaDummy.prefab                  ← 슬롯 C (scale 1, PPU 533)
Assets/Prefabs/Prototype/EnemyDummy.prefab                ← 적 ChairFigure (scale 1, PPU 462)
Assets/Scenes/SpriteCombatPrototype.unity                 ← A-7 테스트 씬
Assets/Scripts/Prototype/SpriteCombat/                    ← 런타임 스크립트
Assets/Scripts/Prototype/SpriteCombat/Editor/             ← BWN 에디터 툴
```

## SeohaDummy 프리팹 세팅 기준

실제 스프라이트 연결 시:
- `Transform.localScale` = **(1, 1, 1)** — PPU 462 설정으로 이미 1.92 world units
- `Animator.Controller` = `SeohaAnimator.controller`
- `SpriteRenderer.sprite` = 첫 프레임 (Animator가 런타임에 교체)

플레이스홀더(UISprite) 사용 시:
- `Transform.localScale` = `WS(1.92)` ≈ **(12, 12, 1)** — SceneSetup이 자동 설정
