# MLCfor3 — CLAUDE.md

> Unity 하이퍼캐주얼 자동차 러너 게임. 2인 팀 (아트 1, 개발 1).

---

## 1. 프로젝트 개요

| 항목 | 내용 |
|------|------|
| 장르 | 하이퍼캐주얼 자동차 러너 |
| 플랫폼 | Android / iOS |
| 엔진 | Unity 2022.3.x (LTS) |
| 언어 | C# |
| UI | NGUI (레거시 프레임워크) |
| 네트워크 | Photon Unity Networking (PUN) — P2P 릴레이 |
| 저장 | EncryptedPlayerPrefs → `"USER_DATA_ENCRYPTED"` 키 |

### 씬 진행 순서
```
Logo → Init → Launcher → Main → StageScene → Loading → InGame → NextStageScene
```

---

## 2. 핵심 아키텍처

### 싱글톤 패턴 (MonoSingleton)
모든 매니저는 `MonoSingleton<T>`를 상속. `.instance` 접근 시 씬에 없으면 자동으로 `"Temp Instance of T"` GameObject를 생성함. **Hierarchy에 보이지 않아도 정상 동작**한다.

```csharp
// 매니저 접근 예시
GameInfoManager.instance._mCurStage
UserDataManager.instance._UserInfo._LastStage
```

### 데이터 흐름
```
Excel/System.xlsm  →  Assets/Resources/GameDataText/*.txt
                              ↓
                    TableDataLoder.cs (파싱)
                              ↓
                    GameDataManager.cs (캐싱)
                              ↓
                    각 게임 시스템
```

데이터 파일 포맷: 탭(\t) 구분 텍스트, 첫 행 = 컬럼 헤더.

### 세이브 데이터 구조
- `UserInfo._LStageInfo` — `List<StageInfo>` (각 스테이지 클리어 여부, 점수, 별)
- `UserInfo._LastStage` — 마지막 클리어 스테이지 번호
- `LocalDatabase.cs`에서 암호화 저장/로드

---

## 3. 핵심 파일 경로

### 매니저 (Assets/Scripts/)
```
GameManager.cs          → 게임 상태 총괄, GameOverType, 스테이지 번호 관리
GameInfoManager.cs      → 현재 플레이 세션 정보 (_mCurStage 등)
GameDataManager.cs      → txt 데이터 파싱 및 캐싱
UserDataManager.cs      → 세이브 데이터 (UserInfo, StageInfo)
LocalDatabase.cs        → EncryptedPlayerPrefs 저장/로드
SoundManager.cs         → BGM/SFX
MapManager.cs           → 맵 블록 생성/재활용
ItemManager.cs          → 인게임 아이템 스폰
EnemyCarController.cs   → 적 차량 생성
MonoSingleton.cs        → 싱글톤 기반 클래스
Common.cs               → 공통 enum / 상수
```

### 인게임 핵심
```
Assets/Scripts/AI/AI_Enemy.cs                  → 적 차량 AI
Assets/Scripts/AI/AI_Item.cs                   → 아이템 차량
Assets/Scripts/PoolSystem/MapPoolManager.cs    → 맵 블록 풀 (34KB)
Assets/Scripts/Obstacle/Obstacle.cs            → 장애물 로직
Assets/Scripts/UI/StateUI/CameraMoving.cs      → 스테이지 선택 화면 카메라+터치
```

### UI
```
Assets/Scripts/Main/MainMenu.cs    → 메인 메뉴 (67KB, 대형 클래스)
Assets/Scripts/Main/ShopPopup.cs   → 상점
Assets/Scripts/Main/OptionPage.cs  → 설정
Assets/Scripts/UI/StateUI/StageBtn.cs → 스테이지 버튼
```

### 네트워크
```
Assets/Scripts/PhotonNetwork/PhotonProtocol.cs → RPC/이벤트 정의
Assets/Scripts/PhotonNetwork/Launcher.cs       → 서버 연결, 방 입장
```

### 게임 데이터 (Assets/Resources/GameDataText/)
```
stage.txt           → 100개 스테이지 정의 (핵심)
cartype.txt         → 12종 차량 타입
carpassive.txt      → 적 차량 패시브 행동 확률
skilldata.txt       → 스킬 6종 × 11레벨
obstacle.txt        → 장애물 세트
block.txt           → 맵 블록 가중치
objectcnt.txt       → 차량 밀도 확률
itemprop.txt        → 아이템 등급 확률
oilprop.txt         → 연료 드롭 확률
infinitemodedata.txt → 무한 모드 시퀀스
multimodedata.txt   → 멀티 모드 시퀀스
gametext.txt        → 현지화 텍스트 (13개 언어)
```

