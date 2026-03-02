# MLCfor3 기획문서
> 실제 구현 기반 게임 전반 기획 정리

---

## 1. 게임 개요

| 항목 | 내용 |
|------|------|
| 장르 | 하이퍼캐주얼 자동차 러너 |
| 플랫폼 | Android / iOS |
| 엔진 | Unity |
| 카메라 | 3인칭 탑뷰 |
| 조작 | 터치 (좌우 스와이프 / 탭) |
| 멀티플레이 | Photon Unity Networking 기반 실시간 1v1 |

### 핵심 루프
1. 도로를 달리며 적 차량 및 장애물 회피
2. 연료 아이템을 수집하여 게임 지속
3. 파츠 아이템을 수집하여 스킬 충전
4. 제한 시간 또는 목표 점수를 달성하면 스테이지 클리어

---

## 2. 게임 모드

코드 정의(`Common.cs` - `GameMode` enum):

```csharp
public enum GameMode { NONE, STAGE, INFINITY, MULTIPLAY }
```

### 2.1 스토리 모드 (STAGE)
- 데이터: `Assets/Resources/GameDataText/stage.txt`
- 100개 스테이지, 순서대로 진행
- 각 스테이지마다 맵, 난이도, 목표점수, 제한시간이 독립 설정

### 2.2 무한 모드 (INFINITY)
- 데이터: `Assets/Resources/GameDataText/infinitemodedata.txt`
- 무한 모드 진행도에 따라 참조할 stage.txt 인덱스를 순서대로 정의
- 스테이지 클리어 없이 최대한 오래 생존하는 모드

### 2.3 멀티플레이 (MULTIPLAY)
- 데이터: `Assets/Resources/GameDataText/multimodedata.txt`
- Photon 기반 실시간 1v1
- 한 판에 블록 10개 시퀀스가 정해져 있으며, 상대방과 동일 구성으로 경쟁

---

## 3. 게임 흐름 (씬 구조)

```
Logo → Init → Launcher
  └── Main / 3dmainmenu (메인 메뉴)
        ├── Prologue          (첫 실행 연출)
        ├── Tutorial 계열     (튜토리얼 단계별)
        ├── StageScene        (스테이지 선택)
        │     └── InGame / NewInGame / NewInGame3D
        │           └── NextStageScene (결과 화면)
        ├── Lobby             (멀티 로비)
        └── InfinitePage      (무한 모드 진입)
```

씬 파일 위치: `Assets/Scenes/` (31개)

---

## 4. 차량 시스템

### 4.1 차량 타입 (`cartype.txt`)

12종 차량, A~F 등급 × 2종:

| 인덱스 | 이름 | cara | carb | carc | card |
|--------|------|------|------|------|------|
| 0 | A_1 | 100 | 0 | 1 | 7 |
| 1 | A_2 | 80 | 20 | 2 | 7 |
| 2 | B_1 | 70 | 30 | 2 | 6 |
| 3 | B_2 | 60 | 40 | 3 | 6 |
| 4 | C_1 | 60 | 40 | 3 | 5 |
| 5 | C_2 | 60 | 40 | 4 | 5 |
| 6 | D_1 | 60 | 40 | 4 | 4 |
| 7 | D_2 | 50 | 50 | 5 | 4 |
| 8 | E_1 | 40 | 60 | 5 | 3 |
| 9 | E_2 | 30 | 70 | 5 | 3 |
| 10 | F_1 | 0 | 100 | 0 | 5 |
| 11 | F_2 | 40 | 0 | 60 | 5 |

> cara~card는 차량 AI 행동 분포 값으로, 코드 내부에서 적 차량 행동 결정에 사용됨

### 4.2 적 차량 행동 타입

코드 정의(`Common.cs` - `CarType` enum):

```csharp
public enum CarType { NONE, SLOW, SLIP, DESTROY, ADS }
```

| 타입 | 설명 |
|------|------|
| SLOW | 느리게 움직이며 주행 방해 |
| SLIP | 미끄러지는 움직임 |
| DESTROY | 충돌 시 플레이어에게 큰 피해 |
| ADS | 광고 차량 |

### 4.3 차량 패시브 (`carpassive.txt`)

적 차량이 갖는 패시브 행동 확률. 스테이지의 `carpassive` 인덱스로 참조:

| 레벨 | slow | explosion | slip | ads |
|------|------|-----------|------|-----|
| LV1 | 0 | 0 | 0 | 10 |
| LV2 | 1 | 1 | 1 | 10 |
| LV3 | 2 | 2 | 2 | 10 |
| ... | ... | ... | ... | ... |
| LV10 | 9 | 9 | 9 | 10 |

- 레벨이 높을수록 적 차량이 slow/explosion/slip 행동을 더 자주 함
- ads(광고 차량)는 모든 레벨에서 확률 10 고정

---

## 5. 아이템 시스템

### 5.1 인게임 아이템 종류

코드 정의(`Common.cs` - `Item` enum):

```csharp
public enum Item { NONE, BOLT, MUFFLER, NUT, OILCAN, PIPIE, WHEEL }
```

| 아이템 | 용도 |
|--------|------|
| OILCAN | 연료 보충 (게임 지속) |
| BOLT / MUFFLER / NUT / PIPE / WHEEL | 파츠 재료 (수집 후 스킬에 사용) |

### 5.2 아이템 등급 확률 (`itemprop.txt`)

스테이지의 `itemprob` 인덱스로 참조. 인덱스가 높을수록 고등급 아이템 등장 확률 증가:

