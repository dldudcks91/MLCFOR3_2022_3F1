# MLCfor3 개발문서
> 클라이언트 아키텍처 및 네트워크(서버) 구조

---

## 1. 기술 스택

| 항목 | 내용 |
|------|------|
| 엔진 | Unity |
| 언어 | C# |
| UI 프레임워크 | NGUI (Next Gen UI) |
| 네트워크 | Photon Unity Networking (PUN) |
| 데이터 포맷 | 탭 구분 텍스트(.txt) / 엑셀(.xlsm) |
| 저장소 | PlayerPrefs (로컬) + LocalDatabase |
| 플랫폼 | Android / iOS |
| 외부 서비스 | Google Play Games, Firebase |

---

## 2. 프로젝트 구조

```
MLCfor3_2022_3f1/
├── Assets/
│   ├── Scripts/          ← 모든 게임 로직 (C# 184개)
│   ├── Scenes/           ← Unity 씬 파일 31개
│   ├── Resources/        ← 런타임 로드 리소스
│   └── Plugins/          ← 네이티브 플러그인
├── Excel/                ← 게임 데이터 원본 엑셀
├── ProjectSettings/      ← Unity 프로젝트 설정
└── Packages/             ← Unity 패키지 목록
```

---

## 3. 클라이언트 아키텍처

### 3.1 Scripts 폴더 전체 구조

```
Assets/Scripts/
├── (루트)                 ← 핵심 매니저 클래스
├── AI/                   ← 적 차량 AI 로직
├── Effect/               ← 이펙트 제어
├── Editor/               ← Unity 에디터 확장 도구
├── Garage/               ← 차고 시스템
├── InGame/               ← 인게임 플레이 로직
├── Item/                 ← 아이템 로직
├── LoadingScene/         ← 로딩 화면
├── Main/                 ← 메인 메뉴 및 UI 페이지
├── Map/                  ← 맵 생성 로직
├── MultiPlay/            ← 멀티플레이 게임 로직
├── Object/               ← 게임 오브젝트
├── Obstacle/             ← 장애물 로직
├── PhotonNetwork/        ← Photon 네트워크 통신
├── PoolSystem/           ← 오브젝트 풀링
├── Shop/                 ← 상점 로직
├── Tool/                 ← 개발용 도구
├── Tutorial_Prologue/    ← 튜토리얼 및 프롤로그
├── UI/                   ← UI 컴포넌트
└── Util/                 ← 범용 유틸리티
```

---

## 4. 핵심 매니저 클래스 (루트 스크립트)

`Assets/Scripts/` 루트에 위치하는 싱글톤 매니저들:

| 파일 | 역할 |
|------|------|
| `GameManager.cs` | 게임 상태 총괄, GameOverType 관리 |
| `GameInfoManager.cs` | 현재 플레이 세션 정보 관리 |
| `GameDataManager.cs` | txt 파일에서 게임 테이블 데이터 파싱/로드 |
| `ItemManager.cs` | 인게임 아이템 스폰 및 효과 관리 |
| `SoundManager.cs` | BGM/SFX 재생, 볼륨 제어 |
| `MapManager.cs` | 맵 블록 생성/재활용 총괄 |
| `UserDataManager.cs` | 플레이어 세이브 데이터 관리 |
| `LocalDatabase.cs` | PlayerPrefs 기반 로컬 저장 |
| `TableDataLoder.cs` | 데이터 테이블 파일 파싱 처리 |
| `EnemyCarController.cs` | 적 차량 생성 및 라이프사이클 관리 |
| `MonoSingleton.cs` | 싱글톤 기반 클래스 (상속용) |
| `TouchEvent.cs` | 터치/마우스 입력 이벤트 처리 |
| `SwipeMotions.cs` | 스와이프 제스처 감지 및 방향 판별 |
| `VideoController.cs` | 동영상 재생 처리 |
| `Common.cs` | 공통 상수 및 유틸리티 함수 |