### 에디터 도구
```
Assets/Scripts/Editor/StageDebugWindow.cs  → Tools > Stage Debug (EditorPrefs 기반 스테이지 강제 시작)
```

---

## 4. 코딩 컨벤션

- 멤버변수: `_m` prefix (예: `_mStageNum`, `_mCurStage`)
- 공개 필드: Unity Inspector 직렬화에 `public` 사용 (SerializeField 혼용)
- enum: `Common.cs`에 중앙 정의 (`GameMode`, `CarType`, `Item`, `SKILLTYPE`, `StageType`, `GameOverType` 등)
- 에디터 전용 코드: `#if UNITY_EDITOR` / `#else` / `#endif` 가드 사용

---

## 5. 에디터 전용 동작 (현재 적용된 것)

### 스테이지 강제 시작 (Tools > Stage Debug)
`EditorPrefs["DebugStartStage"]`에 저장된 값을 `GameManager.cs`의 `InitStageInfo()`에서 읽어 스테이지 번호를 오버라이드.

### 스테이지 잠금 해제 (에디터에서만)
`Assets/Scripts/UI/StateUI/CameraMoving.cs`의 스테이지 잠금 체크가 `#if UNITY_EDITOR`로 비활성화되어 있음 → 에디터에서는 1~100 전 스테이지 선택 가능.

```csharp
#if UNITY_EDITOR
    bool stageIsLocked = false;   // 에디터: 항상 잠금 해제
#else
    bool stageIsLocked = _mStageNum > UserDataManager.instance._UserInfo._LastStage + 1;
#endif
```

---

## 6. 주요 enum 정리 (Common.cs)

```csharp
public enum GameMode    { NONE, STAGE, INFINITY, MULTIPLAY }
public enum CarType     { NONE, SLOW, SLIP, DESTROY, ADS }
public enum Item        { NONE, BOLT, MUFFLER, NUT, OILCAN, PIPIE, WHEEL }
public enum SKILLTYPE   { NONE, BOOSTER, SLOW, TIME, BUMPER, LUCKY, MAGNET, BOOSTER_SLOW }
public enum StageType   { NONE=0, S_=1, S_T=2, S_O=3, S_O_T=4 }
public enum ObstacleType { NONE=-1, SPEEDBUMP=0, OIL=1, OBSTACLE=2, NOOBS=3 }
// GameManager.cs
public enum GameOverType { CAUSE_OIL, CAUSE_TIME, CAUSE_DESTORY, SUCCESS_GAME }
```

---

## 7. 알려진 이슈 및 해결책

| 이슈 | 원인 | 해결 |
|------|------|------|
| PlayServicesResolver DLL 오류 | 어셈블리 이름 불일치 | `.meta`에 `validateReferences: 0` 추가 |
| Google.IOSResolver 오류 | Windows에 iOS 빌드 지원 없음 | Editor `enabled: 0`으로 비활성화 |
| NGUI "AS TextArea" 스킨 오류 | 구버전 Unity 스킨 스타일 제거됨 | `NGUIEditorTools.cs:1342` → `"Box"`로 변경 |

---

## 8. 작업 시 주의사항

1. **데이터 수정은 Excel 원본(`Excel/System.xlsm`)에서 먼저** — txt 파일은 엑셀에서 내보낸 결과물
2. **NGUI 의존** — 표준 Unity UI(uGUI)가 아닌 NGUI 사용. UILabel, UISprite, TweenScale 등 NGUI 컴포넌트 사용
3. **MapPoolManager.cs(34KB), MainMenu.cs(67KB)** 는 대형 클래스 — 수정 전 전체 구조 파악 권장
4. **Photon 연결 필요한 기능** 테스트 시 인터넷 연결 및 Photon AppID 설정 필요
5. **세이브 데이터 초기화**: `EncryptedPlayerPrefs`를 직접 지우거나 `UserDataManager`에서 리셋

---

## 9. 코딩 작업 흐름

> **원칙**: 단계를 건너뛰지 않는다. 각 단계 완료 후 다음으로 넘어간다.

