# -*- coding: utf-8 -*-
# Generates Strings.resx (neutral=English), Strings.ko.resx (Korean) and Strings.Designer.cs
# from one key table, so keys can never drift between the three. Run once, then delete.
import os, html

# (key, english/neutral, korean)
DATA = [
    # Common
    ("Common_Save", "Save", "저장"),
    ("Common_Close", "Close", "닫기"),
    ("Common_Delete", "Delete", "삭제"),
    ("Common_Browse", "Browse", "찾아보기"),
    ("Common_All", "All", "전체"),
    ("Common_Tags", "Tags", "태그"),
    ("Common_Preset", "Preset", "프리셋"),
    ("Common_DefaultPreset", "Default", "기본"),
    ("Common_OK", "OK", "확인"),
    ("Common_Cancel", "Cancel", "취소"),
    ("Common_Done", "Done", "완료"),
    ("Common_Copy", "Copy", "복사"),
    # Tray menu (WinForms)
    ("Tray_CaptureMonitor", "Capture Active Monitor", "활성 모니터 캡처"),
    ("Tray_CaptureNote", "Capture + Memo", "캡처 + 메모"),
    ("Tray_CaptureRegion", "Capture Region", "영역 선택 캡처"),
    ("Tray_CaptureWindow", "Capture Active Window", "활성 창 캡처"),
    ("Tray_CaptureClipboard", "Capture to Clipboard", "클립보드로 캡처"),
    ("Tray_Inbox", "Inbox", "인박스"),
    ("Tray_Compose", "Compose & Export", "글쓰기 내보내기"),
    ("Tray_Settings", "Settings", "설정"),
    ("Tray_Exit", "Exit", "종료"),
    ("Tray_Welcome", "Hotkeys & Tips", "단축키 안내"),
    # Welcome (first-run onboarding) — also reopened from the tray
    ("Welcome_Title", "ShotLog — Welcome", "ShotLog — 시작하기"),
    ("Welcome_Header", "ShotLog is running in your tray", "ShotLog가 트레이에서 실행 중입니다"),
    ("Welcome_Lead", "There is no main window. ShotLog waits in the system tray and works from hotkeys: capture the screen, write down why, done.", "메인 창은 없습니다. ShotLog는 시스템 트레이에 머물며 단축키로 동작합니다. 화면을 찍고, 왜 찍었는지 한 줄 적으면 끝."),
    ("Welcome_TryHeader", "Try it now — press", "지금 눌러 보세요"),
    ("Welcome_TryDesc", "The screen is captured and a small note card opens. Type one line and press Enter.", "화면이 캡처되고 작은 메모 카드가 뜹니다. 한 줄 적고 Enter를 누르세요."),
    ("Welcome_TryNoHotkey", "No capture hotkey is available right now, so try it with the button.", "지금 쓸 수 있는 캡처 단축키가 없어서, 버튼으로 해 보세요."),
    ("Welcome_TryButton", "Capture now", "지금 캡처해 보기"),
    ("Welcome_DoneHeader", "Your first note is saved", "첫 메모가 저장됐습니다"),
    ("Welcome_DoneDesc", "Captures and their notes collect in the Inbox. Compose & Export turns them into one Markdown document.", "캡처와 메모는 인박스에 쌓이고, 글쓰기 내보내기로 Markdown 문서 한 편이 됩니다."),
    ("Welcome_OpenInbox", "Open Inbox", "인박스 열기"),
    ("Welcome_AllHotkeys", "All hotkeys", "전체 단축키"),
    ("Welcome_TrayTip", "Can't see the tray icon? Windows may tuck it under the ^ arrow on the taskbar — drag it out to keep it in view. Left-click it to capture with a note; right-click for the menu.", "트레이 아이콘이 안 보이면 작업 표시줄의 ^ 안에 숨어 있을 수 있습니다. 밖으로 끌어 두면 항상 보입니다. 왼쪽 클릭은 캡처+메모, 오른쪽 클릭은 메뉴입니다."),
    ("Welcome_ChangeHotkeys", "Change hotkeys", "단축키 바꾸기"),
    ("Welcome_Start", "Got it", "시작하기"),
    # QuickNote
    ("QuickNote_Title", "ShotLog — Capture Note", "ShotLog — 캡처 메모"),
    ("QuickNote_Header", "Note on capture", "캡처에 메모"),
    ("QuickNote_SaveLocation", "Save location (preset)", "저장 위치 (프리셋)"),
    ("QuickNote_TagsWatermark", "Type a tag, then Enter", "태그 입력 후 Enter"),
    ("QuickNote_Memo", "Memo", "메모"),
    ("QuickNote_Hint", "Enter to save · Shift+Enter newline · Esc to discard", "Enter 저장 · Shift+Enter 줄바꿈 · Esc 버리기"),
    ("QuickNote_Discard", "Discard", "버리기"),
    ("QuickNote_SaveFailed", "Save failed: ", "저장 실패: "),
    ("QuickNote_Annotate", "✎ Edit", "✎ 편집"),
    # Region select
    ("Region_Title", "ShotLog — Select Region", "ShotLog — 영역 선택"),
    ("Region_Hint", "Drag to select a region · Esc to cancel", "드래그하여 영역 선택 · Esc 취소"),
    # Compose
    ("Compose_Title", "ShotLog — Compose & Export", "ShotLog — 글쓰기 내보내기"),
    ("Compose_GroupBy", "Group by", "묶음 기준"),
    ("Compose_Period", "Period", "기간"),
    ("Compose_TitleLabel", "Title", "제목"),
    ("Compose_OutputFolder", "Output folder", "출력 폴더"),
    ("Compose_Preview", "Preview (standard Markdown)", "미리보기 (표준 Markdown)"),
    ("Compose_IncludeFrontMatter", "Include YAML front matter", "YAML front matter 포함"),
    ("Compose_CreateAndOpen", "Create and open", "생성 후 열기"),
    ("Compose_Today", "Today", "오늘"),
    ("Compose_Last7", "Last 7 days", "최근 7일"),
    ("Compose_CountFormat", "Captures to include · chronological ({0}/{1})", "포함할 캡처 · 시간순 ({0}/{1})"),
    ("Compose_DefaultTitleFormat", "{0} Capture Log", "{0} 캡처 기록"),
    ("Compose_NoTags", "(no tags)", "(태그 없음)"),
    ("Compose_NoMemo", "(no memo)", "(메모 없음)"),
    ("Compose_SelectAtLeastOne", "Select at least one capture to include.", "포함할 캡처를 하나 이상 선택하세요."),
    ("Compose_ExportFailed", "Export failed: ", "내보내기 실패: "),
    ("Compose_GeneratedStatusFormat", "Generated: {0} · {1} image(s)", "생성됨: {0} · 이미지 {1}장"),
    ("Compose_RenderedPreview", "Rendered preview", "렌더링 미리보기"),
    ("Compose_WebViewMissing", "The WebView2 runtime is not installed, so the rendered preview is unavailable. The text preview on the left still works.", "WebView2 런타임이 설치되어 있지 않아 렌더링 미리보기를 표시할 수 없습니다. 왼쪽 텍스트 미리보기는 그대로 사용할 수 있습니다."),
    ("Compose_CopyMarkdown", "Copy Markdown", "MD 복사"),
    ("Compose_ExportHtml", "Export HTML", "HTML 내보내기"),
    ("Compose_CopiedStatus", "Copied Markdown to the clipboard.", "마크다운을 클립보드에 복사했습니다."),
    ("Compose_HtmlGeneratedFormat", "HTML generated: {0}", "HTML 생성됨: {0}"),
    ("Compose_ImageWidth", "Image width (px, 0 = original)", "이미지 너비 (px, 0=원본)"),
    ("Compose_SelectAll", "Select all", "전체 선택"),
    ("Compose_SelectNone", "Clear", "전체 해제"),
    ("Compose_TimestampMode", "Per-image timestamp", "이미지 타임스탬프"),
    ("Compose_TsHeading", "Heading", "헤딩"),
    ("Compose_TsCaption", "Caption", "캡션"),
    ("Compose_TsNone", "None", "없음"),
    ("Compose_TimestampFormat", "Format", "형식"),
    ("Compose_TimestampExampleFormat", "e.g. {0}", "예: {0}"),
    ("Compose_TimestampFormatInvalid", "Invalid format", "형식 오류"),
    # Inbox
    ("Inbox_Title", "ShotLog — Inbox", "ShotLog — 인박스"),
    ("Inbox_Refresh", "Refresh", "새로고침"),
    ("Inbox_ComposeButton", "✍ Compose & Export", "✍ 글쓰기 내보내기"),
    ("Inbox_NoImage", "No image", "이미지 없음"),
    ("Inbox_DeleteButton", "🗑 Delete", "🗑 삭제"),
    ("Inbox_NoMatch", "No captures match the filter.", "조건에 맞는 캡처가 없습니다."),
    ("Inbox_EmptyTitle", "No captures yet", "아직 캡처가 없습니다"),
    ("Inbox_EmptyTry", "Press this anywhere to capture and add a note:", "어디서든 이 단축키로 캡처하고 메모를 남겨 보세요:"),
    ("Inbox_EmptyNoHotkey", "Capture from the tray icon (left-click), or set a hotkey in Settings.", "트레이 아이콘을 왼쪽 클릭해 캡처하거나, 설정에서 단축키를 지정하세요."),
    ("Inbox_DeleteConfirmFormat", "Delete this capture?\n{0}\n\nThe image file will be deleted too.", "이 캡처를 삭제할까요?\n{0}\n\n이미지 파일도 함께 삭제됩니다."),
    ("Inbox_DeleteTitle", "Delete capture", "캡처 삭제"),
    ("Inbox_Annotate", "✎ Annotate", "✎ 주석"),
    ("Inbox_CopyButton", "📋 Copy", "📋 복사"),
    ("Inbox_OpenButton", "📂 Folder", "📂 탐색기"),
    ("Inbox_DeleteSelected", "🗑 Delete selected", "🗑 선택 삭제"),
    ("Inbox_DeleteSelectedConfirmFormat", "Delete the {0} selected capture(s)?\n\nTheir image files will be deleted too.", "선택한 캡처 {0}개를 삭제할까요?\n\n이미지 파일도 함께 삭제됩니다."),
    ("Inbox_NoneSelected", "No captures are selected.", "선택된 캡처가 없습니다."),
    ("Inbox_MoveToPreset", "📁 Move to preset", "📁 프리셋으로 이동"),
    ("Inbox_MoveTitle", "Move to preset", "프리셋으로 이동"),
    ("Inbox_MovePrompt", "Choose the destination preset.", "이동할 대상 프리셋을 선택하세요."),
    ("Inbox_MoveReplaceTags", "Replace tags with the preset's default tags", "태그를 프리셋 기본 태그로 교체"),
    ("Inbox_MoveDoneFormat", "Moved {0} capture(s).", "캡처 {0}개를 이동했습니다."),
    ("Inbox_MovePartialFormat", "Moved {0} capture(s). {1} could not be moved — the file is in use, or the destination folder is not writable. Those were left in their previous preset.", "캡처 {0}개를 이동했습니다. {1}개는 옮기지 못했습니다 — 파일이 사용 중이거나 대상 폴더에 쓸 수 없습니다. 해당 항목은 이전 프리셋에 그대로 두었습니다."),
    ("Inbox_MoveNoPresets", "No presets are defined. Add one in Settings first.", "프리셋이 없습니다. 먼저 설정에서 추가하세요."),
    ("Inbox_TipCopy", "Copy image", "이미지 복사"),
    ("Inbox_TipAnnotate", "Annotate", "주석"),
    ("Inbox_TipFolder", "Show in Explorer", "탐색기에서 보기"),
    ("Inbox_TipDelete", "Delete", "삭제"),
    ("Inbox_EditTags", "Edit tags", "태그 편집"),
    ("Inbox_SelectVisible", "Select all", "전체 선택"),
    ("Inbox_SelectVisibleTip", "Selects only the captures currently shown by the filter", "현재 필터로 보이는 캡처만 전체 선택"),
    ("Inbox_SelectNone", "Clear", "전체 해제"),
    ("Inbox_TagsWatermark", "tag1, tag2 …", "태그1, 태그2 …"),
    # Settings
    ("Settings_Title", "ShotLog — Settings", "ShotLog — 설정"),
    ("Settings_PresetsSection", "Presets (save locations)", "프리셋 (저장 위치)"),
    ("Settings_Name", "Name", "이름"),
    ("Settings_Folder", "Folder", "폴더"),
    ("Settings_DefaultTags", "Default tags (comma)", "기본 태그 (쉼표)"),
    ("Settings_Color", "Color", "색상"),
    ("Settings_AddPreset", "+ Add preset", "+ 프리셋 추가"),
    ("Settings_HotkeysSection", "Hotkeys", "단축키"),
    ("Settings_HkInstant", "Instant capture → active preset", "즉시 캡처 → 활성 프리셋"),
    ("Settings_HkNote", "Capture + memo", "캡처 + 메모"),
    ("Settings_HkRegion", "Region capture", "영역 선택 캡처"),
    ("Settings_HkWindow", "Active window capture", "활성 창 캡처"),
    ("Settings_HkInbox", "Open Inbox", "인박스 열기"),
    ("Settings_HkClipboard", "Capture to clipboard", "클립보드로 캡처"),
    # The hint used to teach a text format, because the user typed the gesture out. They press it
    # now, so it teaches the controls instead — including that a blank field means "off", which is
    # not otherwise discoverable.
    ("Settings_HotkeyHint", "Click a field and press the shortcut · Esc cancels · Backspace clears (blank = off)", "칸을 누르고 단축키를 입력하세요 · Esc 취소 · Backspace 지우기 (비우면 사용 안 함)"),
    ("Settings_ExportSection", "Export", "내보내기"),
    ("Settings_DefaultOutputFolder", "Default output folder", "기본 출력 폴더"),
    ("Settings_Sidecar", "Write a same-named .md sidecar next to the PNG (memo visible in Explorer)", "PNG 옆에 같은 이름 .md 사이드카 생성 (탐색기에서도 메모 확인)"),
    ("Settings_Notify", "Show a tray notification after instant capture", "즉시 캡처 후 트레이 알림 표시"),
    ("Settings_GeneralSection", "General", "일반"),
    ("Settings_AutoStart", "Start with Windows", "Windows 시작 시 자동 실행"),
    ("Settings_Language", "Language", "언어"),
    ("Settings_LangSystem", "System (auto)", "시스템 자동"),
    ("Settings_HkShortInstant", "Instant capture", "즉시 캡처"),
    ("Settings_HkShortNote", "Capture+memo", "캡처+메모"),
    ("Settings_HkShortRegion", "Region", "영역 선택"),
    ("Settings_HkShortWindow", "Active window", "활성 창"),
    ("Settings_HkShortInbox", "Inbox", "인박스"),
    ("Settings_HkShortClipboard", "Clipboard", "클립보드"),
    ("Settings_InvalidHotkeyFormat", "Invalid hotkey: {0}\nA hotkey needs at least one modifier (Ctrl / Alt / Shift / Win).\nExample: Ctrl+Alt+S", "올바르지 않은 단축키: {0}\n수식키(Ctrl / Alt / Shift / Win)가 최소 하나 필요합니다.\n예: Ctrl+Alt+S"),
    ("Settings_DuplicateHotkeyFormat", "The same hotkey is assigned to more than one action: {0}\nGive each action its own gesture.", "같은 단축키가 여러 동작에 할당됐습니다: {0}\n동작마다 다른 제스처를 지정해 주세요."),
    ("Settings_AutoStartLockedTip", "Enable ShotLog in Task Manager > Startup apps.", "작업 관리자 > 시작프로그램에서 ShotLog를 켜야 합니다."),
    # Hotkey recorder (HotkeyBox). The two "already used" messages stay distinct on purpose, the
    # same way Notify_HotkeyFailedFormat and Notify_HotkeyMalformedFormat do: one is fixed by
    # picking a different chord here, the other by quitting some other app.
    ("Hotkey_PressKeys", "Press keys…", "키를 누르세요…"),
    ("Hotkey_NotSet", "Not set", "지정 안 함"),
    ("Hotkey_ClearTip", "Clear this hotkey (Backspace)", "이 단축키 지우기 (Backspace)"),
    ("Hotkey_NeedsModifier", "Hold Ctrl, Alt, Shift or Win as well — a plain key cannot be a global shortcut.", "Ctrl · Alt · Shift · Win 중 하나를 함께 눌러 주세요 — 단독 키는 전역 단축키로 쓸 수 없습니다."),
    ("Hotkey_DuplicateFormat", "Same as “{0}”.", "“{0}” 와(과) 같습니다."),
    ("Hotkey_TakenByOtherApp", "Another app is already using this shortcut.", "다른 앱이 이미 사용 중인 단축키입니다."),
    ("Hotkey_WinKeyWarning", "Windows may keep this shortcut for itself.", "Windows 가 이 단축키를 가져갈 수 있습니다."),
    # Annotation editor
    ("Annot_Title", "ShotLog — Annotate", "ShotLog — 주석"),
    ("Annot_Select", "Move / select", "이동 / 선택"),
    ("Annot_Pen", "Pen", "펜"),
    ("Annot_Highlighter", "Highlighter", "형광펜"),
    ("Annot_Arrow", "Arrow", "화살표"),
    ("Annot_Rect", "Rectangle", "사각형"),
    ("Annot_Text", "Text box", "텍스트 상자"),
    ("Annot_Mosaic", "Mosaic — drag over what to hide (changes the saved pixels)", "모자이크 — 가릴 곳을 드래그 (저장되는 픽셀 자체가 바뀜)"),
    ("Annot_Blur", "Blur — drag over what to hide (changes the saved pixels)", "블러 — 가릴 곳을 드래그 (저장되는 픽셀 자체가 바뀜)"),
    ("Annot_Undo", "Undo", "실행취소"),
    ("Annot_Clear", "Clear all", "모두 지우기"),
    ("Annot_Color", "Color", "색상"),
    ("Annot_Width", "Thickness", "굵기"),
    ("Annot_TextWatermark", "Type text…", "텍스트 입력…"),
    # Dialogs
    ("Dialog_Title", "ShotLog", "ShotLog"),
    ("Picker_Custom", "Custom…", "사용자 지정…"),
    # Export / Sidecar / Notify
    ("Export_Untitled", "Untitled", "제목 없음"),
    ("Sidecar_Time", "Time", "시각"),
    ("Notify_SavedFormat", "{0} · {1} saved (add note {2})", "{0} · {1} 저장됨 (메모 추가 {2})"),
    # Same notification with the memo hotkey cleared. Interpolating an empty gesture into the line
    # above renders "saved (add note )" — a broken sentence pointing at a hotkey that is off.
    ("Notify_SavedNoHotkeyFormat", "{0} · {1} saved", "{0} · {1} 저장됨"),
    ("Notify_Clipboard", "Captured to the clipboard.", "클립보드에 캡처했습니다."),
    ("Notify_CaptureFailed", "Capture failed.", "캡처에 실패했습니다."),
    ("Notify_SaveFailedFormat", "Could not save to {0}. Check the preset's folder in Settings.", "{0} 에 저장하지 못했습니다. 설정에서 프리셋 폴더를 확인해 주세요."),
    ("Notify_Crash", "Something went wrong, but ShotLog is still running. Details are in crash.log.", "문제가 생겼지만 ShotLog 는 계속 실행 중입니다. 자세한 내용은 crash.log 에 있습니다."),
    ("Notify_HotkeyFailedFormat", "These hotkeys are already taken by another app: {0}. Change them in Settings.", "다른 앱이 이미 쓰고 있는 단축키입니다: {0}. 설정에서 바꿔 주세요."),
    # Distinct from the above: the gesture never parsed, so no other app is involved. Only reachable
    # via a hand-edited settings.json, since Settings refuses to save one.
    ("Notify_HotkeyMalformedFormat", "These hotkeys could not be understood: {0}. Fix them in Settings.", "이해할 수 없는 단축키입니다: {0}. 설정에서 고쳐 주세요."),
    # Surfaced from the tray (hotkey copy) and from the Inbox / QuickNote copy buttons alike.
    ("Clipboard_CopyFailed", "Could not copy to the clipboard — another app is holding it. Try again.", "클립보드에 복사하지 못했습니다 — 다른 앱이 점유 중입니다. 다시 시도해 주세요."),
]

