# (3) 단축키 등록 실패를 트레이 알림으로 표면화

커밋 `94edd1e`.

## 배경
블로그 P3(fail-soft)를 쓰려고 코드를 다시 읽다가 발견. `App.RegisterHotkeys()` 가 `HotkeyManager.TryRegister()` 의 `bool` 반환값을 **그냥 버리고** 있었다. 다른 앱이 이미 점유한 제스처는 `RegisterHotKey` 가 예외도 콜백도 없이 `false` 만 돌려주므로, 사용자에게는 "단축키를 눌렀는데 아무 일도 안 일어난다"로만 보인다. 원인을 알 방법이 없다.

`CaptureStore.Load()` 의 silent data loss(v1.2 수정)와 **정확히 같은 병** — 실패를 처리하는 것과 실패를 없었던 일로 만드는 것을 헷갈린 것.

## 변경
- `App.RegisterHotkeys()` — 로컬 `Register()` 헬퍼로 감싸 실패한 제스처를 모으고, 하나라도 있으면 `NotifyHotkeysFailed()` 로 트레이 알림. 설정 저장 시 재등록되므로 바꾼 단축키가 또 충돌하면 다시 알린다.
- 신규 문자열 키 `Notify_HotkeyFailedFormat` — `_gen_strings.py` 테이블에 `(key, en, ko)` 추가 후 재생성(resx 2종 + `Strings.Designer.cs`). 생성 파일은 수기 편집 금지.
- 규율 유지: `NotifyCaptureFailed()` 와 동일하게 best-effort, 절대 throw 하지 않음.

## 검증
`dotnet build ShotLog.sln` 경고 0 / 오류 0 · `--selftest` `RESULT=OK`.

## 함정
- 알림을 `Settings.NotifyOnCapture` 로 게이트하지 **않았다.** 그 토글은 "캡처 성공 알림"을 위한 것이고, 등록 실패는 설정 문제라 알림을 꺼 둔 사용자도 알아야 한다. `NotifyCaptureFailed()` 도 같은 이유로 게이트되지 않는다.
- `_hotkeys` 필드를 클로저에서 직접 쓰면 nullable 경고가 난다 → 지역 변수 `mgr` 에 담아 캡처.
