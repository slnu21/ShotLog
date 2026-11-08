# ShotLog — Microsoft Store(MSIX) 출시 체크리스트

이 문서는 ShotLog를 **MSIX 패키지**로 Microsoft Store에 올리기 위한 단계별 가이드입니다.
코드/패키징 준비물은 이미 리포지토리에 포함돼 있고(아래 "이미 완료" 참고), 나머지는 Partner Center 행정 + VS에서의 빌드/서명입니다.

> 근거: Store는 MSIX를 **무료로 재서명·자동업데이트·클린 설치** 처리하므로 유료 코드서명 인증서가 필요 없습니다.
> 풀트러스트 데스크톱 앱은 Medium IL로 일반 Win32 파일 접근이 되므로 `picturesLibrary`/`broadFileSystemAccess`는 **선언하지 않습니다**(후자는 오히려 심사 가중). 스크린샷을 다루므로 **개인정보처리방침 URL은 필수**입니다(Store 정책 10.5).

---

## 게시 이력

| 버전 | 제출 | 인증 통과 | 게시 | 비고 |
|---|---|---|---|---|
| 1.5.0.0 | — | — | — | 온보딩 · 모자이크/블러 · CapturedAt. 준비 완료(2026-11-08), 미제출 |
| 1.4.0.0 | 2026-07-21 | 2026-07-21 | 2026-07-21 | 단축키 레코더. 게시 완료 |
| 1.3.0.0 | 2026-07-17 | 2026-07-17 | 2026-07-17 | 견고성 릴리스. 게시 완료 |
| 1.2.0.0 | 미기록 | 2026-07-05 | 2026-07-05 | 증분 빌드가 패키지 Identity를 캐시해 업로드 1회 거부 → 클린 리빌드로 해결(**§8**) |
| 1.1.0.0 | 미기록 | 미기록 | 게시됨 | 게시 사실만 확인(`aef2dbc`). 날짜는 당시 기록되지 않음 |
| 1.0.0.0 | 미기록 | 미기록 | 게시됨 | 첫 출시. 로컬 `.msixupload` 빌드 검증은 2026-06 |

> 새 버전을 낼 때마다 이 표 맨 위에 한 줄 추가하고, **제출·인증 통과·게시 시점마다 그 자리에서** 날짜를 채운다.
> (1.0.0.0~1.2.0.0의 "미기록"이 이 표를 만든 이유다 — 나중에 되짚으려니 남은 게 없었다.)
> revision(4번째 자리)은 항상 `0`(§8).

---

## 🚧 1.5.0.0 업데이트 (준비 완료 · 미제출)

**온보딩 + 모자이크/블러 + 캡처 시각.** 「제품 방향 (2026-11-07)」(조회 대비 전환 낮음 → 리스팅 + 설치 후 이탈)의 1.5.0 세 항목. 경위는 `docs/개발로그/2026-11-08-0{1,2,3}-*.md`.

- **버전 1.5.0.0** — 세 곳 동기화(`ShotLog.csproj`, `app.manifest`, `Package.appxmanifest`). revision `0`. SemVer minor: 새 기능(모자이크·블러, 첫 실행 환영 창, 트레이 "단축키 안내")과 동작 변경(`CapturedAt` = 캡처 시각).
- **What's new**: `listing.md` 의 한/영 **"What's new — v1.5.0"** 을 Partner Center "이번 업데이트의 새로운 기능" 칸에 그대로.
- **스크린샷**: ② `02-annotate` 를 **모자이크 장면**으로 교체(이메일·카드번호를 실제 `Redactor.Pixelate` 로 가림, 캡션 "가릴 건 가리고 / 짚을 건 짚고"). ① `01-capture` 와 히어로는 QuickNote 라벨이 고정 시드 시각을 쓰게 되면서 바뀜(내용 동일). 언어별 5장 + 히어로를 **전부 다시 업로드**.
- **리스팅 본문**: 주요 기능에 "모자이크·블러" 한 줄 추가(한/영). 짧은 설명·검색어는 변경 없음.
- **의존성/라이선스**: 배포물 변화 없음. 새로 생긴 xUnit 패키지(`tests/ShotLog.Tests`)는 테스트 전용이라 MSIX 에 들어가지 않는다 → `THIRD-PARTY-NOTICES` 수정 불필요.
- **매니페스트 구조·capability 변화 없음** → 사이드로드는 선택, **§6 WACK 1회 권장**.
- ⚠️ **§8 클린 리빌드 필수** — `src\ShotLog\{obj,bin}` · `src\ShotLog.Package\{obj,bin,AppPackages}` 제거 후 §4. 번들 내부 `<Package Version>` 이 전부 1.5.0.0 인지 확인.
- **제출 후 모니터링**: 「제품 방향」1 의 전환율 측정과 겹친다. 리스팅만 먼저 바꿨다면 그 측정 구간과 1.5.0 게시일을 구분해 기록할 것.