RESX_HEADER = '''<?xml version="1.0" encoding="utf-8"?>
<root>
  <xsd:schema id="root" xmlns="" xmlns:xsd="http://www.w3.org/2001/XMLSchema" xmlns:msdata="urn:schemas-microsoft-com:xml-msdata">
    <xsd:import namespace="http://www.w3.org/XML/1998/namespace" />
    <xsd:element name="root" msdata:IsDataSet="true">
      <xsd:complexType>
        <xsd:choice maxOccurs="unbounded">
          <xsd:element name="metadata">
            <xsd:complexType>
              <xsd:sequence>
                <xsd:element name="value" type="xsd:string" minOccurs="0" />
              </xsd:sequence>
              <xsd:attribute name="name" use="required" type="xsd:string" />
              <xsd:attribute name="type" type="xsd:string" />
              <xsd:attribute name="mimetype" type="xsd:string" />
              <xsd:attribute ref="xml:space" />
            </xsd:complexType>
          </xsd:element>
          <xsd:element name="assembly">
            <xsd:complexType>
              <xsd:attribute name="alias" type="xsd:string" />
              <xsd:attribute name="name" type="xsd:string" />
            </xsd:complexType>
          </xsd:element>
          <xsd:element name="data">
            <xsd:complexType>
              <xsd:sequence>
                <xsd:element name="value" type="xsd:string" minOccurs="0" msdata:Ordinal="1" />
                <xsd:element name="comment" type="xsd:string" minOccurs="0" msdata:Ordinal="2" />
              </xsd:sequence>
              <xsd:attribute name="name" type="xsd:string" use="required" msdata:Ordinal="1" />
              <xsd:attribute name="type" type="xsd:string" msdata:Ordinal="3" />
              <xsd:attribute name="mimetype" type="xsd:string" msdata:Ordinal="4" />
              <xsd:attribute ref="xml:space" />
            </xsd:complexType>
          </xsd:element>
          <xsd:element name="resheader">
            <xsd:complexType>
              <xsd:sequence>
                <xsd:element name="value" type="xsd:string" minOccurs="0" msdata:Ordinal="1" />
              </xsd:sequence>
              <xsd:attribute name="name" type="xsd:string" use="required" />
            </xsd:complexType>
          </xsd:element>
        </xsd:choice>
      </xsd:complexType>
    </xsd:element>
  </xsd:schema>
  <resheader name="resmimetype">
    <value>text/microsoft-resx</value>
  </resheader>
  <resheader name="version">
    <value>2.0</value>
  </resheader>
  <resheader name="reader">
    <value>System.Resources.ResXResourceReader, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value>
  </resheader>
  <resheader name="writer">
    <value>System.Resources.ResXResourceWriter, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value>
  </resheader>
'''

