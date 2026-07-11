# 개발로그 INDEX

최신순. 1 커밋(또는 PR) = 1 파일. 상세는 각 파일을 참조.

새 항목 추가 시: `docs/개발로그/YYYY-MM-DD-NN-<slug>.md` 생성 + 이 파일 상단(해당 날짜 섹션)에 한 줄 추가.

## 2026-07-12
- [(6) 블로그 P4 — 앱에게 시켰습니다, 자기 스크린샷을 직접 찍으라고 — 슬레이트 4편 완결. 테스트 프로젝트 0개짜리 앱이 스스로를 검증하고 릴리스 에셋까지 만드는 CLI 훅 네 개(--selftest·--screens·--genassets·--genicon). 창을 (-10000,-10000)에 띄워 RenderTargetBitmap 렌더 — Show() 직후 렌더하면 덜 그려진 프레임이라 UpdateLayout→Dispatcher(Loaded)→UpdateLayout 두 번 펌핑. APPX1619 는 정수 나눗셈이 71×125%=88.75 를 88 로 자른 것(89여야 함). 에셋이 코드라 한 줄 고치고 재실행하면 52종 전부 재생성. 논지: 낡으려면 앱이 먼저 낡아야 한다. 다이어그램 dev-hooks 동봉](2026-07-12-06-blog-dev-hooks-post.md)
- [(5) 블로그 P3 — 절대 죽지 않게 만들었더니, 조용히 지웠습니다 — 제품 없이도 읽히는 유일한 글. "핫키·저장소 IO 에서 절대 throw 않는다"는 자기 원칙이 낳은 silent data loss: 손상 captures.json → Load 실패 → 빈 리스트 → 다음 Save 가 원장을 영구 삭제(첫 실행과 구별도 안 됨). 해법은 throw 가 아니라 .bak 대피 — fail-soft 는 "조용히 성공한 척"이 아니라 "조용히 훼손하지 않기". 실패 정책 비대칭(핫키는 침묵, 명시적 액션은 알림)과 이번에 찾은 핫키 등록 실패 버그 회수. 훅은 지어내지 않고 실제 경위(코드 리뷰 중 발견)로. 다이어그램 fail-soft-erase 동봉](2026-07-12-05-blog-fail-soft-post.md)
- [(4) CLAUDE.md 문서 부패 수정 + Store 제품 링크 기록 — 에이전트가 매 세션 읽는 파일의 두 문장이 거짓이 돼 있었다: "portable exe, not MSIX"(실제로 AutoStartService 는 런타임에 StartupTask/HKCU Run 분기, DisabledByUser 잠금 포함), "All user-facing strings are Korean"(한/영 이중, 중립=영어 — 문자열 추가는 _gen_strings.py 키 테이블 재생성, 생성 파일 수기 편집 금지). 그리고 Store 제품 ID 9PC70G3LNQ8Q 가 저장소 어디에도 없어 CLAUDE.md·README·listing.md 에 기록. 문서 부패 자체를 글감으로 쓰려다 버린 이유도 함께](2026-07-12-04-docrot-store-link.md)
- [(3) 단축키 등록 실패를 트레이 알림으로 표면화 — RegisterHotkeys() 가 TryRegister() 의 bool 을 버리고 있었다. 타 앱이 점유한 제스처는 RegisterHotKey 가 예외도 콜백도 없이 false 만 반환 → 사용자에겐 "눌렀는데 아무 일도 안 일어남"으로만 보임. CaptureStore 의 silent data loss 와 같은 병. 실패 제스처를 모아 Notify_HotkeyFailedFormat 알림(_gen_strings.py 재생성). NotifyOnCapture 로 게이트하지 않음 — 설정 문제라 알림 끈 사용자도 알아야 한다. 빌드 0/0 · selftest OK](2026-07-12-03-hotkey-failure-notify.md)
- [(2) 블로그 P2 — 겉은 1.2.0.0, 속은 1.1.0.0 — 1.2.0.0 업로드가 "패키지 전체 이름 충돌"로 거부된 사건이 축. 증분 MSIX 빌드가 번들 겉껍질에만 새 버전을 쓰고 내부 개별 패키지 Package Version 은 캐시 재사용 → 클린 리빌드. .msixupload 를 뜯어 AppxBundleManifest 의 모든 버전 확인하는 검증법, WACK 의 모순(미서명 업로드본 vs 서명·신뢰 요구)을 run-wack.ps1 로 푼 방식, 릴리스 노트를 1.1.0.0 미게시로 착각한 실수. Atlas ko-05("왜 스토어인가")를 명시적으로 접고 "그다음"만 다루는 속편 구조 — 제목에서 "Microsoft Store" 의도적 제외. 다이어그램 msix-version-cache 동봉](2026-07-12-02-blog-store-update-post.md)
- [(1) 블로그 소개글 — 캡처와 기록 사이의 틈 — 소재 12종 발굴 후 슬레이트 4편 확정(P1 소개·P2 스토어·P3 fail-soft·P4 dev훅), P5~P7 미채택. 허브 글이라 나머지 3편이 제품 설명을 여기 위임. Atlas ko-05 가 ShotLog 를 이름까지 부르고 링크할 곳이 없던 빚을 갚는 착지점. 제목에서 제품명 제거(훅 규칙), 기존 ko 스크린샷 4장 재활용해 신규 자산 0. 시리즈 내비 없이 허브 앤 스포크 + PulsarDock 식 경량 chrome](2026-07-12-01-blog-intro-post.md)
