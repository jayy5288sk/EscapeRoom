# VR 물리 탈출 게임 — 일차별 실행 가이드 (v2)

> 이 문서는 `VR_PhysicsEscapeRoom_Plan.md`(계획서)를 **실제로 따라 하는 순서**로 풀어 쓴 가이드다.
> 계획서가 "무엇을 만들지"라면, 이 문서는 "어떻게 만들지"를 다룬다.
> **v2 변경:** 일정(2026-12-10 ~ 12-14, 12/12~13 기기 사용 불가)과 `Docs\Claude\TechSpec.md`(Quest 3S, PC VR, Windows 빌드)에 맞춰 작업을 다시 배치했다. 기기 감각이 필요한 작업은 기기가 있는 날로, 기기 없이 되는 작업은 주말로 옮겼다.

---

## 0. 시작하기 전에

### 0.1 이 문서 읽는 법
- 각 일차는 **작업 단위(예: 1-3)** 로 나뉘어 있다. 작업마다 아래 세 가지가 있다.
  - **목표:** 이 작업이 끝나면 무엇이 되어야 하는지
  - **방법:** 메뉴 경로, 설정값, 코드
  - **확인:** 제대로 됐는지 확인하는 방법. **확인을 통과하기 전에는 다음 작업으로 넘어가지 않는다.**
- ⏱ 표시는 예상 소요 시간이다. 두 배 이상 걸리면 계획서 14장의 "일정이 밀릴 때 잘라낼 순서"를 보고 범위를 줄인다.
- 코드는 **Unity 6000.3.9f1, XR Interaction Toolkit 3.x(프로젝트: 3.3.2)** 기준이다.
- 기술 결정의 기준은 `Docs\Claude\TechSpec.md`다. 이 문서와 다르면 TechSpec을 따른다.

### 0.2 준비물 체크
- [ ] Unity 6000.3.9f1 (프로젝트 생성 완료)
- [ ] Meta Quest 3S + Link 케이블(USB-C 데이터 케이블). 무선으로 하려면 Air Link용 5GHz Wi-Fi
- [ ] PC에 **Meta Horizon Link** 앱 설치
- [ ] Git, GitHub 저장소
- [ ] 사용할 무료 에셋 1~2개 미리 골라 두기 (연구실 소품, 가구)

### 0.3 기기 사용 일정
| 날짜 | 기기 | 테스트 방법 | 비고 |
|------|------|-------------|------|
| 12/10 (목) | O | Quest Link | |
| 12/11 (금) | O | Quest Link | **주말 전 마지막 기기 사용일** |
| 12/12 (토) | X | XR Interaction Simulator | 작업량 적음 |
| 12/13 (일) | X | XR Interaction Simulator | |
| 12/14 (월) | O | Quest Link | 외부 테스트, 최종 빌드 |
| 12/15 (화) | — | — | 포트폴리오 문서 작성일 (구현 기간 제외) |

### 0.4 전체 흐름 한눈에 보기
```
1일차 12/10: 방 만들기 + 물건 잡기/던지기/끼우기              → "방에서 물건을 만질 수 있다"
2일차 12/11: 서랍·다이얼·레버·크랭크 + 퍼즐 구조 + 퍼즐 ①      → "기기에서 손맛을 확인했다"
3일차 12/12: UV 손전등 + 퍼즐 ② + 디버그 + 호버 외곽선        → "퍼즐 두 개가 풀린다"
4일차 12/13: 퍼즐 ③⑤ + 게임 흐름 + 피드백 + 에셋 교체         → "시뮬레이터로 끝까지 플레이할 수 있다"
5일차 12/14: 기기 검증 + 외부 테스트 + 폴리싱 + 최적화 + 빌드  → "보여줄 수 있다"
12/15      : README                                            → "설명할 수 있다"
```

---

## 1일차 12/10 (목) [기기 O] — 기반과 핵심 상호작용

> **오늘의 목표:** 화이트박스 방 안에서 물건을 집고, 던지고, 정해진 자리에 끼울 수 있다. Quest Link 연결과 Windows 빌드도 한 번 성공한다.

### 1-1. 프로젝트 확인과 폴더 만들기 ⏱ 15분
**목표:** 이미 만든 프로젝트가 에러 없이 열리고, 작업 폴더가 준비된다.

**방법:**
1. Unity Hub에서 프로젝트를 **Unity 6000.3.9f1**로 연다. (URP, XRI 3.3.2, OpenXR 1.16.1, Starter Assets가 이미 들어 있다)
2. `Assets/_Project/` 폴더와 하위 폴더를 만든다. 외부 에셋은 `Assets/ThirdParty/`에 둔다.
   ```
   _Project/Scenes, Scripts/Core, Scripts/Interaction, Scripts/Puzzle,
   Scripts/Feedback, Scripts/UI, Data, Prefabs, Materials, Audio, Art
   ThirdParty/
   ```

**확인:** 프로젝트가 에러 없이 열리고, Console 창에 빨간 에러가 없다.

### 1-2. 패키지와 XR 설정 ⏱ 30분
**목표:** OpenXR로 Quest 3S를 인식할 수 있게 설정된다.

**방법:**
1. `Window > Package Manager`에서 아래가 설치되어 있는지 확인한다.
   - `XR Plugin Management`
   - `OpenXR Plugin`
   - `XR Interaction Toolkit`
2. `XR Interaction Toolkit` 패키지를 선택 → `Samples` 탭 → **`XR Interaction Simulator`** 를 `Import`한다. (`Starter Assets`는 이미 들어 있다. 없으면 함께 가져온다)
3. `Edit > Project Settings > XR Plug-in Management`
   - **PC 탭(모니터 아이콘):** `OpenXR` 체크
4. `XR Plug-in Management > OpenXR` (PC 탭)
   - `Interaction Profiles`의 `+`를 눌러 **`Oculus Touch Controller Profile`**, **`Meta Quest Touch Plus Controller Profile`** 을 추가한다. (Quest 3S 컨트롤러는 Touch Plus 계열)
   - `Render Mode`: **Single Pass Instanced**
5. `XR Plug-in Management > Project Validation`을 열고 경고가 있으면 **`Fix All`** 을 누른다. 경고가 사라질 때까지 반복한다.

**확인:** Project Validation에 빨간 항목이 없다.

### 1-3. Quest Link 연결과 첫 Windows 빌드 (가장 중요) ⏱ 40분
**목표:** 빈 씬이라도 Quest Link로 헤드셋에서 실행되는 것을 확인한다. **연결·빌드 문제는 첫날 발견해야 한다.** (12/12~13은 기기를 쓸 수 없다)

**방법:**
1. Quest 3S를 Link 케이블로 PC에 연결하고(또는 Air Link), 헤드셋에서 **Link**를 켠다.
2. Meta Horizon Link 앱의 `설정 > 일반 > OpenXR 런타임`에서 Meta Horizon Link를 **활성 런타임으로 설정**한다. (설정되어 있지 않으면 에디터 Play가 헤드셋에 나오지 않는다)
3. 에디터에서 Play를 눌러 헤드셋에 화면이 나오는지 확인한다.
4. `File > Build Profiles` → **Windows** 선택 → `Player Settings`
   - `Other Settings > Color Space`: **Linear**
5. `Build`로 빌드 폴더를 만들고, Link가 연결된 상태에서 실행 파일(exe)을 켠다.

**확인:** 에디터 Play와 Windows 빌드 실행 모두에서 헤드셋 안에 씬이 보이고, 고개를 돌리면 화면이 따라 움직인다.

> 안 되면 여기서 해결하고 넘어간다. 흔한 원인: OpenXR 활성 런타임 미설정, Link 연결 끊김(케이블·USB 포트), Project Validation 경고 미해결.

### 1-4. 메인 씬과 플레이어 배치 ⏱ 30분
**목표:** 씬 안에서 텔레포트와 스냅 턴으로 돌아다닐 수 있다.

**방법:**
1. `_Project/Scenes/Main` 씬을 새로 만든다. 기본 `Main Camera`는 **삭제**한다.
2. `Assets/XRI/Samples/XR Interaction Toolkit/3.3.2/Starter Assets/Prefabs/` 에서 **`XR Origin (XR Rig)`** 프리팹을 씬에 끌어다 놓는다. 위치는 (0, 0, 0).
3. 씬에 **`XR Interaction Manager`** 가 없으면 `GameObject > XR > Interaction Manager`로 추가한다.
4. 기기 없이 테스트할 때만 `Edit > Project Settings > XR Plug-in Management > XR Interaction Toolkit`에서 **`Use XR Interaction Simulator in scenes`** 를 켠다. 씬에 시뮬레이터 프리팹을 직접 넣지 않고, 기기로 테스트할 때는 끈다.
5. 이동 방식 정리
   - XR Origin 하위의 `Locomotion` 오브젝트(이름은 버전마다 조금 다를 수 있다)를 연다.
   - **연속 이동(`Move` / `Continuous Move Provider`)은 끈다.** 멀미 방지.
   - 회전은 **`Snap Turn`** 이 켜져 있는지 확인하고 `Turn Amount`를 45로 둔다.
6. 바닥 만들기: `GameObject > 3D Object > Cube`, 이름 `Floor`, Scale (6, 0.2, 6), Position (0, -0.1, 0)
7. 바닥에 `Teleportation Area` 컴포넌트를 추가한다. (`Add Component` → `Teleportation Area`)

**확인:**
- 시뮬레이터를 켜고 Play → 마우스로 시점이 돌아간다.
- 텔레포트 입력(시뮬레이터 조작 안내에서 확인)으로 바닥 위를 이동할 수 있다.
- Quest Link로 Play했을 때 컨트롤러 모델이 손을 따라온다.

> **XR Interaction Simulator 조작:** Play 중 화면에 나오는 조작 안내를 기준으로 익힌다. 버전마다 키가 달라서 이 문서에는 키를 적지 않는다. 이후 확인 항목의 "그립", "트리거"는 시뮬레이터에서 해당 입력을 뜻한다.

### 1-5. 화이트박스 방 만들기 ⏱ 1시간
**목표:** 실제 에셋 없이 큐브만으로 방 구조와 퍼즐 위치를 잡는다.

**방법:**
1. 방 크기는 **5m × 5m, 높이 3m** 정도. 바닥은 1-4에서 만든 것을 쓴다.
2. 벽 4개: Cube로 만들고 두께 0.2m. 이름은 `Wall_N`, `Wall_S`, `Wall_E`, `Wall_W`.
3. 천장: Cube, 두께 0.2m.
4. 아래 가구를 큐브로 대충 배치한다. 이름을 정확히 붙여 둔다.

| 오브젝트 | 크기(대략, m) | 위치 아이디어 | 퍼즐 |
|---------|--------------|--------------|------|
| `Desk` | 1.4 × 0.75 × 0.7 | 시작 위치 정면 | ① 책, 열쇠 |
| `Cabinet` (서랍장) | 0.6 × 0.8 × 0.5 | 책상 옆 | ① 서랍 |
| `UVWall` (단서 벽) | 벽의 일부 | 서랍장 반대편 벽 | ② 숫자 |
| `Safe` (금고) | 0.5 × 0.5 × 0.5 | 선반 위 | ② 다이얼 |
| `FuseBox` | 0.4 × 0.6 × 0.15 | 벽에 붙임, 높이 1.2m | ③ 퓨즈, 레버 |
| `ExitDoor` | 1 × 2.1 × 0.1 | 시작 위치 뒤쪽 벽 | ⑤ 문 |
| `DoorMechanism` | 0.4 × 0.4 × 0.2 | 문 옆 벽 | ⑤ 톱니, 크랭크 |

5. 시작 위치: 방 중앙에서 책상을 바라보는 방향으로 XR Origin을 둔다.
6. 가구들은 움직이지 않으므로 Inspector 오른쪽 위의 **`Static`** 을 체크한다.

**확인:** Play해서 방을 한 바퀴 돌아본다. 텔레포트 2~3번이면 모든 가구에 닿을 수 있어야 한다. 손을 뻗어 금고와 퓨즈 박스에 닿는 높이인지 확인한다.

### 1-6. 물리 기본 설정 ⏱ 15분
**목표:** 잡은 물건이 떨리거나 바닥을 뚫지 않는 기본 환경을 만든다.

**방법:**
1. `Edit > Project Settings > Time > Fixed Timestep`: **1 / Quest Link 주사율**
   - Meta Horizon Link 앱의 그래픽 환경설정에서 새로 고침 빈도를 확인한다. (72Hz → 0.01388889, 90Hz → 0.01111111)
   - TechSpec에서 `미정`인 항목이다. 값을 정하면 TechSpec을 갱신한다.
2. `Edit > Project Settings > Physics`
   - `Default Solver Iterations`: **10**
   - `Default Solver Velocity Iterations`: **2** 이상
3. 레이어 추가 (`Edit > Project Settings > Tags and Layers`)
   - `Props` (집을 수 있는 소품)
   - `Player` (플레이어 몸)
   - `RespawnZone`
