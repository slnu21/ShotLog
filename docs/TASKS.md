# ShotLog — 작업 추적

> 세션 간에 살아남는 **단일 진실 소스**. 진행 중 작업·백로그·미결 결정을 여기에 둔다. 새 세션은 먼저 이 파일을 읽는다.
> 완료된 작업은 항목을 **제거**하고 `docs/개발로그/YYYY-MM-DD-NN-<slug>.md` 를 새로 생성(1 커밋 = 1 파일). 진입점은 `docs/개발로그/INDEX.md`.

## 진행 중

- [ ] **1.5.0 온보딩 — 첫 실행 환영 창 + 빈 인박스 안내** — 2026-11-07 시작 · slug: `onboarding`
  - 상태(2026-11-07): 구현·검증 완료, 브랜치에 커밋됨. `OnboardingGuide` + xUnit(`tests/ShotLog.Tests`, 21 통과) · `WelcomeWindow` · 트레이 "단축키 안내" · 인박스 empty-state · `--screens` 에 welcome/welcome-done/inbox-empty 렌더 추가. 라이브 UIA 확인 7항목 + 기존 사용자 흡수 확인(실 settings.json 은 백업 후 원복).
  - 다음: 사용자 실사용 확인 → `/devlog onboarding` 으로 마감(백로그 `onboarding-polish` (1) 제거, 「제품 방향」2 의 온보딩 완료 표시).
  - 미결: 워터마크·포커스 비주얼(`onboarding-polish` (2)(3))은 이번 단위에 넣을지 범위 보고 결정.
  - 메모: 기존 사용자는 settings.json 존재 여부로 흡수(`HasSeenWelcome`). Win11 은 새 트레이 아이콘을 ^ 오버플로에 숨긴다 → 환영 창에서 안내.

## 백로그

우선순위 = 위→아래.

### 제품 방향 (2026-11-07) — 다운로드 저조 진단

> 진단: Partner Center 상 **조회 대비 전환이 낮다** → 리스팅 문제 + 설치 후 이탈(온보딩 부재). 블로그 4편은 발행 완료. 결론: 중단하지 않되 기능 확장은 동결, 아래 순서만 진행.

1. **리스팅 개편** — 에셋·카피 완료(데브로그 (10)). **남은 것: Partner Center 에 리스팅만 제출(패키지 없이, 사용자 수동) → 2–3주 전환율 측정** 후 2 로. 히어로의 앱 이름 텍스트가 스토어 오버레이와 겹치면 글자 없는 버전으로. 앱 이름 부제("ShotLog – Screenshot Notes")는 이름 예약+매니페스트 변경이 필요해 별건 검토.
2. **1.5.0 = 온보딩 + 블러/모자이크 (+ `CapturedAt` 수정)** — 새 기능은 이 셋으로 끝낸다.
   - 온보딩은 아래 `onboarding-polish` 계획 그대로. 목표 = **설치 후 30초 안에 첫 메모 저장**(환영 창에서 단축키를 실제로 눌러 보게 유도). 빈 인박스에 같은 안내를 empty-state 로 재사용(두 번째 실행부터 SingleInstance 가 인박스를 연다).
   - 블러/모자이크: 주석 도구에 사각형 **모자이크·블러 두 개만**. 약한 블러는 복원 가능하므로 **기본값은 큰 블록 모자이크**, 출력 PNG 픽셀 자체를 바꾼다. 자동 감지·OCR 가림은 범위 밖.
   - 1.5.0 리스팅 What's new 에 모자이크 → 스크린샷 ② 를 모자이크 장면으로 교체.
3. **평점 유도** — 만족 시점(예: 내보내기 N회 성공 후) 1회 OS 평가 창(`StoreContext.RequestRateAndReviewAppAsync`). 리뷰 0개가 전환을 깎는다. 앱 자체 네트워크 0 원칙과 충돌 없음(OS 대화상자).

### 사용자 관점 UX 검토 (2026-07-19) — 승인된 계획의 잔여 단위

> 전체 검토(4개 티어 26항목)와 설계는 `~/.claude/plans/shotlog-gleaming-raccoon.md`. Tier 0 의 단축키 쪽은 데브로그 (8) 로 완료. 아래는 같은 계획의 나머지.