```
[1. 탐색] → ★소규모 판단★ → [소규모: 사용자에게 물어보기] → 승인 시 바로 수정
                          ↓ 일반 작업
            ★컨텍스트 정리★ → [2. 계획·승인] → [3. 구현] → ★컨텍스트 정리★ → [4. 재검증] → [5. Unity 안내]
```

---

### ★ 소규모 수정 판단 (탐색 직후)

탐색 후 아래 **5가지 조건을 모두** 만족하면 소규모 수정으로 판단한다.

| 조건 | 기준 |
|------|------|
| 수정 파일 수 | 1개 |
| 변경 코드량 | 5줄 이하 |
| 새 `public` 필드 | 없음 |
| 타 시스템 영향 | 없음 (단일 함수 내 변경) |
| 원인 | 명확하고 단일 |

**소규모로 판단해도 반드시 먼저 물어본다. 임의로 수정하지 않는다.**

> 예시 문구:
> "소규모 수정으로 판단했습니다.
> - 수정 위치: `AI_Ads.cs:ShowADs()`
> - 수정 내용: `return;` 추가로 광고 호출 비활성화 (1줄)
> 바로 수정할까요? 전체 워크플로우를 원하시면 알려주세요."

- **승인** → 수정 후 결과 확인만 수행
- **전체 워크플로우 요청** → 아래 5단계 플로우 진행
- **5가지 조건 중 하나라도 불만족** → 묻지 않고 바로 5단계 플로우 진행

---

### 1단계 — 탐색 (코드 작성 전 필수)

**목표**: 건드릴 파일과 위험 요소를 모두 파악한 뒤 계획 단계로 넘어간다.

1. **영향 범위 매핑** — 이 기능이 몇 개 파일에 걸치는지 먼저 파악
   - 진입점(어디서 호출되나) → 데이터 레이어(LocalDatabase) → 로직(GameManager) → UI(OptionPage) 순으로 추적
2. **기존 패턴 찾기** — 비슷한 기능이 이미 있는가?
   - 설정 저장 → LocalDatabase의 `_IsOnBGM` / `IsOnBGM` / `InitData()` 양쪽 블록 패턴
   - 게임 상태 플래그 → GameManager의 `_Is*` bool 패턴
3. **위험 요소 식별**
   - 대형 파일인가? (MainMenu.cs 67KB, GameManager.cs) → 관련 함수 주변 맥락 전체 파악
   - 싱글톤 접근 순서 이슈 가능성? (IL2CPP에서 Start() 실행 순서 다름)
   - `#if UNITY_EDITOR` 가드가 필요한 에디터 전용 코드인가?
   - **`docs/BugLog.md` 교훈 확인** — 수정할 영역(GameManager, LocalDatabase 등)에서 과거에 발생한 패턴이 있는지 먼저 검색
4. **모호한 부분은 즉시 질문** — 방향이 여러 개일 때는 각 방식의 장단점과 추천 방식을 표기한 후 사용자에게 선택 요청

---

### ★ 컨텍스트 정리 (1단계 → 2단계)

탐색으로 쌓인 컨텍스트를 정리하고 계획 단계로 전환한다.

- **탐색 결과 요약**: 수정할 파일 목록, 따를 패턴, 식별된 위험 요소를 한 곳에 정리
- **TodoWrite로 작업 목록 작성**: 파일 단위로 할 일을 쪼개어 진행 상황 추적
- **컨텍스트가 무거우면 `/compact` 제안**: 대형 파일을 여러 개 읽었다면 사용자에게 compact 후 계획 작성 제안

---

### 2단계 — 계획 수립 · 승인

**목표**: 코드를 건드리기 전, 전체 변경 목록을 사용자에게 승인받는다.

계획에 반드시 포함할 항목:
- 수정 파일 × 위치 × 추가/변경 코드 (before/after)
- 구현 순서: **데이터 레이어 → 로직 레이어 → UI 레이어** 순
- Unity 에디터에서 수동으로 해야 할 작업 목록 (Inspector 할당, OnClick 연결 등)
- 예상 위험 요소와 대응 방법

승인 전까지 코드 수정 금지.

---

### 3단계 — 구현

**목표**: 계획대로, 순서대로 구현한다.

