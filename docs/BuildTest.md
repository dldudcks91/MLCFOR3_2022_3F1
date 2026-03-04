# MLCfor3 빌드 전 테스트 체크리스트

> 빌드 전 이 문서를 순서대로 따라 테스트한다.
> 각 항목을 확인하면 `[x]`로 체크.

---

## Phase 1 — Unity 에디터 플레이 모드 테스트

### 1-1. 씬 흐름 기본 동작

- [ ] `Logo → Init → Launcher → Main` 씬 전환 오류 없음
- [ ] 메인 메뉴에서 스테이지 선택 화면(`StageScene`) 진입
- [ ] 스테이지 1 선택 → 인게임 진입 → 클리어/실패 → `NextStageScene` 전환
- [ ] 무한 모드 진입 → 정상 플레이 → 게임오버 처리
- [ ] 멀티플레이 로비(`Lobby`) 진입 → 뒤로 나가기 정상 작동

### 1-2. 세이브 데이터

- [ ] 최초 실행 (PlayerPrefs 초기화 후): `InitData()` 정상 동작, 1스테이지부터 시작
- [ ] 스테이지 클리어 후 별·점수 저장 확인 (`UserInfo._LStageInfo`)
- [ ] 앱 종료 후 재실행 시 클리어 기록 유지 확인
- [ ] 스킬 업그레이드 후 재실행 시 레벨 유지 확인

### 1-3. 게임오버 4가지 케이스

- [ ] `CAUSE_OIL` — 연료 고갈로 종료
- [ ] `CAUSE_TIME` — 제한 시간 초과로 종료
- [ ] `CAUSE_DESTORY` — 차량 충돌 누적으로 파괴
- [ ] `SUCCESS_GAME` — 목표 점수 달성 클리어

### 1-4. NGUI UI 동작

- [ ] 상점 팝업(`ShopPopup`) 열기/닫기, 구매 버튼 반응
- [ ] 설정 팝업(`OptionPage`) BGM/SFX 토글 저장·반영
- [ ] 설정 팝업(`OptionPage`) 조작 방식 토글(버튼 ↔ 조이스틱) — 버튼 이미지 전환 확인
- [ ] 인게임 진입 시 선택한 조작 방식에 맞게 LeftBtn/RightBtn 또는 VirtualJoystick만 활성화되는지 확인
- [ ] VirtualJoystick GameObject가 InGame 씬에 존재하는지 확인 (Start()에서 자동 등록 — Inspector 할당 불필요)
- [ ] 스테이지 버튼(`StageBtn`) 잠금/해제 표시 정상
- [ ] 숫자 UI(키머니, 점수, 연료, 타이머) 표시 정상

---

## Phase 2 — 빌드 설정 확인 (빌드 직전)

### 2-1. `#if UNITY_EDITOR` 가드 점검

> 에디터에서만 동작하는 코드가 빌드에 영향을 주지 않는지 확인

- [ ] `CameraMoving.cs` — `stageIsLocked = false` 블록이 `#if UNITY_EDITOR` 안에 있는지 확인
  (빌드에서는 `UserInfo._LastStage + 1` 기준 잠금이 적용되어야 함)
- [ ] `StageDebugWindow.cs` — `Assets/Scripts/Editor/` 폴더에만 있는지 확인
  (`Editor` 폴더 밖으로 이동 시 빌드 포함되어 오류 발생)
- [ ] `GameManager.cs` — `#if UNITY_EDITOR` 블록 내 `EditorPrefs` 읽기가 빌드에 미포함되는지 확인
- [ ] Android 업적 코드(`GPGSManager.instance`) — 전부 `#if !UNITY_EDITOR && UNITY_ANDROID` 안에 있는지 확인

### 2-2. Unity Build Settings 확인

- [ ] **File > Build Settings** 열기
- [ ] 빌드 포함 씬 목록 순서 확인 (0: Logo, 1: Init, 2: Launcher 순)
- [ ] 현재 Target Platform 올바른지 확인 (Android / iOS)
- [ ] **Development Build** 체크 여부 결정
  - 테스트 빌드: 체크 필수 (`adb logcat` 로그 확인용)
  - 릴리즈 빌드: 체크 해제

### 2-3. Player Settings 확인

- [ ] `Scripting Backend` 확인 (Android: IL2CPP 권장)
- [ ] `Managed Stripping Level` 확인
  - `BinaryFormatter` 사용 중 (`ConvertData.cs`) → `link.xml` 없으면 세이브 데이터 날아갈 수 있음
  - Stripping Level이 `Medium` 이상이면 `Assets/link.xml`에 `BinaryFormatter` 어셈블리 보존 설정 확인
- [ ] `Minimum API Level` / `Target API Level` 확인 (Android)
- [ ] Android Keystore 설정 확인 (`KeyStore/` 폴더)

### 2-4. 리소스 경로 대소문자 점검

