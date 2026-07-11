# (2) 블로그 P2 — 겉은 1.2.0.0, 속은 1.1.0.0 (스토어 업데이트 거부기)

커밋 `ca34074`.

## 배경
슬레이트에서 **가장 센 글**로 판단한 편. 2026-07-05 하루 안에 일어난 사건 — 1.2.0.0 업로드가 Partner Center 에서 "패키지 전체 이름 충돌(`SlnU.ShotLog_1.1.0.0_X64_`)"로 거부됐다가, 원인 규명 후 인증 통과·게시까지 끝난 — 을 서사로 삼는다.

**차별화가 이 글의 전제**다. Atlas `ko-05-microsoft-store.md` 가 "왜 스토어인가"(SmartScreen 파란 경고 → Microsoft 가 서명 → 설치·업데이트·런타임을 Store 가 챙김)를 이미 완결했으므로, 그걸 반복하면 "또 스토어 글"이 된다. 그래서 **첫 게시가 아니라 업데이트 레인**으로 각도를 틀었다.

## 변경
- 신규 `docs/blog/ko-02-store-update-lane.md` (10,295자).
- 소제목 4개 + 회수 섹션 1개. 각각 `docs/store/STORE_RELEASE.md` §8 경고 · `scripts/run-wack.ps1` 헤더 주석 · 커밋 `fb55638`→`aef2dbc` 정정 이력에 사실 근거.
  1. 증분 MSIX 빌드가 번들 겉껍질(파일명·Identity)에만 새 버전을 쓰고 **내부 개별 패키지의 `<Package Version>` 은 캐시된 옛 값을 재사용** → 클린 리빌드(`/t:Rebuild`)로 해결.
  2. `.msixupload` → `.msixbundle` → `AppxMetadata/AppxBundleManifest.xml` 의 **모든** `<Package Version>` 확인하는 검증법.
  3. WACK 의 모순 — 스토어 업로드본은 **미서명**이어야 하는데 WACK 는 **설치 가능한(서명·신뢰) 패키지**를 요구. `run-wack.ps1` 이 테스트 번들만 일회용 자체서명 인증서(subject == 패키지 `Publisher`)로 서명·신뢰·검사 후 흔적 제거. OPTIONAL "차단된 실행 파일" FAIL 은 self-contained .NET 런타임 DLL 이 `cmd`/`reg` 문자열을 상수로 품어 생기는 알려진 오탐.
  4. 릴리스 노트를 "1.1.0.0 미게시"로 착각해 What's new 에 1.1 항목까지 넣었다가 전면 정정한 일 — 이 글의 감정적 정점.
- 신규 다이어그램 `docs/blog/images/msix-version-cache.{mmd,png}`.
- chrome: 이미지 주석 + 태그라인 + 마무리 뒤 중앙 CTA(ko-05 식, `## 설치하기` 섹션 없음).

## 검증
- 이미지·내부 링크(`./images/msix-version-cache.png`, `./ko-01-capture-gap.md`) 실존 확인.
- 띄어쓰기 지문 위반 스캔 0건.

## 함정
- **제목에 "Microsoft Store" 를 넣지 않았다.** ko-05 와 나란히 놓이면 "또 스토어 글?"로 읽힌다. 버전 번호를 제목 앞으로 뺀 게 훅으로도 훨씬 강하다.
- ko-05 로의 링크는 **죽은 앵커 대신 산문 + HTML 주석**으로 남겼다. 다른 저장소(`start`) 글이라 상대경로가 해석되지 않는다 → 발행 시 실제 URL 로 연결해야 함.
- **Mermaid 렌더**: `mmdc` 미설치 + puppeteer 가 번들 크롬을 못 찾아 실패. 설치된 Chrome 을 `executablePath` 로 지정한 puppeteer config 를 `-p` 로 넘겨 해결.
- 분량 10,295자 — 기존 최장보다 20% 길다. 함정 4개를 각각 why→what 으로 풀다 보니 압축이 어려웠다(1차 11,112자에서 트림).