---

## 5. 시스템별 상세 구조

### 5.1 데이터 로딩 시스템

**흐름:**
```
Excel/System.xlsm  →  (내보내기)  →  Assets/Resources/GameDataText/*.txt
                                            ↓
                                    TableDataLoder.cs
                                            ↓
                                    GameDataManager.cs  (파싱 및 캐싱)
                                            ↓
                                    각 게임 시스템에서 참조
```

**데이터 파일 위치:** `Assets/Resources/GameDataText/`
- 탭(\t) 구분 텍스트 포맷
- 첫 행: 컬럼 헤더
- 이후 행: 데이터 레코드

### 5.2 AI 시스템

`Assets/Scripts/AI/`

| 파일 | 역할 |
|------|------|
| `AI_Base.cs` | 모든 AI의 공통 기반 클래스 |
| `AI_Enemy.cs` (19KB) | 일반 적 차량: 회피, 속도 제어, 충돌 반응 |
| `AI_Item.cs` (24KB) | 아이템 차량: 아이템 드롭 로직 포함 |
| `AI_MultiCar.cs` | 멀티플레이 상대방 차량 AI |
| `AI_Ambulance.cs` | 앰뷸런스 특수 차량: 도로 우선권 로직 |
| `AI_Ads.cs` | 광고 표시 차량 AI |

**AI 행동 패턴:**
- 앞 차량과의 거리 유지
- 충돌 시 회피 방향 결정
- 속도 랜덤 변동 (stagedata의 carspeed 기반)

### 5.3 맵 생성 시스템

`Assets/Scripts/Map/`, `Assets/Scripts/PoolSystem/`

| 파일 | 역할 |
|------|------|
| `MapPoolManager.cs` (34KB) | 맵 블록 풀링, 생성/반환 관리 |
| `MenuPoolManager.cs` | 메뉴 오브젝트 풀 관리 |
| `PoolBase.cs` | 오브젝트 풀 기반 클래스 |

**맵 생성 원리:**
1. `block.txt`에서 블록 형태 로드
2. `blockgroup.txt`에서 조합 패턴 선택
3. 플레이어 전방에 프로시저럴 생성
4. 플레이어 후방 블록은 풀로 반환 및 재사용

**맵 프리팹 위치:**
```
Assets/Resources/Prefabs/map/
Assets/Resources/Mapresources/Prefabs/
```

### 5.4 장애물 시스템

`Assets/Scripts/Obstacle/Obstacle.cs` (12KB)

- `obstacle.txt` 데이터 기반으로 종류 결정
- 스테이지 `obstacleindex`로 장애물 세트 선택
- 충돌 이벤트 → GameManager에 내구도 감소 통보
- 프리팹 위치: `Assets/Resources/Prefabs/Obstacle/`

### 5.5 UI 시스템

`Assets/Scripts/UI/`, `Assets/Scripts/Main/`

**NGUI 기반 UI 구조:**

| 폴더/파일 | 내용 |
|-----------|------|
| `UI/Button/` | 버튼 인터랙션 스크립트 (LeftBtn, RightBtn, VirtualJoystick 포함) |
| `UI/Garage/` | 차고 화면 UI 컴포넌트 |
| `UI/NumericalValue/` | 숫자 표시 (점수, 재화 등) |
| `UI/Popup/` | 공통 팝업 UI |
| `UI/StateUI/` | 체력/연료/시간 상태 표시 HUD |
| `UI/ComboUI.cs` | 콤보 카운터 표시 |
| `UI/HudObject.cs` | 인게임 HUD 요소 |

**인게임 조작 입력:**

| 스크립트 | 조작 방식 | 비고 |
|----------|-----------|------|
| `UI/Button/LeftBtn.cs` / `RightBtn.cs` | 화면 좌/우 탭 버튼 | 기존 방식 |
| `UI/Button/VirtualJoystick.cs` | 가상 조이스틱 드래그 | `LocalDatabase._IsControlMode == 2` 일 때 활성 |

