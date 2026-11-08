using System;
using System.Linq;
using ShotLog.Infrastructure;
using Xunit;

namespace ShotLog.Tests.Infrastructure;

public class RedactorTests
{
    /// <summary>w×h BGRA buffer where pixel (x,y) = (x*10+y, x, y, 255) — every pixel distinct.</summary>
    private static byte[] Gradient(int w, int h)
    {
        var b = new byte[w * h * 4];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = (y * w + x) * 4;
                b[i] = (byte)(x * 10 + y); b[i + 1] = (byte)x; b[i + 2] = (byte)y; b[i + 3] = 255;
            }
        return b;
    }

    private static byte[] Px(byte[] buf, int w, int x, int y) => buf.Skip((y * w + x) * 4).Take(4).ToArray();

    private static double Variance(byte[] buf, int channel)
    {
        var v = buf.Where((_, i) => i % 4 == channel).Select(b => (double)b).ToArray();
        double m = v.Average();
        return v.Select(x => (x - m) * (x - m)).Average();
    }

    // ---- Clamp ----

    [Fact]
    public void Clamp_InsideIsUnchanged()
    {
        int x = 2, y = 3, w = 4, h = 5;
        Assert.True(Redactor.Clamp(ref x, ref y, ref w, ref h, 100, 100));
        Assert.Equal((2, 3, 4, 5), (x, y, w, h));
    }

    [Fact]
    public void Clamp_CutsAtEveryEdge()
    {
        int x = -5, y = -2, w = 20, h = 10;
        Assert.True(Redactor.Clamp(ref x, ref y, ref w, ref h, 12, 6));
        Assert.Equal((0, 0, 12, 6), (x, y, w, h));
    }

    [Theory]
    [InlineData(50, 0, 10, 10)]    // entirely right of the image
    [InlineData(-20, 0, 10, 10)]   // entirely left
    [InlineData(5, 5, 0, 10)]      // empty
    public void Clamp_NothingLeft_IsFalse(int x, int y, int w, int h)
        => Assert.False(Redactor.Clamp(ref x, ref y, ref w, ref h, 40, 40));

    // ---- Pixelate ----

    [Fact]
    public void Pixelate_EachBlockIsItsAverage()
    {
        int w = 4, h = 2;
        var buf = Gradient(w, h);
        Redactor.Pixelate(buf, w, h, block: 2);

        // Left block = pixels x∈{0,1}, y∈{0,1}: channel1 (=x) averages to 0.5 → rounds to 1.
        Assert.Equal(Px(buf, w, 0, 0), Px(buf, w, 1, 1));
        Assert.Equal(1, Px(buf, w, 0, 0)[1]);
        // Right block x∈{2,3}: channel1 averages 2.5 → 3; differs from the left block.
        Assert.Equal(Px(buf, w, 2, 0), Px(buf, w, 3, 1));
        Assert.Equal(3, Px(buf, w, 2, 0)[1]);
    }

    [Fact]
    public void Pixelate_EdgeBlocksAreCutShort()
    {
        int w = 5, h = 1;
        var buf = Gradient(w, h);
        Redactor.Pixelate(buf, w, h, block: 2);
        // Last block is the single pixel x=4 → unchanged.
        Assert.Equal(4, Px(buf, w, 4, 0)[1]);
    }

    [Fact]
    public void Pixelate_BlockLargerThanRegion_IsOneColour()
    {
        int w = 7, h = 3;
        var buf = Gradient(w, h);
        Redactor.Pixelate(buf, w, h, block: 50);
        var first = Px(buf, w, 0, 0);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                Assert.Equal(first, Px(buf, w, x, y));
    }

    [Fact]
    public void Pixelate_DestroysDetail()
    {
        int w = 40, h = 40;
        var buf = Gradient(w, h);
        double before = Variance(buf, 0);
        Redactor.Pixelate(buf, w, h, block: 20);
        // Only 4 distinct values remain.
        Assert.Equal(4, Enumerable.Range(0, w * h).Select(i => buf[i * 4]).Distinct().Count());
        Assert.True(Variance(buf, 0) < before);
    }

    // ---- BoxBlur ----

    [Fact]
    public void BoxBlur_UniformStaysUniform()
    {
        int w = 9, h = 6;
        var buf = Enumerable.Repeat((byte)77, w * h * 4).ToArray();
        Redactor.BoxBlur(buf, w, h, radius: 3);
        Assert.All(buf, b => Assert.Equal(77, b));
    }

    [Fact]
    public void BoxBlur_SpreadsASinglePoint()
    {
        int w = 11, h = 11;
        var buf = new byte[w * h * 4];
        int c = (5 * w + 5) * 4;
        buf[c] = 255;
        Redactor.BoxBlur(buf, w, h, radius: 2, passes: 1);
        Assert.True(buf[c] < 255);                    // peak lowered
        Assert.True(Px(buf, w, 7, 7)[0] > 0);         // reached the corner of the 5×5 window
        Assert.Equal(0, Px(buf, w, 8, 5)[0]);         // but not beyond the radius
    }

    [Fact]
    public void BoxBlur_ReducesVariance()
    {
        int w = 30, h = 30;
        var buf = Gradient(w, h);
        double before = Variance(buf, 0);
        Redactor.BoxBlur(buf, w, h, radius: 8);
        Assert.True(Variance(buf, 0) < before / 4);
    }

    [Fact]
    public void BoxBlur_RadiusZero_IsNoOp()
    {
        var buf = Gradient(5, 5);
        var copy = (byte[])buf.Clone();
        Redactor.BoxBlur(buf, 5, 5, radius: 0);
        Assert.Equal(copy, buf);
    }

    [Fact]
    public void ShortBuffer_Throws()
        => Assert.Throws<ArgumentException>(() => Redactor.Pixelate(new byte[10], 2, 2, 2));
}
