# (8) 단축키를 눌러서 지정한다 — 그런데 OS 가 그 키를 먼저 가져간다

- 날짜: 2026-07-20
- 브랜치: `develop-hotkey-recorder` → `main` (`--no-ff`)
- 슬러그: `hotkey-recorder`

## 왜

사용자 관점 검토에서 두 지점이 나왔고 그중 하나가 이번 작업이다: **설정의 단축키를 자유 텍스트로 타이핑해야 했다.** `"Ctrl+Alt+S"` 를 오타 없이 쳐야 하고, 틀렸는지는 **저장 버튼을 눌러야** 모달로 알 수 있었다. 다른 앱이 이미 점유한 제스처인지는 검사조차 하지 않아서, 저장하고 설정창이 닫힌 **뒤에** 트레이 풍선으로 — 그것도 동작 이름이 아니라 raw 제스처 문자열로 — 통보됐다. 게다가 단축키를 **끌 수가 없었다**: 빈 값은 `TryParse` 가 거부하고 그게 저장을 막았다.

여섯 개를 다 쓰고 싶지 않은 사용자에게 출구가 없었다는 뜻이다.

## 설계를 결정지은 발견 — 그리고 계획을 한 번 뒤집은 것

레코더를 만들기로 하고 나서 걸린 것: **`RegisterHotKey` 로 등록된 조합은 OS 가 소유 창으로 라우팅하고 포커스된 창에는 절대 전달하지 않는다.** 즉 레코더가 무장해 있어도 사용자가 자기가 이미 쓰는 `Ctrl+Alt+S` 를 누르면 키 이벤트가 오지 않고 **설정창 위로 캡처가 찍힌다.** 자기 단축키의 재녹화가 원리적으로 불가능하다.

이건 라벨링 문제가 아니라 기능적 차단이라 우회가 없다. 앱이 조합을 놓아줘야 한다.

**처음 안은 "설정창이 열려 있는 동안 해제"였고, 설계 검토에서 기각됐다.** 설정창은 모달이 아니라 사용자가 무한정 열어 둘 수 있고(`App.ShowSettings`), 그동안 캡처 단축키 전부가 죽으면 그건 "ShotLog 가 고장났다"로 읽힌다. 제품의 주기능을 UI 하나 열어둔 대가로 끄는 셈이다.

**채택한 것: 녹화 중일 때만 해제.** `HotkeyBox.BeginRecording()` → `App.SuspendHotkeys()`, `EndRecording()` → `ResumeHotkeys()`. 몇 초짜리 창이고, 그 몇 초는 사용자가 명시적으로 키 입력 모드에 들어간 시점이라 안전하다. `EndRecording` 을 **단일 출구**로 만들어 어느 경로(Esc·커밋·포커스 이탈)로 끝나도 복구가 빠지지 않게 했다.

`Resume()` 은 되돌아오지 못한 제스처를 반환한다 — 자리를 비운 몇 초 사이에 다른 앱이 채갈 수 있고, 그걸 조용히 잃으면 **정확히 "앱이 키를 씹는" 것처럼 보인다.** 기존 `Notify_HotkeyFailedFormat` 으로 보고한다(문자열 추가 없음).

여기에 라벨링 문제가 따로 남는다: 복구 이후 재검증이 돌면 자기 단축키가 "다른 앱이 사용 중"으로 뜬다. `RegisteredChords` + `App.HoldsChord` 로 자기 보유분을 걸러내고, **중복 검사를 프로브보다 먼저** 돌린다. 자기 단축키는 "다른 앱"이 아니라 "영역 선택과 같습니다"로 읽혀야 한다. `HoldsChord` 는 `AppSettings` 가 아니라 **실제 등록분**과 비교한다 — 등록이 실패했을 때 둘은 갈라진다.

## 한 것

**`HotkeyManager` — 순수 추가.** 파서는 손대지 않았다(맨 키 거부는 과거 사고의 산물이고 self-test 가 지킨다).
- `Canonicalize(ModifierKeys, Key)` — 방출 어휘와 파싱 어휘가 갈라질 수 없게 `TryParse` 바로 옆에. 덤으로 헤드리스 self-test 가 왕복을 검증한다.
- **`Enum.IsDefined` 가드**: `Key.ToString()` 은 enum 범위 밖 값에서 맨 숫자를 반환하고 `TryParseKey` 의 한 자리 숫자 슈가가 그걸 `D0` 으로 바꾼다 → **사용자가 누른 적 없는 바인딩**이 조용히 생긴다. 이름 못 붙이면 `null`.
- `IsAvailable(gesture)` — 전용 정적 프로브 창에 등록 → `finally` 에서 해제. **전역 함수(total)**: 파싱 실패는 `false`, 그 외 어떤 예외도 `true`. 잘못된 "이미 사용 중"은 멀쩡한 제스처를 막지만, 판단 불가일 땐 아무 말도 안 하는 게 맞다.
- `Suspend`/`Resume`/`RegisteredChords`/`DisposeProbe`.

