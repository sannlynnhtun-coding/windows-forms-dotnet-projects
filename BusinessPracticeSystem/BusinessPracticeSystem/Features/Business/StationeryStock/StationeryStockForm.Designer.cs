namespace BusinessPracticeSystem.Features.Business.StationeryStock;

public sealed partial class StationeryStockForm
{
    #region Inventory controls

    private Label context = new();

    private Label viewLabel = new();

    private Label selectedLabel = new();

    private Label status = new();

    private Label outcome = new();

    private TextBox search = new();

    private Button refresh = new();

    private Button lowStock = new();

    private Button catalog = new();

    private DataGridView products = new();

    private FlowLayoutPanel editor = new();

    private NumericUpDown level = new();

    private NumericUpDown quantity = new();

    private TextBox reference = new();

    private Button saveLevel = new();

    private Button receive = new();

    private Button issue = new();

    private Button retry = new();

    private Button cancel = new();

    #endregion

    private void InitializeComponent()
    {
        #region Arrange product search and the strict low-stock view

        Text = "14 - Stationery Store Inventory System";

        ClientSize = new Size(1240, 830);

        MinimumSize = new Size(1080, 740);

        Font = new Font("Segoe UI", 10);

        AutoScaleMode = AutoScaleMode.Font;

        StartPosition = FormStartPosition.CenterScreen;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 1,
            RowCount = 8
        };

        foreach (var height in new[] { 45, 52, 42 })
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height));

        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        foreach (var height in new[] { 50, 170, 70, 90 })
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height));

        context.Dock = DockStyle.Fill;
        context.UseMnemonic = false;

        layout.Controls.Add(context);

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true
        };

        search.Name = "stationerySearch";
        search.AccessibleName = "Search stationery";
        search.PlaceholderText = "Product name or SKU";
        search.Width = 290;

        refresh.Text = "All / search";

        lowStock.Text = "Low stock";

        catalog.Text = "Catalog";

        foreach (var button in new[] { refresh, lowStock, catalog })
            button.AutoSize = true;

        toolbar.Controls.AddRange(new Control[] { search, refresh, lowStock, catalog });

        layout.Controls.Add(toolbar);

        viewLabel.Dock = DockStyle.Fill;

        layout.Controls.Add(viewLabel);

        products.Name = "stationeryProducts";
        products.Dock = DockStyle.Fill;
        products.ReadOnly = true;
        products.AllowUserToAddRows = false;
        products.AllowUserToDeleteRows = false;
        products.AutoGenerateColumns = false;
        products.MultiSelect = false;
        products.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        foreach (var field in new[] { "Sku", "Name", "Unit", "OnHand", "Available", "ReorderLevel", "LowStock" })
            products.Columns.Add(
                new DataGridViewTextBoxColumn
            {
                DataPropertyName = field,
                HeaderText = field == "OnHand" ? "On hand" : field == "ReorderLevel" ? "Reorder level" : field == "LowStock" ? "Low stock" : field,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

        layout.Controls.Add(products);

        selectedLabel.Dock = DockStyle.Fill;
        selectedLabel.UseMnemonic = false;

        layout.Controls.Add(selectedLabel);

        #endregion

        #region Reorder editing and referenced receive or issue steps

        editor.Dock = DockStyle.Fill;
        editor.WrapContents = true;
        editor.AutoScroll = true;

        level.Name = "stationeryReorderLevel";
        level.AccessibleName = "Reorder level";
        level.DecimalPlaces = 3;
        level.Maximum = long.MaxValue / 1000m;
        level.Width = 145;

        saveLevel.Text = "Save reorder level";
        saveLevel.AutoSize = true;

        var levelLabel = new Label
        {
            Text = "Reorder level",
            AutoSize = true,
            Margin = new Padding(0, 6, 6, 0)
        };

        editor.Controls.AddRange(new Control[] { levelLabel, level, saveLevel });

        editor.SetFlowBreak(saveLevel, true);

        quantity.Name = "stationeryQuantity";
        quantity.AccessibleName = "Movement quantity";
        quantity.DecimalPlaces = 3;
        quantity.Minimum = .001m;
        quantity.Maximum = 1000000000000;
        quantity.Value = 2;
        quantity.Width = 145;

        reference.Name = "stationeryReference";
        reference.AccessibleName = "Movement reference";
        reference.PlaceholderText = "Reason / reference";
        reference.Width = 250;

        receive.Text = "Receive stock";

        issue.Text = "Issue stock";

        receive.AutoSize = true;

        issue.AutoSize = true;

        editor.Controls.AddRange(
            new Control[] { new Label
        {
            Text = "Quantity",
            AutoSize = true,
            Margin = new Padding(
            0,
            6,
            6,
            0)
        }, quantity, reference, receive, issue });

        layout.Controls.Add(editor);

        outcome.Name = "stationeryOutcome";
        outcome.Dock = DockStyle.Fill;
        outcome.UseMnemonic = false;

        layout.Controls.Add(outcome);

        #endregion

        #region Pending confirmation and cancellable work

        var footer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };

        footer.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        footer.RowStyles.Add(new RowStyle(SizeType.Percent,100));

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill
        };

        retry.Text = "Retry confirmation";

        cancel.Text = "Cancel pending work";

        retry.AutoSize = true;

        cancel.AutoSize = true;

        actions.Controls.AddRange(new Control[] { retry, cancel });

        status.Name = "stationeryStatus";
        status.Dock = DockStyle.Fill;
        status.UseMnemonic = false;

        footer.Controls.Add(actions);
        footer.Controls.Add(status);

        layout.Controls.Add(footer);

        Controls.Add(layout);

        #endregion
    }
}
