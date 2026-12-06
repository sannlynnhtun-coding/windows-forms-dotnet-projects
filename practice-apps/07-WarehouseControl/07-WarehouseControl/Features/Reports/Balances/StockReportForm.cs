namespace WarehouseControl.Features.Reports.Balances;

public sealed class StockReportForm : Form
{
    private readonly BalancesShowBalancesService _service;

    private readonly TextBox _search = new()
    {
        PlaceholderText = "Search product or SKU"
    };

    private readonly ComboBox _location = DocklineUi.Choices();

    private readonly Label _summary = DocklineUi.Text("", color: DocklineUi.Muted);

    private readonly DataGridView _grid = DocklineUi.Grid(
        "Inventory balances",
        ("Location", 33),
        ("Product", 40),
        ("On hand", 13),
        ("Stock status", 14));

    private bool _loading;

    public StockReportForm(BalancesShowBalancesService service)
    {
        #region Build balance filters and the warehouse report

        _service = service;

        DocklineUi.Theme(this, "Stock by location", new(990, 650));

        var page = DocklineUi.Page("Stock by location", "Find current on-hand quantities for each SKU and bin.");
        var report = DocklineUi.Stack(card: true);

        DocklineUi.AddRow(report, DocklineUi.Text("Inventory balances", 22, true));

        DocklineUi.AddRow(report, _summary);

        DocklineUi.AddRow(
            report,
            DocklineUi.Columns(
            57,
            DocklineUi.Field("Find product", _search),
            DocklineUi.Field(
            "Location",
            _location)),
            SizeType.Absolute,
            69);

        DocklineUi.RightAlign(_grid, 2);

        DocklineUi.AddRow(report, _grid, SizeType.Percent, 100);

        DocklineUi.AddRow(page, DocklineUi.Card(report), SizeType.Percent, 100);

        Controls.Add(page);

        _search.TextChanged += (_, _) => Reload();

        _location.SelectedIndexChanged += (_, _) => Reload();

        VisibleChanged += (_, _) =>
        {
            if (Visible)
                Reload(refreshLocations: true);
        };

        #endregion
    }

    private void Reload(bool refreshLocations = false)
    {
        if (_loading)
            return;

        _grid.Rows.Clear();

        var filter = _location.SelectedItem as BinFilter;

        try
        {
            var result = _service.ShowBalances(new(_search.Text, filter?.Code ?? ""));

            if (result.Data is not { } report)
            {
                DocklineUi.Status(_summary, result.Error!.Reason, true);

                return;
            }

            if (refreshLocations)
                SetLocationOptions(report.Locations, filter);

            foreach (var row in report.Balances)
            {
                DocklineUi.Row(
                    _grid,
                    null,
                    $"{row.Bin} · {row.Location}",
                    $"{row.Product} · {row.Sku}",
                    DocklineUi.Number(row.Quantity),
                    row.IsLow ? "Low stock" : "In stock");
            }

            _grid.ClearSelection();

            var units = report.Total == 1 ? "unit" : "units";
            var count = report.Balances.Count == 1 ? "balance" : "balances";

            DocklineUi.Status(
                _summary,
                $"{DocklineUi.Number(report.Total)} {units} across {report.Balances.Count} {count}");
        }
        catch (SqliteException error)
        {
            DocklineUi.StorageError(_summary, "ShowBalances", error);
        }
    }

    private void SetLocationOptions(IReadOnlyList<WarehouseLocation> bins, BinFilter? selected)
    {
        _loading = true;

        try
        {
            BinFilter[] options = [new("", "All locations"), .. bins.Select(bin => new BinFilter(bin.Code, bin.Display))];

            _location.Items.Clear();

            _location.Items.AddRange(options);

            _location.SelectedItem = options.FirstOrDefault(option => option.Code == selected?.Code) ?? options[0];
        }
        finally
        {
            _loading = false;
        }
    }

    private sealed record BinFilter(string Code, string Name)
    {
        public override string ToString() => Name;
    }
}