**`HotkeyBox` (신규 `UserControl`).** lookless `Control` 대신 고른 이유: 이 repo 엔 lookless 컨트롤도 `Themes/Generic.xaml` 도 없고 스타일이 전부 `App.xaml` 인라인이다. 룩 하나·소비자 하나짜리에 `Generic.xaml` 기구를 새로 들이는 건 과하고, `UserControl` 은 `{StaticResource}` 를 `Application.Resources` 까지 걸어 올라가 찾아 테마를 공짜로 물려받는다.
- 정책은 넣지 않았다 — 중복·프로브·자기 보유분 제외는 전부 `SettingsWindow.RevalidateHotkeys` 한 곳. 컨트롤은 녹화하고 보고만 한다.
- 상태 표현에 **기존 `DialogKind`** 재사용(새 enum 안 만듦).
- WPF 함정: `Key.System`→`SystemKey`(Alt), `Key.ImeProcessed`→`ImeProcessedKey`(**한국어 사용자가 기본**), `DeadCharProcessed`. Win 은 `Keyboard.Modifiers` 가 못 믿어서 `IsKeyDown(LWin/RWin)` 별도.
- **Tab 은 삼키지 않는다** — 상자에 갇힌 키보드 사용자가 조합 하나 못 잡는 것보다 나쁘다. Esc·Backspace 는 수식키와 무관하게 취소/지움(대가: `Ctrl+Alt+Backspace` 바인딩 불가, 명시적 선택).

**빈 값 = 사용 안 함.** `OnSave` 의 invalid 필터와 **중복 그룹핑 앞**에서 제외 — 빈 박스 둘은 둘 다 `(0,0)` 으로 파싱돼 **가짜 중복**이 된다. `RegisterHotkeys` 는 skip(malformed 로 오보하지 않음). 그리고 `CaptureInstant` 의 저장 알림이 `NoteHotkey` 를 끼워 넣고 있어서, 메모 단축키를 끄면 `"…saved (add note )"` 가 나갔다 → `Notify_SavedNoHotkeyFormat` 분기.

**트레이 메뉴에 단축키 병기.** 트레이는 마우스만 쓰는 사용자가 이 동작들을 만나는 유일한 자리다 — 거기에 제스처를 적는 게 "단축키가 있다"를 알게 되는 경로다. 캡처 후 풍선은 *이미 아는 사람*에게만 도달한다.

## 검증

- 클린 빌드 **경고 0 / 오류 0**.
- `--selftest` `RESULT=OK`. 단축키 단언 확장: 정규 순서·왕복·맨 키가 거부로 왕복·미정의 키가 `null`·`D1`/`OemQuestion` 파싱·빈 제스처·`IsAvailable("")`.
- **게이트가 실제로 잡는지 증명**: `Canonicalize` 의 수식키 순서를 일부러 뒤집어 `RESULT=FAIL canonical modifier order drifted: Alt+Ctrl+S` 확인 후 되돌림. (데브로그 (7) 의 "게이트부터 실화" 규율.)
- `--screens` 로 `SettingsWindow` 가 `HotkeyBox` 6개를 붙인 채 예외 없이 생성·렌더 — 리소스 해석과 실시간 프로브까지 도는 것 확인.
- **실기 드라이브**(사용자, 격리 설정 + 임시 프리셋 폴더): 자기 조합 재녹화 시 캡처가 안 찍힘 · 맨 키 무장 유지 · 역순 정규화 · **한글 IME 상태에서 기록** · `Alt+F4` 가 창을 안 닫고 기록됨 · Tab 이탈 · 중복이 양쪽 칸에 · 자기 조합이 "중복"으로(다른 앱 아님) · Win 조언 · Esc/Backspace · 빈 값 저장 후 풍선에 `(메모 추가 )` 없음 · 트레이 병기. `crash.log` 무생성.

## 계획에 없던 것 (구현 중 발견)

`HotkeyBox` 의 필드 클릭 핸들러는 `PreviewMouseLeftButtonDown` — **터널링**이라 ✕ 지움 버튼 클릭이 여기 먼저 도달했고, `e.Handled = true` 가 그 버튼의 `Click` 을 통째로 삼켰다. 원본 소스가 ✕ 안쪽인지 시각 트리로 확인해 그 경우 빠져나가게 했다. 같은 자리에서 두 번째: ✕ 가 탭 스톱이라 `Tab` 이 컨트롤 **밖**이 아니라 그 버튼으로 갔다 — "Tab 은 삼키지 않는다"가 무의미해지는 조합이라 `Focusable="False" IsTabStop="False"`.

둘 다 빌드로는 안 잡히고 실기에서만 드러나는 종류다.

## 남긴 것

승인된 계획의 후속 단위 — `preset-switching`(활성 프리셋 가시화 + 프리셋별 단축키), `onboarding-polish`(첫 실행 안내 · 워터마크 · 포커스 비주얼). 전체 검토(4개 티어 26항목)는 `docs/TASKS.md` 백로그로.
