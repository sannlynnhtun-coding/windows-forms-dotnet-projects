namespace BusinessPracticeSystem.Features.Catalog.CatalogMaintenance;

public sealed partial class CatalogMaintenanceForm
{
    #region Catalog controls

    private DataGridView grid = new();

    private TextBox search = new();

    private TextBox sku = new();

    private TextBox productName = new();

    private TextBox unit = new();

    private TextBox category = new();

    private NumericUpDown price = new();

    private CheckBox active = new();

    private TextBox barcode = new();

    private Button fresh = new();

    private Button save = new();

    private Button saveBarcode = new();

    private Button refresh = new();

    private Label status = new();

    #endregion

    private void InitializeComponent()
    {
        #region Arrange searchable catalog and independent edit commands

        Text = "Practice product catalog";

        ClientSize = new Size(1120, 640);

        MinimumSize = new Size(900, 540);

        Font = new Font("Segoe UI", 10);

        StartPosition = FormStartPosition.CenterParent;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 1,
            RowCount = 4
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 174));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill
        };

        toolbar.Controls.Add(
            new Label
        {
            Text = "Find product",
            AutoSize = true,
            Margin = new Padding(0, 6, 10, 0)
        });

        search.Width = 300;

        refresh.Text = "Search / refresh";
        refresh.AutoSize = true;

        toolbar.Controls.AddRange(new Control[] { search, refresh });

        layout.Controls.Add(toolbar);

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoGenerateColumns = false;

        foreach (var field in new[] { "Sku", "Name", "Unit", "Price", "Category", "Quantity", "Active" })
            grid.Columns.Add(
                new DataGridViewTextBoxColumn
            {
                DataPropertyName = field,
                HeaderText = field,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

        layout.Controls.Add(grid);

        var editor = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(0, 12, 0, 0)
        };
        var fields = new (string Caption, Control Editor)[] { ("SKU", sku), ("Name", productName), ("Unit", unit), ("Category", category), ("Price", price) };

        foreach (var field in fields)
        {
            var box = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                Width = 180,
                Height = 70
            };

            box.Controls.Add(
                new Label
            {
                Text = field.Caption,
                AutoSize = true
            });

            field.Editor.Width = 170;

            box.Controls.Add(field.Editor);

            editor.Controls.Add(box);
        }

        price.Maximum = 1000000000;
        price.DecimalPlaces = 4;

        active.Text = "Active";
        active.Checked = true;
        active.AutoSize = true;

        fresh.Text = "New product";
        fresh.AutoSize = true;

        save.Text = "Save product";
        save.AutoSize = true;

        barcode.PlaceholderText = "Barcode (keeps leading zeros)";
        barcode.Width = 240;

        saveBarcode.Text = "Save barcode";
        saveBarcode.AutoSize = true;

        editor.Controls.AddRange(new Control[] { active, fresh, save, barcode, saveBarcode });

        layout.Controls.Add(editor);

        status.Dock = DockStyle.Fill;
        status.AutoEllipsis = true;

        layout.Controls.Add(status);

        Controls.Add(layout);

        #endregion
    }
}
