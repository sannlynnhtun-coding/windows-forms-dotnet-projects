namespace BakeryShop.Shared.Presentation;

internal static class BakeryUi
{
    internal static readonly Color Cream = Color.FromArgb(249, 245, 235);

    internal static readonly Color Paper = Color.FromArgb(255, 253, 246);

    internal static readonly Color Forest = Color.FromArgb(38, 77, 58);

    internal static readonly Color Ink = Color.FromArgb(32, 53, 41);

    internal static readonly Color Harvest = Color.FromArgb(243, 231, 197);

    internal static readonly Color Line = Color.FromArgb(222, 216, 200);

    internal static readonly Color Error = Color.FromArgb(141, 55, 27);

    private static readonly Font BodyFont = new("Segoe UI", 10);

    private static readonly Font TitleFont = new("Georgia", 21);

    private static readonly Font SectionFont = new("Georgia", 14);

    internal static void Page(Form form, string name, Control content, Size? size = null, bool showTitle = true)
    {
        #region Give each native screen the approved bakery frame

        form.AutoScaleMode = AutoScaleMode.Dpi;
        form.AutoScaleDimensions = new SizeF(96, 96);
        form.Font = BodyFont;
        form.Text = "GoldenCrust Bakery — " + name;
        form.BackColor = Cream;
        form.ForeColor = Ink;
        form.ClientSize = size ?? new Size(1160, 735);
        form.MinimumSize = size is null ? new Size(960, 620) : new Size(510, 420);
        form.StartPosition = FormStartPosition.CenterParent;

        var frame = Layout(showTitle ? [68, -100] : [-100]);
        frame.Padding = new Padding(20);

        if (showTitle)
            frame.Controls.Add(Label(name, heading: true), 0, 0);

        content.Dock = DockStyle.Fill;

        frame.Controls.Add(content, 0, showTitle ? 1 : 0);

        form.Controls.Add(frame);

        #endregion
    }

    internal static TableLayoutPanel Layout(float[] heights, params float[] widths)
    {
        #region Use positive values for fixed sizes and negative values for proportions

        var panel = new TableLayoutPanel
        {
            ColumnCount = Math.Max(1, widths.Length),
            RowCount = heights.Length,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty
        };

        foreach (var height in heights)
            panel.RowStyles.Add(new(height < 0 ? SizeType.Percent : SizeType.Absolute, Math.Abs(height)));

        foreach (var width in widths)
            panel.ColumnStyles.Add(new(width < 0 ? SizeType.Percent : SizeType.Absolute, Math.Abs(width)));

        return panel;

        #endregion
    }

    internal static Label Label(string value, bool heading = false)
    {
        return new Label
        {
            Text = value,
            Dock = DockStyle.Fill,
            UseMnemonic = false,
            AutoEllipsis = true,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = heading ? TitleFont : BodyFont
        };
    }

    internal static Label Section(string value)
    {
        var label = Label(value);
        label.Font = SectionFont;

        return label;
    }

    internal static Button Button(string value, EventHandler click, bool primary = false)
    {
        #region Style touch targets and keyboard actions

        var button = new Button
        {
            Text = value,
            AutoSize = true,
            UseMnemonic = false,
            MinimumSize = new Size(82, 44),
            BackColor = primary ? Forest : Paper,
            ForeColor = primary ? Color.White : Ink,
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(0, 0, 8, 8),
            Padding = new Padding(8, 0, 8, 0)
        };

        button.FlatAppearance.BorderColor = primary ? Forest : Line;

        if (primary)
            button.EnabledChanged += (_, _) => button.BackColor = button.Enabled ? Forest : Line;

        button.Click += click;

        return button;

        #endregion
    }

    internal static FlowLayoutPanel Flow(bool scroll = true) =>
        new()
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            AutoScroll = scroll
        };

    internal static FlowLayoutPanel Fields()
    {
        var panel = Flow();
        panel.FlowDirection = FlowDirection.TopDown;
        panel.WrapContents = false;
        panel.BackColor = Paper;
        panel.Padding = new Padding(12);

        return panel;
    }

    internal static ComboBox Choice() => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    internal static NumericUpDown Quantity() => new()
    {
        Minimum = 1,
        Maximum = BakeryLimits.MaximumMovement,
        ThousandsSeparator = true
    };

    internal static Label Feedback() => new()
    {
        AutoSize = true,
        MaximumSize = new Size(350, 0),
        Margin = new Padding(
        4,
        4,
        0,
        7)
    };

    internal static DataGridView Grid(string caption)
    {
        #region Show data with readable selection and accessible headers

        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AccessibleName = caption,
            ReadOnly = true,
            MultiSelect = false,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Paper,
            BorderStyle = BorderStyle.None,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        };

        grid.DefaultCellStyle.ForeColor = Ink;
        grid.DefaultCellStyle.SelectionBackColor = Forest;
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

        return grid;

        #endregion
    }

    internal static TableLayoutPanel Card(string title, Control content)
    {
        var card = Layout([45, -100]);
        card.Padding = new Padding(12);
        card.Margin = new Padding(0, 0, 7, 7);
        card.BackColor = Paper;

        card.Controls.Add(Section(title), 0, 0);

        content.Dock = DockStyle.Fill;

        card.Controls.Add(content, 0, 1);

        return card;
    }
}
