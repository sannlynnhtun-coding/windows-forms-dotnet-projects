namespace WarehouseControl.Shared.Presentation;

internal sealed class DocklineBanner : Panel
{
    private readonly Image _photo;

    private readonly string _heading;

    private readonly string _description;

    private readonly bool _hasActions;

    internal DocklineBanner(string title, string description, params Button[] buttons)
    {
        Dock = DockStyle.Fill;

        DoubleBuffered = true;

        BackColor = DocklineUi.Pine;

        Margin = new Padding(0, 0, 0, 12);

        AccessibleName = title;

        AccessibleDescription = description;

        _heading = title;

        _description = description;

        _hasActions = buttons.Length > 0;

        using var stream = typeof(DocklineBanner).Assembly.GetManifestResourceStream("WarehouseControl.Dockline.jpg")!;
        using var image = Image.FromStream(stream);

        _photo = new Bitmap(image);

        if (_hasActions)
        {
            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 59,
                Padding = new Padding(22, 1, 0, 0),
                BackColor = Color.Transparent
            };

            actions.Controls.AddRange(buttons);

            Controls.Add(actions);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 2 || Height < 2)
            return;

        var photoWidth = Math.Max(1, Width * 4 / 5);
        var sourceHeight = Math.Min(_photo.Height, Math.Max(1, _photo.Width * Height / photoWidth));

        e.Graphics.DrawImage(
            _photo,
            new Rectangle(Width - photoWidth, 0, photoWidth, Height),
            new Rectangle(0, (_photo.Height - sourceHeight) / 2, _photo.Width, sourceHeight),
            GraphicsUnit.Pixel);

        using var shade = new System.Drawing.Drawing2D.LinearGradientBrush(
            ClientRectangle,
            DocklineUi.Pine,
            Color.FromArgb(40, DocklineUi.Pine),
            0f);

        e.Graphics.FillRectangle(shade, ClientRectangle);

        using var line = new SolidBrush(DocklineUi.Amber);

        e.Graphics.FillRectangle(line, 0, Height - 4, Width / 7, 4);

        const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
        using var heading = DocklineUi.Font(38, true);
        var headingHeight = TextRenderer.MeasureText(e.Graphics, _heading, heading, Size.Empty, flags).Height;
        var detailHeight = TextRenderer.MeasureText(e.Graphics, _description, Font, Size.Empty, flags).Height;
        var available = Height - (_hasActions ? 59 : 0);
        var y = Math.Max(1, (available - headingHeight - detailHeight - 5) / 2);
        var width = Math.Max(1, Width - 44);

        TextRenderer.DrawText(
            e.Graphics,
            _heading,
            heading,
            new Rectangle(22, y, width, headingHeight),
            DocklineUi.Paper,
            flags);

        TextRenderer.DrawText(
            e.Graphics,
            _description,
            Font,
            new Rectangle(
            22,
            y + headingHeight + 5,
            width,
            detailHeight),
            DocklineUi.Paper,
            flags);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _photo.Dispose();

        base.Dispose(disposing);
    }
}
