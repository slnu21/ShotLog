using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace ShotLog.Infrastructure;

/// <summary>
/// Synthetic "captured app" art for the Store listing screenshots (the <c>--screens</c> dev hook).
/// Draws a generic light-themed web shop in a browser frame so the dark ShotLog UI has a believable,
/// readable subject to sit on. Everything is invented — the domain is the reserved <c>example.com</c>
/// and no real product or brand is depicted. Not part of the shipping capture path.
/// </summary>
public static class StoreShotArt
{
    /// <summary>The four moments of the sample bug investigation the listing tells.</summary>
    public enum Scene
    {
        /// <summary>Production checkout with a red "payment failed (500)" toast.</summary>
        CheckoutError,
        /// <summary>The same page with a dev-tools console showing the timeout.</summary>
        Console,
        /// <summary>Staging, where the same flow succeeds.</summary>
        StagingOk,
        /// <summary>Production after the fix — succeeds.</summary>
        Fixed,
    }

    // Annotation red — the default pen of AnnotationWindow, so the sample reads like the real tool's output.
    private static readonly Color AnnotRed = Color.FromArgb(0xF8, 0x51, 0x49);

    private const string Font = "Malgun Gothic";

    /// <summary>Renders <paramref name="scene"/> at <paramref name="w"/>×<paramref name="h"/>. Caller disposes.</summary>
    public static Bitmap BrowserScene(Scene scene, bool en, int w = 1600, int h = 1000)
    {
        var bmp = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        float s = w / 1600f; // all geometry is authored at 1600 wide

        // Page + browser chrome.
        g.Clear(Color.FromArgb(0xF6, 0xF7, 0xF9));
        Fill(g, Color.FromArgb(0xDF, 0xE3, 0xE8), 0, 0, w, 46 * s);
        Fill(g, Color.White, 0, 46 * s, w, 50 * s);
        Fill(g, Color.FromArgb(0xD0, 0xD7, 0xDE), 0, 96 * s, w, 1 * s);
        RoundFill(g, Color.FromArgb(0xF6, 0xF7, 0xF9), 18 * s, 8 * s, 300 * s, 38 * s, 8 * s);
        Text(g, en ? "Checkout — Demo Shop" : "결제 — 데모 쇼핑", 13 * s, FontStyle.Regular, Color.FromArgb(0x33, 0x3A, 0x44), 36 * s, 17 * s);
        RoundFill(g, Color.FromArgb(0xEE, 0xF1, 0xF4), 120 * s, 55 * s, w - 240 * s, 32 * s, 16 * s);
        bool staging = scene == Scene.StagingOk;
        Text(g, staging ? "https://staging.shop.example.com/checkout" : "https://shop.example.com/checkout",
            13 * s, FontStyle.Regular, Color.FromArgb(0x4B, 0x55, 0x63), 140 * s, 61 * s);
        for (int i = 0; i < 3; i++)
            Ellipse(g, Color.FromArgb(0x9A, 0xA4, 0xB0), (24 + i * 30) * s, 63 * s, 14 * s);

        // Site header.
        Fill(g, Color.White, 0, 97 * s, w, 64 * s);
        Fill(g, Color.FromArgb(0xE5, 0xE7, 0xEB), 0, 161 * s, w, 1 * s);
        Text(g, en ? "Demo Shop" : "데모 쇼핑", 22 * s, FontStyle.Bold, Color.FromArgb(0x11, 0x18, 0x27), 64 * s, 113 * s);
        if (staging)
        {
            RoundFill(g, Color.FromArgb(0xFE, 0xF3, 0xC7), 230 * s, 117 * s, 92 * s, 28 * s, 6 * s);
            Text(g, "STAGING", 13 * s, FontStyle.Bold, Color.FromArgb(0x92, 0x40, 0x0E), 244 * s, 121 * s);
        }

        // Checkout form (left) and order summary (right).
        float top = 200 * s;
        Text(g, en ? "Checkout" : "결제", 30 * s, FontStyle.Bold, Color.FromArgb(0x11, 0x18, 0x27), 64 * s, top);
        string[] labels = en
            ? new[] { "Name", "Email", "Card number", "Expiry / CVC" }
            : new[] { "이름", "이메일", "카드 번호", "유효기간 / CVC" };
        string[] values = en
            ? new[] { "Alex Kim", "alex@example.com", "4242 4242 4242 4242", "12 / 28 · •••" }
            : new[] { "김하늘", "sky@example.com", "4242 4242 4242 4242", "12 / 28 · •••" };
        for (int i = 0; i < labels.Length; i++)
        {
            float y = top + 70 * s + i * 86 * s;
            Text(g, labels[i], 14 * s, FontStyle.Bold, Color.FromArgb(0x37, 0x41, 0x51), 64 * s, y);
            RoundStroke(g, Color.FromArgb(0xD1, 0xD5, 0xDB), 64 * s, y + 26 * s, 760 * s, 44 * s, 8 * s, 1.2f * s);
            Fill(g, Color.White, 65 * s, y + 27 * s, 758 * s, 42 * s);
            Text(g, values[i], 15 * s, FontStyle.Regular, Color.FromArgb(0x1F, 0x29, 0x37), 80 * s, y + 37 * s);
        }
        RoundFill(g, Color.FromArgb(0x25, 0x63, 0xEB), 64 * s, top + 430 * s, 760 * s, 54 * s, 10 * s);
        CenterText(g, en ? "Pay $48.00" : "₩48,000 결제하기", 17 * s, FontStyle.Bold, Color.White, 64 * s, top + 430 * s, 760 * s, 54 * s);

        float cx = 900 * s;
        RoundFill(g, Color.White, cx, top + 70 * s, 636 * s, 360 * s, 12 * s);
        RoundStroke(g, Color.FromArgb(0xE5, 0xE7, 0xEB), cx, top + 70 * s, 636 * s, 360 * s, 12 * s, 1.2f * s);
        Text(g, en ? "Order summary" : "주문 요약", 18 * s, FontStyle.Bold, Color.FromArgb(0x11, 0x18, 0x27), cx + 28 * s, top + 94 * s);
        string[] items = en
            ? new[] { "Wireless mouse", "USB-C cable ×2", "Shipping" }
            : new[] { "무선 마우스", "USB-C 케이블 ×2", "배송비" };
        string[] prices = en ? new[] { "$32.00", "$13.00", "$3.00" } : new[] { "₩32,000", "₩13,000", "₩3,000" };
        for (int i = 0; i < items.Length; i++)
        {
            float y = top + 146 * s + i * 50 * s;
            Text(g, items[i], 15 * s, FontStyle.Regular, Color.FromArgb(0x37, 0x41, 0x51), cx + 28 * s, y);
            RightText(g, prices[i], 15 * s, FontStyle.Regular, Color.FromArgb(0x37, 0x41, 0x51), cx + 608 * s, y);
        }
        Fill(g, Color.FromArgb(0xE5, 0xE7, 0xEB), cx + 28 * s, top + 306 * s, 580 * s, 1 * s);
        Text(g, en ? "Total" : "합계", 17 * s, FontStyle.Bold, Color.FromArgb(0x11, 0x18, 0x27), cx + 28 * s, top + 326 * s);
        RightText(g, en ? "$48.00" : "₩48,000", 17 * s, FontStyle.Bold, Color.FromArgb(0x11, 0x18, 0x27), cx + 608 * s, top + 326 * s);

        // The moment being captured.
        var toast = ToastRect(w);
        bool failed = scene == Scene.CheckoutError || scene == Scene.Console;
        Color edge = failed ? Color.FromArgb(0xDC, 0x26, 0x26) : Color.FromArgb(0x16, 0xA3, 0x4A);
        Color tint = failed ? Color.FromArgb(0xFE, 0xF2, 0xF2) : Color.FromArgb(0xF0, 0xFD, 0xF4);
        RoundFill(g, tint, toast.X, toast.Y, toast.Width, toast.Height, 10 * s);
        RoundStroke(g, edge, toast.X, toast.Y, toast.Width, toast.Height, 10 * s, 1.5f * s);
        Fill(g, edge, toast.X, toast.Y + 10 * s, 5 * s, toast.Height - 20 * s);
        string head = failed
            ? (en ? "Payment request failed (500)" : "결제 요청에 실패했습니다 (500)")
            : (en ? "Payment complete" : "결제가 완료되었습니다");
        string sub = failed
            ? (en ? "Please try again in a moment." : "잠시 후 다시 시도해 주세요.")
            : (scene == Scene.Fixed ? (en ? "Order #10482 · 1.2 s" : "주문 #10482 · 1.2초") : (en ? "Order #T-0091 · 1.1 s" : "주문 #T-0091 · 1.1초"));
        Text(g, head, 16 * s, FontStyle.Bold, edge, toast.X + 24 * s, toast.Y + 16 * s);
        Text(g, sub, 14 * s, FontStyle.Regular, Color.FromArgb(0x4B, 0x55, 0x63), toast.X + 24 * s, toast.Y + 44 * s);

        if (scene == Scene.Console) DrawConsole(g, w, h, s);
        return bmp;
    }

