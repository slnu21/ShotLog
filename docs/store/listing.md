# ShotLog — Store 리스팅 카피

Partner Center의 언어별 Store listing 입력에 사용하세요. 한국어/영어 두 버전을 제공합니다.

- **앱 이름 / App name:** ShotLog
- **스토어 제품 페이지 / Store product page:** https://apps.microsoft.com/detail/9PC70G3LNQ8Q (제품 ID `9PC70G3LNQ8Q`, 게시자 SlnU)
- **카테고리 / Category:** 생산성 (Productivity) — 보조: 유틸리티 및 도구 (Utilities & tools)
- **검색 키워드 / Search terms** (Partner Center 는 언어별 최대 7개 — 일반어 "스크린샷/캡처"는 기본 캡처 도구·대형 무료 앱이 독식하므로 **쓰임새 조합어**로 간다):
  - ko: `스크린샷 메모` · `캡처 메모` · `마크다운` · `버그 리포트` · `작업 일지` · `스크린샷 정리` · `Obsidian`
  - en: `screenshot notes` · `screenshot markdown` · `bug report` · `annotate screenshot` · `screenshot organizer` · `work log` · `obsidian`
- **스크린샷 / Screenshots:** `screenshots/<ko|en>/01~05` 순서 그대로 + 히어로 `assets/Hero-1920x1080.<ko|en>.png` — 상세는 `screenshots/README.md`.
- **시스템 요구사항 / System requirements:** Windows 10 버전 1809(빌드 17763) 이상, x64

---

## 한국어

### 짧은 설명 (Short description)
왜 찍었는지 잊어버린 스크린샷은 이제 그만. 찍는 순간 한 줄 메모를 붙이고, 모아서 Markdown 문서로 내보내세요.

### 설명 (Description)
스크린샷 폴더를 열면 `Screenshot (47).png`, `(48).png`… 화면은 그대로인데 **왜 찍었는지는 남아 있지 않습니다.** ShotLog는 그 이유가 가장 선명한 순간 — 찍은 직후 — 에 한 줄을 남기게 해 주는 트레이 앱입니다.

단축키를 누르면 화면이 잡히고 작은 메모 카드가 뜹니다. 적고 Enter를 누르면 프리셋 폴더로 분류까지 끝납니다. 쌓인 캡처는 인박스에서 다시 보고, 시간순 Markdown 문서 한 편으로 내보낼 수 있습니다.

**이런 분께**
- **버그 재현을 기록하는 개발자·QA** — 단계마다 찍고 한 줄씩 적으면, 그대로 이슈에 붙일 리포트가 됩니다.
- **공부·리서치 노트를 쓰는 분** — 강의 화면이나 자료를 찍으면서 요점을 적고, 나중에 문서로 묶습니다.
- **Obsidian·Markdown으로 작업 일지를 쓰는 분** — 내보낸 문서와 이미지 폴더가 볼트에 그대로 들어갑니다.

모든 데이터는 내 PC에만 저장됩니다. 네트워크 호출이 전혀 없고, 계정도 필요 없습니다.

**주요 기능**
- 다섯 가지 캡처: 즉시 캡처(활성 모니터 → 활성 프리셋 바로 저장), 캡처+메모, 영역 선택, 활성 창, 클립보드로 바로 복사
- 주석 — 저장 전에 펜·형광펜·화살표·박스·텍스트로 표시(저장한 캡처도 인박스에서 다시 편집)
- 전역 단축키 — 어떤 앱 위에서도 동작, 원하는 키를 눌러서 지정(쓰지 않는 단축키는 끌 수 있음)
- 프리셋 — 저장 폴더·색상·기본 태그를 묶어 두고 캡처 시 한 번에 선택
- 인박스 — 최근 캡처를 썸네일로 모아 보고, 메모/태그를 즉석에서 편집·검색·필터·삭제
- 글쓰기 내보내기 — 태그/프리셋/기간으로 골라 시간순 Markdown 문서로 내보내기(이미지 폴더 포함, GitHub·Obsidian·VS Code에서 그대로 열림)
- 사이드카 — PNG 옆에 같은 이름의 .md를 함께 저장해 탐색기에서도 메모 확인(선택)
- 트레이 상주 · 단일 인스턴스 · Windows 시작 시 자동 실행(선택)
- 한국어/영어 UI — 설정에서 즉시 전환(시스템 자동 / 한국어 / English)
- 로컬 전용 — 스크린샷과 메모는 내 기기에만 저장, 외부 전송·추적 없음

### 이번 버전의 새로운 기능 (What's new) — v1.4.0
단축키를 이제 '눌러서' 지정합니다. 손으로 타이핑하던 설정을 걷어냈습니다.
- **단축키를 눌러서 지정합니다** — 예전엔 `Ctrl+Alt+S`처럼 조합을 손으로 적어야 했습니다. 이제 칸을 누르고 원하는 키를 누르면 그대로 잡힙니다. 오타도, 표기법도 신경 쓸 필요가 없습니다.
- **문제는 그 자리에서 바로 알려 줍니다** — 예전엔 저장을 눌러야 잘못된 지정을 알았고, 다른 앱과 충돌하면 설정 창이 닫힌 뒤에야 알림으로 떴습니다. 이제 수식키가 빠졌거나 이미 쓰이는 조합이면 칸 바로 아래에 즉시 표시됩니다.
- **필요 없는 단축키는 끌 수 있습니다** — 칸을 비우면 그 단축키는 꺼집니다. 예전엔 빈 값이 저장 자체를 막아, 일부만 쓰고 싶어도 방법이 없었습니다.
- **쓰던 단축키도 다시 지정됩니다** — 이미 등록한 단축키를 다시 누르면 재지정 대신 캡처가 실행되던 문제를 고쳤습니다. 녹화하는 몇 초 동안만 단축키를 잠시 내려놓아, 지금 쓰는 조합도 그대로 다시 잡을 수 있습니다.
- **트레이 메뉴에 단축키가 함께 표시됩니다** — 마우스만 쓰더라도 어떤 단축키가 있는지 메뉴에서 바로 확인할 수 있습니다.
- 한글 입력기가 켜져 있어도 녹화되고, Esc로 취소·Backspace로 지웁니다.

