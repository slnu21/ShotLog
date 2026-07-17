# (7) 견고성 후속 — 발행한 글이 고쳤다고 한 버그가 형제 코드에 살아 있었다

커밋 `c1fc8f8` · `e76f711` · `0a9054c` · `1e0cfe4` · `2461875` · `a5af0e4`. 머지 `MERGE_HASH`. WBS #548.

## 배경

"오류 날 만한 곳과 개선 아이디어를 종합적으로 분석해 달라"는 요청으로 코드를 정독했다. `TASKS.md` 백로그의 **코드** 항목은 WGC 백엔드와 `PrintWindow` 그림자 여백 둘뿐이라 "코드는 일단락됐다"는 전제였는데, 그 전제가 흔들렸다.

**데브로그 (3)·(5) 가 찾아 고치고 블로그로까지 발행한 두 버그 유형이 형제 코드에 그대로 살아 있었다.**

- (5) / `ko-03-fail-soft.md` 가 서술한 체인 — 손상 → `Load()` 실패 → `new()` → 다음 `Save()` 가 영구 삭제, 첫 실행과 구별 불가 — 이 `SettingsStore` 에 글자 그대로 남아 있었다. `CaptureStore` 만 고쳐졌다.
- (3) 이 고친 "버려진 `bool`"(`RegisterHotKey`)이 네 곳 더 있었다.

원칙을 선언한 글이 이미 나가 있으니 이건 버그이자 신용 문제다. 게다가 그 수정을 지켜 줄 `--selftest` 게이트가 **사실상 비어 있었다** — 그래서 그것부터 고쳤다.

## 변경

### `c1fc8f8` 게이트부터 — `App.RunSelfTestAndExit`

CLAUDE.md 가 유일한 검증 수단으로 지정한 `RESULT=OK` 는 **예외만 안 새어나오면** 찍히고 있었다. `exists=` 들은 계산해서 로그에 출력만 하고 아무것도 단언하지 않았다. `CaptureIO.WriteSidecar` 는 내부가 `catch {}` 라, 사이드카가 안 써져도 `exists=False` 를 찍은 **바로 다음 줄에** `RESULT=OK` 를 찍었다.

각 단계를 단언으로 바꾸고(PNG 존재+크기>0 · 사이드카 · md · `ImageCount` · 제스처 파싱 · 생성된 문서 안의 메모/이미지 링크/태그), 실패를 모아 `RESULT=FAIL <무엇이>`. 재실행 시 카운트가 의미를 갖도록 scratch 디렉터리를 먼저 비운다. 셀프테스트가 스토어 생성 **이전**에 도는(`App.Settings` 가 `null`) 결합도 주석으로 명시했다.

### `e76f711` `SettingsStore` 손상 대피 + 두 스토어 원자적 쓰기

**captures 보다 나빴다.** `App.EnsureDefaults()` 가 매 시작 **무조건** `Settings.Save()` 를 부르므로 "다음 저장 때"가 아니라 손상을 인지한 그 순간 프리셋·핫키·내보내기 루트가 덮여 사라졌다.

새 `Infrastructure/StoreFile.cs` 로 두 스토어가 규율을 공유한다. `CaptureStore.BackupCorruptFile()` 을 여기로 **올렸다**(복제 아님).
- `BackupCorrupt` — `<name>.corrupt-<ts>.bak` 로 대피. 기존 `captures.corrupt-*.bak` 이름 형식 유지.
- `WriteAtomic` — sibling `.tmp` → 교체. 실패하면 기존 파일을 안 건드리고 false.

대피는 손상이 난 **뒤**의 그물이고 원자적 쓰기는 손상 **자체**를 막는다 — 둘 다 필요하다. `Load()` 는 계속 throw 하지 않는다(스토어 IO 규약).

### `0a9054c` 버려진 `bool` 4곳

