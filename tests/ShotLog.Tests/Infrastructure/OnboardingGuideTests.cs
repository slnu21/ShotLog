using System.Collections.Generic;
using System.Linq;
using ShotLog.Infrastructure;
using Xunit;

namespace ShotLog.Tests.Infrastructure;

public class OnboardingGuideTests
{
    // ---- ResolveHasSeenWelcome ----

    [Theory]
    [InlineData(false, false, false)]   // genuine first run → show the welcome
    [InlineData(true, false, true)]     // upgrading user: old settings.json lacks the flag → absorbed
    [InlineData(false, true, true)]     // already seen (file recreated) → stays seen
    [InlineData(true, true, true)]
    public void ResolveHasSeenWelcome(bool existed, bool seen, bool expected)
        => Assert.Equal(expected, OnboardingGuide.ResolveHasSeenWelcome(existed, seen));

    // ---- PickTryGesture ----

    [Fact]
    public void PickTryGesture_TakesFirstLive()
    {
        var live = new HashSet<string> { "Ctrl+Alt+D", "Ctrl+Alt+R" };
        Assert.Equal("Ctrl+Alt+D",
            OnboardingGuide.PickTryGesture(new[] { "Ctrl+Alt+D", "Ctrl+Alt+R" }, live.Contains));
    }

    [Fact]
    public void PickTryGesture_SkipsSwitchedOffAndTaken()
    {
        // Memo hotkey switched off (blank), region taken by another app → window.
        var live = new HashSet<string> { "Ctrl+Alt+W" };
        Assert.Equal("Ctrl+Alt+W",
            OnboardingGuide.PickTryGesture(new[] { "", "Ctrl+Alt+R", "Ctrl+Alt+W" }, live.Contains));
    }

    [Fact]
    public void PickTryGesture_NeverAsksAboutBlank()
    {
        var asked = new List<string>();
        OnboardingGuide.PickTryGesture(new[] { null, "  ", "Ctrl+Alt+D" }, g => { asked.Add(g); return false; });
        Assert.Equal(new[] { "Ctrl+Alt+D" }, asked);
    }

    [Fact]
    public void PickTryGesture_NoneLive_ReturnsNull()
        => Assert.Null(OnboardingGuide.PickTryGesture(new[] { "Ctrl+Alt+D" }, _ => false));

    // ---- KeyCaps ----

    [Theory]
    [InlineData("Ctrl+Alt+D", new[] { "Ctrl", "Alt", "D" })]
    [InlineData("ctrl + shift + s", new[] { "Ctrl", "Shift", "S" })]
    [InlineData("Control+Windows+F1", new[] { "Ctrl", "Win", "F1" })]
    [InlineData("Ctrl+Alt+D5", new[] { "Ctrl", "Alt", "5" })]
    [InlineData("Ctrl+NumPad3", new[] { "Ctrl", "Num 3" })]
    [InlineData("Ctrl+OemPlus", new[] { "Ctrl", "+" })]
    [InlineData("Alt+Snapshot", new[] { "Alt", "PrtSc" })]
    [InlineData("Ctrl+Next", new[] { "Ctrl", "PgDn" })]
    public void KeyCaps_ReadsLikeTheKeyboard(string gesture, string[] expected)
        => Assert.Equal(expected, OnboardingGuide.KeyCaps(gesture));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void KeyCaps_Blank_IsEmpty(string? gesture)
        => Assert.Empty(OnboardingGuide.KeyCaps(gesture));

    [Fact]
    public void KeyCaps_DoesNotMangleDelete()
        // "Delete" starts with D but is not a digit key.
        => Assert.Equal(new[] { "Ctrl", "Delete" }, OnboardingGuide.KeyCaps("Ctrl+Delete"));

    // ---- Rows ----

    [Fact]
    public void Rows_SkipSwitchedOffHotkeys_KeepOrder()
    {
        var rows = OnboardingGuide.Rows(new (string, string?)[]
        {
            ("Memo", "Ctrl+Alt+D"),
            ("Region", ""),
            ("Window", null),
            ("Inbox", " Ctrl+Alt+I "),
        });
        Assert.Equal(new[] { "Memo", "Inbox" }, rows.Select(r => r.Label));
        Assert.Equal("Ctrl+Alt+I", rows[1].Gesture);
        Assert.Equal(new[] { "Ctrl", "Alt", "I" }, rows[1].Keys);
    }
}