4. `Physics > Layer Collision Matrix`에서 **`Player` ↔ `Props`** 체크를 해제한다. (몸에 물건이 걸려 튀는 것 방지)

**확인:** 설정 저장. 다음 작업에서 물건을 던져 보며 함께 확인한다.

### 1-7. 집을 수 있는 소품 만들기 ⏱ 1시간
**목표:** 소품 5개를 집고, 던지고, 놓을 수 있다.

**방법:**
1. 소품 5개를 큐브/실린더로 만든다: `Book`, `Key`, `Cup`, `Pen`, `Box`
2. 각 소품에 아래를 설정한다.
   - Layer: `Props`
   - `Rigidbody` 추가 → 아래 표대로 설정
   - `XR Grab Interactable` 추가

| 소품 | Mass | Interpolate | Collision Detection | Movement Type |
|------|------|-------------|---------------------|---------------|
| `Key` | 0.1 | Interpolate | Continuous Dynamic | Instantaneous |
| `Pen` | 0.1 | Interpolate | Continuous Dynamic | Instantaneous |
| `Cup` | 0.3 | Interpolate | Continuous Dynamic | Velocity Tracking |
| `Book` | 0.8 | Interpolate | Continuous Dynamic | Velocity Tracking |
| `Box` | 3 | Interpolate | Continuous | Velocity Tracking |

3. `XR Grab Interactable` 공통 설정
   - `Throw On Detach`: 켜기
   - `Use Dynamic Attach`: `Book`, `Box`만 켜기 (잡은 위치 그대로 잡힘)
4. **Attach Transform 지정** (`Key`, `Pen`처럼 특정 방향으로 쥐어야 하는 물건)
   - 소품의 자식으로 빈 오브젝트 `AttachPoint`를 만든다.
   - 쥐는 부분에 위치시키고, **파란 화살표(Z축)가 손가락이 가리키는 방향**이 되도록 회전한다.
   - `XR Grab Interactable > Attach Transform`에 `AttachPoint`를 넣는다.
5. 바닥 콜라이더가 얇으면 작은 물건이 뚫고 떨어지므로 바닥 두께가 0.2m 이상인지 확인한다.

**확인:**
- 각 소품을 그립으로 집고 놓을 수 있다.
- 던지면 날아가고, 바닥에 떨어져도 뚫고 내려가지 않는다.
- 레이(멀리서 가리키기)로 바닥에 떨어진 물건을 집을 수 있다.

### 1-8. 물건 리스폰 ⏱ 30분
**목표:** 방 밖이나 바닥 아래로 떨어진 물건이 원래 자리로 돌아온다.

**방법:**
1. `_Project/Scripts/Interaction/ItemRespawn.cs` 작성
```csharp
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// 집을 수 있는 소품에 붙인다. 시작 위치를 기억했다가 되돌린다.
[RequireComponent(typeof(Rigidbody))]
public class ItemRespawn : MonoBehaviour
{
    private Vector3 _startPosition;
    private Quaternion _startRotation;
    private Rigidbody _rigidbody;
    private XRGrabInteractable _grab;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _grab = GetComponent<XRGrabInteractable>();
        _startPosition = transform.position;
        _startRotation = transform.rotation;
    }

    public void Respawn()
    {
        // 손에 들고 있는 중이면 되돌리지 않는다.
        if (_grab != null && _grab.isSelected)
            return;

        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        transform.SetPositionAndRotation(_startPosition, _startRotation);
    }
}
```
2. `_Project/Scripts/Interaction/RespawnZone.cs` 작성
```csharp
using UnityEngine;

// 방 바깥/바닥 아래에 둔 큰 트리거. 들어온 소품을 리스폰시킨다.
[RequireComponent(typeof(Collider))]
public class RespawnZone : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        ItemRespawn item = other.GetComponentInParent<ItemRespawn>();
        if (item != null)
            item.Respawn();
    }
}
```
3. 모든 소품에 `ItemRespawn`을 붙인다.
4. 바닥 아래(Position y = -2)에 큰 Cube `RespawnZone_Bottom`을 만든다. Scale (30, 1, 30). `Mesh Renderer`는 끄고, `Box Collider`의 `Is Trigger`를 켜고, `RespawnZone`을 붙인다.
5. 바닥을 1-2초 동안 끄고 Play해서 테스트해도 된다.

**확인:** 소품을 벽 너머로 던지거나(벽 위로 넘기기), 바닥 아래로 떨어뜨리면 원래 위치로 돌아온다.

### 1-9. 특정 물건만 받는 소켓 ⏱ 1시간
**목표:** 열쇠 구멍에는 열쇠만, 퓨즈 슬롯에는 퓨즈만 끼워진다.

**방법:**
1. `_Project/Scripts/Interaction/KeyItem.cs`
```csharp
using UnityEngine;

// 소켓이 식별할 수 있도록 ID를 가진 아이템.
public class KeyItem : MonoBehaviour
{
    [SerializeField] private string _keyId;

    public string KeyId => _keyId;
}
```
2. `_Project/Scripts/Interaction/KeySocket.cs`
```csharp
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// 지정한 ID의 KeyItem만 받아들이는 소켓.
public class KeySocket : XRSocketInteractor
{
    [SerializeField] private string _acceptedKeyId;

    public override bool CanHover(IXRHoverInteractable interactable)
    {
        return base.CanHover(interactable) && IsAccepted(interactable.transform);
    }

    public override bool CanSelect(IXRSelectInteractable interactable)
    {
        return base.CanSelect(interactable) && IsAccepted(interactable.transform);
    }

    private bool IsAccepted(Transform target)
    {
        return target.TryGetComponent(out KeyItem item) && item.KeyId == _acceptedKeyId;
    }
}
```
3. `Key` 소품에 `KeyItem`을 붙이고 `Key Id` = `DrawerKey`
4. `Cabinet` 앞면에 빈 오브젝트 `KeyHole`을 만들고:
   - `Sphere Collider` (Is Trigger 켜기, Radius 0.08)
   - `KeySocket` 추가 → `Accepted Key Id` = `DrawerKey`
   - 소켓의 자식으로 `SocketAttach` 빈 오브젝트를 만들고, 열쇠가 꽂힐 위치와 방향으로 맞춘 뒤 `Attach Transform`에 연결
   - `Show Interactable Hover Meshes`: 켜기 (끼울 위치에 반투명 미리보기)
5. 테스트용으로 `Pen`을 같은 소켓에 가져다 대 본다.

**확인:**
- 열쇠를 소켓 근처에 가져가면 반투명 미리보기가 보이고, 놓으면 끼워진다.
- 펜은 가져가도 반응하지 않는다.

### 1-10. 하루 마무리 ⏱ 30분
1. Quest Link로 실제 손으로 테스트한다.
   - 열쇠가 손에 자연스럽게 쥐어지는지 보고, Attach Point 방향을 다시 조정한다.
2. 커밋은 작업 항목마다 나눠 둔다. (예: `[Feat] 필터링 소켓 KeySocket 추가`) `main-develop`을 Push하고 `main`으로 PR을 올린다.

**1일차 완료 체크**
- [ ] Quest Link 에디터 Play, Windows 빌드 실행 성공
- [ ] Fixed Timestep 결정
- [ ] 텔레포트, 스냅 턴
- [ ] 화이트박스 방과 가구 배치
- [ ] 소품 5개 잡기/던지기
- [ ] 리스폰
- [ ] ID로 거르는 소켓

---

## 2일차 12/11 (금) [기기 O] — 상호작용 완성과 퍼즐 구조

> **오늘의 목표:** 서랍, 다이얼, 레버, 크랭크가 손으로 조작되고, 기기에서 손맛을 확인해 값을 정한다. 퍼즐 구조와 GameManager를 만들고 퍼즐 ①(서랍 열쇠)이 풀린다.
> **우선순위:** 오늘은 주말 전 마지막 기기 사용일이다. 기기가 필요한 **2-1 ~ 2-5를 먼저** 끝낸다. 2-6 이후는 기기 없이도 되므로, 밀리면 3일차(12/12, 작업량 적은 날)로 넘긴다.

### 공통 개념: "잡기만 이용하고 움직임은 직접 계산한다"
서랍, 다이얼, 레버는 손을 그대로 따라가면 안 된다. 정해진 축으로만 움직여야 한다. 그래서 세 가지 모두 같은 패턴을 쓴다.
1. `XRGrabInteractable`의 **`Track Position`, `Track Rotation`을 끈다.** → 잡혀도 물건이 손을 따라가지 않는다.
2. 잡은 순간 **손의 위치(Attach Transform)** 를 기억한다.
3. 잡혀 있는 동안 매 프레임, 손의 위치를 **정해진 축/평면에 투영**해서 이동량이나 각도를 계산한다.
4. 계산 결과를 범위 안으로 제한(Clamp)해서 적용한다.

> 이 방식은 물리 조인트보다 훨씬 안정적이다. 포트폴리오 README에 "축 투영 기반 상호작용"으로 정리하기 좋은 내용이다.

### 2-1. 서랍 ⏱ 1시간 30분
**목표:** 서랍을 잡아당기면 앞뒤로만 움직인다. 잠겨 있으면 1~2cm만 덜컹거린다.

**방법:**
1. 계층 구조를 만든다. **`Cabinet`의 +Z(파란 화살표) 방향이 서랍이 열리는 방향**이 되도록 Cabinet을 회전시켜 둔다.
```
Cabinet               (Static 해제하지 않아도 됨 — 단, Drawer는 Static 해제)
 └─ Drawer            ← Rigidbody(Is Kinematic), XR Grab Interactable, Drawer.cs
     ├─ DrawerBody    (서랍 모양 큐브들: 바닥, 옆면, 앞판)
     └─ Handle        (손잡이 큐브 + Box Collider)
```
2. `Drawer` 설정
   - `Rigidbody`: `Is Kinematic` 켜기
   - `XR Grab Interactable`: `Throw On Detach` 끄기 (Track 옵션은 스크립트가 끈다)
   - 서랍 몸통의 콜라이더가 잡히지 않게 하려면 `XR Grab Interactable > Colliders` 목록에 **`Handle`의 콜라이더만** 넣는다.
3. `_Project/Scripts/Interaction/Drawer.cs`
```csharp
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// 부모의 +Z 방향으로만 열리는 서랍. 잠금 상태에서는 아주 조금만 움직인다.
[RequireComponent(typeof(XRGrabInteractable))]
public class Drawer : MonoBehaviour
{
    [SerializeField] private float _maxOpenDistance = 0.35f;
    [SerializeField] private float _lockedWiggle = 0.015f;
    [SerializeField] private bool _isLocked = true;
    [SerializeField] private UnityEvent _onLockedPull;   // 잠긴 상태에서 당겼을 때 (덜컹 소리 연결)

    public event Action Opened;

    private XRGrabInteractable _grab;
    private Transform _hand;
    private Vector3 _closedLocalPosition;
    private float _grabOffset;
    private float _openAmount;
    private bool _hasOpened;
    private bool _wasAtLockLimit;

    private void Awake()
    {
        _grab = GetComponent<XRGrabInteractable>();
        _grab.trackPosition = false;
        _grab.trackRotation = false;
        _grab.throwOnDetach = false;
        _closedLocalPosition = transform.localPosition;
    }

    private void OnEnable()
    {
        _grab.selectEntered.AddListener(HandleGrab);
        _grab.selectExited.AddListener(HandleRelease);
    }

    private void OnDisable()
    {
        _grab.selectEntered.RemoveListener(HandleGrab);
        _grab.selectExited.RemoveListener(HandleRelease);
    }

    public void Unlock()
    {
        _isLocked = false;
    }

    private void HandleGrab(SelectEnterEventArgs args)
    {
        _hand = args.interactorObject.GetAttachTransform(_grab);
        _grabOffset = GetHandDepth() - _openAmount;
    }

    private void HandleRelease(SelectExitEventArgs args)
    {
        _hand = null;
    }

    private void Update()
    {
        if (_hand == null)
            return;

        float limit = _isLocked ? _lockedWiggle : _maxOpenDistance;
        _openAmount = Mathf.Clamp(GetHandDepth() - _grabOffset, 0f, limit);
        transform.localPosition = _closedLocalPosition + Vector3.forward * _openAmount;

        CheckLockedPull(limit);
        CheckOpened();
    }

    // 손 위치를 부모 기준 Z축(열리는 방향)에 투영한 값
    private float GetHandDepth()
    {
        return transform.parent.InverseTransformPoint(_hand.position).z;
    }

    private void CheckLockedPull(float limit)
    {
        bool isAtLimit = _isLocked && _openAmount >= limit - 0.001f;
        if (isAtLimit && !_wasAtLockLimit)
            _onLockedPull?.Invoke();
        _wasAtLockLimit = isAtLimit;
    }

    private void CheckOpened()
    {
        if (_hasOpened || _openAmount < _maxOpenDistance * 0.5f)
            return;

        _hasOpened = true;
        Opened?.Invoke();
    }
}
```
4. `Drawer` 오브젝트에 `Drawer.cs`를 붙인다.

