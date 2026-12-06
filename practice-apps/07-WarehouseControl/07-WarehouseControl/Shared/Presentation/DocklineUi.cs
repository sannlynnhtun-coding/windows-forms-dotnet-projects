namespace WarehouseControl.Shared.Presentation;

internal static class DocklineUi
{
    #region Approved warehouse palette and display formatting

    internal static Color Pine => Color.FromArgb(24, 44, 40);

    internal static Color Ink => Color.FromArgb(24, 45, 38);

    internal static Color Muted => Color.FromArgb(81, 97, 89);

    internal static Color Amber => Color.FromArgb(245, 189, 87);

    internal static Color Paper => Color.FromArgb(255, 254, 250);

    internal static Color Ground => Color.FromArgb(244, 243, 235);

    internal static Color Line => Color.FromArgb(222, 223, 211);

    internal static Color Warning => Color.FromArgb(128, 69, 8);

    internal static Color Error => Color.FromArgb(153, 46, 46);

    internal static string Number(long value) => value.ToString("N0", CultureInfo.InvariantCulture);

    internal static string Kind(MovementKind kind) => kind == MovementKind.Count ? "Cycle count" : kind.ToString();

    internal static string Date(DateOnly date) => date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);

    internal static string Date(string day) => Date(
        DateOnly.ParseExact(day, "yyyy-MM-dd", CultureInfo.InvariantCulture));

    internal static Font Font(float size, bool bold = false) =>
        new("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);

    internal static Label Text(string text, float size = 14, bool bold = false, Color? color = null) => new()
    {
        Text = text,
        AutoSize = true,
        Font = Font(size, bold),
        ForeColor = color ?? Ink,
        Margin = new Padding(0, 0, 0, 5)
    };

    internal static void Status(Label label, string text, bool isError = false)
    {
        label.Text = text;
        label.ForeColor = isError ? Error : Ink;
    }

    internal static void StorageError(Label label, string operation, SqliteException error)
    {
        Trace.TraceError("{0} failed. Turso error {1}", operation, error.SqliteErrorCode);

        Status(label, "Warehouse data could not be loaded. Try again.", true);
    }

    internal static void Theme(Form form, string title, Size size)
    {
        form.Text = $"Dockline Warehouse — {title}";
        form.AutoScaleMode = AutoScaleMode.Dpi;
        form.Font = Font(14);
        form.ForeColor = Ink;
        form.BackColor = Ground;
        form.ClientSize = size;
        form.StartPosition = FormStartPosition.CenterParent;
    }

    #endregion

    #region Native controls and layout

    internal static Button Button(string text, bool primary = false)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            MinimumSize = new Size(0, 33),
            Margin = new Padding(0, 0, 8, 0),
            Padding = new Padding(8, 3, 8, 3),
            UseVisualStyleBackColor = false,
            BackColor = primary ? Amber : Paper,
            ForeColor = Ink,
            FlatStyle = FlatStyle.Flat
        };

        button.FlatAppearance.BorderColor = primary ? Color.FromArgb(218, 160, 62) : Line;

        return button;
    }

    internal static TableLayoutPanel Stack(bool card = false) => new()
    {
        Dock = DockStyle.Fill,
        ColumnCount = 1,
        AutoScroll = true,
        BackColor = card ? Paper : Color.Transparent,
        Padding = card ? new Padding(14) : Padding.Empty
    };

    internal static void AddRow(
        TableLayoutPanel layout,
        Control control,
        SizeType unit = SizeType.AutoSize,
        float size = 0)
    {
        var row = layout.RowCount++;

        layout.RowStyles.Add(new RowStyle(unit, size));

        layout.Controls.Add(control, 0, row);
    }

    internal static TableLayoutPanel Columns(float leftWidth, Control left, Control right)
    {
        var columns = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty
        };

        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, leftWidth));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100 - leftWidth));

        columns.Controls.Add(left, 0, 0);
        columns.Controls.Add(right, 1, 0);

        return columns;
    }

    internal static FlowLayoutPanel Actions(params Control[] controls)
    {
        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 5, 0, 5)
        };

        panel.Controls.AddRange(controls);

        return panel;
    }

    internal static TableLayoutPanel Field(string name, Control control)
    {
        var field = Stack();
        field.Margin = Padding.Empty;

        control.AccessibleName = name;
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(0, 0, 5, 9);

        AddRow(field, Text(name, 13, true));

        AddRow(field, control);

        return field;
    }

    internal static TableLayoutPanel Page(string title, string description)
    {
        var page = Stack();

        AddRow(page, Text(title, 35, true));

        AddRow(page, Text(description, color: Muted));

        AddRow(page, new Panel(), SizeType.Absolute, 10);

        return page;
    }

    internal static Panel Card(Control body)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(1),
            BackColor = Line
        };

        panel.Controls.Add(body);

        return panel;
    }

    internal static ComboBox Choices(params object[] choices)
    {
        var combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        combo.Items.AddRange(choices);

        if (choices.Length > 0)
            combo.SelectedIndex = 0;

        return combo;
    }

    internal static DataGridView Grid(string name, params (string Header, float Width)[] columns)
    {
        var grid = new DataGridView
        {
            AccessibleName = name,
            Dock = DockStyle.Fill,
            ReadOnly = true,
            MultiSelect = false,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            EnableHeadersVisualStyles = false,
            BorderStyle = BorderStyle.None,
            ColumnHeadersHeight = 33,
            GridColor = Line,
            BackgroundColor = Paper,
            RowTemplate =
            {
                Height = 30
            },
            ColumnHeadersDefaultCellStyle = new()
            {
                BackColor = Color.FromArgb(238, 239, 229),
                ForeColor = Ink
            },
            DefaultCellStyle = new()
            {
                ForeColor = Ink,
                SelectionBackColor = Color.FromArgb(226, 236, 218),
                SelectionForeColor = Ink
            }
        };

        foreach (var (header, width) in columns)
        {
            grid.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = header,
                    FillWeight = width,
                    MinimumWidth = 57,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                });
        }

        return grid;
    }

    internal static void RightAlign(DataGridView grid, params int[] indexes)
    {
        foreach (var index in indexes)
        {
            grid.Columns[index].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            grid.Columns[index].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    internal static void Row(DataGridView grid, object? tag, params object[] cells)
    {
        var row = grid.Rows[grid.Rows.Add(cells)];
        row.Tag = tag;

        for (var index = 0; index < cells.Length; index++)
            row.Cells[index].ToolTipText = cells[index].ToString();
    }

    #endregion
}