> Android(Linux 기반)는 파일 경로 대소문자 구분. 에디터(Windows)에서는 통과해도 빌드에서 실패할 수 있음.

- [ ] `Resources.Load()` 호출 경로와 실제 파일명 대소문자 일치 확인
  - 예: `Resources.Load("Prefabs/Charecter/...")` → 폴더명이 `Charecter`인지 확인 (오탈자 주의)
- [ ] `Assets/Resources/GameDataText/` 내 txt 파일 전체 존재 확인
  ```
  stage.txt / cartype.txt / carpassive.txt / carpassiveprob.txt / skilldata.txt
  obstacle.txt / block.txt / objectcnt.txt / itemprop.txt / oilprop.txt
  infinitemodedata.txt / multimodedata.txt / gametext.txt / stagemappos.txt
  ```

### 2-5. 알려진 플러그인 이슈 확인

- [ ] **PlayServicesResolver DLL 오류** — 해당 `.meta` 파일에 `validateReferences: 0` 있는지 확인
- [ ] **Google.IOSResolver** — Windows 빌드 환경에서 `Editor enabled: 0` 비활성화 상태인지 확인
- [ ] **NGUI "AS TextArea" 스킨 오류** — `NGUIEditorTools.cs:1342` 값이 `"Box"`인지 확인

### 2-6. Photon 설정

- [ ] `Assets/Photon Unity Networking/Resources/PhotonServerSettings.asset` 열기
- [ ] `AppID` 값이 유효한지 확인 (`8099eb6c-5751-4765-8ca9-1f82e68ed49f`)
- [ ] [photon.io 대시보드](https://www.photonengine.com)에서 해당 앱 활성 상태 확인
- [ ] RPC List에 모든 RPC 메서드가 등록되어 있는지 확인
  ```
  SendEnemyData / SendCurTimeData / SendStartGameData / SendMapBlockInfo
  SendMapIndex / SendGameOver / SendMyUpdate / TaggedPlayer
  ```

---

## Phase 3 — 빌드 후 실기 테스트 (Android 기준)

### 3-1. 로그 확인

```bash
adb logcat -s Unity
```

- [ ] 앱 시작 시 `NullReferenceException` 없음
- [ ] 씬 전환 시 `UnassignedReferenceException` 없음
- [ ] 데이터 로드(`TableDataLoder`) 오류 없음
- [ ] `MissingReferenceException` 없음 (오브젝트 파괴 후 참조 시도)

### 3-2. 스테이지 모드 실기

- [ ] 스테이지 1 정상 클리어
- [ ] 스테이지 잠금 — 클리어 전 다음 스테이지 선택 불가 확인
  (에디터에선 항상 잠금 해제되므로 **반드시 실기에서 확인**)
- [ ] 클리어 별/점수 저장 후 재실행 시 유지 확인

### 3-3. 멀티플레이 실기 (2대 기기 필요)

- [ ] 두 기기 모두 인터넷 연결 상태에서 Photon 매칭 성공
- [ ] 로비에서 상대방 정보(이름, 전적, 스킬 파츠) 정상 표시
- [ ] 게임 시작 후 상대 차량 위치 동기화 확인
- [ ] 한 쪽 승리 시 양쪽 게임오버 처리 정상
- [ ] 상대 강제 종료 시 `_IsOtherPlayerOut` 처리 정상

### 3-4. 세이브 데이터 엣지 케이스

- [ ] 앱 강제 종료 후 재실행 — 데이터 유실 없음
- [ ] 스테이지 진행 중 강제 종료 — 재실행 시 비정상 상태 없음
- [ ] `EncryptedPlayerPrefs` 삭제 후 재실행 — 첫 실행 처리 정상

### 3-5. 성능 확인

- [ ] 인게임 FPS 30 이상 유지 (특히 차량 밀도 높은 후반 스테이지)
- [ ] 메모리 사용량 — 씬 전환 반복 5회 후 누수 없음
- [ ] 오브젝트 풀링 동작 확인 — 차량/장애물 생성/반환 반복 시 GC Alloc 없음

---

## 빠른 확인 명령

```bash
# Android 로그 확인
adb logcat -s Unity

# 앱 강제 재설치 (데이터 초기화 포함)
adb uninstall com.yourcompany.mlcfor3
adb install -r your_build.apk

# PlayerPrefs 확인 (루팅된 기기)
adb shell run-as com.yourcompany.mlcfor3 cat shared_prefs/...
```

---

## 체크리스트 요약 카드

| 단계 | 핵심 확인 항목 |
|------|--------------|
| 에디터 | 씬 흐름 전체, 세이브 사이클, 게임오버 4종, UI |
| 빌드 전 | `#if UNITY_EDITOR` 가드, 씬 목록, IL2CPP/Stripping, 경로 대소문자, Photon AppID |
| 실기 | adb logcat 오류 없음, 스테이지 잠금 확인, 멀티 동기화, 세이브 엣지케이스 |