    /// <summary>Where the status toast sits, for anything that wants to point at it.</summary>
    public static RectangleF ToastRect(int w)
    {
        float s = w / 1600f;
        return new RectangleF(1080 * s, 120 * s, 470 * s, 80 * s);
    }

    /// <summary>The console's error line, for the annotated sample.</summary>
    public static RectangleF ConsoleErrorRect(int w, int h)
    {
        float s = w / 1600f;
        float y0 = h - 330 * s;
        return new RectangleF(24 * s, y0 + 92 * s, 980 * s, 34 * s);
    }

    /// <summary>The value text of checkout field <paramref name="index"/> (0 name, 1 email, 2 card, 3
    /// expiry) — the line a user would drag over, not the whole input box.</summary>
    public static RectangleF FieldValueRect(int w, int index)
    {
        float s = w / 1600f;
        float y = 200 * s + 70 * s + index * 86 * s;
        return new RectangleF(76 * s, y + 33 * s, 300 * s, 30 * s);
    }

    /// <summary>
    /// Mosaics <paramref name="r"/> with the annotator's own <see cref="Redactor.Pixelate"/>, so the
    /// listing shows exactly what the tool produces rather than an imitation. Mutates in place.
    /// </summary>
    public static void Mosaic(Bitmap bmp, RectangleF r, int block)
    {
        var rect = Rectangle.Round(r);
        int x = rect.X, y = rect.Y, w = rect.Width, h = rect.Height;
        if (!Redactor.Clamp(ref x, ref y, ref w, ref h, bmp.Width, bmp.Height)) return;
        var area = new Rectangle(x, y, w, h);
        var data = bmp.LockBits(area, System.Drawing.Imaging.ImageLockMode.ReadWrite,
            System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        try
        {
            var buf = new byte[w * h * 4];
            for (int row = 0; row < h; row++)
                System.Runtime.InteropServices.Marshal.Copy(data.Scan0 + row * data.Stride, buf, row * w * 4, w * 4);
            Redactor.Pixelate(buf, w, h, block);
            for (int row = 0; row < h; row++)
                System.Runtime.InteropServices.Marshal.Copy(buf, row * w * 4, data.Scan0 + row * data.Stride, w * 4);
        }
        finally { bmp.UnlockBits(data); }
    }

    /// <summary>
    /// Draws what AnnotationWindow would leave on <paramref name="bmp"/>: a red box around the console
    /// error, an arrow toward it and a short text label. Mutates in place.
    /// </summary>
    public static void Annotate(Bitmap bmp, string label)
    {
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        float s = bmp.Width / 1600f;
        var r = ConsoleErrorRect(bmp.Width, bmp.Height);
        r.Inflate(10 * s, 8 * s);
        using (var pen = new Pen(AnnotRed, 5 * s) { LineJoin = LineJoin.Round })
            g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);

        // Arrow from the label (upper right) down-left to the box's right edge.
        var tip = new PointF(r.Right + 14 * s, r.Top + r.Height / 2);
        var tail = new PointF(tip.X + 230 * s, tip.Y - 170 * s);
        using (var pen = new Pen(AnnotRed, 6 * s) { StartCap = LineCap.Round })
            g.DrawLine(pen, tail, Lerp(tail, tip, 0.86f));
        DrawArrowHead(g, tail, tip, 30 * s);

        using var f = new System.Drawing.Font(Font, 30 * s, FontStyle.Bold, GraphicsUnit.Pixel);
        using var b = new SolidBrush(AnnotRed);
        g.DrawString(label, f, b, tail.X - 40 * s, tail.Y - 52 * s);
    }

