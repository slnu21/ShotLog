# (10) 스토어 리스팅 개편 — 결과물을 보여줘야 할 자리가 빈칸이었다

브랜치 `develop-store-listing-v2` · 머지 `b0fe89a` · 커밋 `5503904` · `ea57efc` · 관련: TASKS 「제품 방향 (2026-11-07)」

## 배경

다운로드가 저조해 앱 가치·지속 여부를 검토했다. Partner Center 상 **조회 대비 전환이 낮다**(사용자 확인) → 페이지까지는 오는데 설치를 안 한다 = 리스팅 문제. 블로그 4편은 이미 발행됐으니 유입 쪽보다 **페이지 자체**가 먼저다. 결론은 "중단하지 않되 기능 확장 동결, 리스팅 → 1.5.0(온보딩·블러/모자이크·`CapturedAt`) 순서"로 TASKS 에 박았다.

기존 리스팅을 열어 보니:

- 스크린샷 4장 전부 **검은 캔버스 한가운데 창 하나**, 화면 절반이 빈 공간. 캡처 내용은 회색 줄 자리표시자라 *무엇을 찍어 무엇을 남기는지*가 안 보인다. 캡션 없음.
- 첫 장이 인박스(목록 관리) — 이 앱의 "아하"는 목록이 아니라 **캡처 직후의 메모 카드와 그 결과물**이다. 한 칸은 설정 창이 차지.
- **`02-compose` 의 "렌더된 미리보기" 패널이 빈칸.** WebView2 는 별도 HWND 라 `RenderTargetBitmap` 에 안 찍힌다. 이 앱의 결과물을 보여줘야 할 유일한 자리가 스토어에서 빈 박스로 나가고 있었다.
- 히어로는 아이콘+슬로건뿐이고 **한국어가 구워져** 영어 리스팅에도 그대로 나갔다(`StoreAssetGenerator.BuildHero`).
- 카피는 "가벼운 시스템 트레이 앱입니다"로 시작하는 기능 목록. "네 가지 캡처"(실제 다섯 — 클립보드), 주석 기능 미언급.

## 변경

