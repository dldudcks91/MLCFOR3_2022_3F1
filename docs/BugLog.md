# MLCfor3 — 버그 로그

> 버그 수정 이력. 재발 방지 및 유사 증상 대응을 위해 기록.
> 새 버그 수정 완료 시 이 문서에 추가 후 커밋.

---

## 기록 형식

```
## [BUG-XXX] 제목 (발생 환경)

- **발생일**: YYYY-MM
- **발견 환경**: 에디터 / Android Dev Build / Android Release
- **증상**: 어떤 증상이 나타났는가 (에러 메시지, 로그, 현상)
- **원인**: 왜 이 버그가 발생했는가 (핵심 원인)
- **수정 위치**: 파일명:함수명 (라인 번호 있으면 포함)
- **해결 방법**: 무엇을 어떻게 바꿨는가
- **교훈**: 앞으로 이 버그가 재발하지 않으려면 무엇을 주의해야 하는가
```

---

## [BUG-001] GameManager.SkillSet() NullReferenceException (Android IL2CPP)

- **발생일**: 2026-03
- **발견 환경**: Android Development Build (에디터에서는 정상)
- **증상**:
  ```
  NullReferenceException: Object reference not set to an instance of an object
  at GameManager.SkillSet()
  ```
  게임 시작 직후 크래시. 에디터 Play Mode에서는 재현 불가.
- **원인**:
  IL2CPP 빌드에서 Script Execution Order가 에디터와 다름.
  `GameManager.Start()`가 `AI_Player.Start()`보다 먼저 실행되어,
  `SkillSet()` 호출 시점에 `_PlayerAI._HudUIObj`가 아직 `null` 상태.
  에디터(Mono)에서는 실행 순서가 달라 문제 없이 통과.
- **수정 위치**: `Assets/Scripts/GameManager.cs` — `SkillSet()` 함수
- **해결 방법**:
  `_PlayerAI._HudUIObj` null 가드 추가.
  ```csharp
  // 수정 전
  _OriOil.SetActive(false);
  _BlkOil.SetActive(true);

  // 수정 후
  if (_PlayerAI._HudUIObj != null)
  {
      _OriOil.SetActive(false);
      _BlkOil.SetActive(true);
  }
  ```
- **교훈**:
  - IL2CPP 빌드에서 `Start()` 실행 순서는 에디터와 **다를 수 있다**
  - 다른 MonoBehaviour의 `Start()`에서 초기화되는 필드를 참조할 때는 반드시 null 가드
  - 에디터에서만 테스트하고 빌드 테스트를 생략하면 이 종류의 버그를 놓침
  - 근본 해결: Project Settings > Script Execution Order에서 `AI_Player`를 `-100`으로 설정하면 항상 먼저 실행됨 (선택적 적용)

---

## [BUG-002] GameManager.InitStageInfo() NullReferenceException (Android IL2CPP)

- **발생일**: 2026-03
- **발견 환경**: Android Development Build (에디터에서는 정상)
- **증상**:
  ```
  NullReferenceException: Object reference not set to an instance of an object
  at GameManager.InitStageInfo()
  ```
  스테이지 진입 시 크래시. BUG-001과 동일한 환경에서 발생.
- **원인**:
  BUG-001과 동일한 Script Execution Order 문제.
  `InitStageInfo()`에서 `_playerskillUI`를 참조하는 시점에
  `AI_Player.Start()`가 아직 실행되지 않아 `_playerskillUI`가 `null`.
- **수정 위치**: `Assets/Scripts/GameManager.cs` — `InitStageInfo()` 및 `AddPlayerHud()`
- **해결 방법**:
  1. `InitStageInfo()`에 null 가드 추가:
     ```csharp
     if (_playerskillUI != null)
         _playerskillUI.InitSkillUI();
     ```
  2. `AddPlayerHud()`에 지연 초기화 호출 추가:
     ```csharp
     public void AddPlayerHud(AI_Player player)
     {
         _PlayerAI = player;
         // AI_Player.Start() 완료 후 호출되므로 여기서 안전하게 초기화
         if (_playerskillUI != null)
             _playerskillUI.InitSkillUI();
     }
     ```
- **교훈**:
  - BUG-001과 같은 패턴 — IL2CPP Start() 순서 의존성
  - `InitStageInfo()`처럼 게임 시작 시 한 번만 호출되는 함수에서도
    다른 오브젝트 참조 전 null 체크 필수
  - 유사 증상(에디터 정상 + Android 크래시)이면 **Script Execution Order 문제를 먼저 의심**

---

## [BUG-003] AI_Ads 차량 충돌 시 게임 무한 정지 (광고 SDK 미연결)

- **발생일**: 2026-03
- **발견 환경**: 에디터 / Android (광고 SDK 미연결 상태)
- **증상**:
  광고 차량(`CarType.ADS`)과 충돌 시 게임이 멈추고 재개되지 않음.
  `_IsGamePlaying = false`, `_IsGameStop = true`로 설정된 후 복구 콜백이 없어 영구 정지.
- **원인**:
  `AI_Ads.cs:ShowADs()`에서 게임을 일시 정지 후 광고 SDK(`ADsManager.instance.ShowADsCarCrushAds()`)의
  완료 콜백으로 게임을 재개하는 구조인데, 광고 SDK가 미연결 상태라 완료 콜백이 호출되지 않음.
  `ResetADsPostEvent()`는 버튼 입력 초기화만 하고 게임 상태(`_IsGamePlaying`)는 복구하지 않음.
- **수정 위치**: `Assets/Scripts/AI/AI_Ads.cs` — `ShowADs()` 함수
- **해결 방법**:
  광고 SDK 연결 전까지 `ShowADs()` 최상단에 `return;` 추가.
  충돌 효과(시간 감소, ACCIDENT 상태, 카메라 쉐이크)는 `OnCollisionEnter`에서 이미 처리되므로 게임 진행에 영향 없음.
  ```csharp
  void ShowADs()
  {
      // TODO: 광고 SDK 연결 후 아래 주석 해제
      return;
      // 이하 광고 SDK 호출 코드...
  }
  ```
- **교훈**:
  - 외부 SDK(광고, 결제 등) 콜백에 게임 재개를 의존하는 구조는 SDK 미연결 시 영구 정지 위험
  - SDK 연결 전 임시 처리(`return;`)를 명시적으로 남겨두고 TODO 주석으로 표기
  - `_IsGamePlaying = false`로 게임을 멈출 때는 항상 **복구 경로(콜백/타임아웃)** 가 보장되어야 함

---

<!-- 새 버그는 위 형식대로 BUG-003, BUG-004... 순으로 추가 -->