**확인:**
- `Is Locked`를 끄고 Play → 손잡이를 잡고 당기면 앞뒤로만 움직이고, 35cm 이상 나오지 않는다.
- `Is Locked`를 켜고 Play → 1.5cm만 움직인다.
- 서랍이 옆이나 위로 움직이면: `Cabinet`의 +Z 방향이 잘못된 것이다. Cabinet을 회전시켜 맞춘다.

### 2-2. 다이얼 (금고 숫자, 크랭크 겸용) ⏱ 1시간 30분
**목표:** 다이얼을 잡고 손목을 비틀면 돌아가고, 36°마다 숫자가 바뀐다. 같은 스크립트로 크랭크(원 그리며 돌리기)도 만든다.

**방법:**
1. 계층 구조. **`Dial`의 +Z 방향이 회전 축**이 되도록(보통 금고 바깥쪽을 향하게) 배치한다.
```
Safe
 └─ Dial_1            ← Rigidbody(Is Kinematic), XR Grab Interactable, Dial.cs
     └─ Visual        (실제로 돌아가는 원기둥 모델 + 콜라이더, 회전값 0으로 시작)
```
   - 원기둥은 기본적으로 Y축이 길이 방향이므로 `Visual` 아래에 모델을 하나 더 두고 X축 90° 회전시켜 납작한 다이얼 모양을 만든다.
   - 숫자를 표시하려면 `Visual` 아래에 TextMeshPro(3D) 텍스트를 붙이거나, 다이얼 옆에 고정된 화살표를 두고 다이얼 둘레에 숫자 텍스처를 쓴다. 시간이 없으면 **다이얼 위에 현재 숫자를 표시하는 작은 텍스트**로 대체한다.
2. `_Project/Scripts/Interaction/Dial.cs`
```csharp
using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// 자신의 +Z 축을 중심으로 돌아가는 다이얼.
// Twist: 손목 비틀기로 회전 (금고 다이얼, 열쇠)
// Orbit: 손으로 원을 그려 회전 (크랭크)
[RequireComponent(typeof(XRGrabInteractable))]
public class Dial : MonoBehaviour
{
    public enum InputMode { Twist, Orbit }

    [SerializeField] private Transform _visual;
    [SerializeField] private InputMode _inputMode = InputMode.Twist;
    [SerializeField] private int _steps = 10;          // 0이면 스냅 없음

    public event Action<int> ValueChanged;            // 스냅 칸이 바뀔 때
    public event Action<float> TotalAngleChanged;     // 누적 회전량이 바뀔 때 (크랭크용)

    public int Value { get; private set; }
    public float TotalAngle { get; private set; }

    private XRGrabInteractable _grab;
    private Transform _hand;
    private Vector3 _previousDirection;
    private float _angle;

    private Vector3 Axis => transform.forward;
    private float StepAngle => 360f / _steps;

    private void Awake()
    {
        _grab = GetComponent<XRGrabInteractable>();
        _grab.trackPosition = false;
        _grab.trackRotation = false;
        _grab.throwOnDetach = false;
    }

    private void OnEnable()
    {
        _grab.selectEntered.AddListener(HandleGrab);
        _grab.selectExited.AddListener(HandleRelease);
    }

    private void OnDisable()
    {
        _grab.selectEntered.RemoveListener(HandleGrab);
        _grab.selectExited.RemoveListener(HandleRelease);
    }

    private void HandleGrab(SelectEnterEventArgs args)
    {
        _hand = args.interactorObject.GetAttachTransform(_grab);
        _previousDirection = GetHandDirection();
    }

    private void HandleRelease(SelectExitEventArgs args)
    {
        _hand = null;
        if (_steps > 0)
        {
            _angle = Mathf.Round(_angle / StepAngle) * StepAngle;
            ApplyVisual();
        }
    }

    private void Update()
    {
        if (_hand == null)
            return;

        Vector3 direction = GetHandDirection();
        if (direction == Vector3.zero)
            return;

        float delta = Vector3.SignedAngle(_previousDirection, direction, Axis);
        _previousDirection = direction;

        _angle += delta;
        TotalAngle += delta;
        ApplyVisual();
        UpdateValue();
        TotalAngleChanged?.Invoke(TotalAngle);
    }

    // 손의 방향을 회전 평면에 투영한 단위 벡터
    private Vector3 GetHandDirection()
    {
        Vector3 raw = _inputMode == InputMode.Twist
            ? _hand.up
            : _hand.position - transform.position;
        return Vector3.ProjectOnPlane(raw, Axis).normalized;
    }

    private void ApplyVisual()
    {
        _visual.localRotation = Quaternion.AngleAxis(_angle, Vector3.forward);
    }

    private void UpdateValue()
    {
        if (_steps <= 0)
            return;

        int raw = Mathf.RoundToInt(_angle / StepAngle) % _steps;
        int newValue = raw < 0 ? raw + _steps : raw;
        if (newValue == Value)
            return;

        Value = newValue;
        ValueChanged?.Invoke(Value);
    }
}
```
3. `Dial_1`에 붙이고 `Visual`을 연결, `Input Mode` = Twist, `Steps` = 10
4. 다이얼 4개(`Dial_1` ~ `Dial_4`)를 복제해서 금고 앞면에 나란히 배치한다.
5. 디버깅용: 다이얼 위에 TextMeshPro 텍스트를 두고 `ValueChanged`에서 숫자를 갱신하는 작은 스크립트를 만들거나, 일단 `Debug.Log`로 확인한다.

**확인:**
- 다이얼을 잡고 손목을 비틀면 돌아간다. 놓으면 가장 가까운 칸으로 스냅된다.
- 한 바퀴 돌리면 숫자가 0→9→0으로 순환한다. 반대로 돌리면 0→9로 내려간다.
- 반대로 돌아가는 느낌이면 `Dial`의 Z축 방향을 반대로(Y축 180° 회전) 돌린다.

### 2-3. 레버 ⏱ 1시간
**목표:** 레버를 잡고 위아래로 움직이면 -45°~45° 사이에서만 돌아가고, 끝까지 내리면 On이 된다.

**방법:**
1. 계층 구조. **`Lever`의 X축(빨간 화살표)이 회전 축(경첩)** 이 되도록 배치한다.
```
FuseBox
 └─ Lever             ← Rigidbody(Is Kinematic), XR Grab Interactable, Lever.cs
     ├─ Base          (고정된 받침 모델)
     └─ Pivot         (회전 중심. 회전값 0으로 시작)
         └─ Handle    (Pivot 위쪽(+Y)으로 뻗은 막대 + 손잡이, 콜라이더)
```
2. `_Project/Scripts/Interaction/Lever.cs`
```csharp
using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// 자신의 X축을 경첩으로 회전하는 레버. 한쪽 끝에 닿으면 On, 반대쪽 끝이면 Off.
[RequireComponent(typeof(XRGrabInteractable))]
public class Lever : MonoBehaviour
{
    [SerializeField] private Transform _pivot;
    [SerializeField] private float _maxAngle = 45f;
    [SerializeField] private bool _invertDirection;     // On 방향이 반대면 체크

    public event Action<bool> Toggled;

    public bool IsOn { get; private set; }

    private XRGrabInteractable _grab;
    private Transform _hand;
    private float _angle;

    private float OnAngle => _invertDirection ? -_maxAngle : _maxAngle;

    private void Awake()
    {
        _grab = GetComponent<XRGrabInteractable>();
        _grab.trackPosition = false;
        _grab.trackRotation = false;
        _grab.throwOnDetach = false;
        SetAngle(-OnAngle);
    }

    private void OnEnable()
    {
        _grab.selectEntered.AddListener(HandleGrab);
        _grab.selectExited.AddListener(HandleRelease);
    }

    private void OnDisable()
    {
        _grab.selectEntered.RemoveListener(HandleGrab);
        _grab.selectExited.RemoveListener(HandleRelease);
    }

    // 외부에서 레버를 강제로 Off로 되돌릴 때 (예: 전원이 없을 때)
    public void ResetToOff()
    {
        SetAngle(-OnAngle);
        IsOn = false;
    }

    private void HandleGrab(SelectEnterEventArgs args)
    {
        _hand = args.interactorObject.GetAttachTransform(_grab);
    }

    private void HandleRelease(SelectExitEventArgs args)
    {
        _hand = null;
        SetAngle(IsOn ? OnAngle : -OnAngle);   // 가까운 끝으로 스냅
    }

    private void Update()
    {
        if (_hand == null)
            return;

        Vector3 axis = transform.right;
        Vector3 toHand = Vector3.ProjectOnPlane(_hand.position - _pivot.position, axis);
        float angle = Vector3.SignedAngle(transform.up, toHand, axis);
        SetAngle(Mathf.Clamp(angle, -_maxAngle, _maxAngle));
        UpdateState();
    }

    private void SetAngle(float angle)
    {
        _angle = angle;
        _pivot.localRotation = Quaternion.AngleAxis(_angle, Vector3.right);
    }

    private void UpdateState()
    {
        float threshold = _maxAngle * 0.9f;
        bool reachedOn = _invertDirection ? _angle <= -threshold : _angle >= threshold;
        bool reachedOff = _invertDirection ? _angle >= threshold : _angle <= -threshold;

        if (reachedOn && !IsOn)
        {
            IsOn = true;
            Toggled?.Invoke(true);
        }
        else if (reachedOff && IsOn)
        {
            IsOn = false;
            Toggled?.Invoke(false);
        }
    }
}
```

**확인:**
- 레버를 잡고 손을 위아래로 움직이면 따라 돌아가고, 45°를 넘지 않는다.
- 끝까지 내리면 Console에 On 로그가 찍힌다 (`Toggled`에 임시 로그 연결).
- "올렸을 때 On"이 되면 `Invert Direction`을 체크한다.

### 2-4. 크랭크 (다이얼 재사용) ⏱ 30분
**목표:** 2-2의 `Dial`로 원을 그리며 돌리는 크랭크를 만들고, 누적 회전량이 늘어나는 것을 확인한다. 톱니바퀴·문 연결은 4-2에서 한다.

> 몇 바퀴가 적당한지, 손잡이를 어디에 붙여야 편한지는 실제 손으로 돌려 봐야 알 수 있다. 그래서 기기가 있는 오늘로 앞당겼다.

**방법:**
1. `DoorMechanism`에 2-2의 `Dial`을 복제해서 `Crank`로 만든다.
   - `Input Mode` = **Orbit**, `Steps` = **0** (스냅 없음)
   - `Visual` 아래에 중심에서 15cm 떨어진 손잡이 막대를 붙인다. (손잡이를 잡고 원을 그리는 모양)
2. `TotalAngle` 값을 Inspector Debug 모드로 보거나, `TotalAngleChanged`에 임시 로그를 연결해 확인한다.

**확인:** 손잡이를 잡고 원을 그리면 크랭크가 돌아가고, 누적 각도가 한 바퀴에 약 360°씩 늘어난다. 반대로 돌리면 줄어든다.

### 2-5. 기기에서 손맛 확인 (주말 전 마지막 기기 사용) ⏱ 30분
**목표:** 12/12~13에는 기기를 쓸 수 없으므로, 손 감각으로 정해야 하는 값을 오늘 정해 둔다.

**방법:** Quest Link로 Play하고 아래를 직접 조작해 본다. **정한 값은 메모로 남긴다.**

| 대상 | 확인할 것 | 조정할 값 |
|------|-----------|-----------|
| 서랍 | 당기는 거리가 자연스러운지, 잠김 덜컹이 느껴지는지 | `Max Open Distance`, `Locked Wiggle` |
| 다이얼 | 손목 비틀기가 예민하거나 둔하지 않은지 | `Input Mode` (Twist ↔ Orbit) |
| 레버 | 내리는 각도, On 판정 시점 | `Max Angle`, `Invert Direction` |
| 크랭크 | 몇 바퀴가 적당한지, 손잡이가 잡기 쉬운지 | 필요 회전량(4-2의 `Required Angle`), 손잡이 크기 |
| 소품 | 열쇠·펜 쥐는 방향 | `AttachPoint` 회전 |

**확인:** 표의 값이 모두 정해졌고 메모에 남아 있다.

### 2-6. 퍼즐 뼈대 (PuzzleData, PuzzleStep, PuzzleSequence) ⏱ 1시간
**목표:** 퍼즐을 순서대로 활성화하고, 마지막 퍼즐이 풀리면 알려주는 구조가 생긴다.

