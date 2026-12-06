namespace ElectronicsStock.Shared.Presentation;

internal sealed class TechHubBanner : Control
{
    private readonly Image _photo;

    private readonly string _heading;

    private readonly string _detail;

    internal TechHubBanner(string heading, string detail)
    {
        _heading = heading;

        _detail = detail;

        Dock = DockStyle.Fill;

        DoubleBuffered = true;

        AccessibleName = heading;

        AccessibleDescription = detail;

        AccessibleRole = AccessibleRole.StaticText;

        Margin = new Padding(0, 0, 0, 12);

        using var stream = typeof(TechHubBanner).Assembly.GetManifestResourceStream("ElectronicsStock.TechHub.jpg")!;
        using var image = Image.FromStream(stream);

        _photo = new Bitmap(image);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        #region Paint the approved hero treatment at the current size

        if (Width < 1 || Height < 1)
            return;

        e.Graphics.Clear(TechHubUi.Navy);

        var width = Math.Max(1, Width * 3 / 4);
        var sourceHeight = Math.Min(_photo.Height, _photo.Width * Height / width);

        e.Graphics.DrawImage(
            _photo,
            new Rectangle(Width - width, 0, width, Height),
            new Rectangle(0, (_photo.Height - sourceHeight) / 2, _photo.Width, sourceHeight),
            GraphicsUnit.Pixel);

        using var gradient = new System.Drawing.Drawing2D.LinearGradientBrush(
            ClientRectangle,
            TechHubUi.Navy,
            Color.FromArgb(32, TechHubUi.Navy),
            0f);

        e.Graphics.FillRectangle(gradient, ClientRectangle);

        const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
        using var font = TechHubUi.UiFont(28, bold: true);
        var titleHeight = TextRenderer.MeasureText(e.Graphics, _heading, font, Size.Empty, flags).Height;
        var detailHeight = TextRenderer.MeasureText(e.Graphics, _detail, Font, Size.Empty, flags).Height;
        var y = Math.Max(2, (Height - titleHeight - detailHeight - 4) / 2);
        var textWidth = Math.Max(1, Width - 44);

        TextRenderer.DrawText(
            e.Graphics,
            _heading,
            font,
            new Rectangle(22, y, textWidth, titleHeight),
            Color.White,
            flags);

        TextRenderer.DrawText(
            e.Graphics,
            _detail,
            Font,
            new Rectangle(22, y + titleHeight + 4, textWidth, detailHeight),
            Color.FromArgb(217, 230, 251),
            flags);

        #endregion
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _photo.Dispose();

        base.Dispose(disposing);
    }
}