1. **구현 순서 준수**: 데이터(LocalDatabase) → 로직(GameManager) → UI(OptionPage)
   - 안쪽부터 구현해야 컴파일 오류 없는 상태 유지 가능
2. **각 파일 수정 전 Read로 현재 상태 재확인** — 계획 시점과 달라졌을 수 있음
3. **코딩 규칙**
   - 새 `public` 필드는 반드시 null 가드: `if (_newField != null) { ... }`
   - 핵심 상태 변경(`_IsGamePlaying = true` 등) 앞에 새 코드 삽입 시 try-catch로 감싸기
   - UI는 NGUI — UISprite, UILabel, TweenScale (uGUI 아님)
   - 신규 설정 저장은 LocalDatabase + EncryptedPlayerPrefs 패턴
4. **TodoWrite로 완료된 파일 즉시 체크** — 진행 상황 실시간 업데이트

---

### ★ 컨텍스트 정리 (3단계 → 4단계)

구현 완료 후 재검증 전 상태를 정리한다.

- **변경 파일 목록 재확인**: 계획한 파일을 모두 수정했는지 TodoWrite로 점검
- **구현 중 발생한 변경사항 메모**: 계획에서 벗어난 부분이 있으면 이유와 함께 기록
- 이 시점에서 재검증을 위한 **맑은 눈**을 확보 — 구현 중 익숙해진 코드를 처음 보는 시각으로 다시 본다

---

### 4단계 — 재검증 ⚠️ (가장 중요, 생략 금지)

**목표**: 구현된 코드를 처음 보는 시각으로 전체 검토. 문제를 지금 잡아야 한다.

#### 4-1. 버그 체크
수정한 모든 파일을 다시 Read로 읽고 다음을 확인:

| 체크 항목 | 세부 확인 |
|-----------|-----------|
| **null 가드** | 새로 추가한 `public` 필드 전부 null 체크 있는가? |
| **IL2CPP 위험** | 초기화 순서 의존하는 코드 없는가? (Start() 순서 에디터 ≠ 빌드) |
| **`#if UNITY_EDITOR` 가드** | 에디터 전용 코드가 빌드에 포함되지 않는가? |
| **InitData() 대칭** | 새 설정값이 첫 실행 블록과 else 블록 **양쪽에** 있는가? |
| **복사-붙여넣기 오류** | 변수명, 키 문자열, 인덱스가 서로 뒤바뀌지 않았는가? |
| **호출 누락** | 새 메서드가 실제로 호출되는 곳이 있는가? |
| **BugLog 교훈 대조** | `docs/BugLog.md`의 교훈 항목 중 이번 구현에 해당하는 것이 있는가? |

#### 4-2. 더 나은 방법 검토

- 이 구현보다 단순한 방법이 있는가?
- 기존 코드베이스의 패턴과 일관성이 있는가?
- 중복 코드가 생겼는가? 공통화할 수 있는가?
- 예외 케이스(첫 실행, 필드 미할당, 씬 전환 중 호출 등)를 빠뜨리지 않았는가?

#### 4-3. 요구사항 대조

- 사용자가 요청한 것과 구현된 것이 일치하는가?
- 승인된 계획에서 임의로 변경한 부분이 있다면 사용자에게 고지

#### 4-4. 빌드 리스크 정리

재검증 완료 후 사용자에게 알릴 항목:
- Inspector에서 반드시 할당해야 할 필드 목록
- 에디터에서는 안 나타나지만 빌드에서 나타날 수 있는 위험 요소
- Development Build로 먼저 테스트해야 하는 이유

---

### 5단계 — Unity 에디터 작업 안내

코드 변경 후 사용자가 Unity 에디터에서 수동으로 해야 할 작업을 명확하게 전달한다.

| 항목 | 작업 내용 |
|------|-----------|
| 새 `public` 필드 | Inspector에서 GameObject/Component 할당 |
| 새 버튼 핸들러 | NGUI UIButton의 OnClick에 메서드 연결 |
| 새 GameObject 참조 | 씬에서 드래그&드롭 할당 |
| 새 씬 추가 | File > Build Settings에 씬 등록 및 순서 확인 |

**테스트 순서**

| 순서 | 환경 | 방법 |
|------|------|------|
| 1 | Unity Editor Play Mode | 기본 동작 확인 |
| 2 | Android Development Build | 디바이스 실기 확인 |
| 3 | adb logcat | `adb logcat -s Unity` 로 예외/로그 확인 |