**방법:**
1. `_Project/Scripts/Puzzle/PuzzleData.cs` — 퍼즐 이름, 힌트 문구, 힌트 노출 시간을 코드와 분리해 에셋으로 관리한다. (TechSpec)
```csharp
using UnityEngine;

// 퍼즐 하나의 데이터. Data 폴더에 에셋으로 만들어 PuzzleStep에 연결한다.
[CreateAssetMenu(fileName = "PuzzleData", menuName = "EscapeRoom/Puzzle Data")]
public class PuzzleData : ScriptableObject
{
    [SerializeField] private string _displayName;
    [SerializeField, TextArea] private string[] _hints;
    [SerializeField] private float _hintDelay = 90f;   // 진행이 없을 때 힌트를 보여주기까지의 시간(초)

    public string DisplayName => _displayName;
    public string[] Hints => _hints;
    public float HintDelay => _hintDelay;
}
```
2. `_Project/Scripts/Puzzle/PuzzleStep.cs`
```csharp
using System;
using UnityEngine;
using UnityEngine.Events;

// 모든 퍼즐의 부모 클래스. 활성화된 뒤에만 풀릴 수 있다.
public abstract class PuzzleStep : MonoBehaviour
{
    [SerializeField] private PuzzleData _data;
    [SerializeField] private UnityEvent _onSolvedEffects;   // 해결 연출 연결 (문 열기, 조명, 사운드)

    public event Action<PuzzleStep> Solved;

    public PuzzleData Data => _data;
    public bool IsActive { get; private set; }
    public bool IsSolved { get; private set; }

    public void Activate()
    {
        IsActive = true;
        OnActivated();
    }

    // 디버그용: 조건과 관계없이 바로 해결
    public void ForceSolve()
    {
        if (!IsActive)
            Activate();
        Solve();
    }

    protected void Solve()
    {
        if (!IsActive || IsSolved)
            return;

        IsSolved = true;
        _onSolvedEffects?.Invoke();
        Solved?.Invoke(this);
    }

    protected virtual void OnActivated() { }
}
```
3. `_Project/Scripts/Puzzle/PuzzleSequence.cs`
```csharp
using System;
using UnityEngine;

// 퍼즐을 순서대로 하나씩 활성화한다.
public class PuzzleSequence : MonoBehaviour
{
    [SerializeField] private PuzzleStep[] _steps;

    public event Action<PuzzleStep> StepSolved;
    public event Action AllSolved;

    public PuzzleStep CurrentStep => _currentIndex < _steps.Length ? _steps[_currentIndex] : null;

    private int _currentIndex;

    private void OnEnable()
    {
        foreach (PuzzleStep step in _steps)
            step.Solved += HandleStepSolved;
    }

    private void OnDisable()
    {
        foreach (PuzzleStep step in _steps)
            step.Solved -= HandleStepSolved;
    }

    public void Begin()
    {
        _currentIndex = 0;
        CurrentStep?.Activate();
    }

    private void HandleStepSolved(PuzzleStep step)
    {
        if (step != CurrentStep)
            return;

        StepSolved?.Invoke(step);
        _currentIndex++;

        if (CurrentStep == null)
            AllSolved?.Invoke();
        else
            CurrentStep.Activate();
    }
}
```
4. 씬에 빈 오브젝트 `PuzzleSequence`를 만들고 스크립트를 붙인다. (`Steps`는 퍼즐을 만들면서 채운다)
5. `_Project/Data/` 폴더에서 우클릭 → `Create > EscapeRoom > Puzzle Data`로 퍼즐별 데이터 에셋(`PD_01_Drawer`, `PD_02_Safe`, `PD_03_Power`, `PD_05_Escape`)을 만든다. 힌트 문구는 각 퍼즐을 만들 때 채운다.
6. "현재 퍼즐 강제 해결" 디버그 기능은 3-3에서 별도 컴포넌트로 만든다.

**확인:** 컴파일 에러가 없다. (실제 동작은 2-9에서 확인)

### 2-7. GameManager 기본 구조 (게임 상태, 타이머) ⏱ 1시간
**목표:** 시작 → 플레이 → 클리어 상태가 관리되고, 걸린 시간이 기록된다.

**방법:**
1. `_Project/Scripts/Core/GameManager.cs`
   - 시작 패널(UI)은 4-3에서 만든다. 그 전까지는 **임시 `Start()`** 가 Play하자마자 게임을 시작한다.
```csharp
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// 게임 상태(대기 → 진행 → 클리어)와 타이머를 관리한다.
public class GameManager : MonoBehaviour
{
    public enum GameState { Ready, Playing, Cleared }

    [SerializeField] private PuzzleSequence _sequence;
    [SerializeField] private float _resultDelay = 2f;

    public event Action<GameState> StateChanged;

    public GameState State { get; private set; } = GameState.Ready;
    public float ElapsedTime => State == GameState.Playing ? Time.time - _startTime : _clearTime;
    public int UsedHintCount { get; set; }

    private float _startTime;
    private float _clearTime;

    private void OnEnable()
    {
        _sequence.AllSolved += HandleAllSolved;
    }

    private void OnDisable()
    {
        _sequence.AllSolved -= HandleAllSolved;
    }

    // [임시] UI가 생기기 전까지 Play하면 바로 시작한다. 4-3에서 지운다.
    private void Start()
    {
        StartGame();
    }

    // 시작 버튼에서 호출
    public void StartGame()
    {
        if (State != GameState.Ready)
            return;

        _startTime = Time.time;
        _sequence.Begin();
        SetState(GameState.Playing);
    }

    // 재시작 버튼에서 호출
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void HandleAllSolved()
    {
        _clearTime = Time.time - _startTime;
        StartCoroutine(ShowResultAfterDelay());
    }

    private IEnumerator ShowResultAfterDelay()
    {
        yield return new WaitForSeconds(_resultDelay);   // 문 열리는 연출을 볼 시간
        SetState(GameState.Cleared);
    }

    private void SetState(GameState state)
    {
        State = state;
        StateChanged?.Invoke(state);
    }
}
```
2. 빈 오브젝트 `GameManager`에 붙이고 `PuzzleSequence`를 연결한다.
3. `File > Build Profiles > Scene List`에 `Main` 씬을 추가한다. (재시작에 필요)

**확인:** 컴파일 에러가 없다. (실제 동작은 2-9에서 퍼즐 ①과 함께 확인)

### 2-8. "교체 트릭"과 공용 연출 스크립트 ⏱ 40분
**알아둘 것 — 교체 트릭:** 소켓에 끼운 물건을 다시 못 빼게 하는 가장 쉬운 방법은, 끼운 순간 **진짜 물건을 숨기고 그 자리에 고정된 모형을 보여주는 것**이다. 물리 버그가 생기지 않고 구현이 간단하다. 열쇠, 퓨즈, 톱니바퀴 모두 이 방법을 쓴다.

1. `_Project/Scripts/Interaction/SocketSwap.cs` — 소켓에 끼우면 진짜 물건을 숨기고 모형을 보여준다.
```csharp
using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// 소켓에 아이템이 끼워지면 아이템을 숨기고 고정 모형을 켠다.
[RequireComponent(typeof(XRSocketInteractor))]
public class SocketSwap : MonoBehaviour
{
    [SerializeField] private GameObject _insertedVisual;   // 처음엔 꺼 둔 고정 모형

    public event Action Inserted;

    public bool IsInserted { get; private set; }

    private XRSocketInteractor _socket;

    private void Awake()
    {
        _socket = GetComponent<XRSocketInteractor>();
        _insertedVisual.SetActive(false);
    }

    private void OnEnable()
    {
        _socket.selectEntered.AddListener(HandleInserted);
    }

    private void OnDisable()
    {
        _socket.selectEntered.RemoveListener(HandleInserted);
    }

    private void HandleInserted(SelectEnterEventArgs args)
    {
        if (IsInserted)
            return;

        IsInserted = true;
        args.interactableObject.transform.gameObject.SetActive(false);
        _insertedVisual.SetActive(true);
        _socket.socketActive = false;
        Inserted?.Invoke();
    }
}
```
2. `_Project/Scripts/Interaction/SimpleMover.cs` — 금고 문, 해치, 탈출 문 같은 것을 부드럽게 열어 준다.
```csharp
using System.Collections;
using UnityEngine;

// Open()을 호출하면 지정한 위치/회전으로 부드럽게 이동한다.
public class SimpleMover : MonoBehaviour
{
    [SerializeField] private Vector3 _openLocalPosition;
    [SerializeField] private Vector3 _openLocalEuler;
    [SerializeField] private float _duration = 1f;

    public void Open()
    {
        StartCoroutine(MoveRoutine());
    }

    private IEnumerator MoveRoutine()
    {
        Vector3 startPosition = transform.localPosition;
        Quaternion startRotation = transform.localRotation;
        Quaternion targetRotation = Quaternion.Euler(_openLocalEuler);

        for (float t = 0f; t < 1f; t += Time.deltaTime / _duration)
        {
            float eased = Mathf.SmoothStep(0f, 1f, t);
            transform.localPosition = Vector3.Lerp(startPosition, _openLocalPosition, eased);
            transform.localRotation = Quaternion.Slerp(startRotation, targetRotation, eased);
            yield return null;
        }

        transform.localPosition = _openLocalPosition;
        transform.localRotation = targetRotation;
    }
}
```
> 문처럼 경첩으로 열리는 것은, 경첩 위치에 빈 부모 오브젝트를 만들고 그 부모에 `SimpleMover`를 붙여 회전시킨다.

3. `_Project/Scripts/Interaction/RewardItem.cs` — 보상 아이템을 퍼즐이 풀릴 때까지 고정해 두고 숨긴다.
```csharp
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// 퍼즐이 풀리기 전까지 잡을 수 없고 물리가 꺼진 보상 아이템.
public class RewardItem : MonoBehaviour
{
    private Rigidbody _rigidbody;
    private XRGrabInteractable _grab;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _grab = GetComponent<XRGrabInteractable>();
        _rigidbody.isKinematic = true;
        _grab.enabled = false;
    }

    public void Release()
    {
        _rigidbody.isKinematic = false;
        _grab.enabled = true;
    }
}
```

### 2-9. 퍼즐 ① 서랍 열쇠 ⏱ 1시간
**목표:** 책 밑의 열쇠를 찾아 열쇠 구멍에 꽂으면 서랍이 풀리고, 서랍을 열면 UV 손전등이 나온다.

**방법:**
1. 배치
   - `Book`을 책상 위에 두고, `Key`를 책 **바로 밑**에 둔다. 열쇠 끝이 살짝 보이게.
   - `Cabinet/KeyHole` 소켓(1-9)에 `SocketSwap`을 추가하고, 꽂힌 열쇠 모형(`InsertedKey`, 콜라이더 없음)을 만들어 연결한다.
   - 서랍 안에 `UVFlashlight` 소품을 넣는다. (3-1에서 만든다. 지금은 실린더로 대신) 손전등에 `RewardItem`을 붙이고, **서랍(`Drawer`)의 자식**으로 둔다. 그래야 서랍과 함께 움직인다.
2. `_Project/Scripts/Puzzle/DrawerKeyPuzzle.cs`
```csharp
using UnityEngine;

// 열쇠를 꽂으면 서랍 잠금 해제 → 서랍을 열면 해결.
public class DrawerKeyPuzzle : PuzzleStep
{
    [SerializeField] private SocketSwap _keyHole;
    [SerializeField] private Drawer _drawer;
    [SerializeField] private RewardItem _reward;

    private void OnEnable()
    {
        _keyHole.Inserted += HandleKeyInserted;
        _drawer.Opened += HandleDrawerOpened;
    }

    private void OnDisable()
    {
        _keyHole.Inserted -= HandleKeyInserted;
        _drawer.Opened -= HandleDrawerOpened;
    }

    // 활성화 전에 열쇠를 먼저 꽂아 둔 경우도 처리한다.
    protected override void OnActivated()
    {
        if (_keyHole.IsInserted)
            _drawer.Unlock();
    }

    private void HandleKeyInserted()
    {
        if (IsActive)
            _drawer.Unlock();
    }

    private void HandleDrawerOpened()
    {
        _reward.transform.SetParent(null);   // 서랍에서 분리해서 자유롭게 집을 수 있게
        _reward.Release();
        Solve();
    }
}
```
3. 빈 오브젝트 `Puzzle_01_Drawer`에 붙이고 참조를 연결한다. `Data`에 `PD_01_Drawer`를 넣고, 그 에셋의 `Hints`에 "책상 위 물건들을 들어 보세요", "책 밑을 확인해 보세요"를 넣는다.
4. `PuzzleSequence > Steps`의 0번에 연결한다.

**확인:** Play(2-7의 임시 시작으로 퍼즐 ①이 바로 활성화됨) → 서랍을 당기면 덜컹거리기만 함 → 책을 들고 열쇠를 꽂음 → 서랍이 열림 → 손전등을 집을 수 있음. `Puzzle_01_Drawer.IsSolved`가 true (Inspector Debug 모드로 확인 가능).

