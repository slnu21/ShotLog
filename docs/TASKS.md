# ShotLog — 작업 추적

> 세션 간에 살아남는 **단일 진실 소스**. 진행 중 작업·백로그·미결 결정을 여기에 둔다. 새 세션은 먼저 이 파일을 읽는다.
> 완료된 작업은 항목을 **제거**하고 `docs/개발로그/YYYY-MM-DD-NN-<slug>.md` 를 새로 생성(1 커밋 = 1 파일). 진입점은 `docs/개발로그/INDEX.md`.

## 진행 중

<!-- 없음 -->

## 백로그

우선순위 = 위→아래.

- [ ] **블로그 발행 파이프라인** — 원고 4편이 `docs/blog/` 에 있지만 **아직 아무 데도 발행되지 않았다.** 발행처는 `SlnU-blog`(Jekyll · GitHub Pages). 필요한 것:
  - `_posts/YYYY-MM-DD-<slug>.md` 로 이관 + front matter(`title`·`date`(+0900)·`categories`·`tags`·`series`·`excerpt`)
  - 이미지(`./images/*.png`, `../store/screenshots/ko/*.png`)를 호스팅 URL 로 교체
  - `ko-02` 본문의 **Atlas ko-05 참조를 실제 URL 로 연결**(현재 산문 + HTML 주석 자리표시). 다른 저장소 글이라 상대경로가 해석되지 않는다.
  - 참고: Atlas·Pulsar 기존 7편도 미이관이라 이 파이프라인 자체가 아직 없다. 한 번 만들면 전부에 재사용된다.
- [ ] **Atlas `ko-05-microsoft-store.md` 역방향 링크** — 그 글 61행의 ShotLog 소개 불릿에 `ko-01-capture-gap` 링크 연결. `start` 저장소, 별도 커밋. **위 발행 파이프라인이 생긴 뒤에** 해야 링크가 유효하다.
- [ ] **`docs/store/STORE_RELEASE.md` 에 게시 이력 섹션** — P2 글에서 "지금은 출시 문서 맨 위에 게시 이력을 적는다"고 썼는데, 실제로는 1.2.0.0 절에 산문으로만 있다. 버전 · 인증 통과일 · 게시일 표를 맨 위에 두는 게 글과도 맞고 다음 릴리스에도 맞다.
- [ ] **WGC 캡처 백엔드** — `ICaptureService` 구현체는 `GdiCaptureService` 하나뿐. 전체화면 게임이 GDI 에서 검게 나오는 알려진 한계 때문에 seam 만 남겨 둔 상태. 실제로 `Windows.Graphics.Capture` 백엔드를 붙이면 "미리 비워 둔 자리"라는 블로그 글이 그때 성립한다(지금은 결말이 없어 글감에서 제외).
- [ ] **`PrintWindow` 의 DWM 그림자 여백** — `GetWindowRect` 는 그림자를 포함한 사각형을 주므로 활성 창 캡처에 투명 여백이 생긴다. 해법인 `DWMWA_EXTENDED_FRAME_BOUNDS`(=9)와 `DwmGetWindowAttribute` 가 `Native.cs` 에 **선언만 돼 있고 쓰이지 않는다.**

---

**갱신 규칙**
- 새 작업 착수 → 진행 중에 항목 추가(시작일 + slug + 다음 단계 + 미결 결정). `/work` 가 자동 등록.
- 단계 전환·세션 종료 → 진행 중 항목의 "다음" 메모 최신화.
- 작업 완료 → 항목 제거 + `docs/개발로그/YYYY-MM-DD-NN-<slug>.md` 생성 + `INDEX.md` 해당 날짜 섹션 상단에 한 줄. `/devlog` 가 처리.

**블로그 슬레이트(완료)** — 4편 전부 `docs/blog/` 에 있다. 기획·문체 규칙은 데브로그 (1)(2)(5)(6) 참조. 시리즈 내비 없이 **허브 앤 스포크**(`ko-01` 이 허브, 나머지는 산문 링크로 참조). Mermaid 렌더는 `npx -y @mermaid-js/mermaid-cli -i x.mmd -o x.png -b transparent -s 2 -p <pptr.json>` — puppeteer 가 크롬을 못 찾으므로 `executablePath` 를 설치된 Chrome 으로 지정한 config 가 필요하다.
