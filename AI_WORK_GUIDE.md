# AI_WORK_GUIDE.md — DefaultsMod 프로젝트 가이드

> 작업 시작 시 프로젝트 README, 이 파일, RimWorldModBase 공통 개발 규칙을 순서대로 읽는다. C#·UI·빌드·문서·릴리스 작업은 해당 공통 SKILL.md도 읽는다.

이 문서는 DefaultsMod 고유의 구조와 주의사항만 기록한다. 공통 개발 규칙을 복사하지 않는다.

## 1. 프로젝트 개요

- 모드 이름: 1trickPwnyta's Defaults
- PackageId: defaults.1trickPwnyta
- 저장소: https://github.com/RimWorldLilly/DefaultsMod
- 개발 브랜치: experimental
- 지원 버전 메타데이터: RimWorld 1.7 only
- 주요 의존성: Harmony
- 1.7 빌드 대상: 1.7/Source/Source.csproj, .NET SDK 10
- 원작: 1trickPwnyta, https://github.com/1trickPwnyta/DefaultsMod

저장소에는 1.7 폴더만 유지한다. 구버전 폴더와 지원 메타데이터는 제거한다.

## 2. 구조와 핵심 파일

| 경로 | 역할 | 주의사항 |
|---|---|---|
| About/About.xml | 모드 식별자, 지원 버전, 아이콘, 설명 | PackageId와 원작자 표기를 유지한다. |
| 1.7/ | 유일한 지원 버전의 Def, 소스, DLL 및 리소스 | 모든 게임 코드와 리소스 변경은 이 폴더에 적용한다. |
| 1.7/Source/DefaultsMod.cs | 모드 초기화, Harmony 패치 등록, 설정 준비 완료 상태 | 독서 정책 안전 패치는 설정 worker 생성 전에 등록한다. |
| 1.7/Source/Policies/VanillaPolicyStore.cs | 바닐라 정책 스냅샷 보관 | ReadingPolicyDatabase는 Lazy로 생성한다. |
| 1.7/Source/Policies/ReadingPolicies/Patch_ReadingPolicyDatabase.cs | 독서 정책 데이터베이스 초기 생성 보호 및 기본 정책 복사 | ReadingPolicyDatabaseSafety 카테고리로 항상 먼저 패치한다. |
| 1.7/Source/Workers/DefaultSettingsCategoryWorker.cs | 설정 카테고리 카드 및 worker 공통 동작 | DoButton의 우측 상단 체크박스는 카테고리 활성 상태를 바꾼다. |
| 1.7/Source/UI/Dialog_MainSettings.cs | 메인 설정 화면, 검색, 카테고리 표시, 재시작 안내 | 활성 카테고리 변경 시 재시작 안내를 유지한다. |
| 1.7/Source/UI/Dialog_Common.cs | Defaults 공통 대화상자 | Defaults 대화상자끼리 겹칠 때만 뒤쪽 Defaults 창을 어둡게 한다. 바닐라 게임 메뉴 때문에 모드 설정창이 추가로 어두워지지 않게 한다. |
| 1.7/Source/Fishing/FishingUtility.cs | 낚시 구역 기본값 적용 | 최소 개체수 비율은 0%를 포함해 설정값 그대로 적용한다. |
| 1.7/Source/Fishing/Patch_ITab_Fishing.cs | Odyssey 낚시 탭 슬라이더 하한 | 수역별 10마리 하한 계산에 쓰이는 10f만 0f로 변경한다. 다른 UI 간격 상수는 변경하지 않는다. |
| 1.7/Defs/ | 설정 카테고리와 개별 설정 Def | workerClass/defName과 실제 C# 형식이 일치해야 한다. |
| 1.7/Languages/ | 게임 내 번역 | Korean은 현재 추가한 체크박스 키만 부분 번역한다. |
| Build.bat | 1.7 로컬 Release 빌드 | 실제 프로젝트 경로는 1.7/Source/Source.csproj다. |
| .github/workflows/build.yml | 1.7 CI 빌드와 DLL 갱신 | 성공한 경우에만 1.7 DLL을 커밋한다. |
| Deploy-Experimental.ps1, Deploy-Master.ps1 | 로컬 배포 사본 구성 | 루트 공통 파일과 1.7 폴더만 배포한다. |

## 3. 초기화 흐름과 정책 동작

### Defaults 초기화

DefaultsModInitializer의 초기화 순서는 중요하다.

1. Harmony 인스턴스를 만든다.
2. ReadingPolicyDatabaseSafety 패치를 먼저 적용한다.
3. DefaultsSettings.PreLoadSettings()로 category worker와 초기 기본값을 준비한다.
4. ModSettings를 읽고 신규 Def를 처리한다.
5. SettingsInitialized를 true로 설정한다.
6. 나머지 비분류 패치와 활성 카테고리별 패치를 등록한다.

