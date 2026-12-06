# Changelog & QA Report

## Final Release (2026-12-07)

### 1. 엔진 / 플러그인 (`Pathologic3KoreanFont` v1.2.0)
- 3D 추론(Deduction) 화면 내 `TMP_SubMeshUI` 및 `TextMeshProProjectedTextDataSetupperUGUI` 한글 투명화/미출력 버그 해결
- `.webm` 영상 컷신 자막이 영어·러시아어 음성 모두에서 한국어로 정상 동기화되도록 `VideoWindow.ComputeSubtitles` Harmony 패치 추가
- 누락 컷신 키(`Videos.Korean.cutscene_intro_station.Name`, `Videos.Korean.cutscene_simon2.Name`) 보완 및 `Data/Replicas.txt` 정리

### 2. 번역 품질 전면 대수술
- **화자별 말투 일관성 통일 (Pass 1 + Pass 2)**: 767개 장면 전수 점검, **5,300행** 교정, 동일 선택지 화면 내 말투 충돌 1,493건 -> 175건(-88.3%, 인트로/프롤로그 0건)
- **전 파일 교차 용어 통일**: UI·대화·구름·마음의 궁전 간 불일치 용어(진료 기록부, 조사관, 소장, 전철수, 방부 처리사, 미아스마, 포고령, 인명 등) 전수 통일
- **Track 1 (관용구·지뢰 구간) + Track 2 (`Clouds2` + `MindPalace` 전수)**: 1,047행 RU+EN+KO 3자 윤문
- **Track 3 (`Dialogs2` + `Prologue.Dialogs` 33,399행 전수)**: 46개 샤드 전수 RU+EN+KO 문학·정확도 윤문 (**4,062행** 개선)
- **인게임 피드백 최종 보완**:
  - 티무르 대사 포함 `"알겠나,"`(`Знаешь,`) 직역투 4건 교정
  - 전체 대화·UI·자막의 모든 라틴어·고전어 구절 **316행**에 `라틴어 (한국어 뜻)` 괄호 병기 추가

### 3. 최종 QA 검증 지표
- **인코딩/포맷**: UTF-8 with BOM + CRLF (`Korean.txt` 8,831행 / `Korean_Dialogs.txt` 52,710행 / `Korean_Subtitles.txt` 6,654행)
- **구문/태그/줄바꿈/키릴 잔존/AI 메모 오류**: `0건`
- **한국어 조사 오류(`은/는·이/가·을/를·와/과·으로/로`)**: 3개 파일 전체 `0건`
- **확정 용어집 회귀 / 실제 말투 회귀**: `0건`