    private static void DrawConsole(Graphics g, int w, int h, float s)
    {
        float y0 = h - 330 * s;
        Fill(g, Color.FromArgb(0x20, 0x21, 0x24), 0, y0, w, h - y0);
        Fill(g, Color.FromArgb(0x29, 0x2A, 0x2D), 0, y0, w, 40 * s);
        string[] tabs = { "Elements", "Console", "Network", "Sources" };
        float tx = 24 * s;
        for (int i = 0; i < tabs.Length; i++)
        {
            var c = i == 1 ? Color.FromArgb(0xE8, 0xEA, 0xED) : Color.FromArgb(0x9A, 0xA0, 0xA6);
            Text(g, tabs[i], 14 * s, FontStyle.Regular, c, tx, y0 + 10 * s);
            if (i == 1) Fill(g, Color.FromArgb(0x8A, 0xB4, 0xF8), tx, y0 + 37 * s, 64 * s, 3 * s);
            tx += 110 * s;
        }
        (string text, Color color, Color? bg)[] lines =
        {
            ("› POST https://shop.example.com/api/payments", Color.FromArgb(0x9A, 0xA0, 0xA6), null),
            ("✖ POST /api/payments 500 (Internal Server Error)", Color.FromArgb(0xF2, 0x8B, 0x82), Color.FromArgb(0x29, 0x00, 0x00)),
            ("✖ PaymentGatewayError: upstream timeout after 30000 ms", Color.FromArgb(0xF2, 0x8B, 0x82), Color.FromArgb(0x29, 0x00, 0x00)),
            ("    at createPaymentIntent (payments.ts:88)", Color.FromArgb(0x9A, 0xA0, 0xA6), null),
            ("    at async checkout (checkout.ts:41)", Color.FromArgb(0x9A, 0xA0, 0xA6), null),
        };
        for (int i = 0; i < lines.Length; i++)
        {
            float y = y0 + 56 * s + i * 36 * s;
            if (lines[i].bg is Color bgc) Fill(g, bgc, 0, y - 2 * s, w, 34 * s);
            using var f = new System.Drawing.Font("Consolas", 16 * s, FontStyle.Regular, GraphicsUnit.Pixel);
            using var b = new SolidBrush(lines[i].color);
            g.DrawString(lines[i].text, f, b, 24 * s, y + 4 * s);
        }
    }

