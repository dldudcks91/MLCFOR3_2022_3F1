# MLCfor3 아트문서
> 아트 리소스 구조 및 아트 가이드

---

## 1. 아트 방향성

| 항목 | 내용 |
|------|------|
| 스타일 | 로우 폴리(Low Poly) 기반 하이퍼캐주얼 |
| 시점 | 탑뷰 3인칭 (위에서 내려다보는 시점) |
| 색감 | 밝고 채도 높은 컬러, 심플한 형태 |
| 차량 | 로우 폴리 자동차 모델 (FBX) |
| 환경 | 로우 폴리 도시/사막/자연 배경 |
| UI | 플랫 디자인, NGUI 아틀라스 기반 |

---

## 2. 전체 아트 리소스 폴더 구조

```
Assets/
├── Resources/                    ← 런타임 로드 리소스 (핵심 아트)
│   ├── Atlas/                    ← UI 스프라이트 아틀라스
│   ├── Animations/               ← 애니메이션 클립
│   ├── Font/                     ← 게임 내 폰트
│   ├── Materials/                ← 공유 재질(Material)
│   ├── RenderTexture/            ← 차고/프롤로그/튜토리얼 렌더 텍스처
│   ├── Prefabs/                  ← 완성된 게임 오브젝트 프리팹 (168개)
│   └── Mapresources/             ← 맵 전용 아트 리소스
│       ├── FBX/                  ← 맵 3D 모델
│       ├── Material/             ← 맵 전용 재질
│       ├── Prefabs/              ← 맵 블록 프리팹
│       └── Texture/              ← 맵 텍스처
│
├── Police_Car/                   ← 경찰차 3D 모델
├── SmallCars_Offroad/            ← 오프로드 소형차 모델 세트
├── SmallCars_WRC/                ← WRC 레이싱카 모델 세트
│
├── UITexture/                    ← UI 전용 텍스처 원본
├── Font/                         ← 폰트 원본
├── Materials/                    ← 프로젝트 공유 재질
├── Shader/                       ← 커스텀 셰이더
│
├── AnimationController/          ← Animator Controller 파일
│
├── Confetti FX/                  ← 색종이 파티클 이펙트
├── Dust Particles/               ← 먼지/타이어 스모크 파티클
├── Particle Ribbon by Moonflower Carnivore/ ← 리본 이펙트
├── Water Animation_New/          ← 물 애니메이션 셰이더
├── Water FX Particles/           ← 물 스플래시 파티클
├── Lens Flares/                  ← 렌즈 플레어 이펙트
├── Selected Effect --- Outline/  ← 오브젝트 아웃라인 이펙트
│
├── Low Poly Landscape Set/       ← 로우 폴리 자연 지형 세트
├── Low Poly Desert Starter Kit/  ← 로우 폴리 사막 환경
├── 3LE Low Poly Cloud Pack/      ← 로우 폴리 구름
├── Adorable 3D/                  ← 귀여운 스타일 3D 모델
├── Hyperbit Arsenal/             ← 로우 폴리 소품/공구 세트
├── Gem/                          ← 보석/아이템 모델
│
└── _MK/                          ← MK 커스텀 셰이더/에셋
```

---

## 3. 3D 차량 모델

### 3.1 플레이어 차량

**차량 타입:** 12종 (A_1 ~ F_2 등급)

프리팹 위치: `Assets/Resources/Prefabs/Charecter/`

| 등급 | 특징 | 용도 |
|------|------|------|
| A_1, A_2 | 최고 등급, 고퀄리티 디자인 | 최종 목표 차량 |
| B_1, B_2 | 스포츠카 스타일 | 중상위 차량 |
| C_1, C_2 | 튼튼한 외형 | 중위 차량 |
| D_1, D_2 | 밸런스 외형 | 중위 차량 |
| E_1, E_2 | 경량 스타일 | 초중반 차량 |
| F_1, F_2 | 입문 스타일 | 시작 차량 |

### 3.2 적 차량 모델

프리팹 위치: `Assets/Resources/Prefabs/EnemyCharecter/`
- `LowEnemyCar/`: 저사양 기기용 단순화 모델

**특수 차량:**
- **경찰차**: `Assets/Police_Car/police_car.fbx` (231KB FBX)
- **앰뷸런스**: EnemyCharecter 폴더 내 별도 모델
- **광고 차량**: EnemyCharecter 폴더 내 별도 모델

### 3.3 외부 차량 에셋

| 폴더 | 내용 | 특징 |
|------|------|------|
| `SmallCars_Offroad/` | 오프로드 소형차 세트 | 비포장도로 스타일 |
| `SmallCars_WRC/` | WRC 레이싱카 세트 | 레이싱 스타일 |