안전 패치를 설정 worker 생성 뒤로 이동하면 초기 독서 정책 생성에서 동일한 NullReferenceException이 재발할 수 있다.

### ReadingPolicyDatabase null 보호

바닐라 ReadingPolicyDatabase.GenerateStartingPolicies()는 모든 ThingDef에 thingClass가 있다고 가정하고 Book 파생 여부를 검사한다. 일부 모드의 ThingDef에서 thingClass == null이면 SameOrSubclassOf<Book>() 호출에서 NullReferenceException이 발생한다.

- VanillaPolicyStore의 독서 정책 DB를 다른 정책 DB와 함께 즉시 생성하지 않는다.
- ReadingPolicyDatabase는 Lazy 초기화로 미룬다.
- GenerateSafeStartingPolicies는 thingClass != null 확인 후 Book 타입을 검사한다.
- 안전 패치는 설정 준비 전, 정책 카테고리가 비활성화된 경우, 바닐라 정책 스냅샷 생성 중에 안전한 기본 정책을 생성한다.
- 설정 준비 완료 후 Policies 카테고리가 활성화된 경우에만 저장된 Defaults 독서 정책을 새 게임 DB로 복사한다.

이 가드 로직을 제거하거나 Harmony 등록 순서를 뒤로 옮기지 않는다.

### 설정 카테고리 체크박스

메인 설정 화면의 각 카테고리 타일 우측 상단 체크박스는 DefaultSettingsCategoryWorker.disabled를 반전한다. canDisable=false인 General 카테고리에는 체크박스를 표시하지 않는다. 카테고리 활성 상태는 기존 ModSettings 저장 경로를 사용하며, 변경 후 재시작 안내는 Dialog_MainSettings.PreClose()에서 처리한다.

기존 우클릭 활성/비활성 메뉴는 호환 조작으로 유지한다.

## 4. 정책 초기화 및 신규 Def 처리

### HandleNewDefs의 비동기 초기화 예외

- 사용자 로그의 Defaults.Policies.DefaultSettingsCategoryWorker_Policies.HandleNewDefs 예외를 1.7/Assemblies/Defaults.dll의 IL과 대조했다.
- 로그 토큰 0x060001F1의 메서드 본문에서 +0xCE 부근은 defaultFoodPolicies 필드를 읽고 열거자를 얻는 루프 진입부다. 해당 리스트가 null이면 foreach의 GetEnumerator 호출에서 NullReferenceException이 발생한다.
- HandleNewDefs 진입 시 EnsurePolicyCollections()를 호출해 정책 목록과 잠금 집합을 확인한다. null/빈 컬렉션은 바닐라 기본 정책으로 복구하고, null 항목은 제거한다.
- 각 정책과 ThingFilter 참조를 개별 확인한다. 선택적 ThingCategoryDefOf 및 Nutrition Def 참조도 null-safe하게 처리한다.
- ValidateDrugPolicies는 PostLoadInit이 아니거나 정책 목록이 없을 때 즉시 반환하고, null 정책·항목·약물 참조를 건너뛴다.
- ReadingPolicyDatabaseSafety Harmony 패치 선등록과 Lazy 독서 정책 DB 초기화는 그대로 유지한다.

### 저장 구역 ThingFilter의 누락 Def 처리

- `DefaultSettingsCategoryWorker_Storage.ExposeCategorySettings`는 `Scribe_Collections.Look`를 호출하기 전에 현재 저장 카테고리 XML 전체를 재귀 탐색한다. 따라서 사용자 저장 설정의 컬렉션을 역직렬화하기 시작하기 전에 누락된 참조를 제거한다.
- 같은 재귀 정리 함수는 `ZoneType.ExposeData`에서도 사용해 직접 역직렬화되는 저장 구역 객체를 보호한다. 중첩 위치가 달라져도 `thingDefs`와 `disallowedThingDefs`는 `ThingDef`, `categories`와 `disallowedCategories`는 `ThingCategoryDef`, `specialFiltersToAllow`와 `specialFiltersToDisallow`는 `SpecialThingFilterDef`의 DefDatabase와 대조해 존재하지 않는 항목만 제거한다.
- `exceptedThingDefs`는 ThingFilter 저장 키가 아니므로 사용하지 않는다. 특정 모드나 DefName에 종속된 예외 처리를 추가하지 않고, 유효한 허용·제외 설정은 그대로 복원한다.

## 5. 1.7 빌드 설정

1.7/Source/Source.csproj는 SDK 스타일 프로젝트이며 net10.0을 대상으로 한다. 소스 파일은 SDK 기본 C# 파일 탐색으로 포함한다.

참조 기준:
- RimWorld 루트의 Assembly-CSharp.dll
- RimWorld 루트의 UnityStubs.dll
- Steam Workshop Harmony 3.0의 2009463077/1.7/Assemblies/0Harmony.dll

