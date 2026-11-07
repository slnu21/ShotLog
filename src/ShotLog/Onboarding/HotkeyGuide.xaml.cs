using System.Collections.Generic;
using System.Windows.Controls;
using ShotLog.Infrastructure;

namespace ShotLog.Onboarding;

/// <summary>Read-only table of the current hotkeys, as key caps. Deliberately dumb: the caller
/// decides which rows to show (see App.HotkeyRows).</summary>
public partial class HotkeyGuide : UserControl
{
    public HotkeyGuide()
    {
        InitializeComponent();
    }

    public void SetRows(IReadOnlyList<HotkeyRow> rows) => Rows.ItemsSource = rows;
}