| 위치 | 결과 |
|---|---|
| `InboxWindow.OnMoveToPreset` | `MoveCapture` 실패해도 재태깅 → **레코드가 파일 위치를 거짓말** |
| `App.CaptureInstantToClipboard` | 복사 실패해도 "클립보드에 캡처했습니다" **거짓 알림** |
| `QuickNoteWindow.OnCopy` · `InboxWindow.OnCopy` | 무반응 |

`MoveCapture` 는 `CaptureIO.cs` 에 "실패 시 false, 레코드는 그대로"라고 **계약이 적혀 있는데** 호출부가 무시했다. 이동 실패 시 PNG 는 옛 폴더인데 인덱스는 새 프리셋이라 주장하고, 사이드카는 옛 경로에 새 이름으로 다시 쓰였다. 실제로 옮겨진 것만 재태깅한다.

덤: `Inbox_MoveDoneFormat` 이 **정의만 되고 한 번도 쓰이지 않았다** — 이동은 성공도 실패도 보고하지 않았다.

### `1e0cfe4` `CaptureInstant` 저장 실패 표면화

프리셋 폴더가 사라지면(드라이브 분리·폴더 삭제·권한 회수) `SavePng` 의 `CreateDirectory` 가 throw 하고 캡처가 조용히 증발했다. 핫키엔 UI 가 없으니 사용자는 이유를 영영 모른다. **코드가 스스로 적어 둔 정책과 모순이었다** — `NotifyCaptureFailed` 의 주석은 "a swallowed exception should not leave them wondering" 인데, 정작 그게 가장 필요한 플로우만 그 함수를 안 썼다.

예외는 계속 삼키고 *알리기*만 추가. 캡처 실패와 저장 실패를 구분해 저장 실패는 폴더 경로를 이름으로 부른다. `NotifyOnCapture` 로 게이트하지 **않는다** — (3) 의 판단을 그대로 잇는다.

### `2461875` 전역 예외 핸들러 + `crash.log`

세 종류의 미처리 예외 이벤트 중 **어느 것도 구독돼 있지 않았다.** `%APPDATA%\ShotLog\crash.log` 에 append(256KB 회전), dispatcher 예외는 `Handled = true` 로 상주 유지, 세션당 1회 알림.

### `a5af0e4` 핫키 검증

`TryParse` 가 `parts.Length == 1` 이면 수식키 루프를 건너뛰고 `mods = 0` 으로 성공을 반환했다. 설정의 검증은 `TryParse` 가 전부라, 핫키 칸에 `S` 한 글자를 치면 저장·등록되어 **어느 앱에서 타이핑하든 모든 S 키를 ShotLog 가 가로챘다.** 되돌리려면 settings.json 을 손으로 고치는 수밖에 없다.

중복 제스처는 저장 전 차단(파싱된 (수식키, 키)로 비교 — `Ctrl+Alt+S` = `Alt+Ctrl+S`). `RegisterResult { Ok, BadGesture, Conflict }` 로 실패 원인을 나눠, 파싱 실패인데 "다른 앱이 이미 쓰고 있다"는 오답을 주지 않는다.

## 검증

```powershell
dotnet build ShotLog.sln --no-incremental     # 경고 0 · 오류 0 (클린 리빌드)
dotnet run --project src/ShotLog/ShotLog.csproj -- --selftest
```
`%APPDATA%\ShotLog\selftest.log` → `RESULT=OK`, 그리고 이제 그 줄이 **의미를 갖는다**:
```
hotkey parse Ctrl+Alt+S = True, bare "S" rejected = True
store: atomic write ok, evacuation ok (baks=1)
RESULT=OK
```

**게이트가 실패를 잡는지 증명했다** — `WriteSidecar` 를 일부러 무력화하니 `RESULT=FAIL sidecar not written`. 옛 게이트가 `RESULT=OK` 를 내던 바로 그 시나리오다. 되돌린 뒤 `RESULT=OK`.