- [ ] **`preset-switching`** — 즉시 캡처의 목적지가 보이지도, 고를 수도 없다. `ActivePresetId` 는 있으나 **명시적으로 바꿀 UI 가 앱 전체에 없고**, 유일한 쓰기는 QuickNote 저장 시의 암묵적 갱신(`QuickNoteWindow.xaml.cs:199`)이라 실질적으로 "마지막으로 메모 저장한 프리셋"이다. 할 것: (1) `App.SetActivePreset` 단일 쓰기 경로 — 지금은 트레이 몰래 두 곳(`QuickNoteWindow:199`, `SettingsWindow:153`)에서 바뀐다. (2) 트레이 "활성 프리셋 ▸" 서브메뉴 + 툴팁. (3) `Preset.Hotkey` 로 프리셋별 직접 캡처(모드 우회). (4) QuickNote `Ctrl+1..9`.
  - **함정**: 자기 클릭 핸들러 안에서 `ContextMenuStrip` dispose → `ObjectDisposedException`, 그리고 **WinForms 콜백엔 WPF 크래시 바닥이 없다**. 프리셋 집합 무변경 시 `Checked` 만 제자리 갱신으로 회피. `NotifyIcon.Text` 는 63자 초과 시 `ArgumentException`. 프리셋 이름은 사용자 텍스트라 `&` 가 나올 수 있어 `TrayIconService.cs:68` 의 `M()` 을 반드시 통과. 좌우 방향키는 `MemoBox` 가 캐럿용으로 소유하고 열릴 때 포커스가 거기 있으므로 **바인딩 금지**.
  - **같이 고칠 버그**: `QuickNoteWindow.xaml.cs:44` 가 기본 태그를 생성자에서 한 번만 시드 → 칩으로 프리셋을 바꿔도 이전 프리셋 태그가 남는다. 시드된 집합의 출처만 추적해 교체(사용자가 직접 친 태그는 보존).
- [ ] **`onboarding-polish`** — (1) **첫 실행 온보딩 전무**(`FirstRun|Onboard|Welcome` 검색 0건): 메인 창이 없는 앱인데 제품의 전부인 단축키가 미발견 상태다. 유일한 학습 채널인 캡처 후 풍선은 *이미 단축키를 알아야* 도달한다. 트레이 "단축키 안내"로 재사용할 것. `AppSettings.HasSeenWelcome`(기본 false) + `EnsureDefaults` 에서 기존 사용자는 true 로 흡수. (2) **워터마크가 죽어 있다** — `App.xaml:77-99` 의 `FieldBox` 템플릿이 렌더하지 않아 `QuickNote_TagsWatermark` 등 3개가 선언만 되고 안 나온다. 인박스 검색창은 placeholder 문자열조차 없다. (3) `Btn`/`Chip`/`IconBtn` 에 포커스 비주얼 없음 → Tab 내비게이션이 눈에 안 보인다. 인박스 아이콘 버튼에 `AutomationProperties.Name`(기존 `Inbox_Tip*` 재사용, 새 문자열 불필요).
- [ ] **삭제 되돌리기 · toast 알림** — 삭제가 `File.Delete` 라 휴지통도 아니고, 즉시 캡처는 무음·무확인이라 잘못 찍어도 되돌릴 수단이 없다. 알림은 클릭 액션 없는 레거시 WinForms 풍선(고정 2500ms). 둘을 같이 풀면 "열기 · 폴더 · 취소" 액션 toast 가 된다.
- [ ] **Tier 2 — 제품 논지("시간순 작업 기록")와 충돌**: `CapturedAt` 이 저장 시각(아래 항목 참조) · **내보낸 것/안 내보낸 것 구분 없음**(`CaptureRecord` 에 `ExportedAt` 류 없음 → 두 번째 내보내기에서 "지난번 이후 새것"을 못 알려준다) · 인박스에 날짜 그룹핑 없음 · 인박스에 태그·기간 필터 없음(`ComposeWindow.BuildTagFilter`/`BuildDateFilter` 재사용 가능) · Compose 순서 변경 불가(`OrderBy(CapturedAt)` 고정, "Group by" 라벨은 있는데 그룹핑 없음) · 보존 정책 없음.
- [ ] **Tier 3 — 캡처 도구 표준 기대치**: (블러/모자이크는 위 「제품 방향」의 1.5.0 으로 승격) · 저장본 주석이 파괴적(`OverwritePng`, 사본·되돌리기 없음) · 영역 선택에 확대경·좌표·스냅·비율고정·핸들조정 없고 커서 모니터 하나만 덮음 · 지연 캡처 없음 · 캡처와 동시 클립보드 복사 옵션 없음 · 이미지 포맷/파일명 템플릿 고정.
- [ ] **Tier 4 — Win11 최신성**: 다크 전용(시스템 테마 미추종). **선행 조건**: 브러시가 `App.xaml` 인라인이라 `ResourceDictionary` 분리 + 토큰 우회 하드코딩 hex 10여 곳(`#FF2A3340`·`#FF11161D`·RegionSelect 팔레트 전부) 정리부터. 그 밖에 고대비 미지원 · 설정이 하나의 긴 스크롤(프리셋 카드 ~270px, Close 가 편집을 조용히 버림) · 트레이 좌클릭이 캡처+메모(대부분의 트레이 앱은 창 열기) · Compose 의 "chronological (4/4)" 라벨이 옆 버튼에 잘림.

