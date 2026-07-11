# ShotLog — 작업 추적

> 세션 간에 살아남는 **단일 진실 소스**. 진행 중 작업·백로그·미결 결정을 여기에 둔다. 새 세션은 먼저 이 파일을 읽는다.
> 완료된 작업은 항목을 **제거**하고 `docs/개발로그/YYYY-MM-DD-NN-<slug>.md` 를 새로 생성(1 커밋 = 1 파일). 진입점은 `docs/개발로그/INDEX.md`.

## 진행 중

<!-- 없음 -->

## 백로그

- [ ] **블로그 슬레이트 나머지 2편** — 기획·P1·P2 는 2026-07-12 완료(데브로그 (1)(2)). 기획 원본은 계획 파일 `shotlog-cozy-moon.md`.
  - **P3** `docs/blog/ko-03-fail-soft.md` — 「절대 죽지 않게 만들었더니, 조용히 지웠습니다」. 근거: `Infrastructure/CaptureStore.cs` 의 `Load()` catch 주석·`BackupCorruptFile()`, `App.xaml.cs` 의 `NotifyCaptureFailed()`(실패 정책 비대칭 — 핫키는 침묵, 명시적 액션은 알림). 다이어그램 `images/fail-soft-erase.mmd` 필요. chrome 은 ko-04 식(태그라인만, CTA 없음) — 제품 없이도 읽히는 유일한 글이라.
  - **P4** `docs/blog/ko-04-dev-hooks.md` — 「앱에게 시켰습니다 — 자기 스크린샷을 직접 찍으라고」. `--selftest`/`--genicon`/`--genassets`/`--screens`, 오프스크린 렌더의 두 번 펌핑, APPX1619 반올림(71×125%=88.75→89). 다이어그램 `images/dev-hooks.mmd` 필요. P2 에서 흘린 에셋 52종을 여기서 회수.
  - 메모: 시리즈 내비 없이 **허브 앤 스포크** — P1이 허브, 나머지는 산문 링크로 참조.
  - 메모: Mermaid 렌더는 `npx -y @mermaid-js/mermaid-cli -i x.mmd -o x.png -b transparent -s 2 -p <pptr.json>`. puppeteer 가 크롬을 못 찾으므로 `executablePath` 를 설치된 Chrome 으로 지정한 config 를 `-p` 로 넘겨야 한다.
- [ ] **Store 제품 링크를 저장소에 기록** — 제품 ID `9PC70G3LNQ8Q` 가 `README.md`·`docs/store/listing.md` 어디에도 없다. 지금은 블로그 CTA 에만 박혀 있다.
- [ ] **`CLAUDE.md` 문서 부패 수정** — 두 문장이 이제 거짓: "ShotLog ships as a portable exe, not MSIX"(현재 MSIX 로 스토어 게시), "All user-facing strings are Korean"(한/영 UI, 중립 리소스는 영어).
- [ ] **핫키 등록 실패가 조용히 죽는다** — `App.RegisterHotKeys()` 가 `HotkeyManager.TryRegister()` 의 `bool` 반환값을 보지 않는다. 다른 앱과 단축키가 충돌하면 예외 없이 `false` 만 돌아오고, 사용자는 "왜 이 단축키만 안 되지?" 를 알 길이 없다. (P3 의 논지와 정확히 같은 병 — 고치면 P3 에서 상호 참조 가능.)
- [ ] **Atlas 블로그 ko-05 역방향 링크** — `start` 저장소 `docs/blog/ko-05-microsoft-store.md` 의 ShotLog 소개 불릿에 P1 링크 연결(별도 repo·별도 커밋). P2 본문의 ko-05 참조도 발행 URL 로 연결해야 한다(현재 산문 + HTML 주석).
- [ ] **블로그 발행 이관** — `SlnU-blog` Jekyll `_posts/YYYY-MM-DD-slug.md` + front matter + 이미지 URL 교체. Atlas·Pulsar 기존 7편도 미이관이라 파이프라인 자체가 아직 없다.

---

**갱신 규칙**
- 새 작업 착수 → 진행 중에 항목 추가(시작일 + slug + 다음 단계 + 미결 결정). `/work` 가 자동 등록.
- 단계 전환·세션 종료 → 진행 중 항목의 "다음" 메모 최신화.
- 작업 완료 → 항목 제거 + `docs/개발로그/YYYY-MM-DD-NN-<slug>.md` 생성 + `INDEX.md` 해당 날짜 섹션 상단에 한 줄. `/devlog` 가 처리.
