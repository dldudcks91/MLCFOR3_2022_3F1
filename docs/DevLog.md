# DevLog — 개발 및 버그 수정 기록

> 날짜 내림차순 (최신 항목이 맨 위)

---

## 작성 규칙

- **버그 수정**: `[BUG]` 태그, 원인·수정 파일·수정 내용 기재
- **기능 추가**: `[FEAT]` 태그
- **리팩토링**: `[REFACTOR]` 태그
- **빌드/환경**: `[BUILD]` 태그
- 재현 조건, 원인, 수정 위치를 간결하게 기록

---

## 2026-03-04

### [BUG] Android 빌드 시 NullReferenceException at GameManager.InitStageInfo()

**증상**
```
NullReferenceException: Object reference not set to an instance of an object.
at GameManager.InitStageInfo () [0x00000]
at GameManager.Start () [0x00000]
```
에디터에서는 정상 동작, Android 빌드에서만 크래시.

**원인 1 — 대/소문자 불일치 (Android 파일시스템)**
- Windows 파일시스템은 대소문자 구분 없음 → 에디터에서 통과
- Android(Linux) 파일시스템은 대소문자 구분 → `Resources.Load("GameDataText/ObjectCnt")` 실패 (`objectcnt.txt`)
- 영향 파일: `objectcnt`, `stagemappos`, `startgametext`, `infinitemodedata`, `multimodedata`, `skilldata`, `gametext`
- 존재하지 않는 파일 `LoadingTip` 호출도 포함

**원인 2 — null 체크 후 return 누락**
- `VT_GameData.Read_TextAsset()`: `txtTemp == null` 확인 후 `Debug.LogError`만 하고 return 없음
- → `txtTemp.ToString()` 에서 NullReferenceException 발생
- → 데이터 로딩 실패 → `GameDataManager` 딕셔너리 비어있음 → `InitStageInfo()`에서 크래시

**수정**

`Assets/Scripts/VT_GameData.cs`
- `Read_TextAsset()` null 체크 블록에 `return new List<List<string>>();` 추가 (L178)
- `InitGD()` 호출명 전부 소문자로 통일, 존재하지 않는 `LoadingTip` 제거

`Assets/Scripts/TableDataLoder.cs`
- `GetGameData()` 쿼리 테이블명 7개 소문자로 수정
  - `"ObjectCnt"` → `"objectcnt"`
  - `"StageMapPos"` → `"stagemappos"`
  - `"StartGameText"` → `"startgametext"`
  - `"InfiniteModeData"` → `"infinitemodedata"`
  - `"MultiModeData"` → `"multimodedata"`
  - `"SkillData"` → `"skilldata"`
  - `"GameText"` → `"gametext"`

**교훈**
- `Resources.Load()` 경로는 항상 소문자 또는 실제 파일명과 완전히 일치시킬 것
- null 체크 후에는 반드시 return 처리

---