### 코드 — 2026-07-17 정독에서 나온 것

> `robustness-followup` 에서 재발분(스토어 대피·원자적 쓰기·버려진 bool)과 안전망(캡처 실패 알림·전역 예외 핸들러·SingleInstance·핫키 검증)은 처리했다. 아래는 같은 정독에서 찾았으나 그 범위 밖으로 미룬 것들. 근거는 전부 코드에 있다.

- [ ] **`CapturedAt` 이 캡처 시각이 아니라 저장 시각** — `QuickNoteWindow.xaml.cs:183` 의 `Save()` 가 `DateTimeOffset.Now` 를 새로 찍는다. 메모를 5분 쓰면 레코드는 5분 뒤 시각이 된다. **시간순 작업 기록이 제품의 존재 이유**인데 그 축이 틀어진다. 캡처 시각은 `App` 의 각 진입점(`_capture.CaptureActiveMonitor()` 부르는 자리)에서 확정해 생성자로 넘겨야 한다. `UpdateMapLabel`(`:101-102`)이 라벨 렌더 시각으로 파일명을 예고하는 문제(표시된 이름으로 저장되는 일이 사실상 없다)도 같이 해소된다.
- [ ] **`Export` 만 폴더를 유니크화하지 않는다** — `MarkdownExporter.cs:30` 은 `Path.Combine(outputRoot, slug)` 그대로라 같은 제목으로 다시 내보내면 `.md` 를 **덮어쓴다.** 반면 `ExportHtml`(`:73-75`)은 `_2`,`_3` 으로 피한다. 같은 사용자 행위에 두 정책. 게다가 `.md` 는 덮어쓰면서 이미지는 `UniqueDestName`(`:293`)으로 계속 쌓여 폴더에 고아 이미지만 남는다.
- [ ] **미리보기 3종이 누락 이미지를 다르게 처리** — `Export:42`(파일 없으면 이미지 줄 생략) / `BuildPreview:92`(검사 없이 깨질 링크 표시) / `BuildHtmlPreview:143-149`(`.missing` 자리표시자). `:82` 의 독 코멘트는 "Same text Export would write" 라고 약속하는데 사실이 아니다 — 파일명도 다르다(미리보기=원본명, Export=`UniqueDestName` 결과).
- [ ] **로컬라이제이션 규약 위반** — CLAUDE.md 는 "never hard-coded" 인데:
  - `ComposeWindow.xaml.cs:182` — 한국어 전용 날짜 형식 `"yyyy년 M월 d일 HH:mm"` 이 **영어 사용자 드롭다운에도** 뜬다.
  - `Package.appxmanifest:43` — 한국어 전용 `Description` 이 모든 Store 로케일에 노출.
  - `AnnotationWindow.cs:99-101` — `Strings.Annot_Width + " S"` 문자열 접합(어순 가정) + 맨 S/M/L.
  - (위반 아님 — 고치지 말 것: `SettingsWindow.xaml:148-149` 의 `한국어`/`English` 는 endonym.)
