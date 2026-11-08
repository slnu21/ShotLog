using System;
using System.Globalization;
using System.Threading;
using ShotLog.Infrastructure;
using Xunit;

namespace ShotLog.Tests.Infrastructure;

public class CaptureIOTests
{
    private static readonly DateTimeOffset At = new(2026, 11, 8, 9, 5, 7, TimeSpan.FromHours(9));

    [Fact]
    public void FileStem_IsSortableLocalTimestamp()
        => Assert.Equal("2026-11-08_09-05-07", CaptureIO.FileStem(At));

    [Theory]
    [InlineData("th-TH")]   // Buddhist calendar: year would read 2569
    [InlineData("ar-SA")]   // Hijri calendar
    [InlineData("ko-KR")]
    public void FileStem_IgnoresCurrentCulture(string culture)
    {
        var prev = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(culture);
            Assert.Equal("2026-11-08_09-05-07", CaptureIO.FileStem(At));
        }
        finally { CultureInfo.CurrentCulture = prev; }
    }

}