---

## ✅ 1.4.0.0 업데이트 (게시 완료 · 2026-07-21)

**단축키 레코더.** 설정의 단축키를 자유 텍스트 입력에서 눌러서 지정하는 레코더로 교체했다. 빌드 → §8 클린 리빌드로 `.msixupload` 생성(번들 내부 패키지 5개 전부 1.4.0.0 검증) → **제출 · 게시(2026-07-21)**. 상세 경위는 `docs/개발로그/2026-07-20-01-hotkey-recorder.md`.

- **버전 1.4.0.0** — 세 곳 동기화 완료(`ShotLog.csproj`, `app.manifest`, `Package.appxmanifest`). revision `0` 유지.
  1.3.0.0이 게시돼 있으므로 그보다 높아야 한다. SemVer minor 인 이유: 순수 버그 수정이 아니라 새 기능(단축키를 눌러 지정하는 레코더)과 동작 변경(**빈 값 = 단축키 끄기**, 트레이 메뉴에 단축키 병기)이 들어갔다.
- **이번 빌드의 기술 변경 요약**(Partner Center "이번 업데이트의 새로운 기능" 칸에는 `listing.md`의
  **한/영 "What's new — v1.4.0"** 카피를 그대로 붙여넣을 것):
  - **단축키 레코더**: 설정의 6개 자유 텍스트 입력을 `HotkeyBox` 레코더로 교체. 키를 눌러 지정하고, 오타·충돌·수식키 누락을
    칸 바로 아래 인라인으로 즉시 표시(기존: 저장 시 모달 + 창이 닫힌 뒤 raw 제스처 트레이 풍선).
  - **빈 값 = 끄기**: 빈 제스처는 이제 해당 단축키를 끈다(기존: 파서가 거부해 저장 자체를 막음 → 일부만 쓰는 사용자가 막혔다).
  - **자기 단축키 재녹화**: `RegisterHotKey`로 등록된 조합은 OS가 소유 창으로 라우팅해 포커스된 창엔 전달하지 않으므로 재녹화가
    불가능했다 → **녹화 중일 때만** 전역 단축키 해제(`EndRecording` 단일 출구). 중복 검사를 프로브보다 먼저 돌려 자기 조합이
    "다른 앱 점유"로 오표시되지 않게.
  - **트레이 메뉴 단축키 병기**: 마우스 사용자도 어떤 단축키가 있는지 메뉴에서 발견.
- **스크린샷 갱신 불필요**: 변경은 설정 창 스크롤 하단(단축키 영역)이라 리스팅 스크린샷(설정 스크린샷은 상단 프리셋 프레이밍)에
  드러나지 않는다. 재생성해도 기존과 사실상 동일 → 기존 `docs/store/screenshots/{ko,en}/*.png` 그대로 사용(1.3.0.0과 같은 판단).
- **의존성/라이선스 변화 없음**: PackageReference 추가 없음(`Microsoft.Web.WebView2` 그대로).
  `docs/THIRD-PARTY-NOTICES.md` 수정 불필요.
