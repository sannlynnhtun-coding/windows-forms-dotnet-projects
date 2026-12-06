using System.Drawing.Drawing2D;

namespace BakeryShop.Shared.Presentation;

internal sealed class BakeryBanner : Panel
{
    private static readonly Font HeadingFont = new("Georgia", 21, FontStyle.Italic);

    private static readonly Font TextFont = new("Segoe UI", 9);

    private static readonly Color Gold = Color.FromArgb(250, 225, 160);

    private readonly Image _photo;

    private string _status = "";

    internal BakeryBanner()
    {
        #region Load the same bakery photo as the approved prototype

        AccessibleName = "Bakery counter";

        Dock = DockStyle.Fill;

        DoubleBuffered = true;

        ResizeRedraw = true;

        using var stream = typeof(BakeryBanner).Assembly.GetManifestResourceStream("GoldenCrust.BakeryCounter")
            ?? throw new InvalidOperationException("The bakery image resource is missing.");
        using var source = Image.FromStream(stream);

        _photo = new Bitmap(source);

        #endregion
    }

    internal void ShowStatus(string status)
    {
        _status = status;

        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        #region Fit the photo and keep text legible over the forest-green banner

        base.OnPaint(e);

        if (Width == 0 || Height == 0)
            return;

        var scale = Math.Max((double)Width / _photo.Width, (double)Height / _photo.Height);
        var width = (int)Math.Ceiling(_photo.Width * scale);
        var height = (int)Math.Ceiling(_photo.Height * scale);

        e.Graphics.DrawImage(_photo, (Width - width) / 2, (Height - height) / 2, width, height);

        using var shade = new LinearGradientBrush(
            ClientRectangle,
            BakeryUi.Forest,
            Color.FromArgb(10, BakeryUi.Forest),
            LinearGradientMode.Horizontal);

        e.Graphics.FillRectangle(shade, ClientRectangle);

        var padding = Math.Max(12, Width / 30);

        TextRenderer.DrawText(e.Graphics, _status, TextFont, new Point(padding, 10), Gold);

        TextRenderer.DrawText(e.Graphics, "Bakery counter", HeadingFont, new Point(padding, Height / 3), Color.White);

        #endregion
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _photo.Dispose();

        base.Dispose(disposing);
    }
}