### 2-10. 하루 마무리 ⏱ 30분
1. Quest Link로 퍼즐 ①을 처음부터 한 번 풀어 본다.
2. 커밋은 작업 항목마다 나눠 둔다. (예: `[Feat] 서랍 Drawer 추가`) `main-develop`을 Push하고 `main`으로 PR을 올린다.

**2일차 완료 체크**
- [ ] 서랍 (잠금 포함), 다이얼 (스냅, 값 이벤트), 레버 (On/Off), 크랭크
- [ ] 기기에서 손맛 확인, 조정값 메모
- [ ] PuzzleData, PuzzleStep, PuzzleSequence
- [ ] GameManager 기본 구조
- [ ] 퍼즐 ① 완성

> 2일차가 끝나지 않았다면: 2-1 ~ 2-5(기기가 필요한 작업)를 먼저 끝내고, 2-6 이후는 3일차(12/12)로 넘긴다.

---

## 3일차 12/12 (토) [기기 X, 작업량 적음] — 퍼즐 ②와 디버그 도구

> **오늘의 목표:** UV 손전등으로 숫자를 찾아 금고를 열 수 있다. 퍼즐을 건너뛰는 디버그 기능과 호버 외곽선이 생긴다.
> 기기 없이 진행한다. `Use XR Interaction Simulator in scenes`를 켠다. 2일차에서 넘어온 작업이 있으면 먼저 끝낸다.

### 3-1. UV 손전등과 숨은 숫자 ⏱ 1시간 30분
**목표:** 손전등을 켜고 벽을 비추면, 비춘 범위 안의 숫자만 서서히 나타난다.

**방법:**
1. 손전등 소품 만들기
```
UVFlashlight          ← Rigidbody, XR Grab Interactable, ItemRespawn, RewardItem, UVFlashlight.cs
 ├─ Body              (실린더 모델 + 콜라이더)
 ├─ AttachPoint       (손잡이 위치, Z축이 빛 방향)
 └─ Spot Light        (Type: Spot, Color: 보라색 (130, 60, 255), Range 4, Spot Angle 40, 처음엔 꺼 둠)
```
2. 단서 숫자 만들기
   - 벽 앞(벽에서 1cm 떨어진 곳)에 Quad 4개를 만들고 숫자 텍스처를 넣는다. 텍스처가 없으면 **TextMeshPro(3D)** 로 숫자를 쓴다.
   - Quad를 쓸 경우 머티리얼: `Universal Render Pipeline/Unlit`, `Surface Type: Transparent`, 색은 형광 보라, **알파 0**.
   - 각 숫자 옆에 점 1~4개를 그려 **순서**를 알려준다 (점 1개 = 첫 번째 다이얼).
3. `_Project/Scripts/Interaction/UVRevealTarget.cs`
```csharp
using UnityEngine;

// UV 손전등에 비춰지면 서서히 나타나는 단서.
public class UVRevealTarget : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField] private Renderer _renderer;
    [SerializeField] private Color _color = new Color(0.7f, 0.3f, 1f, 1f);
    [SerializeField] private float _fadeSpeed = 3f;

    private MaterialPropertyBlock _block;
    private float _alpha;
    private bool _isLit;

    private void Awake()
    {
        _block = new MaterialPropertyBlock();
        Apply();
    }

    public void SetLit(bool isLit)
    {
        _isLit = isLit;
    }

    private void Update()
    {
        float target = _isLit ? 1f : 0f;
        if (Mathf.Approximately(_alpha, target))
            return;

        _alpha = Mathf.MoveTowards(_alpha, target, _fadeSpeed * Time.deltaTime);
        Apply();
    }

    private void Apply()
    {
        Color color = _color;
        color.a = _alpha;
        _renderer.GetPropertyBlock(_block);
        _block.SetColor(BaseColorId, color);
        _renderer.SetPropertyBlock(_block);
    }
}
```
> TextMeshPro를 쓰는 경우에는 `Renderer` 대신 `TMP_Text.alpha`를 바꾸는 방식으로 수정한다.

4. `_Project/Scripts/Interaction/UVFlashlight.cs`
```csharp
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// 트리거로 켜고 끄는 UV 손전등. 빛의 원뿔 안에 들어온 단서를 드러낸다.
[RequireComponent(typeof(XRGrabInteractable))]
public class UVFlashlight : MonoBehaviour
{
    [SerializeField] private Light _light;
    [SerializeField] private UVRevealTarget[] _targets;

    private XRGrabInteractable _grab;
    private bool _isOn;

    private void Awake()
    {
        _grab = GetComponent<XRGrabInteractable>();
        _light.enabled = false;
    }

    private void OnEnable()
    {
        _grab.activated.AddListener(HandleActivated);
        _grab.selectExited.AddListener(HandleReleased);
    }

    private void OnDisable()
    {
        _grab.activated.RemoveListener(HandleActivated);
        _grab.selectExited.RemoveListener(HandleReleased);
    }

    private void HandleActivated(ActivateEventArgs args)
    {
        SetOn(!_isOn);
    }

    private void HandleReleased(SelectExitEventArgs args)
    {
        SetOn(false);
    }

    private void SetOn(bool isOn)
    {
        _isOn = isOn;
        _light.enabled = isOn;
    }

    private void Update()
    {
        float halfAngle = _light.spotAngle * 0.5f;
        Vector3 origin = _light.transform.position;
        Vector3 forward = _light.transform.forward;

        foreach (UVRevealTarget target in _targets)
        {
            Vector3 toTarget = target.transform.position - origin;
            bool isInRange = toTarget.magnitude <= _light.range;
            bool isInCone = Vector3.Angle(forward, toTarget) <= halfAngle;
            target.SetLit(_isOn && isInRange && isInCone);
        }
    }
}
```
5. 손전등의 `UVFlashlight`에 `Spot Light`와 숫자 4개의 `UVRevealTarget`을 연결한다.

**확인:**
- 손전등을 잡고 트리거를 누르면 불이 켜진다. 다시 누르면 꺼진다.
- 숫자 쪽을 비추면 숫자가 서서히 나타나고, 빛을 치우면 사라진다.
- 비추는 각도가 너무 빡빡하면 Spot Angle을 넓힌다.

### 3-2. 퍼즐 ② 금고 ⏱ 45분
**목표:** UV로 찾은 숫자를 다이얼 4개에 맞추면 금고 문이 열리고 퓨즈가 나온다.

**방법:**
1. 금고 문: 경첩 쪽에 빈 부모 `SafeDoorHinge`를 만들고 `SimpleMover`를 붙인다. `Open Local Euler` = (0, -100, 0) 같은 식으로 열린 각도를 넣는다.
2. 금고 안에 `Fuse` 소품을 둔다. `KeyItem`(Key Id = `Fuse`), `ItemRespawn`, `RewardItem`을 붙인다.
3. `_Project/Scripts/Puzzle/SafeDialPuzzle.cs`
```csharp
using UnityEngine;

// 다이얼 값이 정답과 모두 같아지면 해결.
public class SafeDialPuzzle : PuzzleStep
{
    [SerializeField] private Dial[] _dials;
    [SerializeField] private int[] _answer;
    [SerializeField] private RewardItem _reward;

    private void OnEnable()
    {
        foreach (Dial dial in _dials)
            dial.ValueChanged += HandleDialChanged;
    }

    private void OnDisable()
    {
        foreach (Dial dial in _dials)
            dial.ValueChanged -= HandleDialChanged;
    }

    // 활성화 전에 이미 정답을 맞춰 둔 경우도 처리한다.
    protected override void OnActivated()
    {
        CheckAnswer();
    }

    private void HandleDialChanged(int value)
    {
        CheckAnswer();
    }

    private void CheckAnswer()
    {
        if (!IsActive)
            return;

        for (int i = 0; i < _dials.Length; i++)
        {
            if (_dials[i].Value != _answer[i])
                return;
        }

        _reward.Release();
        Solve();
    }
}
```
4. 빈 오브젝트 `Puzzle_02_Safe`에 붙이고, `Data`(`PD_02_Safe`), 다이얼 4개, 정답(예: 4, 7, 1, 9 — **벽의 UV 숫자와 반드시 일치**), 퓨즈를 연결한다.
5. `On Solved Effects`에 `SafeDoorHinge > SimpleMover.Open`을 연결한다.
6. `PuzzleSequence > Steps`의 1번에 연결한다.

**확인:** 퍼즐 ①을 푼 뒤(3-3을 만든 뒤에는 F9로 건너뛰어도 됨) 다이얼을 정답으로 맞추면 금고 문이 열리고 퓨즈를 집을 수 있다. **퍼즐 ①을 풀기 전에 정답을 맞추면 열리지 않는다.**

### 3-3. 디버그: 현재 퍼즐 강제 해결 ⏱ 20분
**목표:** 에디터에서 F9 키나 Inspector 우클릭 메뉴로 현재 퍼즐을 바로 해결할 수 있다. 마지막 퍼즐을 테스트하려고 매번 처음부터 플레이하지 않아도 된다.

**방법:**
1. 디버그용 입력 액션을 만든다. (입력은 `InputActionReference`로 참조한다 — TechSpec)
   - `_Project/Data/`에서 `Create > Input Actions`로 `DebugControls`를 만든다.
   - Action Map `Debug` → Action `ForceSolve` (Button) → Binding: `<Keyboard>/f9`
2. `_Project/Scripts/Puzzle/PuzzleDebugger.cs`
```csharp
using UnityEngine;
using UnityEngine.InputSystem;

// 에디터 전용: 단축키나 우클릭 메뉴로 현재 퍼즐을 강제로 해결한다.
public class PuzzleDebugger : MonoBehaviour
{
    [SerializeField] private PuzzleSequence _sequence;
    [SerializeField] private InputActionReference _forceSolveAction;

    private void Awake()
    {
        // 빌드에서는 동작하지 않게 스스로 끈다.
        if (!Application.isEditor)
            enabled = false;
    }

    private void OnEnable()
    {
        _forceSolveAction.action.performed += HandleForceSolve;
        _forceSolveAction.action.Enable();
    }

    private void OnDisable()
    {
        _forceSolveAction.action.performed -= HandleForceSolve;
        _forceSolveAction.action.Disable();
    }

    private void HandleForceSolve(InputAction.CallbackContext context)
    {
        ForceSolveCurrent();
    }

    [ContextMenu("현재 퍼즐 강제 해결")]
    private void ForceSolveCurrent()
    {
        _sequence.CurrentStep?.ForceSolve();
    }
}
```
3. `PuzzleSequence` 오브젝트에 `PuzzleDebugger`를 붙이고, `Sequence`와 `Force Solve Action`(`DebugControls/Debug/ForceSolve`)을 연결한다.

**확인:** Play 후 F9를 누르면 퍼즐 ①이 해결되고 퍼즐 ②가 활성화된다. Inspector에서 `PuzzleDebugger` 우클릭 → "현재 퍼즐 강제 해결"도 같은 결과를 낸다.

### 3-4. 호버 외곽선 ⏱ 30분
**목표:** 집을 수 있는 물건에 손을 가져가면 외곽선이 표시된다.

**방법:**
1. Asset Store의 무료 에셋 **"Quick Outline"** 을 `Assets/ThirdParty/`에 임포트한다.
2. 집을 수 있는 물건에 `Outline` 컴포넌트를 붙이고 꺼 둔다.
3. `_Project/Scripts/Feedback/HoverHighlight.cs`
```csharp
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// 손이 가까이 오면(호버) 지정한 하이라이트 컴포넌트를 켠다.
[RequireComponent(typeof(XRBaseInteractable))]
public class HoverHighlight : MonoBehaviour
{
    [SerializeField] private Behaviour _highlight;   // 예: Quick Outline의 Outline 컴포넌트

    private XRBaseInteractable _interactable;

    private void Awake()
    {
        _interactable = GetComponent<XRBaseInteractable>();
        _highlight.enabled = false;
    }

    private void OnEnable()
    {
        _interactable.hoverEntered.AddListener(HandleHoverEntered);
        _interactable.hoverExited.AddListener(HandleHoverExited);
    }

    private void OnDisable()
    {
        _interactable.hoverEntered.RemoveListener(HandleHoverEntered);
        _interactable.hoverExited.RemoveListener(HandleHoverExited);
    }

    private void HandleHoverEntered(HoverEnterEventArgs args)
    {
        _highlight.enabled = true;
    }

    private void HandleHoverExited(HoverExitEventArgs args)
    {
        _highlight.enabled = _interactable.isHovered;
    }
}
```
4. 각 소품에 `HoverHighlight`를 붙이고 `Highlight`에 `Outline`을 연결한다.

**확인:** 시뮬레이터에서 손을 소품에 가까이 가져가면 외곽선이 켜지고, 멀어지면 꺼진다.

### 3-5. 하루 마무리 ⏱ 20분
1. 시뮬레이터로 퍼즐 ① → ②를 이어서 풀어 본다. F9로 퍼즐 ①을 건너뛰고 ②만 확인해 보기도 한다.
2. 커밋은 작업 항목마다 나눠 둔다. (예: `[Feat] UV 손전등 각도 체크 추가`) `main-develop`을 Push하고 `main`으로 PR을 올린다.