### 3.4 차량 파츠 모델

프리팹 위치: `Assets/Resources/Prefabs/Parts/`

6종 파츠 슬롯 각각의 3D 모델:
- 부스터 (Booster)
- 스포일러 (Spoiler)
- 범퍼 (Bumper)
- 휠 (Wheel)
- 안테나 (Antenna)
- 자석 (Magnet)

---

## 4. 맵 및 환경 아트

### 4.1 맵 리소스 구조

```
Assets/Resources/Mapresources/
├── FBX/          ← 맵 구성 3D 모델 (건물, 도로, 소품)
├── Material/     ← 맵 전용 재질 (도로 색, 건물 색 등)
├── Prefabs/      ← 조립된 맵 블록 프리팹
└── Texture/      ← 맵 텍스처 (타일, 디칼 등)
```

### 4.2 맵 블록 프리팹

`Assets/Resources/Prefabs/map/`

- 도로 블록, 커브, 교차로 등 단위 조각
- 블록들이 조합되어 스테이지 맵 구성
- `block.txt` 데이터와 1:1 매칭

### 4.3 환경 에셋 세트

| 에셋 | 사용 환경 | 위치 |
|------|-----------|------|
| Low Poly Landscape Set | 자연/초원 배경 | `Assets/Low Poly Landscape Set/` |
| Low Poly Desert Starter Kit | 사막/건조 배경 | `Assets/Low Poly Desert Starter Kit/` |
| 3LE Low Poly Cloud Pack | 하늘 구름 | `Assets/3LE Low Poly Cloud Pack/` |
| Adorable 3D | 귀여운 소품 | `Assets/Adorable 3D/` |
| Hyperbit Arsenal | 도구/장애물 소품 | `Assets/Hyperbit Arsenal/` |

### 4.4 소품 (Props)

`Assets/Resources/Prefabs/Probs/`

도로 주변에 배치되는 장식 오브젝트들 (나무, 가로등, 표지판 등)

### 4.5 구름 오브젝트

`Assets/Resources/Prefabs/Cloud/`
- 배경 장식용 구름 프리팹
- `Assets/Scripts/InGame/CloudManager.cs`로 동적 생성

---

## 5. 이펙트 (VFX)

### 5.1 파티클 이펙트

| 폴더 | 이펙트 | 사용 시점 |
|------|--------|-----------|
| `Confetti FX/` | 색종이 터짐 | 스테이지 클리어, 목표 달성 |
| `Dust Particles/` | 먼지/타이어 흙먼지 | 주행 중, 오프로드 구간 |
| `Particle Ribbon/` | 리본 궤적 | 부스터/스킬 사용 시 |
| `Water FX Particles/` | 물 스플래시 | 물웅덩이 통과 시 |
| `Lens Flares/` | 렌즈 플레어 | 태양광, 라이트 연출 |
| `Selected Effect --- Outline/` | 아웃라인 강조 | UI에서 차량/아이템 선택 시 |

이펙트 프리팹 위치: `Assets/Resources/Prefabs/Effect/`

스크립트 연동: `Assets/Scripts/Effect/`

### 5.2 물 애니메이션

`Assets/Water Animation_New/`
- 셰이더 기반 물 표면 애니메이션
- 강, 웅덩이 등 수면 표현

---

## 6. UI 아트

### 6.1 UI 아틀라스

`Assets/Resources/Atlas/`

- NGUI 스프라이트 아틀라스 방식
- 여러 UI 이미지를 하나의 텍스처로 합친 아틀라스 파일
- 아틀라스 단위로 UI 화면/테마별 관리

### 6.2 UI 텍스처 원본

`Assets/UITexture/`

- 버튼, 아이콘, 배경판, 프레임 등 UI 원본 이미지
- PNG 포맷, 아틀라스 팩킹 전 원본 파일

### 6.3 폰트

`Assets/Resources/Font/`, `Assets/Font/`

- 게임 내 사용 폰트 파일 (TTF/OTF → Unity Font Asset)
- 점수, 재화, 스테이지 번호, 팝업 텍스트 등에 사용

### 6.4 UI 프리팹

`Assets/Resources/Prefabs/UI/`

- 팝업, HUD, 버튼 조합 등 완성된 UI 프리팹

### 6.5 렌더 텍스처 (차량 프리뷰)

`Assets/Resources/RenderTexture/`

```
RenderTexture/
├── Garage/        ← 차고 화면에서 차량 3D 프리뷰 렌더
├── Prologue/      ← 프롤로그 연출용 렌더 텍스처
└── Tutorial/      ← 튜토리얼 화면 차량 렌더 텍스처
```