    private static PointF Lerp(PointF a, PointF b, float t) => new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);

    private static void DrawArrowHead(Graphics g, PointF from, PointF tip, float size)
    {
        double ang = Math.Atan2(tip.Y - from.Y, tip.X - from.X);
        const double spread = 0.45;
        var p1 = new PointF(tip.X - size * (float)Math.Cos(ang - spread), tip.Y - size * (float)Math.Sin(ang - spread));
        var p2 = new PointF(tip.X - size * (float)Math.Cos(ang + spread), tip.Y - size * (float)Math.Sin(ang + spread));
        using var b = new SolidBrush(AnnotRed);
        g.FillPolygon(b, new[] { tip, p1, p2 });
    }

    private static void Fill(Graphics g, Color c, float x, float y, float w, float h)
    {
        using var b = new SolidBrush(c);
        g.FillRectangle(b, x, y, w, h);
    }

    private static void Ellipse(Graphics g, Color c, float x, float y, float d)
    {
        using var b = new SolidBrush(c);
        g.FillEllipse(b, x, y, d, d);
    }

    private static GraphicsPath Round(float x, float y, float w, float h, float r)
    {
        var p = new GraphicsPath();
        float d = r * 2;
        p.AddArc(x, y, d, d, 180, 90);
        p.AddArc(x + w - d, y, d, d, 270, 90);
        p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
        p.AddArc(x, y + h - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    private static void RoundFill(Graphics g, Color c, float x, float y, float w, float h, float r)
    {
        using var p = Round(x, y, w, h, r);
        using var b = new SolidBrush(c);
        g.FillPath(b, p);
    }

    private static void RoundStroke(Graphics g, Color c, float x, float y, float w, float h, float r, float width)
    {
        using var p = Round(x, y, w, h, r);
        using var pen = new Pen(c, width);
        g.DrawPath(pen, p);
    }

    private static void Text(Graphics g, string t, float px, FontStyle st, Color c, float x, float y)
    {
        using var f = new System.Drawing.Font(Font, px, st, GraphicsUnit.Pixel);
        using var b = new SolidBrush(c);
        g.DrawString(t, f, b, x, y);
    }

    private static void RightText(Graphics g, string t, float px, FontStyle st, Color c, float right, float y)
    {
        using var f = new System.Drawing.Font(Font, px, st, GraphicsUnit.Pixel);
        using var b = new SolidBrush(c);
        var size = g.MeasureString(t, f);
        g.DrawString(t, f, b, right - size.Width, y);
    }

    private static void CenterText(Graphics g, string t, float px, FontStyle st, Color c, float x, float y, float w, float h)
    {
        using var f = new System.Drawing.Font(Font, px, st, GraphicsUnit.Pixel);
        using var b = new SolidBrush(c);
        using var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(t, f, b, new RectangleF(x, y, w, h), fmt);
    }
}
