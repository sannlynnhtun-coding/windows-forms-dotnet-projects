namespace CafeBilling.Shared.Presentation;

internal static class CafeLook
{
    internal static readonly Color Oat = Color.FromArgb(247, 240, 229);

    internal static readonly Color Espresso = Color.FromArgb(52, 36, 43);

    internal static readonly Color Plum = Color.FromArgb(98, 54, 83);

    internal static readonly Color Apricot = Color.FromArgb(244, 219, 202);

    internal static readonly Color Paper = Color.FromArgb(255, 250, 243);

    internal static void Apply(Form form, string name, Control content, Size? size = null)
    {
        #region Build the approved café page frame

        form.AutoScaleMode = AutoScaleMode.Dpi;
        form.AutoScaleDimensions = new SizeF(96, 96);
        form.Font = new Font("Segoe UI", 10);
        form.Text = "RoastHouse Café — " + name;
        form.ClientSize = size ?? new Size(1080, 670);
        form.MinimumSize = size is null ? new Size(900, 590) : new Size(480, 380);
        form.StartPosition = FormStartPosition.CenterParent;
        form.BackColor = Oat;
        form.ForeColor = Espresso;

        var page = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(20)
        };

        page.RowStyles.Add(new(SizeType.Absolute, 64));
        page.RowStyles.Add(new(SizeType.Percent, 100));

        var heading = new Label
        {
            Text = name,
            Font = new Font("Georgia", 23),
            TextAlign = ContentAlignment.MiddleLeft,
            Dock = DockStyle.Fill
        };

        content.Dock = DockStyle.Fill;

        page.Controls.Add(heading, 0, 0);
        page.Controls.Add(content, 0, 1);

        form.Controls.Add(page);

        #endregion
    }

    internal static Button Button(string text, EventHandler click, bool primary = false)
    {
        #region Style a touch-sized café action

        var button = new Button
        {
            Text = text,
            UseMnemonic = false,
            AutoSize = true,
            MinimumSize = new Size(100, 44),
            BackColor = primary ? Plum : Paper,
            ForeColor = primary ? Color.White : Espresso,
            FlatStyle = FlatStyle.Flat,
            Padding = new Padding(9, 0, 9, 0),
            Margin = new Padding(0, 0, 8, 8)
        };

        button.FlatAppearance.BorderColor = Color.FromArgb(213, 195, 192);

        button.Click += click;

        return button;

        #endregion
    }

    internal static DataGridView Grid()
    {
        #region Configure read-only selection and visible focus

        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            MultiSelect = false,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Paper,
            BorderStyle = BorderStyle.None
        };

        grid.RowTemplate.Height = 36;

        grid.DefaultCellStyle.SelectionBackColor = Plum;
        grid.DefaultCellStyle.SelectionForeColor = Color.White;

        return grid;

        #endregion
    }

    internal static FlowLayoutPanel Flow() => new()
    {
        Dock = DockStyle.Fill,
        AutoScroll = true,
        WrapContents = true
    };
}
