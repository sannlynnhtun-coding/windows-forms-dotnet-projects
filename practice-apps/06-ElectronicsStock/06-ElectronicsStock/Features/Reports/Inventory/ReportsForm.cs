namespace ElectronicsStock.Features.Reports.Inventory;

public sealed class ReportsForm : Form
{
    private readonly InventoryShowReportService _show;

    private readonly DateTimePicker _date = new()
    {
        Format = DateTimePickerFormat.Short
    };

    private readonly StoreMetrics _metrics = new();

    private readonly Label _status = TechHubUi.Status();

    private readonly DataGridView _stock = TechHubUi.Grid(
        ("Product", 48),
        ("SKU", 24),
        ("Available", 16),
        ("Status", 16));

    private readonly DataGridView _receipts = TechHubUi.Grid(("Receipt", 20), ("Operator", 46), ("Total", 24));

    public ReportsForm(InventoryShowReportService show, TimeProvider clock)
    {
        #region Build date-specific reports and the current stock balance

        _show = show;

        TechHubUi.SetTheme(this, "Reports", new(1040, 660));

        var page = TechHubUi.Page("Reports", "Review current inventory and cash receipts by business date.");

        _date.Value = StoreDay.From(clock.GetUtcNow()).ToDateTime(TimeOnly.MinValue);
        _date.AccessibleName = "Business date";

        TechHubUi.AddRow(page, TechHubUi.Actions(TechHubUi.Text("Business date", bold: true), _date));

        TechHubUi.AddRow(page, _metrics, SizeType.Absolute, 90);

        var stockPanel = TechHubUi.Stack(card: true);
        var receiptPanel = TechHubUi.Stack(card: true);

        TechHubUi.AddRow(stockPanel, TechHubUi.Text("Inventory on hand", 16, true));

        TechHubUi.AddRow(stockPanel, _stock, SizeType.Percent, 100);

        TechHubUi.AddRow(receiptPanel, TechHubUi.Text("Cash receipts", 16, true));

        TechHubUi.AddRow(receiptPanel, _receipts, SizeType.Percent, 100);

        TechHubUi.AddRow(
            page,
            TechHubUi.Columns(57, TechHubUi.Card(stockPanel), TechHubUi.Card(receiptPanel)),
            SizeType.Percent,
            100);

        TechHubUi.AddRow(page, _status);

        Controls.Add(page);

        _date.ValueChanged += (_, _) => Reload();

        VisibleChanged += (_, _) =>
        {
            if (Visible)
                Reload();
        };

        #endregion
    }

    private void Reload()
    {
        _stock.Rows.Clear();

        _receipts.Rows.Clear();

        var result = _show.ShowReport(new(DateOnly.FromDateTime(_date.Value)));

        _metrics.Set(result.Data?.Report);

        if (result.Data?.Report is not { } report)
        {
            TechHubUi.SetStatus(_status, result.Error!.Reason, true);

            return;
        }

        foreach (var product in report.Stock)
            TechHubUi.GridRow(
                _stock,
                null,
                product.Name,
                product.Sku,
                product.Available,
                product.Active == 1 ? "Active" : "Inactive");

        foreach (var receipt in report.Receipts)
            TechHubUi.GridRow(
                _receipts,
                null,
                $"TH-{receipt.Id:D3}",
                receipt.Operator,
                TechHubUi.Money(
                receipt.TotalMinor));

        TechHubUi.SetStatus(_status, report.Receipts.Count == 0 ? "No cash receipts for this business date." : "");

        _stock.ClearSelection();

        _receipts.ClearSelection();
    }
}