_이전 버전 v1.3.0: 조용히 실패하던 자리 정리 — 손상된 설정 백업·중단돼도 잘리지 않는 저장, 저장/복사 실패 알림, 안전해진 단축키 규칙, 문제 발생 시 로그 기록. v1.2.0: 글쓰기 내보내기의 이미지별 타임스탬프(위치·형식 지정, 실시간 미리보기), 캡처 실패 트레이 알림, 손상된 캡처 기록 자동 백업. v1.1.0: 글쓰기 내보내기 개선(메모 인라인 편집·이미지 너비·전체 선택/해제·출력 폴더 기억), 인박스 카드 개편·프리셋 이동, 설정 색상 피커. v1.0.0: 첫 출시(네 가지 캡처 모드, 프리셋, 인박스, Markdown 내보내기, 사이드카, 한국어/영어 UI)._

---

## English

### Short description
Never forget why you took a screenshot. Add a one-line note the moment you capture, then export your captures as a Markdown document.

### Description
Open your screenshots folder: `Screenshot (47).png`, `(48).png`… The pixels are all there, but **the reason you took them is gone.** ShotLog is a tray app that lets you write that reason down at the moment it's clearest — right after you capture.

Press a hotkey, the screen is grabbed, and a small note card appears. Type a line, hit Enter, and it's filed into its preset folder. Later, review everything in the Inbox and export it as one chronological Markdown document.

**Made for**
- **Developers and QA logging a bug repro** — capture each step with a line of context, and you already have a report to paste into the issue.
- **Study and research notes** — grab slides or sources as you go, jot the point, bundle them into a document later.
- **Obsidian / Markdown work logs** — the exported document and its images folder drop straight into your vault.

Everything stays on your PC. No network calls, no account.

**Highlights**
- Five capture modes: instant (active monitor → active preset), capture + note, region select, active window, and straight to the clipboard
- Annotate — pen, highlighter, arrows, boxes and text before you save (re-edit saved captures from the Inbox too)
- Global hotkeys that work over any app — set one by pressing it, and switch off the ones you don't need
- Presets that bundle a destination folder, an accent color, and default tags — pick one at capture time
- Inbox to browse recent captures as thumbnails and edit memos/tags inline, with search, preset filter, and delete
- Export to portable Markdown — filter by tag/preset/date, pick what to include, and get a chronological document plus an images folder that opens anywhere (GitHub, Obsidian, VS Code)
- Optional sidecar: a same-named .md next to each PNG so notes are visible in Explorer too
- Tray-resident, single-instance, optional start-with-Windows
- Korean & English UI — switch instantly in Settings (System auto / 한국어 / English)
- Local-only: screenshots and notes are stored on your device — no uploads, no tracking

### What's new — v1.4.0
You now *press* a shortcut to set it — no more typing gestures by hand.
- **Press to set a hotkey** — you used to spell out the combo, like `Ctrl+Alt+S`. Now click the field, press the keys, and it's captured. No spelling, no syntax.
- **Problems show up right there** — an invalid binding used to surface only after you hit Save, and a clash with another app only after the window had closed, as a notification. Now a missing modifier or an already-taken combo appears inline, right under the field, as you press.
- **Turn off the shortcuts you don't need** — leave a field empty to disable it. An empty value used to block saving entirely, so there was no way to use only some of them.
- **Re-recording one you already use now works** — pressing an already-registered shortcut used to fire a capture instead of rebinding. The hotkeys stand down for the few seconds you're recording, so even a combo you use rebinds cleanly.
- **Shortcuts now show next to their actions in the tray menu** — even mouse-only, you can see which shortcuts exist.
- Records even with the Korean IME on; Esc cancels, Backspace clears.

_Previous v1.3.0: cleaned up the places that failed quietly — corrupt-settings backup and saves that can't be left truncated, save/copy-failure notices, safer hotkey rules, a log when something goes wrong. v1.2.0: per-image timestamps in Compose & Export (placement, custom format, live preview), capture-failure tray notifications, auto-backup of a corrupt capture index. v1.1.0: Compose & Export improvements (inline memo edit, image width, select all/clear, remembered output folder), redesigned Inbox cards & move-to-preset, Settings color picker. v1.0.0: initial release (four capture modes, presets, Inbox, Markdown export, sidecars, Korean & English UI)._

> 참고: 앱 UI는 **한국어/영어를 모두 지원**합니다(설정에서 즉시 전환, 기본은 시스템 언어 자동). 스크린샷은 `screenshots/ko` · `screenshots/en` 두 세트를 제공하니 Partner Center의 언어별 리스팅(ko-KR / en-US)에 각각 사용하세요.
