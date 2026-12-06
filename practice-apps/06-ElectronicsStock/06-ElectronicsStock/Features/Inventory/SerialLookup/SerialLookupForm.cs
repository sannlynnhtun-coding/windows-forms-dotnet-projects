namespace ElectronicsStock.Features.Inventory.SerialLookup;

public sealed class SerialLookupForm : Form
{
    private readonly SerialLookupFindUnitService _lookup;

    private readonly ComboBox _type = TechHubUi.Choices(["IMEI", "Serial"]);

    private readonly TextBox _identifier = new()
    {
        PlaceholderText = "Enter the complete identifier"
    };

    private readonly Label _status = TechHubUi.Status();

    private readonly Label _product = TechHubUi.Text("", 15, true);

    private readonly DataGridView _details = TechHubUi.Grid(("Detail", 32), ("Value", 68));

    private readonly DataGridView _history = TechHubUi.Grid(
        ("Event", 36),
        ("Date", 23),
        ("Operator", 26),
        ("Receipt", 15));

    public SerialLookupForm(SerialLookupFindUnitService lookup)
    {
        #region Build identifier search and serial history panels

        _lookup = lookup;

        TechHubUi.SetTheme(this, "Serial lookup", new(1040, 660));

        var page = TechHubUi.Page("Serial lookup", "Find a unit’s stock status, receipt and warranty dates.");
        var search = TechHubUi.Stack(card: true);
        var typeField = TechHubUi.Stack();
        var idField = TechHubUi.Stack();

        TechHubUi.AddField(typeField, "Identifier type", _type);

        TechHubUi.AddField(idField, "Serial or IMEI", _identifier);

        var find = TechHubUi.Button("Find unit", primary: true);
        var action = TechHubUi.Stack();
        action.Padding = new Padding(9, 18, 0, 0);

        find.Dock = DockStyle.Fill;

        TechHubUi.AddRow(action, find);

        var query = TechHubUi.Columns(27, typeField, TechHubUi.Columns(75, idField, action));

        TechHubUi.AddRow(search, query, SizeType.Absolute, 70);

        TechHubUi.AddRow(search, _status);

        TechHubUi.AddRow(page, TechHubUi.Card(search), SizeType.Absolute, 125);

        var details = TechHubUi.Stack(card: true);
        var history = TechHubUi.Stack(card: true);

        TechHubUi.AddRow(details, _product);

        TechHubUi.AddRow(details, _details, SizeType.Percent, 100);

        TechHubUi.AddRow(history, TechHubUi.Text("Serial history", 16, true));

        TechHubUi.AddRow(history, _history, SizeType.Percent, 100);

        TechHubUi.AddRow(
            page,
            TechHubUi.Columns(44, TechHubUi.Card(details), TechHubUi.Card(history)),
            SizeType.Percent,
            100);

        Controls.Add(page);

        find.Click += (_, _) => FindUnit();

        _identifier.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;

            FindUnit();
        };

        _type.SelectedIndexChanged += (_, _) => ClearResult();

        _identifier.TextChanged += (_, _) => ClearResult();

        VisibleChanged += (_, _) =>
        {
            if (Visible && !_identifier.Text.IsNullOrEmpty())
                FindUnit();
        };

        ClearResult();

        #endregion
    }

    private void FindUnit()
    {
        ClearResult();

        var result = _lookup.FindUnit(new(_type.Text, _identifier.Text));

        if (result.Data is not { } unit)
        {
            TechHubUi.SetStatus(_status, result.Error!.Reason, true);

            return;
        }

        _product.Text = $"{unit.Product} · {unit.Sku}";

        TechHubUi.GridRow(_details, null, unit.Tracking, unit.Identifier);

        TechHubUi.GridRow(_details, null, "Stock status", unit.SaleId is null ? "Available" : "Sold");

        if (unit.SaleId is { } saleId)
        {
            TechHubUi.GridRow(_details, null, "Receipt", $"TH-{saleId:D3}");

            TechHubUi.GridRow(_details, null, "Sale date", TechHubUi.Date(unit.SaleDay!));

            TechHubUi.GridRow(
                _details,
                null,
                "Warranty",
                unit.WarrantyMonths > 0 ? $"{unit.WarrantyMonths} months" : "No warranty");
        }

        if (unit.WarrantyExpiry is { } expiry)
        {
            TechHubUi.GridRow(_details, null, "Warranty status", unit.WarrantyStatus ?? "—");

            TechHubUi.GridRow(_details, null, "Covered through", TechHubUi.Date(expiry.AddDays(-1)));

            TechHubUi.GridRow(_details, null, "Expires on", TechHubUi.Date(expiry));
        }

        foreach (var entry in unit.History)
        {
            TechHubUi.GridRow(
                _history,
                null,
                entry.Event,
                TechHubUi.Date(entry.Day),
                entry.Operator,
                entry.SaleId is { } receipt ? $"TH-{receipt:D3}" : "—");
        }

        _details.ClearSelection();

        _history.ClearSelection();
    }

    private void ClearResult()
    {
        _product.Text = "Unit details";

        _details.Rows.Clear();

        _history.Rows.Clear();

        TechHubUi.SetStatus(_status, "");
    }
}