**실기(실데이터는 전부 사전 백업 → 세션 시작 원본과 byte-for-byte 복원 확인, 잔여물 0):**
- **손상 주입** — `settings.json` 을 700B 로 잘라(크래시가 남길 모양) 기동 → `settings.corrupt-<ts>.bak` 생성, 주입한 파일과 byte-identical, 그 안에 프리셋 2개가 온전. 옛 코드였다면 영구 소실.
- **저장 실패 알림** — 활성 프리셋을 `Q:\ShotLog-dead`(없는 드라이브)로 돌리고 Ctrl+Alt+S → "Q:\ShotLog-dead 에 저장하지 못했습니다…" 토스트. 옛 코드는 무반응.
- **SingleInstance** — 2차 실행이 설계대로 종료(`_owns=false` Dispose 경로 = 가드가 바뀌는 지점), 1차는 살아서 인박스 표시, crash.log 없음.

## 결정·함정

- **주장 하나를 측정으로 정정했다.** 전역 예외 핸들러 커밋에 "핸들러가 없으면 앱이 죽는다"고 쓰려 했으나 A/B 로 **재현되지 않았다.** `QuickNoteWindow.OnLoaded` 에 결함을 주입해 몰아 보니 핸들러 유무와 무관하게 프로세스가 살아 있었다 — 캡처 플로우가 전부를 자기 `catch` 로 감싸 삼킨 뒤 "캡처에 실패했습니다"라고 (사실과 다르게) 보고하기 때문이다. 그래서 이 커밋이 실제로 바꾸는 것은 **기록**이다(핸들러 없음 → crash.log 없음 / 있음 → 스택 트레이스). 살아남는 것이 우연이 아니라 의도가 된다. 자기 `catch` 가 없는 경로는 그런 요행이 없다.
- **의심 하나가 반증됐다 — 안 고치길 잘했다.** 인박스 메모가 `UpdateSourceTrigger=LostFocus` 라 창을 닫으면 날아간다고 의심했으나, UI Automation 으로 메모를 넣고 **포커스를 쥔 채** `WindowPattern.Close()` 하니 정상 저장됐다(넣은 직후엔 미저장 → 닫은 뒤 저장). WPF 는 `Window.Close()` 때 `LostFocus` 를 발화한다. 추측으로 고쳤다면 없는 버그에 코드를 넣을 뻔했다.
- **혼합 DPI 는 재현 조건이 없다.** 이 머신은 모니터 2개가 **전부 96 DPI(1x)** 라 `RegionSelectWindow` 의 `PxLeft / Scale` 이 `PxLeft / 1.0` 이 되어 어긋나지 않는다. 주 100% + 보조 150% 구성이 생기면 그때. 백로그에 근거만 남겼다.
- **PowerShell 로 소스 파일을 왕복시키지 말 것.** 대조 실험을 하려고 `Get-Content -Raw | Set-Content -Encoding utf8` 로 한 줄을 바꿨다가 파일의 em-dash·한글이 전부 깨졌다(Windows PowerShell 5.1). `git checkout` 으로 되돌리고 Edit 도구로 다시 했다. 코드 편집은 항상 Edit 으로.
- **SendKeys 는 UI 검증 도구로 못 미덥다.** 전역 핫키(`^%s`)는 잘 먹었지만 `^%i`·`^%c` 는 들쭉날쭉했고, 포커스된 컨트롤에 텍스트를 넣는 데는 실패했다(값이 빈 채로 "저장 안 됨" 결론이 나올 뻔). 인박스를 확실히 띄우는 방법은 **2차 인스턴스 실행**이고, 값 주입은 **UIA `ValuePattern.SetValue`** 가 맞다(다른 앱으로 키가 새지도 않는다).

## 비목표

3단계로 잡았던 항목(`CapturedAt` 이 저장 시각인 문제 · `Export` 폴더 미유니크화 · 미리보기 3종 불일치 · 로컬라이제이션 위반 · CLAUDE.md 문서 부패 재발 · `PathUtil` 통합 등)은 이번 범위 밖 — 근거(파일:줄)와 함께 `TASKS.md` 백로그로 이관했다. 트레이 메뉴발 활성 창 캡처(`?2`)는 라이브 데스크톱에서 트레이 메뉴를 자동으로 몰아야 해 비용 대비 가치가 낮아 미검증으로 남겼다.
