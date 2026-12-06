namespace BakeryShop.Features.Reports.Daily;

public sealed class ReportsForm : Form
{
    private readonly DailyShowDailyReportService _show;

    private readonly Label _summary = BakeryUi.Section("");

    private readonly DataGridView _ledger = BakeryUi.Grid("Activity ledger");

    public ReportsForm(DailyShowDailyReportService show)
    {
        #region Display the report separately from operational screens

        _show = show;

        var view = BakeryUi.Layout([55, -100, 66]);

        _summary.BackColor = BakeryUi.Harvest;
        _summary.Padding = new Padding(10, 0, 0, 0);

        view.Controls.Add(_summary, 0, 0);
        view.Controls.Add(BakeryUi.Card("Activity ledger", _ledger), 0, 1);

        var actions = BakeryUi.Flow(scroll: false);

        actions.Controls.Add(BakeryUi.Button("Refresh report", (_, _) => RefreshReport()));

        view.Controls.Add(actions, 0, 2);

        Load += (_, _) => RefreshReport();

        BakeryUi.Page(this, "Daily reports", view);

        #endregion
    }

    private void RefreshReport()
    {
        #region Display the Rangoon day's complete ledger

        var result = _show.ShowDailyReport();

        if (this.ShowFailure(result))
            return;

        var report = result.RequireData();

        _summary.Text = $"{report.Day}  ·  Sales {report.SalesMinor.Money()}  ·  Receipts {report.ReceiptCount:N0}"
            + $"  ·  Baked {report.BakedUnits:N0}  ·  Waste {report.WasteUnits:N0}";

        _ledger.DataSource = report
            .Activity
            .Select(
            entry => new ReportRow(
            entry.Kind,
            entry.Detail,
            entry.Operator,
            DateTimeOffset
                .Parse(entry.RecordedUtc, CultureInfo.InvariantCulture)
                .ToOffset(TimeSpan.FromMinutes(390))
                .ToString(
                "HH:mm:ss")))
            .ToList();

        if (_ledger.Columns["Detail"] is { } detail)
            detail.FillWeight = 250;

        if (_ledger.Columns["LocalTime"] is { } time)
            time.HeaderText = "Local time";

        #endregion
    }

    private sealed record ReportRow(string Movement, string Detail, string Operator, string LocalTime);
}
