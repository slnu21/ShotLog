# (4) CLAUDE.md 문서 부패 수정 + Store 제품 링크 기록

커밋 `dd0a6a0`.

## 배경
블로그 기획 중 저장소를 훑다가 발견한 부채 둘.

1. **`CLAUDE.md` 가 코드보다 뒤처져 두 문장이 거짓**이 돼 있었다. 에이전트가 매 세션 읽는 파일이라, 틀린 문장은 그대로 틀린 코드를 부른다.
2. **Store 제품 ID 가 저장소 어디에도 없었다.** `README.md`·`docs/store/listing.md`·`STORE_RELEASE.md` 전부. 게시된 앱의 제품 페이지 주소를 아는 사람이 나뿐인 상태.

## 변경
- `CLAUDE.md`
  - "ShotLog ships as a portable exe, not MSIX" → 거짓. `AutoStartService` 는 **런타임에** 패키지 여부를 판별해 MSIX 는 `windows.startupTask`, 비패키지는 HKCU `Run` 으로 분기한다(컨테이너 안에서는 Run 키가 가상화돼 실제로 실행되지 않으므로). 사용자가 작업 관리자에서 끄면 `DisabledByUser` 로 잠기고 프로그램이 되돌릴 수 없다는 점도 기록.
  - "All user-facing strings are Korean" → 거짓. 한/영 이중 UI, 중립 리소스는 영어. 문자열 **추가 절차**(`_gen_strings.py` 키 테이블 → 재생성)와 생성 파일 수기 편집 금지를 명시. `x:Static` 재평가 불가로 언어 전환 시 트레이 메뉴를 다시 만들고 열린 창을 닫는 회피책도 함께.
  - 상단에 Store 게시 사실 + 제품 링크 추가.
- `README.md` — 상단 배지 자리에 Store CTA 링크.
- `docs/store/listing.md` — 제품 페이지 URL + 제품 ID `9PC70G3LNQ8Q` 기록.

## 검증
문서 변경만. 빌드 영향 없음.

## 함정
- 문서 부패 자체를 블로그 글감으로 쓰려다 **버렸다.** Atlas `ko-04-agent-memory.md` 가 "슬림한 CLAUDE.md"를 방법론으로 처방해 놓은 터라, 그게 24일 만에 무너졌다는 글은 그 글의 신용을 깎는다. 글 대신 파일을 고치는 게 맞다.
