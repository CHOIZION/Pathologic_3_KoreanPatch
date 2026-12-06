# Pathologic 3 한국어 패치 (Korean Localization & Font/Subtitle Fix)

*Pathologic 3*의 비공식 한국어 패치 백업 및 소스코드 저장소입니다.  
러시아어 원문(`RU`)을 1차 기준으로, 공식 영문(`EN`)을 2차 교차 검증하여 전체 대사·UI·자막·생각의 구름·마음의 궁전을 전수 윤문했으며, 한글 폰트 렌더링 및 영상 컷신 자막 버그를 수정하는 BepInEx 플러그인(`v1.2.0`) 소스코드를 함께 제공합니다.

> **주의**: 이 저장소에는 원작 게임의 저작권 파일(`Russian*.txt`, `English*.txt` 등) 및 상용/OS 폰트 파일(`malgun.ttf` 등)이 포함되어 있지 않습니다.

---

## 주요 개선 사항

1. **러시아어 원문 기반 전수 3자 대조 윤문 (RU + EN + KO)**
   - 활성 대화(`Dialogs2` + `Prologue.Dialogs`) **33,399행** 전수 검토 및 문학 윤문 (**4,062행** 정밀 개선)
   - `Clouds2` (4,660행) 및 `MindPalace` (2,773행) 전수 검토 (**895행** 정밀 개선)
   - 직역투·관용구 오역·조사 오류(`은/는·이/가·을/를·와/과`) 전수 교정 (**오류 0건**)
2. **화자·장면별 말투(경어/반말/하게체) 일관성 통일**
   - 767개 대화 장면 전수 분석 및 1·2차 말투 대수술 (**5,300행** 이상 교정)
   - 동일 선택지 화면 내 말투 충돌 **88.3% 감소** (인트로/프롤로그 충돌 `0건`)
3. **라틴어·고전어 괄호 병기 전수 보강**
   - 대화·UI·자막 전반의 라틴어/고전어/의학 라틴어 **316행**에 `라틴어 (한국어 뜻)` 괄호 병기 추가
4. **전용 BepInEx 플러그인 (`Pathologic3KoreanFont` v1.2.0)**
   - **3D 추론(Deduction) 화면 한글 미출력 수정**: `TMP_SubMeshUI.get_materialForRendering` / `TextMeshProProjectedTextDataSetupperUGUI.Revalidate` / `TMP_MaterialManager.GetFallbackMaterial` Harmony 패치
   - **영상 컷신(`.webm`) 한국어 자막 수정**: `VideoWindow.ComputeSubtitles` Harmony 패치로 영어·러시아어 음성 모두 타임스탬프 동기화된 한국어 자막 출력
   - **자동 한글 폰트 폴백**: Windows 기본 `맑은 고딕(malgun.ttf)` 자동 로드 및 `BepInEx/plugins/KoreanFont/korean.ttf` 커스텀 폰트 우선 지원

---

## 저장소 구조

```text
.
├── localization/
│   ├── Korean.txt                 # UI / 퀘스트 / 아이템 / 생각의 지도 (8,831행)
│   ├── Korean_Dialogs.txt         # 전체 대화 / 생각의 구름 / 마음의 궁전 (52,710행)
│   ├── Korean_Subtitles.txt       # 인게임 음성 및 컷신 자막 (6,654행)
│   └── Data/
│       ├── Languages.txt          # 언어 목록 (Korean 등록)
│       ├── Subtitles.txt          # 자막 언어 목록 (Korean 등록)
│       └── Replicas.txt           # 음성 언어 목록 (English, Russian)
├── plugin/
│   ├── src/
│   │   └── KoreanFontPlugin.cs    # BepInEx 플러그인 v1.2.0 C# 소스코드
│   ├── bin/
│   │   └── Pathologic3KoreanFont.dll
│   └── build_plugin.ps1           # Windows csc.exe 재현 빌드 스크립트
├── docs/
│   ├── GLOSSARY.md                # 통일 용어집
│   └── CHANGELOG.md               # 작업 내역 및 QA 검증 요약
├── SHA256SUMS.txt                 # 최종 배포 파일 무결성 해시
└── README.md
```

---

## 설치 방법

### 방법 A: 배포용 압축파일 사용 (권장)
1. 릴리스의 `Pathologic3_Korean_Patch_Final.zip`을 다운로드합니다.
2. Steam의 `Pathologic 3` 설치 폴더에 그대로 덮어씌워 압축 해제합니다.
3. 게임 실행 후 설정에서 **언어 / 자막을 한국어**로 선택합니다.

### 방법 B: 이 저장소에서 수동 설치
1. 게임 폴더에 [BepInEx 5 (x64)](https://github.com/BepInEx/BepInEx/releases)를 설치합니다.
2. `plugin/bin/Pathologic3KoreanFont.dll`을 `Pathologic 3/BepInEx/plugins/KoreanFont/`에 복사합니다.
3. `localization/` 안의 모든 파일(`Korean*.txt` 및 `Data/*.txt`)을 `Pathologic 3/Pathologic3_Data/StreamingAssets/Localizations/`에 복사합니다.
4. (선택) 원하는 한글 폰트를 사용하려면 `.ttf` 파일을 `Pathologic 3/BepInEx/plugins/KoreanFont/korean.ttf`로 넣습니다.

---

## 플러그인 직접 빌드 방법

Windows 환경에서 .NET Framework 4.x `csc.exe`로 추가 SDK 설치 없이 바로 빌드할 수 있습니다.

```powershell
cd plugin
.\build_plugin.ps1 -GameDir "C:\Program Files (x86)\Steam\steamapps\common\Pathologic 3"
```

---

## 라이선스 및 안내
- 본 프로젝트는 팬 제작 비공식 한국어 패치이며, *Pathologic 3*의 모든 저작권은 **Ice-Pick Lodge** 및 권리자에게 있습니다.
- 플러그인 소스코드(`plugin/src/KoreanFontPlugin.cs`)는 자유롭게 참고·수정·재배포할 수 있습니다.