**에디터 ↔ 빌드 차이 주의점**
- Mono(에디터) vs IL2CPP(빌드): 초기화 순서, 리플렉션 동작 다를 수 있음
- 에디터에서 정상인데 빌드에서 멈추면 → `Debug.LogError("[태그] ...")` 추가 후 재빌드 → `adb logcat`으로 정확한 원인 확인
- 새 기능 추가 후 빌드 테스트는 **Development Build 체크** 필수

---

## 10. 참고 문서

| 파일 | 내용 | 참조 시점 |
|------|------|-----------|
| `docs/GameDesign.md` | 게임 모드, 차량/아이템/스킬/장애물 시스템, 씬 흐름, 현지화 | 게임 로직·밸런스 관련 코딩 시 |
| `docs/Client.md` | 클라이언트 아키텍처, 스크립트 폴더 구조, Photon 구조, 씬 목록, 빌드 설정 | 새 시스템 추가·네트워크·씬 구조 작업 시 |
| `docs/Art.md` | 아트 리소스 폴더 구조, 프리팹 경로, 이펙트·셰이더·UI 아틀라스 위치 | 프리팹·리소스 경로 확인, 아트 연동 작업 시 |
| `docs/LevelDesign.md` | 100스테이지 파라미터 분석, 난이도 곡선, 무한/멀티 모드 시퀀스 | stage.txt 수정, 밸런스 조정, 스테이지 시스템 작업 시 |
| `docs/BuildTest.md` | 빌드 전 테스트 체크리스트 | 빌드 전 테스트 시 |
| `docs/BugLog.md` | 버그 원인·해결 이력 (재발 방지용) | 유사 증상 발생 시, 빌드 오류 시 |

### 문서 활용 가이드

**게임 로직 수정 시** → `docs/GameDesign.md`
- 스킬 수치 변경, 아이템 추가, 게임오버 조건 변경 등
- enum 목록 확인 (`GameMode`, `Item`, `SKILLTYPE` 등)

**새 스크립트·씬 추가 시** → `docs/Client.md`
- 어느 폴더에 넣을지, 기존 씬 목록, 매니저 역할 확인
- Photon RPC 추가 시 프로토콜 구조 확인

**Resources.Load 경로 확인 시** → `docs/Art.md`
- 프리팹, 아틀라스, 폰트 경로 (`Assets/Resources/` 하위 구조)

**stage.txt / 데이터 파일 수정 시** → `docs/LevelDesign.md`
- 각 파라미터(mapindex, carpassive, itemprob 등)의 의미와 범위 확인

**빌드 전** → `docs/BuildTest.md`
- 체크리스트 순서대로 테스트 후 빌드

**유사 버그 발생 시** → `docs/BugLog.md`
- 증상으로 검색해서 과거 원인·해결 방법 참고

---

## 11. 버전 관리

### 커밋 단위 원칙

**기능 하나 = 커밋 하나** — 반완성 상태는 커밋하지 않는다.

```
기능 구현 완료 → 재검증(4단계) → 관련 문서 업데이트 → 커밋
```

### 커밋 메시지 컨벤션

```
feat: 새 기능 추가          예) feat: 조이스틱 조작 모드 설정 추가
fix:  버그 수정             예) fix: InitStageInfo NullRef (IL2CPP 초기화 순서)
docs: 문서만 수정           예) docs: CLAUDE.md 코딩 흐름 섹션 개선
refactor: 동작 변경 없는 정리  예) refactor: GameManager SkillSet 중복 제거
```

### 문서 업데이트 트리거

| 변경 내용 | 업데이트할 문서 |
|-----------|----------------|
| 새 스크립트 / 씬 추가 | `docs/Client.md` |
| 새 게임 시스템 / 밸런스 변경 | `docs/GameDesign.md` |
| 새 패턴 발견 / 알려진 이슈 추가 | `CLAUDE.md` |
| stage.txt 대규모 변경 | `docs/LevelDesign.md` |
| 버그 수정 완료 | `docs/BugLog.md` |
| 빌드 체크리스트 항목 변경 | `docs/BuildTest.md` |

### 브랜치 전략 (2인팀)

- 일반 기능: **master 직접 커밋** (2인팀에서 PR 오버헤드 불필요)
- 실험적이거나 큰 리팩토링: `feature/기능명` 브랜치 → 검증 후 merge
