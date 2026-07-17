# ShotLog — Store 리스팅 카피

Partner Center의 언어별 Store listing 입력에 사용하세요. 한국어/영어 두 버전을 제공합니다.

- **앱 이름 / App name:** ShotLog
- **스토어 제품 페이지 / Store product page:** https://apps.microsoft.com/detail/9PC70G3LNQ8Q (제품 ID `9PC70G3LNQ8Q`, 게시자 SlnU)
- **카테고리 / Category:** 생산성 (Productivity) — 보조: 유틸리티 및 도구 (Utilities & tools)
- **검색 키워드 / Search terms:** 스크린샷, 캡처, 메모, 마크다운, 노트, screenshot, capture, markdown, notes, annotate, screenshot organizer
- **시스템 요구사항 / System requirements:** Windows 10 버전 1809(빌드 17763) 이상, x64

---

## 한국어

### 짧은 설명 (Short description)
화면을 캡처하고 곧바로 메모를 붙여, 프리셋 폴더에 정리하고 Markdown으로 내보내는 트레이 도구.

### 설명 (Description)
ShotLog는 "캡처하고, 메모하고, 한 번에 정리"를 위한 가벼운 시스템 트레이 앱입니다. 단축키 한 번으로 화면을 잡고, 떠오른 생각을 바로 적어 두면, 나중에 인박스에서 검토하고 Markdown 문서로 깔끔하게 내보낼 수 있습니다. 모든 데이터는 내 PC에만 저장되며, 네트워크 전송이 전혀 없습니다.

**주요 기능**
- 네 가지 캡처: 즉시 캡처(활성 모니터 → 활성 프리셋 바로 저장), 캡처+메모, 영역 선택, 활성 창
- 전역 단축키 — 어떤 앱 위에서도 동작, 단축키는 직접 변경 가능
- 프리셋 — 저장 폴더·색상·기본 태그를 묶어 두고 캡처 시 한 번에 선택
- 인박스 — 최근 캡처를 썸네일로 모아 보고, 메모/태그를 즉석에서 편집·검색·필터·삭제
- 글쓰기 내보내기 — 태그/프리셋/기간으로 골라 시간순 Markdown 문서로 내보내기(이미지 폴더 포함, GitHub·Obsidian·VS Code에서 그대로 열림)
- 사이드카 — PNG 옆에 같은 이름의 .md를 함께 저장해 탐색기에서도 메모 확인(선택)
- 트레이 상주 · 단일 인스턴스 · Windows 시작 시 자동 실행(선택)
- 한국어/영어 UI — 설정에서 즉시 전환(시스템 자동 / 한국어 / English)
- 로컬 전용 — 스크린샷과 메모는 내 기기에만 저장, 외부 전송·추적 없음

### 이번 버전의 새로운 기능 (What's new) — v1.3.0
조용히 실패하던 자리들을 찾아 없앴습니다. 기록을 잃지 않는 쪽에 집중한 업데이트입니다.
- **설정이 손상돼도 프리셋·단축키가 사라지지 않습니다** — 설정 파일이 깨지면 기본값으로 되돌아가며 그대로 덮어써졌습니다. 이제 원본을 먼저 백업해 두고, 저장이 중간에 끊겨도 기존 파일이 잘리지 않습니다.
- **저장에 실패하면 알려 드립니다** — 프리셋 폴더의 드라이브를 분리했거나 폴더가 지워졌으면, 단축키를 눌러도 아무 일도 일어나지 않고 이유도 알 수 없었습니다. 이제 어느 폴더가 문제인지 알려 줍니다.
- **"복사했습니다"가 사실일 때만 뜹니다** — 다른 앱이 클립보드를 쥐고 있어 복사가 실패해도 성공했다고 알리던 문제를 고쳤습니다.
- **프리셋 이동이 정확해졌습니다** — 파일을 옮기지 못했는데 기록만 바뀌어 실제 위치와 어긋나던 문제를 고치고, 이동 결과를 알려 줍니다.
- **단축키 설정이 안전해졌습니다** — 수식키 없이 글자 하나만 지정하면 그 키를 시스템 전체에서 가로채던 문제를 막고, 같은 단축키를 두 동작에 중복 지정하는 것도 미리 걸러 줍니다.
- 문제가 생겨도 트레이에 계속 남아 있고, 원인은 로그로 남습니다.