- 차량을 별도 카메라로 렌더링 → UI에 텍스처로 표시하는 방식

---

## 7. 애니메이션

### 7.1 애니메이션 파일

`Assets/Resources/Animations/`

- 차량 주행 애니메이션 (바퀴 회전 등)
- UI 연출 애니메이션 (팝업 등장, 보상 연출)
- 파티클 애니메이션

### 7.2 Animator Controller

`Assets/AnimationController/`

- Unity Animator Controller (.controller) 파일
- 애니메이션 상태 머신 정의 (차량, UI, 이펙트 등)

---

## 8. 셰이더

`Assets/Shader/`, `Assets/_MK/`

| 폴더 | 내용 |
|------|------|
| `Shader/` | 프로젝트 커스텀 셰이더 |
| `_MK/` | MK Glow 등 외부 셰이더 패키지 |
| `Water Animation_New/` | 물 표면 커스텀 셰이더 |

### 주요 셰이더 용도
- 로우 폴리 차량/환경 셰이더 (라이팅 단순화)
- 아웃라인 셰이더 (Selected Effect)
- 물 표면 셰이더

---

## 9. 재질 (Material) 구조

| 위치 | 내용 |
|------|------|
| `Assets/Materials/` | 프로젝트 공유 재질 |
| `Assets/Resources/Materials/` | 런타임 로드 재질 |
| `Assets/Resources/Mapresources/Material/` | 맵 전용 재질 |

---

## 10. 인게임 아이템 모델

`Assets/Resources/Prefabs/Item/`

- 연료 캔, 파츠 아이템, 콤보 아이템 등
- 도로 위에 스폰되는 수집 아이템 오브젝트

`Assets/Gem/`

- 보석 형태 아이템 모델 (등급별 색상 차별화)

---

## 11. 표시 오브젝트 (Indicator)

`Assets/Resources/Prefabs/IndigateObj/`

- 목표 지점, 방향 화살표, 경고 표시 등
- HUD와 연동되는 월드 스페이스 UI 요소

---

## 12. 씬별 라이팅 데이터

씬 파일과 같은 이름의 폴더에 라이팅 데이터 저장:

| 씬 | 라이팅 데이터 위치 |
|----|-------------------|
| `InGame.unity` | `Assets/Scenes/InGame/` |
| `NextStageScene.unity` | `Assets/Scenes/NextStageScene/` |
| `Tutorial.unity` | `Assets/Scenes/Tutorial/` |

- Baked 라이트맵 포함
- 인게임 씬은 퍼포먼스를 위해 라이트맵 베이킹 적용

---

## 13. 아트 리소스 경로 요약

```
Assets/Resources/Prefabs/Charecter/          → 플레이어 차량 프리팹
Assets/Resources/Prefabs/EnemyCharecter/     → 적 차량 프리팹
Assets/Resources/Prefabs/LowEnemyCar/        → 저사양 적 차량
Assets/Resources/Prefabs/Parts/              → 차량 파츠 모델
Assets/Resources/Prefabs/Item/               → 아이템 오브젝트
Assets/Resources/Prefabs/Obstacle/           → 장애물 오브젝트
Assets/Resources/Prefabs/Effect/             → VFX 이펙트
Assets/Resources/Prefabs/map/                → 맵 블록
Assets/Resources/Prefabs/Probs/              → 환경 소품
Assets/Resources/Prefabs/UI/                 → UI 프리팹
Assets/Resources/Atlas/                      → UI 스프라이트 아틀라스
Assets/Resources/Font/                       → 폰트
Assets/Resources/Animations/                 → 애니메이션
Assets/Resources/Materials/                  → 공유 재질
Assets/Resources/RenderTexture/              → 차량 프리뷰 렌더 텍스처
Assets/Resources/Mapresources/               → 맵 아트 리소스 전체
Assets/Police_Car/                           → 경찰차 FBX
Assets/SmallCars_Offroad/                    → 오프로드 차량 에셋
Assets/SmallCars_WRC/                        → WRC 레이싱카 에셋
Assets/UITexture/                            → UI 이미지 원본
Assets/Shader/                               → 커스텀 셰이더
Assets/AnimationController/                  → Animator Controller
Assets/Confetti FX/                          → 색종이 이펙트
Assets/Dust Particles/                       → 먼지 파티클
Assets/Low Poly Landscape Set/               → 자연 환경 에셋
Assets/Low Poly Desert Starter Kit/          → 사막 환경 에셋
Assets/3LE Low Poly Cloud Pack/              → 구름 에셋
```