**3일차 완료 체크**
- [ ] UV 손전등과 숨은 숫자
- [ ] 퍼즐 ② 완성
- [ ] 디버그 강제 해결 (F9, 우클릭 메뉴)
- [ ] 호버 외곽선

> 남는 시간은 2일차에서 넘어온 작업이나 4일차 준비(사운드 수집, 에셋 고르기)에 쓴다.

---

## 4일차 12/13 (일) [기기 X] — 퍼즐 체인 완성과 게임 흐름 (MVP 완성)

> **오늘의 목표:** 시뮬레이터에서 시작 버튼 → 퍼즐 전부 해결 → 문 열고 탈출 → 결과 화면까지 플레이할 수 있다.
> 기기 없이 진행한다. 햅틱은 코드만 넣고, 세기와 길이는 5일차(5-2)에 기기로 조정한다.

### 4-1. 퍼즐 ③ 퓨즈와 전원 복구 ⏱ 1시간 30분
**목표:** 퓨즈를 퓨즈 박스에 넣고 레버를 내리면 방의 조명이 켜진다. 퓨즈 없이 레버를 내리면 "치직" 소리만 나고 레버가 다시 올라간다.

**방법:**
1. `FuseBox`에 빈 오브젝트 `FuseSlot`을 만들고: `Box Collider`(Is Trigger), `KeySocket`(Accepted Key Id = `Fuse`), `SocketSwap`(꽂힌 퓨즈 모형 연결)
2. 2-3에서 만든 레버를 `FuseBox`에 배치한다.
3. 조명 두 세트 준비
   - `Lights_Emergency`: 어두운 붉은 Point Light 1~2개 (처음엔 켜짐)
   - `Lights_Main`: 천장 Point Light 2~3개 + 형광등 모델(Emission 켠 머티리얼) (처음엔 꺼짐)
   - `Environment` 설정(`Window > Rendering > Lighting > Environment`)에서 Ambient를 아주 어둡게 해 두면 정전 느낌이 확실해진다.
4. `_Project/Scripts/Core/ObjectSwitcher.cs` — 오브젝트 묶음을 켜고 끄는 공용 스크립트
```csharp
using UnityEngine;

// 오브젝트 묶음을 한 번에 켜고 끈다. (조명 전환 등)
public class ObjectSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject[] _turnOn;
    [SerializeField] private GameObject[] _turnOff;

    public void Switch()
    {
        foreach (GameObject target in _turnOn)
            target.SetActive(true);
        foreach (GameObject target in _turnOff)
            target.SetActive(false);
    }
}
```
5. `_Project/Scripts/Puzzle/FusePowerPuzzle.cs`
```csharp
using UnityEngine;
using UnityEngine.Events;

// 퓨즈가 꽂힌 상태에서 레버를 On 하면 해결. 퓨즈가 없으면 실패 연출 후 레버를 되돌린다.
public class FusePowerPuzzle : PuzzleStep
{
    [SerializeField] private SocketSwap _fuseSlot;
    [SerializeField] private Lever _lever;
    [SerializeField] private RewardItem _reward;
    [SerializeField] private UnityEvent _onNoPower;   // 치직 소리, 스파크 이펙트

    private void OnEnable()
    {
        _lever.Toggled += HandleLeverToggled;
    }

    private void OnDisable()
    {
        _lever.Toggled -= HandleLeverToggled;
    }

    private void HandleLeverToggled(bool isOn)
    {
        if (!isOn)
            return;

        if (!IsActive || !_fuseSlot.IsInserted)
        {
            _onNoPower?.Invoke();
            _lever.ResetToOff();
            return;
        }

        _reward.Release();
        Solve();
    }
}
```
6. 보상: 전원이 켜지면 `DoorMechanism`용 **톱니바퀴(`Gear`)** 가 나오도록 한다. 예) 벽의 작은 해치가 열리고 그 안에 톱니바퀴. 해치에 `SimpleMover`, 톱니바퀴에 `KeyItem`(Key Id = `Gear`), `ItemRespawn`, `RewardItem`.
7. 빈 오브젝트 `Puzzle_03_Power`에 붙이고 연결한다. (`Data` = `PD_03_Power`)
   - `On Solved Effects`: `ObjectSwitcher.Switch`, 해치 `SimpleMover.Open`
8. `PuzzleSequence > Steps`의 2번에 연결한다.

> 주의: `ResetToOff()`는 손에 쥔 상태에서도 레버를 되돌린다. 계속 쥐고 있으면 다음 프레임에 다시 손 위치를 따라가므로, 실패 시 **짧은 햅틱 + 소리**로 "안 된다"를 알려주는 것이 핵심이다.

**확인:**
- 퓨즈 없이 레버를 내림 → 치직 소리(아직 소리가 없으면 로그) → 레버가 올라감
- 퓨즈를 꽂고 레버를 내림 → 붉은 조명이 꺼지고 메인 조명이 켜짐 → 해치가 열리고 톱니바퀴가 나옴

### 4-2. 퍼즐 ⑤ 톱니바퀴, 크랭크, 탈출 문 ⏱ 1시간
**목표:** 톱니바퀴를 장치에 끼우면 크랭크를 돌릴 수 있게 되고, 크랭크를 세 바퀴 돌리면 문이 열린다.

**방법:**
1. `DoorMechanism`에 `GearSlot`(KeySocket: Accepted Key Id = `Gear`, SocketSwap) 배치
2. 크랭크: 2-4에서 만든 `Crank`를 쓴다. 2-5에서 정한 필요 회전량을 아래 `Required Angle`에 넣는다.
3. 문: 경첩 위치에 빈 부모 `ExitDoorHinge`를 만들고 `SimpleMover`(Open Local Euler = (0, 90, 0), Duration = 2)
4. `_Project/Scripts/Puzzle/EscapeDoorPuzzle.cs`
```csharp
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// 톱니바퀴를 끼우면 크랭크가 활성화되고, 크랭크를 충분히 돌리면 해결.
public class EscapeDoorPuzzle : PuzzleStep
{
    [SerializeField] private SocketSwap _gearSlot;
    [SerializeField] private Dial _crank;
    [SerializeField] private XRGrabInteractable _crankGrab;
    [SerializeField] private float _requiredAngle = 1080f;   // 세 바퀴

    private void Awake()
    {
        _crankGrab.enabled = false;
    }

    private void OnEnable()
    {
        _gearSlot.Inserted += HandleGearInserted;
        _crank.TotalAngleChanged += HandleCrankTurned;
    }

    private void OnDisable()
    {
        _gearSlot.Inserted -= HandleGearInserted;
        _crank.TotalAngleChanged -= HandleCrankTurned;
    }

    private void HandleGearInserted()
    {
        _crankGrab.enabled = true;
    }

    private void HandleCrankTurned(float totalAngle)
    {
        if (Mathf.Abs(totalAngle) >= _requiredAngle)
            Solve();
    }
}
```
5. 빈 오브젝트 `Puzzle_05_Escape`에 붙이고 연결한다. (`Data` = `PD_05_Escape`) `On Solved Effects`에 `ExitDoorHinge > SimpleMover.Open`
6. `PuzzleSequence > Steps`의 3번에 연결한다.
7. 문 너머에 밝은 빛(흰색 Plane + 강한 Emission, 또는 큰 Point Light)을 두면 문이 열릴 때 효과가 좋다.

> (선택) 크랭크를 돌리는 동안 문이 조금씩 열리게 하고 싶으면, `HandleCrankTurned`에서 `totalAngle / _requiredAngle` 비율로 문 각도를 직접 바꾼다.

**확인:** 처음부터(F9로 건너뛰어도 됨) 진행해서 톱니바퀴 → 크랭크 3바퀴 → 문 열림까지 된다. 톱니바퀴를 끼우기 전에는 크랭크를 잡을 수 없다.

### 4-3. VR UI (시작 패널, 결과 패널) ⏱ 1시간
**목표:** 공중에 뜬 패널의 버튼을 레이로 눌러 게임을 시작하고, 클리어하면 결과 패널이 나온다.

**방법:**
0. 2-7에서 `GameManager`에 넣은 **임시 `Start()`를 지운다.** 이제 START 버튼이 게임을 시작한다.
1. **EventSystem 준비**
   - `GameObject > UI > Event System`으로 만든다.
   - 기본 `Standalone Input Module`(또는 `Input System UI Input Module`)을 지우고 **`XR UI Input Module`** 을 추가한다.
2. **시작 패널**
   - `GameObject > UI > Canvas` → `Render Mode`: **World Space**
   - Canvas에 **`Tracked Device Graphic Raycaster`** 추가 (기본 `Graphic Raycaster`는 지운다)
   - Scale (0.001, 0.001, 0.001), Width 800, Height 500 → 실제 크기 0.8m × 0.5m
   - 위치: 시작 지점에서 1.5m 앞, 높이 1.4m, 플레이어를 바라보게
   - 내용: 제목(TextMeshPro), 한 줄 설명("전원을 복구하고 탈출하라"), `START` 버튼
3. **결과 패널**: 문 바깥이나 방 중앙에 같은 방식으로 만든다. 클리어 시간 텍스트, 사용한 힌트 수, `RESTART` 버튼.
4. `_Project/Scripts/UI/GameUI.cs`
```csharp
using TMPro;
using UnityEngine;

// 게임 상태에 따라 패널을 전환하고 결과를 표시한다.
public class GameUI : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private GameObject _startPanel;
    [SerializeField] private GameObject _resultPanel;
    [SerializeField] private TMP_Text _resultTimeText;
    [SerializeField] private TMP_Text _resultHintText;

    private void Awake()
    {
        _startPanel.SetActive(true);
        _resultPanel.SetActive(false);
    }

    private void OnEnable()
    {
        _gameManager.StateChanged += HandleStateChanged;
    }

    private void OnDisable()
    {
        _gameManager.StateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(GameManager.GameState state)
    {
        _startPanel.SetActive(state == GameManager.GameState.Ready);
        _resultPanel.SetActive(state == GameManager.GameState.Cleared);

        if (state == GameManager.GameState.Cleared)
            ShowResult();
    }

    private void ShowResult()
    {
        int totalSeconds = Mathf.FloorToInt(_gameManager.ElapsedTime);
        _resultTimeText.text = $"클리어 시간  {totalSeconds / 60:00}:{totalSeconds % 60:00}";
        _resultHintText.text = $"사용한 힌트  {_gameManager.UsedHintCount}회";
    }
}
```
5. `START` 버튼 `OnClick` → `GameManager.StartGame`, `RESTART` 버튼 `OnClick` → `GameManager.Restart`
6. 한글 폰트: TextMeshPro 기본 폰트는 한글이 안 나온다. `Window > TextMeshPro > Font Asset Creator`로 한글 폰트 에셋을 만들거나, **UI 문구를 영어로** 쓴다. 시간이 없으면 영어를 추천한다.

**확인:**
- Play → 시작 패널이 보이고, 레이로 START를 누르면 패널이 사라진다.
- 시작 전에는 퍼즐이 반응하지 않는다. (시작 전에 열쇠를 꽂아도 서랍은 잠긴 채로 있고, START를 누르면 그때 풀린다)
- 문을 열고 2초 뒤 결과 패널에 시간이 표시된다. RESTART를 누르면 처음 상태로 돌아간다.

> 팁: 시작 전 조작 문제를 깔끔하게 피하려면, **시작 패널을 방 밖 작은 공간(대기실)에 두고 START를 누르면 방 안으로 텔레포트**시키는 방법이 가장 간단하다. (`XR Origin`의 위치를 방 안 시작 지점으로 옮긴다)

### 4-4. 피드백: 사운드와 햅틱 ⏱ 1시간 15분
**목표:** 모든 상호작용에 소리와 진동 코드가 들어간다. (호버 외곽선은 3-4에서 만들었다)

> 진동은 시뮬레이터로 느낄 수 없다. 오늘은 계획서 10.1 표의 값으로 넣어 두고, 세기와 길이는 5-2에서 기기로 조정한다.

**방법:**
1. **사운드 구하기:** freesound.org, Kenney Audio, Unity Asset Store 무료 팩에서 아래를 구한다. 라이선스를 적어 둔다.
   - 잡기, 충돌(나무/금속), 딸깍(소켓), 틱(다이얼), 덜컹(잠긴 서랍), 철컥(레버), 치직(전원 없음), 해결 징글, 문 열림, 배경음(웅웅거리는 기계음)