> **VirtualJoystick Inspector 설정 (InGame 씬)**
> - `VirtualJoystick` 오브젝트에 컴포넌트 부착 후 아래 3개 필드 할당 필요:
>   - `_joystickVisual` : JoystickVisual GameObject (평소 비활성)
>   - `_background`    : JoystickVisual > Background RectTransform
>   - `_handle`        : JoystickVisual > Background > Handle RectTransform ← **반드시 Background 자식**
> - `_player` 필드는 Inspector 할당 불필요 — `GameManager.AddPlayerHud()`에서 런타임 주입됨
> - `GameManager._virtualJoystick` 필드는 Inspector 할당 불필요 — `VirtualJoystick.Start()`에서 자기 자신을 GameManager에 등록함
> - 비주얼 오브젝트 없어도 입력 로직은 동작 (null 가드 처리됨) — 테스트 시 생략 가능

**주요 페이지 스크립트:**

| 파일 | 화면 | 크기 |
|------|------|------|
| `Main/MainMenu.cs` | 메인 메뉴 전반 | 67KB |
| `Main/OptionPage.cs` | 설정 화면 | 32KB |
| `Main/ShopPopup.cs` | 상점 팝업 | 29KB |
| `Main/MainTitle.cs` | 타이틀 화면 | 23KB |
| `Main/GaragePopup.cs` | 차고 팝업 | - |
| `Main/LobbyPage.cs` | 멀티 로비 | - |
| `Main/MultiPage.cs` | 멀티 게임 페이지 | - |
| `Main/InfinitePage.cs` | 무한 모드 | - |

### 5.6 오브젝트 풀링

`Assets/Scripts/PoolSystem/`

- 빈번하게 생성/파괴되는 오브젝트(차량, 장애물, 이펙트)를 풀로 관리
- `PoolBase.cs`: 풀 기반 클래스 (상속하여 각 풀 구현)
- `MapPoolManager.cs`: 맵 블록 전담 풀 (34KB 대형 클래스)
- 프리팹 위치: `Assets/Resources/Prefabs/`

---

## 6. 네트워크(서버) - Photon

### 6.1 구조

`Assets/Scripts/PhotonNetwork/`, `Assets/Photon Unity Networking/`

| 파일 | 역할 |
|------|------|
| `PhotonProtocol.cs` (27KB) | 멀티플레이 이벤트/RPC 프로토콜 정의 |
| `Launcher.cs` | Photon 서버 연결, 방 입장/생성 |

### 6.2 Photon 아키텍처

```
클라이언트 A ──┐
               ├── Photon Cloud Server (Relay) ── 상태 동기화
클라이언트 B ──┘
```

- **서버 종류:** Photon Cloud (자체 서버 불필요, P2P 릴레이)
- **동기화 대상:** 차량 위치, 속도, 점수, 게임 이벤트
- **프로토콜:** PhotonProtocol.cs에서 RPC 및 이벤트 코드 정의

### 6.3 멀티플레이 스크립트

`Assets/Scripts/MultiPlay/`
- 멀티플레이 전용 게임 로직
- 상대방 차량 상태 수신 및 렌더링
- AI_MultiCar.cs와 연동

---

## 7. 플랫폼 플러그인

`Assets/Plugins/`

| 폴더 | 내용 |
|------|------|
| `Plugins/Android/` | Android 네이티브 연동 (권한, 알림 등) |
| `Plugins/StansAssets/` | iOS 네이티브 기능 연동 |
| `Plugins/PlayServicesResolver/` | Google Play Services 의존성 해결 |

### 7.1 외부 서비스 연동
- **Google Play Games**: 업적, 리더보드 (`ProjectSettings/GooglePlayGameSettings.txt`)
- **Firebase**: 분석/푸시 알림 (추정)
- **Photon Chat API**: `Assets/PhotonChatApi/` - 채팅 기능