- **매니페스트 구조·capability 변화 없음** → 1.2.0.0/1.3.0.0과 같은 이유로 사이드로드 테스트는 선택, **§6 WACK 1회 권장**.
- ⚠️ **§8 클린 리빌드 필수** — 1.2.0.0에서 이 함정에 실제로 걸려 업로드가 거부됐다. 아래 §4 전에
  `src\ShotLog\{obj,bin}` · `src\ShotLog.Package\{obj,bin,AppPackages}` 제거.

---

## ✅ 1.3.0.0 업데이트 (게시 완료 · 2026-07-17)

**견고성 릴리스.** 조용히 실패하던 경로들을 제거했다. 빌드 → 제출 → **인증 통과 · 게시 완료(2026-07-17)**. 상세 경위는 `docs/개발로그/2026-07-17-01-robustness-followup.md`.

- **버전 1.3.0.0** — 세 곳 동기화 완료(`ShotLog.csproj`, `app.manifest`, `Package.appxmanifest`). revision `0` 유지.
  1.2.0.0이 게시돼 있으므로 그보다 높아야 한다. SemVer minor 인 이유: 순수 버그 수정이 아니라 새 동작(저장 실패/클립보드 실패 알림, `crash.log`)이 추가됐고, **핫키 규칙 변경은 기존에 수식키 없는 제스처를 쓰던 사용자에게 동작이 바뀐다**(그 제스처는 이제 등록되지 않고 트레이 알림으로 보고된다).
- **이번 빌드의 기술 변경 요약**(Partner Center "이번 업데이트의 새로운 기능" 칸에는 `listing.md`의
  **한/영 "What's new — v1.3.0"** 카피를 그대로 붙여넣을 것):
  - **스토어 IO**: 신규 `StoreFile` — 손상 파일 `.bak` 대피 + 원자적 쓰기(temp→replace)를 두 스토어가 공유.
    `settings.json`은 그동안 대피가 없어 손상 시 프리셋·핫키가 즉시 영구 삭제됐다(`EnsureDefaults`가 매 시작 무조건 저장).
  - **실패 보고**: 버려지던 `bool` 4곳 제거 — `MoveCapture` 실패 시 재태깅 금지(인덱스가 파일 위치를 거짓말하던 문제),
    클립보드 실패 시 성공 알림 금지. `CaptureInstant` 저장 실패를 폴더명과 함께 알림.
  - **상주성**: 전역 예외 핸들러 3종 + `%APPDATA%\ShotLog\crash.log`(256KB 회전). `SingleInstance` 종료 경로 정리.
  - **핫키**: 수식키 없는 맨 키 거부(전역 키 하이재킹), 중복 제스처 저장 전 차단, 실패 원인(파싱/충돌) 구분.
  - **검증 게이트**: `--selftest`가 실제로 단언한다(이전 `RESULT=OK`는 예외만 없으면 찍혔다).
- **스크린샷 갱신 불필요**: UI 레이아웃·컨트롤 변화 없음(새로 생긴 것은 알림·대화상자뿐). 기존
  `docs/store/screenshots/{ko,en}/*.png` 그대로 사용.
- **의존성/라이선스 변화 없음**: PackageReference 추가 없음(`Microsoft.Web.WebView2` 그대로).
  `docs/THIRD-PARTY-NOTICES.md` 수정 불필요.
- **매니페스트 구조·capability 변화 없음** → 1.2.0.0과 같은 이유로 사이드로드 테스트는 선택, **§6 WACK 1회 권장**.
- ⚠️ **§8 클린 리빌드 필수** — 1.2.0.0에서 이 함정에 실제로 걸려 업로드가 거부됐다. 아래 §4 전에
  `src\ShotLog\{obj,bin}` · `src\ShotLog.Package\{obj,bin,AppPackages}` 제거.

---

## ✅ 1.2.0.0 업데이트 (게시 완료 · 2026-07-05)

1.1.0.0 스토어 게시 이후의 **기능 업데이트**. 빌드 → 제출 → **인증 통과 · Microsoft Store 게시 완료(2026-07-05)**.
증분 빌드가 패키지 Identity를 1.1.0.0으로 캐시하는 이슈로 업로드가 한 번 거부됐으나, 클린 리빌드(§8 경고)로 해결 후 게시.