2. **3D 사운드 설정:** `AudioSource`의 `Spatial Blend` = 1, `Max Distance` = 10
3. **햅틱 공용 함수** `_Project/Scripts/Feedback/HapticUtil.cs`
```csharp
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// 인터랙터(손)에 진동을 보낸다.
public static class HapticUtil
{
    public static void Send(IXRInteractor interactor, float amplitude, float duration)
    {
        if (interactor == null)
            return;

        HapticImpulsePlayer player = interactor.transform.GetComponentInParent<HapticImpulsePlayer>();
        if (player != null)
            player.SendHapticImpulse(amplitude, duration);
    }
}
```
> XRI 버전에 따라 컨트롤러에 `Haptic Impulse Player`가 없을 수 있다. 그 경우 컨트롤러 오브젝트에 직접 추가하거나, 인터랙터에 붙은 **`Simple Haptic Feedback`** 컴포넌트(잡기/호버 시 진동을 인스펙터에서 설정)를 먼저 활용한다. 잡기·놓기 진동은 `Simple Haptic Feedback`만으로 충분하다.

4. **상호작용 피드백 컴포넌트** `_Project/Scripts/Feedback/GrabFeedback.cs` — 잡을 때 소리와 진동
```csharp
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRBaseInteractable), typeof(AudioSource))]
public class GrabFeedback : MonoBehaviour
{
    [SerializeField] private AudioClip _grabClip;
    [SerializeField] private float _hapticAmplitude = 0.2f;
    [SerializeField] private float _hapticDuration = 0.05f;

    private XRBaseInteractable _interactable;
    private AudioSource _audio;

    private void Awake()
    {
        _interactable = GetComponent<XRBaseInteractable>();
        _audio = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        _interactable.selectEntered.AddListener(HandleGrab);
    }

    private void OnDisable()
    {
        _interactable.selectEntered.RemoveListener(HandleGrab);
    }

    private void HandleGrab(SelectEnterEventArgs args)
    {
        if (_grabClip != null)
            _audio.PlayOneShot(_grabClip);
        HapticUtil.Send(args.interactorObject, _hapticAmplitude, _hapticDuration);
    }
}
```
5. **충돌음** `_Project/Scripts/Feedback/CollisionSound.cs`
```csharp
using UnityEngine;

// 부딪힌 세기에 비례한 볼륨으로 충돌음을 낸다.
[RequireComponent(typeof(AudioSource))]
public class CollisionSound : MonoBehaviour
{
    [SerializeField] private AudioClip[] _clips;
    [SerializeField] private float _minSpeed = 0.3f;
    [SerializeField] private float _maxSpeed = 4f;
    [SerializeField] private float _cooldown = 0.1f;

    private AudioSource _audio;
    private float _lastPlayTime;

    private void Awake()
    {
        _audio = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        float speed = collision.relativeVelocity.magnitude;
        if (speed < _minSpeed || Time.time - _lastPlayTime < _cooldown || _clips.Length == 0)
            return;

        _lastPlayTime = Time.time;
        float volume = Mathf.InverseLerp(_minSpeed, _maxSpeed, speed);
        _audio.PlayOneShot(_clips[Random.Range(0, _clips.Length)], volume);
    }
}
```
6. **다이얼 틱, 레버 철컥 등:** `Dial.ValueChanged`, `Lever.Toggled`, `Drawer._onLockedPull`에 소리를 연결한다.
   - C# 이벤트(`event Action`)는 인스펙터에서 연결할 수 없으므로, 소리 재생용 작은 스크립트를 만들어 구독하거나, 각 컴포넌트에 `[SerializeField] AudioClip`을 추가해서 직접 재생한다. **시간이 없으면 후자가 빠르다.**
   - 다이얼 틱에 진동도 넣으려면 `Dial`에서 잡고 있는 인터랙터를 기억해 두었다가 `HapticUtil.Send(interactor, 0.1f, 0.02f)`를 호출한다.
7. **퍼즐 해결 연출:** 각 퍼즐의 `On Solved Effects`에 해결 징글 `AudioSource.Play`를 연결한다.

**확인:** 시뮬레이터에서 모든 상호작용에 소리가 난다. 진동은 5-2에서 기기로 확인한다.

### 4-5. 화이트박스를 실제 에셋으로 교체 ⏱ 1시간 30분
**목표:** 큐브 방이 연구실처럼 보인다.

**방법:**
1. 에셋을 `Assets/ThirdParty/`에 임포트한다.
2. **교체 방식:** 기존 큐브 오브젝트의 `Mesh Renderer`만 끄고, 그 자식으로 실제 모델을 넣는다. 콜라이더와 스크립트는 그대로 두므로 **동작이 깨지지 않는다.**
3. 모델 크기가 맞지 않으면 모델 쪽 Scale만 조정한다.
4. 순서: 큰 것부터 (벽/바닥 텍스처 → 가구 → 퍼즐 장치 → 소품)
5. 소품(열쇠, 퓨즈, 톱니바퀴)은 **눈에 잘 띄는 색**으로 유지한다. 퍼즐 아이템이 배경에 묻히면 안 된다.
6. 조명 베이크
   - 고정된 가구와 벽: `Static` 체크
   - `Window > Rendering > Lighting` → `Generate Lighting`
   - 퍼즐 장치 근처에 `Light Probe Group`을 대략 배치 (움직이는 소품이 조명을 받도록)
   - 베이크가 오래 걸리면 `Lightmap Resolution`을 낮춘다 (10~20).

**확인:** 모든 퍼즐을 F9 없이 다시 한 번 플레이해서 동작이 깨지지 않았는지 확인한다.

### 4-6. (선택) 힌트 시스템 ⏱ 45분
시간이 남으면 넣는다. 힌트 문구와 노출 시간은 각 퍼즐의 `PuzzleData`에서 가져온다.
```csharp
using TMPro;
using UnityEngine;

// 현재 퍼즐에서 일정 시간 진행이 없으면 힌트를 보여줄 수 있게 한다.
public class HintSystem : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private PuzzleSequence _sequence;
    [SerializeField] private TMP_Text _hintText;
    [SerializeField] private GameObject _hintButtonGlow;   // 힌트 가능 표시

    private float _stepStartTime;
    private int _hintIndex;

    private void OnEnable()
    {
        _sequence.StepSolved += HandleStepSolved;
    }

    private void OnDisable()
    {
        _sequence.StepSolved -= HandleStepSolved;
    }

    private void Start()
    {
        ResetHint();
    }

    private void Update()
    {
        PuzzleStep step = _sequence.CurrentStep;
        bool canHint = _gameManager.State == GameManager.GameState.Playing
            && step != null
            && Time.time - _stepStartTime >= step.Data.HintDelay;
        _hintButtonGlow.SetActive(canHint);
    }

    // 힌트 버튼에서 호출
    public void ShowNextHint()
    {
        PuzzleStep step = _sequence.CurrentStep;
        if (step == null || step.Data.Hints.Length == 0)
            return;

        string[] hints = step.Data.Hints;
        _hintText.text = hints[Mathf.Min(_hintIndex, hints.Length - 1)];
        _hintIndex++;
        _gameManager.UsedHintCount++;
    }

    private void HandleStepSolved(PuzzleStep step)
    {
        ResetHint();
    }

    private void ResetHint()
    {
        _stepStartTime = Time.time;
        _hintIndex = 0;
        _hintText.text = string.Empty;
    }
}
```
- 힌트 패널은 방 벽에 붙은 "모니터" 형태로 만들면 세계관에도 맞고 구현도 쉽다.
- 주의: `_stepStartTime`을 게임 시작 시점에도 리셋하려면 `GameManager.StateChanged`를 구독해서 `Playing`일 때 `ResetHint()`를 호출한다.

### 4-7. 하루 마무리 ⏱ 30분
1. 시뮬레이터로 **F9 없이** 처음부터 끝까지 한 번 플레이한다.
2. 커밋은 작업 항목마다 나눠 둔다. (예: `[Feat] 퓨즈 퍼즐 추가`) `main-develop`을 Push하고 `main`으로 PR을 올린다.

**4일차 완료 체크 (= 시뮬레이터 기준 MVP 완성)**
- [ ] 퍼즐 ③ 전원 복구 (조명 전환)
- [ ] 퍼즐 ⑤ 톱니바퀴, 크랭크, 탈출 문
- [ ] 시작 패널 → 플레이 → 결과 패널 → 재시작
- [ ] 사운드, 햅틱 코드
- [ ] 실제 에셋 적용, 조명 베이크

---

## 5일차 12/14 (월) [기기 O] — 기기 검증, 폴리싱, 최종 빌드

> **오늘의 목표:** 기기에서 처음부터 끝까지 문제없이 플레이되는 최종 빌드를 만든다. **새 기능은 넣지 않는다.**
> 오전은 기기 검증과 외부 테스트, 오후는 폴리싱과 빌드. 오후 3시 이후에는 코드를 고치지 않고 빌드만 작업한다.

### 5-1. 기기로 전체 플레이 ⏱ 30분
**목표:** 주말에 시뮬레이터로만 만든 부분이 기기에서도 동작하는지 확인한다.

**방법:**
1. `Use XR Interaction Simulator in scenes`를 끄고 Quest Link로 Play한다.
2. **F9 없이** 처음부터 끝까지 플레이하며, 시뮬레이터에서는 보이지 않던 문제를 메모한다.
   - UV 손전등 비추는 각도, 금고 다이얼 4개 조작감, 레이로 UI 버튼 누르기, 손이 닿는 높이
3. 메모는 5-3의 수정 목록에 합친다.

**확인:** 진행을 막는 문제가 있으면 5-3(외부 테스트) 전에 먼저 고친다.

### 5-2. 햅틱 조정 ⏱ 30분
**목표:** 4-4에서 넣어 둔 진동의 세기와 길이를 실제 손으로 맞춘다.

**방법:**
1. 계획서 10.1 표의 상황을 하나씩 조작해 보며 세기(0~1)와 길이(초)를 조정한다.
2. 기준: 다이얼 틱처럼 자주 울리는 진동은 약하고 짧게, 퍼즐 해결은 확실하게.
3. 컨트롤러 기본 잡기 진동(`Simple Haptic Feedback`)과 겹쳐서 너무 강하지 않은지도 본다.

**확인:** 눈을 감고 조작해도 소리와 진동만으로 "잡았다/끼웠다/돌아갔다/잠겨 있다"를 구분할 수 있다.

### 5-3. 외부 테스트 ⏱ 30분
**방법:**
1. 처음 해보는 사람 1~2명에게 헤드셋을 씌운다.
2. **아무 설명도 하지 않는다.** 조작법만 짧게 알려준다 ("그립으로 잡고, 트리거로 사용, 스틱으로 이동").
3. 옆에서 관찰하며 메모한다.

| 기록할 것 | 메모 |
|-----------|------|
| 첫 행동까지 걸린 시간 | |
| 가장 오래 멈춘 퍼즐과 이유 | |
| 의도하지 않은 방법으로 푼 것 | |
| 버그 (물건 사라짐, 끼임 등) | |
| 멀미, 불편함 | |
| 전체 클리어 시간 | |

4. 테스트 후 **수정 목록**을 우선순위(치명적 버그 → 진행 막힘 → 불편함 → 꾸밈) 순서로 정리한다. 5-1에서 메모한 문제와 합쳐 5-4에서 처리한다.

### 5-4. 외부 테스트 수정 목록 처리 ⏱ 2시간
**방법:**
1. 5-3에서 만든 목록을 위에서부터 처리한다.
2. 자주 나오는 문제와 빠른 해결법

| 문제 | 빠른 해결 |
|------|-----------|
| 열쇠를 못 찾음 | 열쇠를 책 밑에서 조금 더 삐져나오게 + 금속 반짝임 머티리얼 |
| UV 숫자 순서를 모름 | 점 개수를 더 크게, 또는 숫자 위에 1~4 작은 번호 |
| 레버를 내려야 하는지 모름 | 퓨즈를 꽂으면 레버 옆 표시등이 깜빡이게 |
| 크랭크 돌리는 게 어색함 | 필요 각도를 1080° → 720°로 줄이기, 손잡이를 더 크게 |
| 다이얼이 너무 예민함 | Twist ↔ Orbit 교체, 또는 회전량에 0.7 같은 배율 곱하기 |
| 물건이 가구 뒤로 빠짐 | 보이지 않는 콜라이더로 틈 막기 |
| 서랍이 덜컥거림 | 서랍 안 물건 콜라이더가 서랍 벽과 겹치는지 확인 |

3. 수정할 때마다 **해당 퍼즐을 다시 플레이해서** 다른 곳이 깨지지 않았는지 확인한다.

### 5-5. 폴리싱 ⏱ 1시간 30분
우선순위대로, 시간이 되는 데까지만 한다.
1. **전원 복구 연출 강화:** 조명이 한 번에 켜지지 않고, 0.3초 간격으로 하나씩 켜지게 (코루틴). 켜질 때 "철컥" 소리.
2. **퍼즐 해결 시 양손 진동:** 해결 징글과 함께 짧은 진동.
3. **문 열림 연출:** 문 너머 빛 + 바람 소리 + 배경음이 밝은 음악으로 전환.
4. **배경음:** 정전 상태는 낮은 기계음, 전원 복구 후 형광등 웅웅거림.
5. **먼지 파티클:** 손전등 빛 안에 떠다니는 먼지 (Particle System, 적은 개수).
6. (선택) UV 셰이더 방식 교체 — 시간이 2시간 이상 남을 때만.