- [ ] **CLAUDE.md 문서 부패 재발** (`dd0a6a0` 로 고친 지 5일 만에) — Gotchas 가 "`QuickNoteWindow` **and `RegionSelectWindow`** take ownership and dispose on close" 라 적었으나 **`RegionSelectWindow` 는 dispose 하지 않는다** — `App.xaml.cs` 의 `CaptureRegion` `finally` 가 한다. "정확히 한 번 dispose"를 요구하는 영역에서 소유자를 잘못 적은 문서는 그대로 이중 해제/누수를 부른다. 덤으로 `AppSettings.cs:21,27`·`InboxWindow.xaml.cs:26` 이 영어 주석 안에 옛 한국어 UI 문구(`글쓰기 내보내기`)를 인용 — 지금은 `Strings.Inbox_ComposeButton`.
- [ ] **캡처 플로우의 포괄 `catch` 가 원인을 오보한다** — `CaptureMonitorWithNote` 등의 `catch { NotifyCaptureFailed(); }` 가 **창이 뜨는 중 난 결함까지** 삼키고 "캡처에 실패했습니다"라고 보고한다. 캡처는 성공했는데 말이다. (`robustness-followup` 의 전역 예외 핸들러 A/B 중 실측으로 확인.) 이제 `crash.log` 에 진짜 원인이 남으니 최소한 추적은 된다.
- [ ] **중복 로직 통합** — 충돌 회피 네이밍이 4곳(`CaptureIO.SavePng:19-24` · `CaptureIO.UniqueInFolder:93-105` · `MarkdownExporter.UniqueDestName:293-305` · 인라인 `MarkdownExporter.cs:74-75`) → `PathUtil.Unique(folder, name)` 하나로. 같은 성격: `Slugify`(`MarkdownExporter.cs:316`)/`Sanitize`(`SettingsWindow.xaml.cs:158`), `SafeBrush`(`QuickNoteWindow.xaml.cs:228`)/`HexToBrushConverter.cs`, `public` 인 `SafeFormat`(`MarkdownExporter.cs:177`)을 `ComposeWindow.xaml.cs:203-213` 이 재구현.
- [ ] **경로 방어** — `Slugify`/`Sanitize` 둘 다 Windows 예약 장치명(`CON`·`NUL`·`COM1`…)·후행 점/공백 미방어 → 제목 "NUL" 로 내보내면 `CreateDirectory` throw. `app.manifest` 에 `longPathAware` 미설정 → 깊은 프리셋 폴더 + 23자 파일명이면 `PathTooLongException`.
- [ ] **성능·재진입** — `CaptureInstant` 가 4K 캡처 + PNG 인코딩 + 전체 JSON 재직렬화 + 사이드카를 **핫키 `WndProc` 안에서 동기 실행**(매 캡처마다 메시지 펌프 정지). `Save()` 는 `WriteIndented=true` 로 매번 전체 목록을 재직렬화 → 기록이 쌓일수록 O(n). `MessageWindow.Confirm`(`InboxWindow.xaml.cs`)의 중첩 메시지 루프가 열린 채 캡처 핫키를 누르면 `Captures.Items` 가 대화상자 아래에서 변한다 — `_capturing` 가드로 닫힌다.
- [ ] **Compose 자원 누수** — `ComposeWindow.xaml.cs:316-322` 의 `Navigate` 는 **비동기**인데 직후 `File.Delete(prev)` 로 경합 → 공유 위반 시 `catch` 가 삼켜 `%APPDATA%\ShotLog\webview2\tmp` 에 `preview-N.html` 이 무한 누적(시작 시 청소 없음, `CleanupWebView` 는 마지막 1개만). `_renderTimer` 는 `Closed` 에서 `Stop()` 안 함. `_dataUriCache` 무제한.
- [ ] **예외 경로 비트맵 누수** — `App.CaptureMonitorWithNote` 는 `OpenQuickNote` 를 `try/finally` 없이 부른다. `QuickNoteWindow` 생성자가 `Closed` 훅을 걸기 전에 throw 하면(`ToBitmapSource`·`FindResource` 등) 풀 모니터 32bpp 비트맵(4K 기준 ~33MB)이 샌다. `CaptureRegion:289`·`CaptureActiveWindow` 도 동일 형태.
- [ ] **쓰이지 않는 문자열 키** — `Annot_Color` · `Annot_TextWatermark` · `Inbox_Annotate` · `Inbox_CopyButton` · `Inbox_DeleteButton` · `Inbox_OpenButton` · `Inbox_TagsWatermark`. (`Inbox_MoveDoneFormat` 은 `robustness-followup` 에서 연결했다 — 이동이 성공도 실패도 보고하지 않고 있었다.)
- [ ] **`PrintWindow`(`Native.cs:72-74`) 에 `SetLastError=true` 누락** → 실패해도 진단 불가.
- [ ] **arm64 선언만 있고 번들 안 됨** — `ShotLog.Package.wapproj` 가 arm64 구성을 선언하지만 `AppxBundlePlatforms` 는 x64 뿐.

### 실기 확인 결과 (2026-07-17) — 추측으로 고치지 않은 것들

