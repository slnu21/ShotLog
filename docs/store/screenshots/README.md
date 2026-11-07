# Store 리스팅 스크린샷 / Store listing screenshots

**1920×1080** PNG 5장 + 16:9 히어로를 **한국어(`ko/`)·영어(`en/`)** 두 세트로 제공합니다. 파일명 순서가 곧 리스팅 순서입니다.

| 파일 | 장면 / Scene | 말하려는 것 |
|---|---|---|
| `01-capture.png` | 실제 앱 위에 뜬 메모 카드 / Note card over a real app | 핵심 가치 — 찍는 순간 "왜"를 남긴다 |
| `02-annotate.png` | 주석이 들어간 캡처 / Annotated capture | 화살표·박스로 콕 집기 |
| `03-export.png` | Markdown 원문 + 렌더 결과 / Markdown source + rendered | 결과물 — 어디서나 열리는 문서 |
| `04-inbox.png` | 인박스 / Inbox | 나중에 찾고 고치기 |
| `05-local.png` | 로컬 전용 + 기능 요약 / Local-only + highlights | 신뢰 · 기능 범위 |

히어로: `../assets/Hero-1920x1080.ko.png` · `../assets/Hero-1920x1080.en.png`.
설정 창은 의도적으로 뺐습니다 — 설치를 설득하지 못하는 화면이라서입니다.

## 재생성 / Regenerate

```powershell
powershell -ExecutionPolicy Bypass -File scripts\render-store-shots.ps1 -Build
```

두 단계로 나뉩니다.

1. **재료** — 앱의 `--screens <dir> <ko|en>` dev 훅이 샘플 시나리오("결제 500 에러 조사")를 시드해 창 렌더(2x), 합성 앱 화면(`StoreShotArt`), **실제 내보내기 결과**(`export.md`/`export.html`)를 `%TEMP%\ShotLog-store-shots\<lang>\` 에 씁니다.
2. **조립** — 헤드리스 Chrome(없으면 Edge)이 `scripts/store-shots/scene.html` 로 재료를 배치하고 캡션을 얹어 찍습니다.

캡션 문구는 `scene.html` 의 `COPY` 한 곳에서 고칩니다(앱 UI 문자열이 아니므로 `_gen_strings.py` 대상 아님).
캡션 폰트(Pretendard)는 jsDelivr 에서 받으며, 오프라인이면 맑은 고딕으로 대체됩니다.

## 참고 / Notes

- Partner Center는 데스크톱 스크린샷 **1~10장**(1366×768 이상, PNG)을 언어별로 받습니다 — ko-KR 에 `ko/`, en-US 에 `en/`.
- 캡처된 앱 화면은 전부 합성입니다(가상의 "데모 쇼핑", 도메인은 예약 도메인 `example.com`). 실제 제품·브랜드는 나오지 않습니다.
- 메모 카드의 파일명 미리보기(`MapLabel`)는 렌더 시각을 따르므로 실행할 때마다 바뀝니다(TASKS의 `CapturedAt` 항목과 같은 뿌리).