### 5-6. 성능 점검 ⏱ 1시간
**목표:** 실제 기기에서 목표(Quest 3S 72fps 이상, 드로우콜 100 이하)를 유지한다.

**방법:**
1. **URP 설정** (`Project Settings > Quality`에서 사용 중인 URP Asset 선택)
   - `HDR`: 끄기
   - `Anti Aliasing (MSAA)`: 4x
   - `Post Processing`: 최소화 (필요 없으면 끄기)
   - `Main Light Shadows`: 꺼도 됨 (베이크 사용), `Additional Lights Shadows`: 손전등만 쓰거나 끄기
2. **XR 설정:** `XR Plug-in Management > OpenXR > Render Mode`가 **Single Pass Instanced**인지 확인한다. (1-2에서 설정)
3. **드로우콜 확인:** Game 뷰 `Stats` 버튼 → `Batches`가 100 이하인지 확인
   - 많으면: 가구 `Static` 체크(정적 배칭), 같은 머티리얼 공유, 작은 장식 소품 줄이기
4. **실제 기기 측정**
   - 빌드 설정에서 `Development Build` + `Autoconnect Profiler`를 켜고 Windows 빌드 → Quest Link 연결 상태에서 실행
   - `Window > Analysis > Profiler`에서 CPU/GPU 시간 확인 (72fps = 프레임당 13.9ms 이하)
   - 또는 Meta Horizon Link의 **Oculus Debug Tool**에서 성능 HUD를 켜서 헤드셋 안에서 FPS 확인
5. 측정한 수치(FPS, 드로우콜)를 README용으로 메모한다.
6. 프레임이 부족할 때 손댈 순서: 실시간 그림자 끄기 → 실시간 조명 수 줄이기 → 텍스처 크기 줄이기(1024) → 파티클 줄이기 → 렌더 스케일 0.9

**확인:** 가장 무거운 장면(전원 복구 후, 모든 조명이 켜진 상태)에서 목표 프레임 유지.

### 5-7. 최종 빌드 ⏱ 30분
1. `Development Build` **끄기**
2. `Player Settings`: `Company Name`, `Product Name`, `Version` = 1.0.0, 아이콘 설정
3. Windows 빌드 → Quest Link 연결 상태에서 실행 → **처음부터 끝까지 한 번 더 플레이** (마지막 확인)
4. 빌드 폴더를 zip으로 묶어 따로 보관한다.

### 5-8. 최종 정리 ⏱ 30분
1. 사용하지 않는 테스트 오브젝트, 에셋 정리 (단, 무리하게 지우다 참조가 깨지지 않게 주의)
2. `Debug.Log` 정리
3. 커밋 → `main-develop` Push → PR(`main-develop` → `main`) 병합 → `main`에 태그 `v1.0` → Push
4. (선택) GitHub Releases에 빌드 파일 첨부

**5일차 완료 체크**
- [ ] 기기로 전체 플레이, 햅틱 조정
- [ ] 외부 테스트 수정 사항 반영
- [ ] 폴리싱 (최소: 전원 복구 연출, 해결 진동)
- [ ] 목표 프레임 유지, 수치 기록
- [ ] 최종 빌드, 처음부터 끝까지 클리어 확인
- [ ] 태그, Push

---

## 12/15 (화) — 포트폴리오 문서 작성 (구현 기간 제외)

> 코드는 고치지 않는다. 1~5일차에 남긴 트러블슈팅 메모와 5-6의 성능 수치를 정리한다.

### P-1. README 작성 ⏱ 1시간
**방법:** 저장소 최상위 `README.md`를 아래 틀로 작성한다.

```markdown
# Escape Lab (가제)
> 정전된 연구실의 물건을 직접 집고, 돌리고, 끼워 맞춰 탈출하는 VR 물리 퍼즐 게임

| 항목 | 내용 |
|------|------|
| 개발 기간 | 5일 (2026-12-10 ~ 12-14) |
| 인원 | 1인 |
| 엔진 | Unity 6000.3.9f1, URP, OpenXR, XR Interaction Toolkit 3.x |
| 플랫폼 | Meta Quest 3S (PC VR, Quest Link) |

## 핵심 기능
- 축 투영 기반 서랍·레버·다이얼 상호작용
- ID 기반 소켓 필터링
- UV 손전등으로 숨겨진 단서 찾기
- 퍼즐 체인과 전원 복구 연출

## 기술 포인트
### 1. 이벤트 기반 퍼즐 구조
(구조도 이미지 또는 텍스트 다이어그램)
상호작용 컴포넌트 → PuzzleStep → PuzzleSequence → GameManager
새 퍼즐 추가 = PuzzleStep 상속 + Sequence에 등록. 기존 코드 수정 없음.
퍼즐 이름·힌트 문구·힌트 노출 시간은 PuzzleData(ScriptableObject)로 분리.

### 2. 물리 조인트 대신 축 투영으로 구현한 상호작용
- 이유: ConfigurableJoint/HingeJoint는 VR 손 입력과 만나면 떨림, 튐이 발생
- 방법: 손 위치를 축/평면에 투영 → 범위 제한 → 직접 적용
- 핵심 코드 링크

### 3. 물리 안정화
- Fixed Timestep을 Quest Link 주사율에 맞춤
- 작은 소품 Continuous Dynamic 충돌 + 리스폰 존

### 4. 최적화
- 베이크 조명, Single Pass Instanced, 드로우콜 N개, 평균 N fps

## 트러블슈팅
### 서랍 안 손전등이 서랍을 뚫고 떨어지는 문제
- 원인: ...
- 해결: 보상 아이템을 퍼즐 해결 전까지 Kinematic으로 고정

(2~3개 더)

## 스크립트 구조
(_Project/Scripts 폴더 설명)

## 개선하고 싶은 점
- 물리 손, 핸드 트래킹, 퍼즐 추가

## Credits
- 3D 에셋: (이름, 링크, 라이선스)
- 사운드: (이름, 링크, 라이선스)
```

**트러블슈팅 소재는 지금까지 작업하며 겪은 문제 중에서 고른다.** 1~5일차에 겪은 문제를 그때그때 메모해 두면 이 단계가 빨라진다.

작성이 끝나면 `main-develop`에 커밋하고 Push한 뒤 `main`으로 PR을 올린다. (`v1.0` 태그는 5-8에서 빌드 기준으로 이미 붙였다)

**12/15 완료 체크**
- [ ] README (기술 포인트, 트러블슈팅, 성능 수치, Credits)
- [ ] 커밋, Push

---

## 부록 A. 최종 씬 계층 구조 예시
```
Main
 ├─ --- SYSTEM ---
 ├─ XR Interaction Manager
 ├─ EventSystem (XR UI Input Module)
 ├─ GameManager
 ├─ PuzzleSequence (+ PuzzleDebugger, 에디터 전용)
 ├─ HintSystem (선택)
 ├─ XR Origin (XR Rig)
 │
 ├─ --- PUZZLES ---
 ├─ Puzzle_01_Drawer
 ├─ Puzzle_02_Safe
 ├─ Puzzle_03_Power
 ├─ Puzzle_05_Escape
 │
 ├─ --- ROOM ---
 ├─ Floor, Walls, Ceiling
 ├─ Desk, Cabinet(Drawer, KeyHole), Safe(Dials, SafeDoorHinge)
 ├─ UVWall (UVRevealTarget x4)
 ├─ FuseBox (FuseSlot, Lever), Hatch
 ├─ ExitDoorHinge, DoorMechanism (GearSlot, Crank)
 │
 ├─ --- PROPS ---
 ├─ Book, Key, Cup, Pen, Box, UVFlashlight, Fuse, Gear
 │
 ├─ --- LIGHTING ---
 ├─ Lights_Emergency, Lights_Main, Light Probe Group
 │
 ├─ --- UI ---
 ├─ StartPanel, ResultPanel, HintMonitor
 │
 └─ RespawnZone_Bottom
```
> `--- SYSTEM ---` 같은 빈 오브젝트는 계층 구분용이다. XR Interaction Simulator는 씬에 두지 않고, 기기 없이 테스트할 때만 `Project Settings`에서 켠다. 빌드 전에는 꺼 둔다.

## 부록 B. 작성할 스크립트 목록
| 일차 | 작업 | 스크립트 | 폴더 | 역할 |
|------|------|----------|------|------|
| 1 | 1-8 | `ItemRespawn` | Interaction | 시작 위치 기억, 되돌리기 |
| 1 | 1-8 | `RespawnZone` | Interaction | 떨어진 물건 감지 |
| 1 | 1-9 | `KeyItem` | Interaction | 아이템 ID |
| 1 | 1-9 | `KeySocket` | Interaction | ID 필터 소켓 |
| 2 | 2-1 | `Drawer` | Interaction | 직선 이동 서랍 |
| 2 | 2-2 | `Dial` | Interaction | 회전 다이얼/크랭크 |
| 2 | 2-3 | `Lever` | Interaction | On/Off 레버 |
| 2 | 2-6 | `PuzzleData` | Puzzle | 퍼즐 이름, 힌트, 힌트 노출 시간 (ScriptableObject) |
| 2 | 2-6 | `PuzzleStep` | Puzzle | 퍼즐 부모 클래스 |
| 2 | 2-6 | `PuzzleSequence` | Puzzle | 퍼즐 순서 관리 |
| 2 | 2-7 | `GameManager` | Core | 게임 상태, 타이머 |
| 2 | 2-8 | `SocketSwap` | Interaction | 끼우면 고정 모형으로 교체 |
| 2 | 2-8 | `SimpleMover` | Interaction | 문/해치 열기 연출 |
| 2 | 2-8 | `RewardItem` | Interaction | 보상 아이템 잠금/해제 |
| 2 | 2-9 | `DrawerKeyPuzzle` | Puzzle | 퍼즐 ① |
| 3 | 3-1 | `UVRevealTarget` | Interaction | UV 단서 |
| 3 | 3-1 | `UVFlashlight` | Interaction | UV 손전등 |
| 3 | 3-2 | `SafeDialPuzzle` | Puzzle | 퍼즐 ② |
| 3 | 3-3 | `PuzzleDebugger` | Puzzle | 현재 퍼즐 강제 해결 (에디터 전용) |
| 3 | 3-4 | `HoverHighlight` | Feedback | 호버 외곽선 |
| 4 | 4-1 | `ObjectSwitcher` | Core | 조명 묶음 전환 |
| 4 | 4-1 | `FusePowerPuzzle` | Puzzle | 퍼즐 ③ |
| 4 | 4-2 | `EscapeDoorPuzzle` | Puzzle | 퍼즐 ⑤ |
| 4 | 4-3 | `GameUI` | UI | 패널 전환, 결과 |
| 4 | 4-4 | `HapticUtil` | Feedback | 진동 |
| 4 | 4-4 | `GrabFeedback` | Feedback | 잡기 소리/진동 |
| 4 | 4-4 | `CollisionSound` | Feedback | 충돌음 |
| 4 | 4-6 | `HintSystem` (선택) | UI | 힌트 |

## 부록 C. 막혔을 때 빠른 점검표
| 증상 | 먼저 확인할 것 |
|------|----------------|
| 물건이 안 잡힘 | `XR Grab Interactable`이 있는지, 콜라이더가 있는지, `Interaction Layer Mask`가 손과 맞는지 |
| 소켓에 안 끼워짐 | 소켓 콜라이더 `Is Trigger`, `Accepted Key Id` 철자, 물건에 `KeyItem`이 있는지 |
| 서랍/레버가 엉뚱한 방향으로 움직임 | 부모(Cabinet)의 Z축, 레버의 X축 방향 |
| 다이얼이 반대로 돎 | 다이얼 오브젝트 Y축 180° 회전 |
| 퍼즐이 안 풀림 | `PuzzleSequence > Steps` 순서, 이전 퍼즐이 풀렸는지, `IsActive` |
| UI 버튼이 안 눌림 | `XR UI Input Module`, `Tracked Device Graphic Raycaster`, Canvas가 World Space인지 |
| 한글이 □로 나옴 | TextMeshPro 한글 폰트 에셋 필요 → 영어로 대체 |
| 기기에서만 입력이 안 됨 | OpenXR `Interaction Profiles`에 컨트롤러 프로필 추가 여부 |
| 잡은 물건이 떨림 | `Fixed Timestep`, `Interpolate`, Movement Type |
| 헤드셋에 화면이 안 나옴 | Link 연결 상태, Meta Horizon Link가 OpenXR 활성 런타임인지 |
| 기기로 테스트하는데 시뮬레이터가 켜짐 | `Use XR Interaction Simulator in scenes` 꺼짐 여부 |