_이전 버전 v1.2.0: 글쓰기 내보내기의 이미지별 타임스탬프(위치·형식 지정, 실시간 미리보기), 캡처 실패 트레이 알림, 손상된 캡처 기록 자동 백업. v1.1.0: 글쓰기 내보내기 개선(메모 인라인 편집·이미지 너비·전체 선택/해제·출력 폴더 기억), 인박스 카드 개편·프리셋 이동, 설정 색상 피커. v1.0.0: 첫 출시(네 가지 캡처 모드, 프리셋, 인박스, Markdown 내보내기, 사이드카, 한국어/영어 UI)._

---

## English

### Short description
A tray app to capture your screen, jot a note on the spot, sort it into preset folders, and export to Markdown.

### Description
ShotLog is a lightweight system-tray app for "capture, note, organize — in one go." Grab the screen with a single hotkey, type the thought that prompted it, then review everything later in the Inbox and export a clean Markdown document. Everything stays on your PC — ShotLog makes no network calls.

**Highlights**
- Four capture modes: instant (active monitor → active preset), capture + note, region select, and active window
- Global hotkeys that work over any app, fully remappable
- Presets that bundle a destination folder, an accent color, and default tags — pick one at capture time
- Inbox to browse recent captures as thumbnails and edit memos/tags inline, with search, preset filter, and delete
- Export to portable Markdown — filter by tag/preset/date, pick what to include, and get a chronological document plus an images folder that opens anywhere (GitHub, Obsidian, VS Code)
- Optional sidecar: a same-named .md next to each PNG so notes are visible in Explorer too
- Tray-resident, single-instance, optional start-with-Windows
- Korean & English UI — switch instantly in Settings (System auto / 한국어 / English)
- Local-only: screenshots and notes are stored on your device — no uploads, no tracking

### What's new — v1.3.0
This one hunts down the places that used to fail quietly. It is all about not losing your work.
- **A corrupt settings file no longer costs you your presets and hotkeys** — it used to fall back to defaults and overwrite the original. Now the original is backed up first, and a save that gets interrupted can't leave the file truncated.
- **You're told when a save fails** — if the preset's folder was on a drive you unplugged, or the folder was deleted, the hotkey simply did nothing and never said why. Now it names the folder that's the problem.
- **"Copied" only appears when it's true** — a clipboard held by another app used to still report success.
- **Move-to-preset is honest** — a file that couldn't be moved no longer gets re-filed in the index anyway, and you get told what actually moved.
- **Safer hotkey settings** — a single letter with no modifier used to bind globally and swallow that key everywhere; that's now refused, along with assigning one gesture to two actions.
- If something does go wrong, the tray stays put and the cause is written to a log.

_Previous v1.2.0: per-image timestamps in Compose & Export (placement, custom format, live preview), capture-failure tray notifications, auto-backup of a corrupt capture index. v1.1.0: Compose & Export improvements (inline memo edit, image width, select all/clear, remembered output folder), redesigned Inbox cards & move-to-preset, Settings color picker. v1.0.0: initial release (four capture modes, presets, Inbox, Markdown export, sidecars, Korean & English UI)._

> 참고: 앱 UI는 **한국어/영어를 모두 지원**합니다(설정에서 즉시 전환, 기본은 시스템 언어 자동). 스크린샷은 `screenshots/ko` · `screenshots/en` 두 세트를 제공하니 Partner Center의 언어별 리스팅(ko-KR / en-US)에 각각 사용하세요.
