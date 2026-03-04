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

### 1단계 — 사전 조사 (코드 작성 전)
1. **수정할 파일을 먼저 읽는다** — 특히 대형 파일(MainMenu.cs 67KB, GameManager.cs 등)은 관련 함수 주변 전체 맥락 파악 후 수정
2. **기존 패턴을 찾아 따른다** — 새 기능 추가 시 유사 기능의 구현 방식을 먼저 확인
   - 설정 저장 → LocalDatabase의 BGM/EFM 패턴 (`_IsOnBGM`, `IsOnBGM` 프로퍼티, `InitData()` 양쪽 블록)
   - 게임 상태 플래그 → GameManager의 `_Is*` bool 패턴
3. **호출 체인을 추적한다** — 어디서 시작해서 어디서 끝나는지 파악
   예: `StartStage()` → `GameStartForVoice()` → `GameStart()` → `_IsGamePlaying = true`

### 2단계 — 구현 규칙
0. 애매하거나 여러가지 방식이 있을떄는 어떤방식으로 만들지 나에게 물어본다.
  - 각 방식의 장단점을 표기, 추천방식 또한 표기한다.
1. **새 `public` 필드는 반드시 null 가드 추가** — Inspector 미할당 시 `UnassignedReferenceException` 방지
   ```csharp
   if (_newField != null) { ... }
   ```
2. **핵심 상태 변경(`_IsGamePlaying = true` 등) 앞에 새 코드를 삽입할 때는 try-catch로 감싼다**
   — 예외 발생 시 게임 상태 꼬임 방지
3. **UI는 NGUI** — UISprite, UILabel, TweenScale 등 사용 (uGUI의 Image, Text 아님)
4. **신규 설정 저장은 LocalDatabase + EncryptedPlayerPrefs 패턴**

### 3단계 — Unity 에디터 작업 (코드 변경 후 필수)
| 항목 | 작업 |
|------|------|
| 새 `public` 필드 | Inspector에서 반드시 할당 |
| 새 버튼 핸들러 | OnClick에 메서드 연결 |
| 새 GameObject 참조 | 씬에서 드래그&드롭 할당 |

### 4단계 — 테스트 순서
| 순서 | 환경 | 방법 |
|------|------|------|
| 1 | Unity Editor Play Mode | 기본 동작 확인 |
| 2 | Android Development Build | 디바이스 실기 확인 |
| 3 | adb logcat | `adb logcat -s Unity` 로 예외/로그 확인 |

### 에디터 ↔ 빌드 차이 주의점
- **Mono(에디터) vs IL2CPP(빌드)**: 초기화 순서, 리플렉션 동작 다를 수 있음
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