- [ ] **혼합 DPI 영역 선택 — 미검증(재현 불가)** — `RegionSelectWindow.xaml.cs:29-32` 가 `Left = shot.PxLeft / shot.Scale` 로 **대상** 모니터 배율을 쓰는데, WPF `Window.Left/Top` 은 그 좌표 공간이 아닐 수 있다(PerMonitorV2, `app.manifest:15`). **이 머신은 모니터 2개가 전부 96 DPI(1x)** 라 `PxLeft/1.0` 이 되어 어긋나지 않는다 — 즉 재현 조건이 없다. 주 100% + 보조 150% 같은 구성이 생기면 그때 확인할 것. 틀렸다면 오버레이 위치와 크롭 좌표(`:73-75`)가 함께 어긋난다. `MonitorHelper.CursorWorkAreaDip`(`:27-39`)도 같은 계산이라 QuickNote 카드 위치에 동일 영향.
- [ ] **트레이 메뉴발 "활성 창 캡처" — 미검증** — `TrayIconService.cs:73` 의 클릭 핸들러가 도는 시점에 `ContextMenuStrip`(또는 NotifyIcon 의 소유자 창)이 전경일 수 있고, 그렇다면 `GdiCaptureService.cs:25` 의 `GetForegroundWindow()` 가 사용자의 창이 아닌 것을 준다. 같은 이유로 메뉴발 `CaptureInstant` 스크린샷에 닫히는 메뉴가 찍힐 수 있다. 라이브 데스크톱에서 트레이 메뉴를 자동으로 몰아야 해 비용 대비 가치가 낮아 미뤘다. **핫키 경로는 포커스를 안 뺏으므로 무관.**
- [x] ~~인박스 `LostFocus` 커밋~~ — **반증됨.** `InboxWindow.xaml:120,157` 의 `UpdateSourceTrigger=LostFocus` 가 창을 닫을 때 커밋되지 않아 메모가 날아간다고 의심했으나, UI Automation 으로 메모를 넣고 **포커스를 쥔 채** `WindowPattern.Close()` 하니 `captures.json` 에 정상 저장됐다(넣은 직후엔 미저장 → 닫은 뒤 저장, 커밋 시점 명확). WPF 가 `Window.Close()` 때 `LostFocus` 를 발화한다. 고칠 것 없음.

### 발행 · 기존 백로그

- [ ] **Atlas `ko-05-microsoft-store.md` 역방향 링크** — 그 글 61행의 ShotLog 소개 불릿에 발행된 `ko-01-capture-gap` URL 연결. `start` 저장소 원고와 이미 발행된 글 양쪽 다. (ShotLog 원고 4편은 **발행 완료**(2026-11-07 확인) → 이제 진행 가능. 이미 했다면 지울 것.)
- [ ] **WGC 캡처 백엔드** — `ICaptureService` 구현체는 `GdiCaptureService` 하나뿐. 전체화면 게임이 GDI 에서 검게 나오는 알려진 한계 때문에 seam 만 남겨 둔 상태. 실제로 `Windows.Graphics.Capture` 백엔드를 붙이면 "미리 비워 둔 자리"라는 블로그 글이 그때 성립한다(지금은 결말이 없어 글감에서 제외).
- [ ] **`PrintWindow` 의 DWM 그림자 여백** — `GetWindowRect` 는 그림자를 포함한 사각형을 주므로 활성 창 캡처에 투명 여백이 생긴다. 해법인 `DWMWA_EXTENDED_FRAME_BOUNDS`(=9)와 `DwmGetWindowAttribute` 가 `Native.cs` 에 **선언만 돼 있고 쓰이지 않는다.**
  - (2026-07-17 보강) 결함이 더 뚜렷하게 드러나는 자리는 **폴백 경로**다 — `GdiCaptureService.cs:43-45` 는 `PrintWindow` 실패 시 `CopyFromScreen` 으로 같은 사각형을 뜨는데, 그 여백에는 투명이 아니라 **뒤에 있던 바탕화면 픽셀**이 박혀 창 둘레에 잡동사니 테두리가 생긴다.

---

**갱신 규칙**
- 새 작업 착수 → 진행 중에 항목 추가(시작일 + slug + 다음 단계 + 미결 결정). `/work` 가 자동 등록.
- 단계 전환·세션 종료 → 진행 중 항목의 "다음" 메모 최신화.
- 작업 완료 → 항목 제거 + `docs/개발로그/YYYY-MM-DD-NN-<slug>.md` 생성 + `INDEX.md` 해당 날짜 섹션 상단에 한 줄. `/devlog` 가 처리.

**블로그 슬레이트(완료)** — 4편 전부 `docs/blog/` 에 있다. 기획·문체 규칙은 데브로그 (1)(2)(5)(6) 참조. 시리즈 내비 없이 **허브 앤 스포크**(`ko-01` 이 허브, 나머지는 산문 링크로 참조). Mermaid 렌더는 `npx -y @mermaid-js/mermaid-cli -i x.mmd -o x.png -b transparent -s 2 -p <pptr.json>` — puppeteer 가 크롬을 못 찾으므로 `executablePath` 를 설치된 Chrome 으로 지정한 config 가 필요하다.
