namespace ElectronicsStock.Features.Inventory.Intake;

public sealed class ReceiveStockForm : Form
{
    private readonly IntakeShowIntakeService _show;

    private readonly IntakeReceiveStockService _receive;

    private readonly ComboBox _product = TechHubUi.Choices([]);

    private readonly TextBox _identifiers = new()
    {
        Multiline = true,
        ScrollBars = ScrollBars.Vertical,
        Height = 132,
        PlaceholderText = "One identifier per line"
    };

    private readonly TextBox _quantity = new()
    {
        Text = "1"
    };

    private readonly Label _identifierLabel = TechHubUi.Text("Device identifiers", bold: true);

    private readonly Label _quantityLabel = TechHubUi.Text("Quantity", bold: true);

    private readonly Label _hint = TechHubUi.Text("", color: TechHubUi.Muted);

    private readonly Label _status = TechHubUi.Status();

    private readonly Button _save = TechHubUi.Button("Save stock entry", primary: true);

    private readonly DataGridView _history = TechHubUi.Grid(("Product", 50), ("Received", 22), ("Operator", 28));

    public ReceiveStockForm(IntakeShowIntakeService show, IntakeReceiveStockService receive)
    {
        #region Build entry fields and the recent intake table

        _show = show;

        _receive = receive;

        TechHubUi.SetTheme(this, "Receive stock", new(1040, 660));

        var page = TechHubUi.Page(
            "Receive stock",
            "Record incoming units and capture device identifiers when required.");
        var entry = TechHubUi.Stack(card: true);

        TechHubUi.AddRow(entry, TechHubUi.Text("New stock entry", 16, true));

        TechHubUi.AddField(entry, "Product", _product);

        _identifiers.AccessibleName = "Device identifiers";
        _identifiers.Dock = DockStyle.Fill;

        TechHubUi.AddRow(entry, _identifierLabel);

        TechHubUi.AddRow(entry, _identifiers);

        TechHubUi.AddRow(entry, _hint);

        _quantity.AccessibleName = "Quantity";
        _quantity.Dock = DockStyle.Fill;

        TechHubUi.AddRow(entry, _quantityLabel);

        TechHubUi.AddRow(entry, _quantity);

        TechHubUi.AddRow(entry, TechHubUi.Actions(_save));

        TechHubUi.AddRow(entry, _status);

        var recent = TechHubUi.Stack(card: true);

        TechHubUi.AddRow(recent, TechHubUi.Text("Recent stock entries", 16, true));

        _history.AccessibleName = "Recent stock entries";

        TechHubUi.AddRow(recent, _history, SizeType.Percent, 100);

        TechHubUi.AddRow(
            page,
            TechHubUi.Columns(48, TechHubUi.Card(entry), TechHubUi.Card(recent)),
            SizeType.Percent,
            100);

        Controls.Add(page);

        _product.DisplayMember = nameof(ProductChoice.Label);
        _product.SelectedIndexChanged += (_, _) => UpdateFields();

        _save.Click += (_, _) => ReceiveStock();

        VisibleChanged += (_, _) =>
        {
            if (Visible)
                Reload();
        };

        #endregion
    }

    private void Reload()
    {
        var result = _show.ShowIntake();

        if (result.Data is not { } data)
        {
            _product.Items.Clear();

            _history.Rows.Clear();

            TechHubUi.SetStatus(_status, result.Error!.Reason, true);

            return;
        }

        var current = (_product.SelectedItem as ProductChoice)?.Product.Sku;
        var identifiers = _identifiers.Text;
        var quantity = _quantity.Text;

        _product.Items.Clear();

        var choices = data.Products.Select(product => new ProductChoice(product)).ToArray();

        _product.Items.AddRange(choices);

        _product.SelectedItem = choices.FirstOrDefault(choice => choice.Product.Sku == current) ?? choices.FirstOrDefault();

        if ((_product.SelectedItem as ProductChoice)?.Product.Sku == current)
        {
            _identifiers.Text = identifiers;

            _quantity.Text = quantity;
        }

        _history.Rows.Clear();

        foreach (var row in data.Entries)
            TechHubUi.GridRow(_history, null, row.Product, $"+{row.Quantity}", row.Operator);

        _history.ClearSelection();
    }

    private void UpdateFields()
    {
        var product = (_product.SelectedItem as ProductChoice)?.Product;
        var tracking = product?.Tracking;
        var tracked = tracking is "Serial" or "IMEI";

        _save.Enabled = product is not null;

        _identifiers.Visible = _identifierLabel.Visible = _hint.Visible = tracked;

        _quantity.Visible = _quantityLabel.Visible = tracking == "None";

        _hint.Text = tracking == "IMEI" ? "Enter 15 digits per IMEI." : "Enter one manufacturer serial per line.";

        _identifiers.Clear();

        _quantity.Text = "1";

        TechHubUi.SetStatus(_status, "");
    }

    private void ReceiveStock()
    {
        if (_product.SelectedItem is not ProductChoice choice)
            return;

        long.TryParse(_quantity.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var quantity);

        var result = _receive.ReceiveStock(new(choice.Product.Sku, _identifiers.Text, quantity));

        if (result.Data is not { } data)
        {
            TechHubUi.SetStatus(_status, result.Error!.Reason, true);

            return;
        }

        _identifiers.Clear();

        _quantity.Text = "1";

        Reload();

        TechHubUi.SetStatus(_status, $"Received {data.Received}. {data.Available} available for {data.Product}.");
    }

    private sealed record ProductChoice(StockProduct Product)
    {
        public string Label => $"{Product.Name} · {Product.Sku}";
    }
}