def write_resx(path, idx):
    parts = [RESX_HEADER]
    for key, *vals in DATA:
        val = html.escape(vals[idx], quote=False)  # escapes & < >
        parts.append('  <data name="%s" xml:space="preserve">\n    <value>%s</value>\n  </data>\n' % (key, val))
    parts.append('</root>\n')
    with open(path, "w", encoding="utf-8") as f:
        f.write("".join(parts))

def write_designer(path):
    lines = []
    lines.append("// <auto-generated>")
    lines.append("//   Generated by _gen_strings.py from the single key table. Do not edit by hand;")
    lines.append("//   regenerate to keep Strings.resx / Strings.ko.resx / this file in sync.")
    lines.append("// </auto-generated>")
    lines.append("#nullable enable")
    lines.append("using System.Globalization;")
    lines.append("using System.Resources;")
    lines.append("")
    lines.append("namespace ShotLog.Resources;")
    lines.append("")
    lines.append("/// <summary>Typed accessor over the embedded Strings resources (neutral = English, ko satellite).</summary>")
    lines.append("public static class Strings")
    lines.append("{")
    lines.append('    private static readonly ResourceManager _rm =')
    lines.append('        new ResourceManager("ShotLog.Resources.Strings", typeof(Strings).Assembly);')
    lines.append("")
    lines.append("    /// <summary>Overrides the lookup culture. Null falls back to CurrentUICulture.</summary>")
    lines.append("    public static CultureInfo? Culture { get; set; }")
    lines.append("")
    lines.append("    private static string G(string key) => _rm.GetString(key, Culture) ?? key;")
    lines.append("")
    for key, *_ in DATA:
        lines.append('    public static string %s => G("%s");' % (key, key))
    lines.append("}")
    with open(path, "w", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")

base = os.path.join("src", "ShotLog", "Resources")
os.makedirs(base, exist_ok=True)
write_resx(os.path.join(base, "Strings.resx"), 0)      # English / neutral
write_resx(os.path.join(base, "Strings.ko.resx"), 1)   # Korean
write_designer(os.path.join(base, "Strings.Designer.cs"))
print("generated %d keys -> %s" % (len(DATA), base))
# sanity: keys unique
ks = [k for k, *_ in DATA]
assert len(ks) == len(set(ks)), "DUPLICATE KEY!"
print("unique keys OK")