### 2단계 파이프라인 — 재료는 앱이, 조립은 HTML 이
- `App.xaml.cs:RunScreensAndExit` — `--screens <dir> <ko|en>` 이 이제 **재료만** 쓴다: 창 2x 렌더(`inbox.png`·`quicknote.png`, 캔버스 합성 없이 투명 그대로), 합성 앱 화면(`host.png`·`annotated.png`), 그리고 **실제 exporter 출력**(`MarkdownExporter.BuildPreview` → `export.md`, `BuildHtmlPreview` → `export.html`). 시드는 한 이야기("결제 500 에러 조사" — 재현 → 콘솔 타임아웃 → 스테이징 정상 → 해결)라 내보낸 문서가 진짜 버그 리포트처럼 읽힌다. 시각은 고정(2026-11-04)이라 재실행해도 문서가 같다. `QuickNoteWindow.MemoBox` 에 메모를 채우고 캐럿을 끝으로.
- `App.xaml.cs:ShotWindow` — 2x(192 DPI) 렌더로. 1920 장면에서 1x 를 늘리면 흐리다. 옛 `SaveComposited`·`MakeSampleBitmap` 제거.
- `Infrastructure/StoreShotArt.cs`(신규) — 가상의 "데모 쇼핑" 결제 화면을 GDI 로 그린다(4장면: 실패 토스트·콘솔·스테이징·해결). 도메인은 예약 도메인 `example.com`, 실제 브랜드 없음. `Annotate` 는 `AnnotationWindow` 기본 펜(#F85149)으로 박스+화살표+텍스트 — 실제 도구 결과와 같은 모양.
- `scripts/store-shots/scene.html`(신규) — 1920×1080 장면 조립 + ko/en 캡션(`COPY` 한 곳). 장면: capture · annotate · export(원문 `.md` 창 + 렌더 결과 창) · inbox · local(기능 칩) · hero.
- `scripts/render-store-shots.ps1`(신규) — 언어별로 `--screens` → `materials.js` 생성 → 헤드리스 Chrome(없으면 Edge) `--screenshot`. 출력 `docs/store/screenshots/<lang>/0N-<scene>.png`, `docs/store/assets/Hero-1920x1080.<lang>.png`.

### 에셋·카피
- `StoreAssetGenerator` — `BuildHero` 삭제(타일만). 히어로는 렌더 파이프라인이 언어별로. 옛 `Hero-1920x1080.png` 삭제.
- `docs/store/listing.md` — 짧은 설명을 문제 제기형으로("왜 찍었는지 잊어버린 스크린샷은 이제 그만…"), 설명 첫머리에 "이런 분께" 3줄(버그 재현 개발자·QA / 공부·리서치 / Obsidian 작업 일지), 다섯 가지 캡처·주석·눌러서 지정하는 단축키. 검색 키워드를 쓰임새 조합어 7개로(일반어 "스크린샷/캡처"는 기본 캡처 도구·대형 무료 앱이 독식).
- `README.md` 스크린샷 섹션을 새 이미지로. `docs/store/screenshots/README.md`·`STORE_RELEASE.md` 경로/절차 갱신.
- 블로그 원고(`ko-01`·`ko-04`)는 **옛 스크린샷을 설명하는 글**이라 링크만 새 것으로 바꾸면 본문과 어긋난다 → 옛 ko 4장을 `docs/blog/images/app-*.png` 로 보존하고 링크 이전.

## 검증

- `dotnet build ShotLog.sln` → 경고 0 · 오류 0.
- `dotnet run --project src/ShotLog/ShotLog.csproj -- --selftest` → `RESULT=OK`(캡처/저장/내보내기 파이프라인 무변경 확인).
- `scripts\render-store-shots.ps1 -Build` → 12장 생성, `screens.log` 언어별 `RESULT=OK`. 12장 전부 열어 육안 확인(줄바꿈 깨짐 `열립니/다`·한글 자간·아이콘 크기 수정 후 재렌더).
- 단위 테스트 없음: 이번 변경은 dev 훅의 렌더링 코드뿐이라 테스트할 순수 로직이 없다(저장소에 테스트 프로젝트도 없음).

## 결정·함정

- **③ 결과물 장면은 실제 Obsidian 창이 아니라 앱 자신의 HTML 내보내기 결과로.** 제3자 앱 UI 를 모사하지 않고, 사용자가 실제로 받는 것을 보여준다. "GitHub·Obsidian·VS Code 에서 열림"은 캡션 텍스트로만.
- **레이아웃·카피는 C# 이 아니라 HTML 에.** WPF `DrawingVisual` 로 타이포를 짜면 캡션 한 줄 고칠 때마다 빌드다. 캡션은 앱 UI 문자열이 아니므로 `_gen_strings.py` 대상도 아니다.
- **함정 — WebView2 는 `RenderTargetBitmap` 에 안 찍힌다.** 옛 02-compose 빈칸의 원인. 렌더된 결과가 필요하면 HTML 을 브라우저로 따로 찍어야 한다.
- **함정 — PowerShell 5.1 의 `Get-Content -Raw` 는 문자열에 PS\* note property 를 붙인다** → `ConvertTo-Json` 이 문자열이 아니라 객체를 직렬화(`md.split is not a function`). `[IO.File]::ReadAllText` + `ConvertTo-Json -InputObject`.
- **함정 — `$ErrorActionPreference='Stop'` 아래서 Chrome 의 stderr 진행 메시지가 PS 5.1 에서 종료 오류가 된다.** 호출 구간만 `Continue`.
- **함정 — `file://` 페이지는 `fetch()` 불가** → Markdown 은 `materials.js` 로 넘긴다.
- 메모 카드의 파일명 미리보기(`MapLabel`)는 렌더 시각을 따라 스크린샷마다 바뀐다 — TASKS 의 `CapturedAt` 항목과 같은 뿌리라 거기서 함께 푼다.
- **재개 트리거:** 리스팅만 제출(패키지 없이) → 2–3주 전환율 측정 → 1.5.0. 히어로에 앱 이름 텍스트가 스토어 오버레이와 겹치면 글자 없는 버전으로.

## 비목표

- Partner Center 제출 — 외부 게시라 사용자가 수동으로.
- 앱 이름 부제("ShotLog – Screenshot Notes") — 이름 예약 + 매니페스트 변경이 필요해 별건.
- 온보딩·블러/모자이크·평점 유도 — 1.5.0 범위(TASKS 「제품 방향」).
