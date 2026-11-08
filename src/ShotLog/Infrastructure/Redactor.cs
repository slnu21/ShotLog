using System;

namespace ShotLog.Infrastructure;

/// <summary>
/// Pixel operations behind the annotator's mosaic and blur tools. They work on a tightly packed
/// 4-bytes-per-pixel region buffer (BGRA, premultiplied or not — every channel is treated alike),
/// so they stay WPF-free and testable. The caller copies the region out of the image, runs one of
/// these, and writes it back: the output pixels themselves change, nothing is layered on top.
///
/// Both are meant to hide, not to soften. A light blur can be partly undone and small mosaic blocks
/// over known fonts can be brute-forced, so the annotator defaults to large blocks.
/// </summary>
public static class Redactor
{
    /// <summary>
    /// Clips a rectangle to the image. False when nothing is left (entirely outside, or empty).
    /// </summary>
    public static bool Clamp(ref int x, ref int y, ref int w, ref int h, int imageW, int imageH)
    {
        int x2 = Math.Min(imageW, x + w), y2 = Math.Min(imageH, y + h);
        x = Math.Max(0, x);
        y = Math.Max(0, y);
        w = x2 - x;
        h = y2 - y;
        return w > 0 && h > 0;
    }

    /// <summary>
    /// Replaces each <paramref name="block"/>×<paramref name="block"/> cell (aligned to the region's
    /// top-left; edge cells are cut short) with the average of its pixels.
    /// </summary>
    public static void Pixelate(byte[] buf, int w, int h, int block)
    {
        Check(buf, w, h);
        if (block < 1) block = 1;
        int stride = w * 4;
        for (int by = 0; by < h; by += block)
        {
            int bh = Math.Min(block, h - by);
            for (int bx = 0; bx < w; bx += block)
            {
                int bw = Math.Min(block, w - bx);
                long b = 0, g = 0, r = 0, a = 0;
                for (int y = by; y < by + bh; y++)
                {
                    int i = y * stride + bx * 4;
                    for (int x = 0; x < bw; x++, i += 4)
                    {
                        b += buf[i]; g += buf[i + 1]; r += buf[i + 2]; a += buf[i + 3];
                    }
                }
                int n = bw * bh;
                byte ab = (byte)((b + n / 2) / n), ag = (byte)((g + n / 2) / n),
                     ar = (byte)((r + n / 2) / n), aa = (byte)((a + n / 2) / n);
                for (int y = by; y < by + bh; y++)
                {
                    int i = y * stride + bx * 4;
                    for (int x = 0; x < bw; x++, i += 4)
                    {
                        buf[i] = ab; buf[i + 1] = ag; buf[i + 2] = ar; buf[i + 3] = aa;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Box blur, horizontal then vertical, repeated <paramref name="passes"/> times (three passes
    /// approximate a Gaussian). Samples only inside the region, clamping at its edges, so pixels
    /// outside the selection never bleed in and the result depends on the selection alone.
    /// </summary>
    public static void BoxBlur(byte[] buf, int w, int h, int radius, int passes = 3)
    {
        Check(buf, w, h);
        if (radius < 1 || passes < 1) return;
        var tmp = new byte[buf.Length];
        for (int p = 0; p < passes; p++)
        {
            BlurLine(buf, tmp, w, h, radius, horizontal: true);
            BlurLine(tmp, buf, w, h, radius, horizontal: false);
        }
    }

    private static void BlurLine(byte[] src, byte[] dst, int w, int h, int radius, bool horizontal)
    {
        int lines = horizontal ? h : w;
        int len = horizontal ? w : h;
        int step = horizontal ? 4 : w * 4;          // byte distance between neighbours along the line
        int window = radius * 2 + 1;
        Span<int> sum = stackalloc int[4];

        for (int line = 0; line < lines; line++)
        {
            int start = horizontal ? line * w * 4 : line * 4;
            for (int c = 0; c < 4; c++)
            {
                // Prime the window centred on 0, edge pixels repeated.
                int s = 0;
                for (int k = -radius; k <= radius; k++)
                    s += src[start + Math.Clamp(k, 0, len - 1) * step + c];
                sum[c] = s;
            }
            for (int i = 0; i < len; i++)
            {
                int o = start + i * step;
                for (int c = 0; c < 4; c++)
                {
                    dst[o + c] = (byte)((sum[c] + window / 2) / window);
                    int outIdx = Math.Clamp(i - radius, 0, len - 1);
                    int inIdx = Math.Clamp(i + radius + 1, 0, len - 1);
                    sum[c] += src[start + inIdx * step + c] - src[start + outIdx * step + c];
                }
            }
        }
    }

    private static void Check(byte[] buf, int w, int h)
    {
        if (w < 0 || h < 0 || buf.Length < w * h * 4)
            throw new ArgumentException("buffer smaller than w*h*4", nameof(buf));
    }
}
