namespace ElectronicsStock.Shared.Presentation;

internal static class TechHubUi
{
    #region Color, typography and formatting

    internal static Color Navy
    {
        get;
    } = Color.FromArgb(16, 27, 49);

    internal static Color Ink
    {
        get;
    } = Color.FromArgb(20, 35, 60);

    internal static Color Muted
    {
        get;
    } = Color.FromArgb(79, 95, 118);

    internal static Color Blue
    {
        get;
    } = Color.FromArgb(25, 70, 204);

    internal static Color Cyan
    {
        get;
    } = Color.FromArgb(101, 231, 245);

    internal static Color Pale
    {
        get;
    } = Color.FromArgb(239, 243, 249);

    internal static Color Line
    {
        get;
    } = Color.FromArgb(220, 228, 239);

    internal static Color Error
    {
        get;
    } = Color.FromArgb(159, 37, 62);

    internal static Color Success
    {
        get;
    } = Color.FromArgb(20, 101, 76);

    internal static string Money(long minor) => (minor / 100m).ToString("N2", CultureInfo.InvariantCulture);

    internal static string Date(DateOnly date) => date.ToString("d MMM yyyy", CultureInfo.InvariantCulture);

    internal static string Date(string date) => Date(
        DateOnly.ParseExact(
        date,
        "yyyy-MM-dd",
        CultureInfo.InvariantCulture));

    internal static Font UiFont(float size, bool bold = false) =>
        new("Segoe UI", size * 4 / 3, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);

    internal static Label Text(string value, float size = 10, bool bold = false, Color? color = null) => new()
    {
        AutoSize = true,
        ForeColor = color ?? Ink,
        Font = UiFont(size, bold),
        Text = value,
        Margin = new Padding(0, 0, 0, 5)
    };

    internal static Label Status() => Text("", color: Muted);

    internal static void SetStatus(Label label, string value, bool error = false)
    {
        label.ForeColor = error ? Error : Success;
        label.Text = value;
    }

    #endregion

    #region Reusable controls and layouts

    internal static void SetTheme(Form form, string title, Size size)
    {
        form.Text = $"TechHub Electronics — {title}";
        form.Font = UiFont(11);
        form.ForeColor = Ink;
        form.BackColor = Pale;
        form.ClientSize = size;
        form.StartPosition = FormStartPosition.CenterParent;
        form.AutoScaleMode = AutoScaleMode.Dpi;
    }

    internal static Button Button(string text, bool primary = false)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            MinimumSize = new Size(0, 34),
            Margin = new Padding(0, 0, 8, 0),
            Padding = new Padding(9, 3, 9, 3),
            UseVisualStyleBackColor = false,
            BackColor = primary ? Blue : Color.White,
            ForeColor = primary ? Color.White : Blue,
            FlatStyle = FlatStyle.Flat
        };

        button.FlatAppearance.BorderColor = primary ? Blue : Line;

        return button;
    }

    internal static TableLayoutPanel Stack(bool card = false) => new()
    {
        Dock = DockStyle.Fill,
        ColumnCount = 1,
        AutoScroll = true,
        BackColor = card ? Color.White : Color.Transparent,
        Padding = card ? new Padding(16) : new Padding(0)
    };

    internal static void AddRow(
        TableLayoutPanel layout,
        Control control,
        SizeType size = SizeType.AutoSize,
        float height = 0)
    {
        var row = layout.RowCount++;

        layout.RowStyles.Add(new RowStyle(size, height));

        layout.Controls.Add(control, 0, row);
    }

    internal static TableLayoutPanel Columns(float first, params Control[] controls)
    {
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = controls.Length,
            RowCount = 1,
            Margin = new Padding(0)
        };

        for (var index = 0; index < controls.Length; index++)
        {
            var weight = controls.Length == 2 ? (index == 0 ? first : 100 - first) : 100f / controls.Length;

            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, weight));

            table.Controls.Add(controls[index], index, 0);
        }

        return table;
    }

    internal static FlowLayoutPanel Actions(params Control[] buttons)
    {
        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 5, 0, 5)
        };

        panel.Controls.AddRange(buttons);

        return panel;
    }

    internal static void AddField(TableLayoutPanel table, string label, Control control)
    {
        control.AccessibleName = label;
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(0, 0, 0, 12);

        AddRow(table, Text(label, 10, true));

        AddRow(table, control);
    }

    internal static TableLayoutPanel Page(string title, string description)
    {
        var page = Stack();

        AddRow(page, Text(title, 26, true));

        AddRow(page, Text(description, color: Muted));

        AddRow(page, new Panel(), SizeType.Absolute, 10);

        return page;
    }

    internal static ComboBox Choices(IEnumerable<string> values)
    {
        var combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        combo.Items.AddRange(values.Cast<object>().ToArray());

        if (combo.Items.Count > 0)
            combo.SelectedIndex = 0;

        return combo;
    }

    internal static DataGridView Grid(params (string Title, float Width)[] columns)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            BorderStyle = BorderStyle.None,
            BackgroundColor = Color.White,
            GridColor = Line,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 34,
            RowTemplate =
            {
                Height = 30
            },
            ColumnHeadersDefaultCellStyle = new()
            {
                BackColor = Pale,
                ForeColor = Ink
            },
            DefaultCellStyle = new()
            {
                ForeColor = Ink,
                SelectionBackColor = Color.FromArgb(217, 233, 255),
                SelectionForeColor = Ink
            }
        };

        foreach (var (title, width) in columns)
        {
            grid.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = title,
                    FillWeight = width,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    MinimumWidth = 58
                });
        }

        return grid;
    }

    internal static void GridRow(DataGridView grid, object? tag, params object[] values)
    {
        var row = grid.Rows[grid.Rows.Add(values)];
        row.Tag = tag;

        for (var index = 0; index < values.Length; index++)
            row.Cells[index].ToolTipText = values[index].ToString();
    }

    internal static Panel Card(Control content)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(1),
            BackColor = Line
        };

        card.Controls.Add(content);

        return card;
    }

    #endregion
}