UnityEngine.CoreModule.dll을 별도로 추가하지 않는다. 게임 DLL은 RimWorldWin64_Data/Managed가 아닌 게임 설치 루트에서 찾는다. 프로젝트의 기본 GameRoot 상대경로는 1.7/Source 위치를 기준으로 계산한다.

로컬 빌드는 모드 루트에서 Build.bat을 실행한다. GitHub Actions는 베이스 저장소의 dll/에서 참조 DLL을 가져와 같은 프로젝트를 빌드한다. DLL이 변경된 경우에만 산출 DLL, About PATCH(해당 빌드 커밋까지의 누적 커밋 수), CHANGELOG를 같은 커밋으로 갱신한다. 빌드 실패, DLL 생성 실패, DLL 변경 없음 상태에서는 커밋하지 않는다.

## 6. UI와 번역 주의사항

- 설정 카테고리 타일의 체크박스는 Widgets.Checkbox를 사용한다. 체크박스 입력이 타일의 좌클릭 창 열기 이벤트로 전파되지 않도록 한다.
- 비활성 오버레이를 그린 뒤 체크박스를 그려 비활성 상태에서도 다시 켤 수 있도록 유지한다.
- General 카테고리(canDisable=false)는 체크박스 대상이 아니다.
- 체크박스 번역 키: Defaults_UseCategory, Defaults_UseCategoryTip.
- English는 기본 번역을 추가했고 Korean은 두 키의 부분 번역만 제공한다.

## 7. 알려진 제한과 테스트

- 이 저장소의 유일한 빌드·배포 타깃은 RimWorld 1.7이다. 1.5 및 1.6 폴더는 저장소에서 제거되었다.
- 식물 유형 선택 기능의 구현은 `1.7/Source/Misc/PlantType/`에 있다. 구형 `1.7/Source/PlantType/PlantTypeUtility.cs`는 이전 설정 시스템의 `DefaultsSettings.DefaultPlantType`을 참조하는 중복 코드였으므로 제거했다. 동일 이름의 중복·구형 소스를 다시 추가하지 않는다.
- 코드 정적 검토, CI 컴파일, 실제 게임 실행 및 UI 확인은 서로 다른 검증 단계다. 각 결과를 분리해 기록한다.
- 읽기 정책 문제는 여러 모드가 등록한 ThingDef 중 thingClass가 null인 항목으로 재현될 수 있다.
- 화면 검증 시 모든 카테고리 체크박스, 비활성 카테고리 재활성화, 재시작 안내, Policies 카테고리 비활성화 상태의 새 게임 생성을 확인한다.

## 8. 사용자 확정 사항

- RimWorld 1.7을 신규 개발·빌드의 기준으로 사용한다.
- 베이스 저장소의 DLL 경로 및 프로젝트 규칙을 따른다.
- 프로젝트 파일명은 실제 저장소에 있는 Source.csproj이며 Mod.csproj라고 가정하지 않는다.
- 구버전 폴더를 다시 추가하지 않는다. 모든 버전 메타데이터와 배포 스크립트는 1.7만 대상으로 유지한다.
- 코드나 문서 변경 시 About 버전과 CHANGELOG를 같은 커밋에서 갱신한다.


### 낚시 구역 최소 개체수 기준

- `FishingZoneOptions.DefaultFishTargetPopulation`은 0~1 비율로 저장하며 0은 유효한 설정값이다.
- `FishingUtility.SetDefaultFishingZoneSettings`는 수역별 10마리 하한을 추가하지 않고 `Mathf.Clamp01(options.DefaultFishTargetPopulation)`로 설정값을 적용한다. 따라서 0%는 실제 0%다.
- `Patch_ITab_Fishing`은 Odyssey의 `ITab_Fishing.FillTab`에서 `10f / waterBody.MaxPopulation` 계산에 사용되는 10f 상수 하나만 0f로 바꿔 낚시 탭 슬라이더도 0%까지 허용한다. 다른 10f 레이아웃 간격 상수는 변경하지 않는다.
- transpiler가 대상 상수를 정확히 하나 찾지 못하면 원본 코드를 유지하고 경고를 기록한다. RimWorld/Odyssey 업데이트 후 이 경고가 발생하면 실제 IL을 확인한 뒤 패턴을 갱신한다.
- 반복 모드가 DoForever이고 최소 개체수 비율이 0%이면 개체수 하한으로 낚시를 중단하지 않으며, 해당 수역의 물고기 개체수가 0이 될 때까지 계속할 수 있다. 낚시 금지, 얼음, 유효 셀 등 그 밖의 바닐라 조건은 그대로 적용된다.

### Defaults 설정창 중첩 표시

- `Dialog_Common.LateWindowOnGUI`는 다른 `Dialog_Common`이 위에 쌓인 경우에만 뒤쪽 Defaults 창을 어둡게 한다.
- 바닐라 게임 메뉴나 다른 모드의 창이 최상단이라는 이유만으로 Defaults 설정창 전체에 추가 검은 오버레이를 그리지 않는다.
