# ShotLog — Store 리스팅 카피

Partner Center의 언어별 Store listing 입력에 사용하세요. 한국어/영어 두 버전을 제공합니다.

- **앱 이름 / App name:** ShotLog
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

### 이번 버전의 새로운 기능 (What's new) — v1.2.0
글쓰기 내보내기를 실제 "초안 작성" 흐름에 맞게 다듬고, 안정성을 높였습니다.
- 글쓰기 내보내기 — 이미지별 타임스탬프: **섹션 제목 / 이미지 아래 캡션 / 표시 안 함** 중에서 선택하고, `yyyy-MM-dd HH:mm:ss`처럼 날짜·시간 형식을 직접 지정(실시간 미리보기). 기존엔 시간만 고정 표시됐습니다.
- 안정성: 캡처 실패 시 트레이 알림으로 알려주고, 캡처 기록 파일이 손상돼도 자동 백업으로 기록을 보호합니다.

_이 업데이트는 1.0.0 이후 첫 스토어 업데이트로, 아래 v1.1.0 개선도 함께 포함합니다._
- 글쓰기 내보내기: 목록에서 메모 바로 편집, 내보내기 이미지 너비 지정, 전체 선택/해제, 출력 폴더·이미지 너비 기억. HTML 내보내기 레이아웃 문제 수정.
- 인박스: 카드 디자인 개편(큰 이미지·아이콘 액션·인라인 편집 가능한 태그 칩), 다른 프리셋으로 이동(태그 교체 선택·기억), 필터로 보이는 항목 전체 선택/해제, 슬림해진 상단 툴바.
- 설정: 프리셋 색상을 팔레트나 Windows 색상 선택기로 지정 — 더 이상 색상 코드를 직접 입력하지 않아도 됩니다.
- 전역: 어디서나 읽기 쉬운 다크 툴팁.

_이전 버전 v1.0.0: 첫 출시(네 가지 캡처 모드, 프리셋, 인박스, Markdown 내보내기, 사이드카, 한국어/영어 UI)._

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

### What's new — v1.2.0
Compose & Export is now tuned for real drafting, plus a stability boost.
- Compose & Export — per-image timestamp: choose **section heading / caption under the image / hidden**, and set your own date-time format like `yyyy-MM-dd HH:mm:ss` (live preview). Previously it only ever showed the time.
- Stability: capture failures now surface as a tray notification, and a corrupt capture-index file is auto-backed-up so your history is never silently lost.

_This is the first Store update since 1.0.0, so it also includes the v1.1.0 improvements below._
- Compose & Export: edit memos inline right in the list, set an export image width, select all / clear, and ShotLog now remembers your output folder and image width. Fixed an HTML-export layout glitch.
- Inbox: redesigned cards (larger image, icon actions, tag chips you can edit inline), move captures to another preset (optionally replacing tags, your choice is remembered), select everything the current filter shows, and a slimmer toolbar.
- Settings: pick preset colors from a swatch palette or the Windows color picker — no more typing hex codes.
- Throughout: readable dark tooltips.

_Previous v1.0.0: initial release (four capture modes, presets, Inbox, Markdown export, sidecars, Korean & English UI)._

> 참고: 앱 UI는 **한국어/영어를 모두 지원**합니다(설정에서 즉시 전환, 기본은 시스템 언어 자동). 스크린샷은 `screenshots/ko` · `screenshots/en` 두 세트를 제공하니 Partner Center의 언어별 리스팅(ko-KR / en-US)에 각각 사용하세요.