---

## 8. 씬별 구성 및 역할

`Assets/Scenes/` (31개 씬)

| 씬 | 역할 |
|----|------|
| `Logo.unity` | 회사 로고 스플래시 |
| `Init.unity` | 초기화: 데이터 로드, 싱글톤 생성 |
| `Launcher.unity` | Photon 서버 연결 시도 |
| `Main.unity` / `3dmainmenu.unity` | 메인 메뉴 (2D/3D 버전) |
| `Loading.unity` | 씬 전환 로딩 화면 |
| `Prologue.unity` | 첫 실행 스토리 연출 |
| `Tutorial.unity` 외 4개 | 단계별 튜토리얼 |
| `StageScene.unity` | 스테이지 선택 맵 |
| `InGame.unity` / `NewInGame.unity` / `NewInGame3D.unity` | 실제 플레이 씬 |
| `NextStageScene.unity` | 스테이지 결과/보상 화면 |
| `Lobby.unity` | 멀티플레이 로비 |
| `MapManager.unity` | 맵 에디터/관리 도구 씬 |
| `BlockCreateScene.unity` / `CreaterScene.unity` | 맵 블록 제작 도구 씬 |
| `TestScreen.unity` / `VideoTest.unity` | 개발/QA 테스트 씬 |

---

## 9. 빌드 설정

`ProjectSettings/EditorBuildSettings.asset`

### 빌드 포함 씬 순서 (인덱스 순)
1. Logo
2. Init
3. Launcher
4. Loading
5. Main (메뉴)
6. InGame 계열
7. 기타 씬

### 플랫폼 설정
- Android: `KeyStore/` 폴더에 서명 키 저장
- iOS: StansAssets 플러그인으로 네이티브 연동
- 입력: `ProjectSettings/InputManager.asset` (터치/스와이프 맵핑)
- 물리: `ProjectSettings/DynamicsManager.asset`
- 품질: `ProjectSettings/QualitySettings.asset` (Low/Mid/High)

---

## 10. 로컬 저장 구조

`Assets/Scripts/LocalDatabase.cs`, `UserDataManager.cs`

| 데이터 | 저장 방식 |
|--------|-----------|
| 플레이어 레벨/경험치 | PlayerPrefs |
| 보유 재화 | PlayerPrefs |
| 차량 보유/업그레이드 정보 | PlayerPrefs |
| 스테이지 클리어 현황 | PlayerPrefs |
| 설정 (음량, 품질 등) | PlayerPrefs |
| 스킬 레벨 | PlayerPrefs |

---

## 11. 에디터 도구

`Assets/Scripts/Editor/`, `Assets/Scripts/Tool/`

- Unity 에디터 커스텀 창/인스펙터
- 맵 블록 배치 도구 (`BlockCreateScene.unity`, `CreaterScene.unity`)
- 데이터 검증 및 내보내기 유틸리티

---

## 12. 주요 스크립트 경로 요약

```
Assets/Scripts/GameManager.cs              → 게임 상태 핵심
Assets/Scripts/GameDataManager.cs          → 데이터 파싱
Assets/Scripts/UserDataManager.cs          → 세이브 데이터
Assets/Scripts/AI/AI_Enemy.cs             → 적 차량 AI
Assets/Scripts/AI/AI_Item.cs              → 아이템 AI
Assets/Scripts/PoolSystem/MapPoolManager.cs → 맵 블록 풀
Assets/Scripts/Obstacle/Obstacle.cs        → 장애물
Assets/Scripts/PhotonNetwork/PhotonProtocol.cs → 멀티 통신
Assets/Scripts/PhotonNetwork/Launcher.cs   → 서버 연결
Assets/Scripts/Main/MainMenu.cs            → 메인 메뉴
Assets/Scripts/Main/ShopPopup.cs           → 상점
Assets/Scripts/Main/OptionPage.cs          → 설정
```