| itemprob | 1등급 | 2등급 | 3등급 | 4등급 | 5등급 |
|----------|-------|-------|-------|-------|-------|
| 0 | 100% | 0% | 0% | 0% | 0% |
| 4 | 60% | 40% | 0% | 0% | 0% |
| 9 | 40% | 50% | 10% | 0% | 0% |
| 14 | 10% | 40% | 40% | 10% | 0% |
| 17 | 0% | 5% | 60% | 30% | 5% |
| 19 | 0% | 0% | 40% | 40% | 20% |

### 5.3 연료 드롭 확률 (`oilprop.txt`)

스테이지의 `oilprob` 인덱스로 참조:

| oilprob | 연료 없음 | 연료 1개 | 연료 2개 이상 |
|---------|-----------|-----------|--------------|
| 0 | 80% | 20% | 0% |
| 5 | 35% | 65% | 0% |
| 9 | 0% | 96% | 4% |
| 14 | 0% | 25% | 75% |
| 19 | 0% | 0% | ~100% |

---

## 6. 스킬 시스템 (`skilldata.txt`)

6종 스킬, 최대 10레벨 (11행 = 레벨 0~10):

```csharp
public enum SKILLTYPE { NONE, BOOSTER, SLOW, TIME, BUMPER, LUCKY, MAGNET, BOOSTER_SLOW }
```

| 레벨 | booster | slow | time | bumper | lucky | magnet | 강화 비용 |
|------|---------|------|------|--------|-------|--------|-----------|
| 0 | 0 | 10 | 7 | 0 | 0 | 0 | 0 |
| 1 | 0.5 | 9.5 | 6 | 10 | 2 | 0.2 | 180 |
| 5 | 2.5 | 6 | 2.7 | 45 | 20 | 0.89 | 420 |
| 10 | 5 | 3.5 | 0 | 70 | 45 | 1.4 | 0 (최대) |

| 스킬 | 효과 |
|------|------|
| booster | 속도 증가량 |
| slow | 적 차량 감속 지속 시간 |
| time | 시간 추가 (초) |
| bumper | 충돌 방어 수치 |
| lucky | 아이템 드롭 보너스 |
| magnet | 아이템 흡입 범위 |

---

## 7. 장애물 시스템 (`obstacle.txt`)

코드 정의(`Common.cs` - `ObstacleType` enum):

```csharp
public enum ObstacleType { NONE = -1, SPEEDBUMP = 0, OIL = 1, OBSTACLE = 2, NOOBS = 3 }
```

스테이지의 `obstacleindex`로 장애물 세트 선택:

| 인덱스 | 개수(num) | speedbump | oil | barrier | none |
|--------|-----------|-----------|-----|---------|------|
| 0 | 0 | 0 | 0 | 0 | 0 |
| 1 | 1 | 100 | 0 | 0 | 80 |
| 3 | 2 | 65 | 35 | 0 | 80 |
| 5 | 2 | 40 | 40 | 20 | 80 |
| 7 | 3 | 30 | 30 | 40 | 80 |
| 8 | 5 | 0 | 0 | 100 | 0 |
| 10 | 5 | 0 | 100 | 0 | 0 |
| 12 | 6 | 100 | 0 | 0 | 0 |

---

## 8. 게임오버 조건

코드 정의(`GameManager.cs` - `GameOverType` enum):

```csharp
public enum GameOverType { CAUSE_OIL, CAUSE_TIME, CAUSE_DESTORY, SUCCESS_GAME }
```

| 조건 | 설명 |
|------|------|
| CAUSE_OIL | 연료 고갈 |
| CAUSE_TIME | 제한 시간 초과 |
| CAUSE_DESTORY | 차량 파괴 (충돌 누적) |
| SUCCESS_GAME | 목표 점수 달성 클리어 |

---

## 9. 스테이지 타입 (stagetype)

코드 정의(`Common.cs` - `StageType` enum):

```csharp
public enum StageType { NONE=0, S_=1, S_T=2, S_O=3, S_O_T=4 }
```

스테이지 데이터에서 1→2→3→4→1→2→3→4 순서로 반복되며, 4개 스테이지가 하나의 그룹을 구성

---

## 10. 현지화 지원

코드 정의(`Common.cs` - `LANGUAGE` enum):

지원 언어: 기본, 한국어(KOR), 영어(ENG), 중국어 번체(CHI), 중국어 간체(ZHO),
이탈리아어(ITA), 스페인어(SPA), 포르투갈어(POR), 러시아어(RUS),
인도네시아어(IND), 일본어(JPN), 프랑스어(FRM), 독일어(GMH)

텍스트 데이터: `Assets/Resources/GameDataText/gametext.txt`

---

## 11. 주요 데이터 파일 경로

```
Excel/System.xlsm                                 → 게임 밸런스 원본 엑셀
Assets/Resources/GameDataText/stage.txt           → 100개 스테이지 정의
Assets/Resources/GameDataText/cartype.txt         → 12종 차량 타입
Assets/Resources/GameDataText/carpassive.txt      → 적 차량 패시브 행동 확률
Assets/Resources/GameDataText/carpassiveprob.txt  → 패시브 발동 확률
Assets/Resources/GameDataText/skilldata.txt       → 스킬 11단계 수치
Assets/Resources/GameDataText/obstacle.txt        → 장애물 세트 정의
Assets/Resources/GameDataText/block.txt           → 맵 블록 가중치
Assets/Resources/GameDataText/objectcnt.txt       → 차량 밀도 분포 확률
Assets/Resources/GameDataText/itemprop.txt        → 아이템 등급 확률
Assets/Resources/GameDataText/oilprop.txt         → 연료 드롭 확률
Assets/Resources/GameDataText/infinitemodedata.txt → 무한 모드 스테이지 시퀀스
Assets/Resources/GameDataText/multimodedata.txt   → 멀티 모드 블록 시퀀스
Assets/Resources/GameDataText/stagemappos.txt     → 스테이지별 맵 스크롤 위치
```
