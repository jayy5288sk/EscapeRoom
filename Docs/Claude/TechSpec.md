# Tech Specification
> 이 프로젝트의 기술 스택 관련 결정 사항이다.
> Claude Code는 코드를 작성할 때 이 문서를 기준으로 한다.
>
> `미정`으로 표기된 항목은 결정 전까지 임의로 정하지 않고 사용자에게 질문한다. 결정되면 이 문서만 갱신한다.
---

## 프로젝트 제원
- 프로젝트명: 미정
- 장르: 방 하나 크기의 물리 기반 VR 탈출 퍼즐 게임
- 팀 구성: 1인
- 기간: 2026-12-10 (목) ~ 2026-12-14 (월)
  - 12/12 (토): 작업량 적음
  - 12/12 (토) ~ 12/13 (일): Meta Quest 3S 사용 불가 → XR Interaction Simulator로 제한적으로 진행
  - 12/15 (화)는 포트폴리오 문서 작성일로, 구현 기간에서 제외
- 구현 범위(MVP / 확장)와 일정의 원본: `Docs\VR_PhysicsEscapeRoom_Plan.md`, `Docs\VR_PhysicsEscapeRoom_DailyGuide_v2.md`, `Docs\VR_PhysicsEscapeRoom_LearningGuide_v2.md`

## Unity 환경
- 버전: Unity 6000.3.9f1 LTS
- 렌더 파이프라인: URP
- 대상 기기: Meta Quest 3S
- 실행 방식: PC VR (Quest Link로 PC에 연결)
- 빌드 플랫폼: Windows
- XR 패키지
  - XR Plugin Management, OpenXR Plugin
  - XR Interaction Toolkit 3.x (Samples: Starter Assets, XR Interaction Simulator)
  - XR Hands는 핸드 트래킹을 확장 기능으로 넣을 때만 추가한다.
- 기기 없이 테스트할 때는 `Project Settings > XR Plug-in Management > XR Interaction Toolkit`에서
  `Use XR Interaction Simulator in scenes`를 켜고 진행한다. 실제 기기 확인은 Quest 3S를 쓸 수 있는 날에 몰아서 한다.

## 플레이어 리그와 이동
- Starter Assets의 `XR Origin (XR Rig)` 프리팹을 사용하고, 씬에 `XR Interaction Manager`는 하나만 둔다.
- `Tracking Origin Mode: Floor`
- 이동: 텔레포트(기본) + 룸스케일 실제 걷기
  - 연속 이동은 넣는다면 옵션으로만 두고, 비네트 효과를 반드시 함께 쓴다.
- 회전: 스냅 턴 45° (기본), 연속 회전은 옵션
- 카메라를 강제로 움직이지 않는다. 화면 페이드는 0.2~0.3초로 짧게 쓴다.

## 상호작용 구현 방식
- 각 상호작용은 독립된 컴포넌트로 만들고, 상태가 바뀌면 이벤트만 발생시킨다. (퍼즐을 알지 않는다)
- 잡기/던지기: `XRGrabInteractable`
  - 물건마다 Attach Transform을 지정하고, 벽을 뚫으면 안 되는 물건은 `Velocity Tracking`을 쓴다.
- 소켓: `XRSocketInteractor`를 상속해 아이템 ID로 필터링한다. (`KeySocket`, `KeyItem`)
- 서랍·다이얼·레버: 조인트를 쓰지 않고 직접 구현한다. (손 위치의 축 투영, 각도 계산)
- 탈출 문: 크랭크와 연동해 자동으로 열리는 연출로 만든다.
- UV 손전등: 각도 체크 방식을 기본으로 하고, 셰이더 방식 교체는 선택 구현이다.
- 햅틱: XRI 3.x의 `HapticImpulsePlayer` 또는 `SendHapticImpulse`를 사용한다. (설치된 버전의 API를 확인한다)

## 코드 아키텍처
- 이벤트 기반 구조: 상호작용 → `PuzzleStep`(조건 판단) → `PuzzleSequence`(진행 관리) → `GameManager`(시작/클리어/타이머)
  - 새 퍼즐은 `PuzzleStep`을 상속하고 시퀀스에 등록한다. 기존 코드는 고치지 않는다.
- 퍼즐 데이터(이름, 힌트 문구, 힌트 노출 시간)는 `PuzzleData` ScriptableObject로 관리한다.
- 퍼즐 순서는 물리적 잠금(보상 아이템이 잠긴 공간 안에 있음)을 기본으로 하고, `PuzzleStep`의 활성화 플래그를 보조 안전장치로 쓴다.
- 에디터 전용 "현재 퍼즐 강제 해결" 디버그 기능을 둔다.
- 폴더 구조: 직접 작성한 것은 `Assets/_Project/` 아래(Scenes, Scripts, Data, Prefabs, Materials, Audio, Art), 외부 에셋은 `Assets/Imports/`로 분리한다. (`.gitignore`로 Git에서 제외되어 있다)

## 물리 설정
- `Fixed Timestep`: 미정 (프로젝트 구성 중 Quest Link 주사율에 맞춰 결정한다. 1/72 ~ 1/90)
- `Default Solver Iterations`: 8~10
- Layer Collision Matrix에서 플레이어 몸 ↔ 소품 충돌을 끈다.
- 움직이는 소품은 Interpolate를 켜고, 작은·중간 소품은 Continuous Dynamic을 쓴다. 고정된 가구에는 Rigidbody를 넣지 않는다.
- 콜라이더는 Box, Capsule 조합을 쓴다. Mesh Collider가 필요하면 Convex로 설정한다.
- 방 밖으로 떨어진 물건은 `RespawnZone`으로 시작 위치에 되돌린다.

## 유저 입력 시스템
- new Input System
  - 구 `InputManager`는 사용하지 않는다.
- 특정 입력에 대한 기능 구현 시 `InputActionReference`를 사용해 InputAction을 참조하는 형태로 구현한다.
- OnEnable에서 InputAction에 대한 Enable(), OnDisable()에서 Disable()을 사용한다.

## UI와 렌더링
- UI는 World Space만 사용한다. (Screen Space UI 금지)
  - 조작은 `Tracked Device Graphic Raycaster` + 레이 인터랙터, 또는 손으로 누르는 물리 버튼으로 한다.
- `Stereo Rendering Mode: Single Pass Instanced`
- URP Asset: MSAA 4x, HDR 끔, Post Processing 최소화
- 조명은 베이크하고, 실시간 라이트는 손전등만 쓴다. 정전 → 복구 전환은 Emission 머티리얼 + 소수의 실시간 라이트로 처리한다.
- 목표 프레임: Quest 3S 72fps 이상 / 드로우콜 100 이하

## 제외 사항
- 여러 개의 방
- 스토리 컷신
- 세이브/로드
- 멀티플레이
- 인벤토리 UI
- 3D 모델 직접 제작 (외부 에셋을 사용한다)