- **버전 1.2.0.0** — 세 곳 동기화 완료(`ShotLog.csproj`, `app.manifest`, `Package.appxmanifest`).
  revision(4번째)은 `0` 유지(§8 규칙). **1.1.0.0이 이미 스토어에 게시**돼 있으므로 반드시 그보다 높은 1.2.0.0.
- **이번 빌드의 기술 변경 요약**(Partner Center "이번 업데이트의 새로운 기능" 칸에는 `listing.md`의
  **한/영 "What's new — v1.2.0"** 카피를 그대로 붙여넣을 것):
  - Compose(신규): 이미지별 타임스탬프 위치(헤딩/캡션/없음) + .NET 형식 문자열 지정 + 실시간 예시,
    옵션 settings.json 영속화. `ExportOptions`로 4개 진입점 통일, `SafeFormat` 폴백.
  - 견고성(신규): 캡처 실패(memo/region/window) 트레이 알림, 손상 `captures.json` 로드 시 자동 `.bak` 백업.
  - (v1.1.0 개선 항목은 이미 스토어에 게시됨 → 이번 요약·What's new에서 제외.)
- **스크린샷 갱신**: Compose UI에 타임스탬프 옵션 행이 추가됐으므로 `docs/store/screenshots/{ko,en}/*.png` 재생성(§0 `--screens` 훅).
- **의존성/라이선스 리스크 없음**: `docs/THIRD-PARTY-NOTICES.md` 참고(WebView2·.NET 모두 무료·상용 배포 허용,
  번들 폰트 없음 → 시스템 폰트 폴백).
- **자체서명 사이드로드 테스트는 이번 업데이트엔 선택**: 매니페스트 구조·capability 변화 없이 순수 관리코드(C#/XAML)만
  바뀌었고 1.0.0.0에서 전체 파이프라인+WACK PASS를 이미 검증했으므로, 곧장 §4의 Store 빌드(`.msixupload`)로 진행 가능.
  (제출 전 §6 WACK 1회만 권장.)

---

## ✅ 1.0.0.0 상태 (2026-06: 로컬에서 `.msixupload` 빌드 검증 완료)

VS Community **2026 (18.5.2)** 환경에서 Store 업로드 패키지까지 빌드·검증 완료. 남은 건 Partner Center 제출(§7)뿐.

- **Identity 채움(§2 완료)**: `Name=SlnU.ShotLog`, `Publisher=CN=1398342C-A2D7-4B4A-BFE2-34D8CCFD7FBA`, `PublisherDisplayName=SlnU`
- **솔루션 통합(§3 완료)**: `ShotLog.sln`에 wapproj + `Debug/Release|x64` 추가. `dotnet build ShotLog.sln`(Any CPU) 호환 유지(wapproj는 x64에서만 Build).
- **산출물**: `src/ShotLog.Package/AppPackages/ShotLog.Package_1.0.0.0_x64_bundle.msixupload` (self-contained, ~74MB)

### 빌드 전제조건 (VS 2026 기준)
- VS 컴포넌트 **`Microsoft.VisualStudio.ComponentGroup.MSIX.Packaging`** (DesktopBridge MSBuild 타겟). 미설치 시:
  `& "<VS>\..\Installer\setup.exe" modify --installPath "<VS>" --add Microsoft.VisualStudio.ComponentGroup.MSIX.Packaging --passive --norestart`
- Windows SDK **10.0.26100.0** (wapproj `TargetPlatformVersion`이 이 버전을 참조).

### 빌드를 위해 적용된 수정 (리포지토리에 반영됨)
1. `ShotLog.csproj` — `<RuntimeIdentifiers>win-x64</RuntimeIdentifiers>` 추가 (self-contained 복원; 누락 시 NETSDK1047).
2. `ShotLog.Package.wapproj` — `SelfContained`/`RuntimeIdentifier win-x64` 활성화, `TargetPlatformVersion`을 `10.0.26100.0`으로.
3. `Package.appxmanifest` — self-contained 페이로드가 `ShotLog\` 하위로 하베스팅되므로 Executable을 `ShotLog\ShotLog.exe`로 (Application + startupTask 둘 다).
4. `StoreAssetGenerator.cs` — 스케일 에셋 크기를 round-half-up으로 (정수나눗셈 잘림 → APPX1619). 수정 후 `--genassets`로 52종 재생성.

### 검증된 빌드 명령 (CLI)
```powershell
$msbuild = "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe"
& $msbuild src\ShotLog.Package\ShotLog.Package.wapproj /restore `
  /p:Configuration=Release /p:Platform=x64 `
  /p:UapAppxPackageBuildMode=StoreUpload /p:AppxBundle=Always
```

---

## 0. 이미 완료된 준비물 (이 리포지토리)

| 항목 | 위치 |
|---|---|
| MSIX 인지 autostart(StartupTask, TaskId=`ShotLogStartup`) | `src/ShotLog/Infrastructure/AutoStartService.cs` |
| 패키지 매니페스트(runFullTrust, startupTask, 타일 BackgroundColor `#0D1117`) | `src/ShotLog.Package/Package.appxmanifest` |
| 패키징 프로젝트(.wapproj, x64/arm64) | `src/ShotLog.Package/ShotLog.Package.wapproj` |
| 스토어/타일 비주얼 에셋(52종) | `src/ShotLog.Package/Images/` |
| 버전 1.2.0.0 (revision=0) | `src/ShotLog/ShotLog.csproj`, `app.manifest`, `Package.appxmanifest` |
| 리스팅 카피/개인정보처리방침/스크린샷 | `docs/store/` |

에셋·스크린샷은 앱의 dev 훅으로 언제든 재생성:
```powershell
# 빌드
dotnet build ShotLog.sln
# 타일/스토어 로고 + 프로모 아트 (Images/ 와 docs/store/assets/ 로)
dotnet run --project src/ShotLog/ShotLog.csproj --no-build -- --genassets "src\ShotLog.Package\Images" "docs\store\assets"
# 리스팅 스크린샷 4종 (docs/store/screenshots/ 로)
dotnet run --project src/ShotLog/ShotLog.csproj --no-build -- --screens "docs\store\screenshots"
```

---

## 1. Partner Center 계정 & 이름 예약
1. https://partner.microsoft.com/dashboard 에서 개발자 계정 생성. 스크린샷을 다루는 앱이므로 **회사 계정 권장**(등록비/검증은 가입 시 현행 기준 확인).
2. **Apps and games → New product → MSIX/PWA app** 에서 이름 **"ShotLog"** 예약(사용 가능 시).
3. 예약 후 **Product → Product identity** 에서 다음 3개 값을 확인:
   - **Package/Identity/Name** (예: `12345Publisher.ShotLog`)
   - **Publisher** (예: `CN=ABCD1234-...`)
   - **Publisher display name**

## 2. 매니페스트 Identity 채우기
`src/ShotLog.Package/Package.appxmanifest` 의 placeholder를 1번에서 받은 값으로 교체:
```xml
<Identity Name="<Package/Identity/Name>" Publisher="<Publisher>" Version="1.0.0.0" />
...
<PublisherDisplayName><Publisher display name></PublisherDisplayName>
```
> 로컬 사이드로드 테스트만 할 때는 `Publisher`를 자체서명 인증서 주체(예 `CN=ShotLog-Test`)로 맞춰도 됩니다.

## 3. 솔루션에 패키징 프로젝트 추가 (Visual Studio 2022)
> `.wapproj`는 **MSBuild/VS 전용**입니다. VS 2022 설치 시 **"Windows 애플리케이션 패키징 프로젝트"/"MSIX Packaging Tools"** 구성요소가 필요합니다(없으면 Visual Studio Installer에서 추가).
1. `ShotLog.sln`을 VS로 열기 → 솔루션 우클릭 → **Add → Existing Project →** `src/ShotLog.Package/ShotLog.Package.wapproj`.
2. **Configuration Manager**에서 활성 플랫폼을 **x64**로(“Any CPU” 아님). `ShotLog`와 `ShotLog.Package` 모두 x64로 빌드되게 체크.
3. (권장) **self-contained .NET 8** — 사용자가 런타임 설치 없이 실행. `ShotLog.Package.wapproj` 의 주석 처리된 두 줄을 활성화:
   ```xml
   <SelfContained>true</SelfContained>
   <RuntimeIdentifier>win-x64</RuntimeIdentifier>
   ```
   (대안: framework-dependent — 패키지 작지만 .NET 8 Desktop Runtime 필요.)

## 4. MSIX 빌드
- VS: `ShotLog.Package` 우클릭 → **Publish → Create App Packages → Microsoft Store** 마법사(이름 예약과 연결) → `.msixupload` 생성.
- 또는 CLI(개발자 명령 프롬프트):
  ```powershell
  msbuild src\ShotLog.Package\ShotLog.Package.wapproj /restore `
    /p:Configuration=Release /p:Platform=x64 `
    /p:UapAppxPackageBuildMode=StoreUpload /p:AppxBundle=Always
  ```
  산출물: `src/ShotLog.Package/AppPackages/.../*.msixupload`(스토어 업로드용), `*.msix`(로컬 테스트용).

## 5. 로컬 사이드로드 테스트 (제출 전 권장)
```powershell
# 1) 자체서명 인증서 생성 — Subject는 매니페스트 Publisher와 동일해야 함
$cert = New-SelfSignedCertificate -Type Custom -Subject "CN=ShotLog-Test" `
  -KeyUsage DigitalSignature -CertStoreLocation "Cert:\CurrentUser\My" `
  -TextExtension @("2.5.29.37={text}1.3.6.1.5.5.7.3.3","2.5.29.19={text}")
# 2) (VS Publish가 서명까지 해주면 생략) signtool로 .msix 서명
# 3) 인증서를 "신뢰할 수 있는 사람/루트"에 설치한 뒤 .msix 더블클릭 → 설치
```
설치 후 확인:
- 트레이 아이콘(흰 노트 카드)·창 제목표시줄/작업표시줄 아이콘 정상.
- **autostart**: 설정에서 "Windows 시작 시 자동 실행" 토글 → **작업 관리자 → 시작프로그램**에 "ShotLog" 표시, 로그인 시 시작. 끄면 비활성. (작업 관리자에서 사용자가 끄면 설정 체크박스가 비활성+안내 표시.)
- 단축키·캡처(즉시/영역/창)·Inbox/Compose/Markdown 내보내기 동작.
- 타일: 시작 메뉴에서 네이비 타일 위 흰 카드.

## 6. WACK (Windows App Certification Kit)
> WACK는 **관리자 권한** + **설치 가능(서명·신뢰)된 패키지**가 필요합니다(앱을 배포해 테스트하므로).
> Store 업로드 패키지는 미서명이라 그대로는 못 돌리므로, **테스트 번들**을 일회용 자체서명 인증서로 서명해 검사합니다.
> (배포용 `.msixupload`는 건드리지 않음.)

**간편 실행(권장)** — 위 전 과정을 자동화한 스크립트. **관리자 PowerShell**에서:
```powershell
powershell -ExecutionPolicy Bypass -File scripts\run-wack.ps1
# 결과: build\wack\wack-<package>.xml  (브라우저로 열어 OVERALL_RESULT 확인)
```

**수동(참고)**:
```powershell
& "C:\Program Files (x86)\Windows Kits\10\App Certification Kit\appcert.exe" reset
& "C:\Program Files (x86)\Windows Kits\10\App Certification Kit\appcert.exe" test `
  -appxpackagepath "<...>\ShotLog_1.2.0.0_x64.msix" -reportoutputpath "wack.xml"
```
- 실제 결과(2026-06, 이 패키지): **OVERALL_RESULT = PASS** (`APP_TYPE=Centennial`).
  - 선택(OPTIONAL) 테스트 **"차단된 실행 파일"** 1건만 FAIL → self-contained .NET 런타임 DLL들이 `cmd`/`reg`/`CreateProcess`/`ShellExecute` 문자열을 내부에 포함하는 **알려진 오탐**. OPTIONAL이라 OVERALL/제출을 차단하지 않음.
  - `runFullTrust`는 제출 노트의 정당화 문구로 통과(§7).

## 7. Partner Center 제출
- **Packages**: `.msixupload` 업로드.
- **Store listing(언어별: 한국어/영어)**: `docs/store/listing.md` 의 카피 사용. 스크린샷 `docs/store/screenshots/<ko|en>/0N-*.png`(1920×1080, 순서대로) 5장, 1:1 타일 `docs/store/assets/StoreTile-300x300.png`, 16:9 히어로 `docs/store/assets/Hero-1920x1080.<ko|en>.png`. 재생성: `scripts/render-store-shots.ps1 -Build`.
- **Privacy policy URL**(필수): GitHub Pages로 호스팅됨 →
  **`https://slnu21.github.io/ShotLog/store/privacy-policy.html`** (소스: `docs/store/privacy-policy.md`, main:/docs).
  ⚠️ 제출 전 정책 본문의 `[연락처 이메일]`/`[contact email]`을 실제 값으로 채울 것.
- **Age ratings(IARC)**: 설문 작성(스크린샷 유틸리티 → 전연령 예상).
- **Properties**: 카테고리 *생산성*(또는 *유틸리티 및 도구*), 지원 연락처.
- **Notes for certification**: 아래 정당화 문구 붙여넣기.

### runFullTrust 정당화 (제출 노트에 붙여넣기)
```
ShotLog is a full-trust Win32 (.NET 8 WPF) desktop utility. The runFullTrust capability is
required to: (1) register system-wide capture hotkeys via RegisterHotKey, (2) capture the
screen / active window via GDI (CopyFromScreen, PrintWindow), and (3) provide a system-tray
presence (Shell_NotifyIcon) — none of which are available from an AppContainer. The app makes
no network calls; all screenshots and notes are stored locally on the user's device only.
```

## 8. 제출 후
- 인증 보통 수 영업일. 통과 시 게시.
- **버전 규칙**: MSIX 버전은 4부분 `Major.Minor.Build.Revision`. **Store 업로드 패키지는 4번째(revision)를
  반드시 `0`으로** 둬야 하며(Store가 예약), 업데이트는 `Major`/`Minor`/`Build` 중 하나를 올려 단조 증가시킨다.
  세 매니페스트(`ShotLog.csproj <Version>`, `app.manifest`, `Package.appxmanifest <Identity Version>`)를
  같은 값으로 맞춰 재빌드·재업로드.
- ⚠️ **버전 올릴 땐 반드시 클린 리빌드**: 증분(incremental) MSIX 빌드는 `Package.appxmanifest` 버전 변경을
  개별 패키지 Identity에 반영하지 않고 캐시된 옛 버전을 재사용할 수 있다(번들 파일명/Identity는 새 버전이지만
  내부 `<Package Version>`이 옛 버전으로 남음 → 업로드 시 "패키지 전체 이름 충돌"). 버전 범프 후에는
  `src\ShotLog\{obj,bin}` · `src\ShotLog.Package\{obj,bin,AppPackages}`를 지우거나 `msbuild … /t:Rebuild`로
  빌드할 것. 검증: `.msixupload`→`.msixbundle`의 `AppxMetadata/AppxBundleManifest.xml`에서 모든
  `<Package Version>`가 목표 버전인지 확인(1.2.0.0에서 이 문제 실제 발생·수정).

---

## 참고: 패키지 안에서 달라지는 동작
- **데이터 저장 위치**: 패키지 앱의 `%APPDATA%\ShotLog`(설정·인덱스) 쓰기는 컨테이너로 리다이렉트될 수 있어, 기존 비패키지 사용자 데이터와 분리됩니다(첫 출시엔 무관).
- **autostart**: 비패키지(개발/포터블) 빌드는 HKCU Run, 패키지 빌드는 StartupTask로 자동 분기됩니다(`AutoStartService`).
- 캡처 PNG·내보내기는 풀트러스트로 Pictures/Documents/사용자 지정 폴더에 그대로 저장됩니다.
