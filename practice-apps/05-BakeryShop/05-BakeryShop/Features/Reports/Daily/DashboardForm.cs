using BakeryShop.Features.Catalog.Products;
using BakeryShop.Features.Inventory.Stock;
using BakeryShop.Features.Owner.DayClose;
using BakeryShop.Features.Reports.Daily;

namespace BakeryShop.Features.Business.BakeryShop;

public sealed class DashboardForm : Form
{
    private readonly DailyShowDailyReportService _report;

    private readonly IServiceScopeFactory _scopes;

    private readonly Label _day = BakeryUi.Label("");

    private readonly TableLayoutPanel _totals = BakeryUi.Layout([-100], -25, -25, -25, -25);

    private readonly DataGridView _low = BakeryUi.Grid("Stock to review");

    private readonly DataGridView _activity = BakeryUi.Grid("Recent activity");

    public DashboardForm(DailyShowDailyReportService report, BakerySession session, IServiceScopeFactory scopes)
    {
        #region Show the overview with direct navigation to separate workflow screens

        _report = report;

        _scopes = scopes;

        var view = BakeryUi.Layout([62, 67, 73, -100]);

        _day.Text = $"{session.Name}  ·  {session.Role}";

        var account = BakeryUi.Layout([-100], -55, -45);
        var accountActions = BakeryUi.Flow(scroll: false);
        accountActions.FlowDirection = FlowDirection.RightToLeft;

        accountActions.Controls.AddRange(
            [
            BakeryUi.Button("Sign out", (_, _) => Close()),
            BakeryUi.Button("Settings", (_, _) => Open<SettingsForm>())
        ]);

        account.Controls.Add(_day, 0, 0);
        account.Controls.Add(accountActions, 1, 0);

        view.Controls.Add(account, 0, 0);

        var nav = BakeryUi.Flow();
        var products = BakeryUi.Button("Products", (_, _) => Open<ProductsForm>());
        var close = BakeryUi.Button("Day close", (_, _) => Open<DayCloseForm>());

        products.Visible = session.IsOwner;

        close.Visible = session.IsOwner;

        nav.Controls.AddRange(
            [
            BakeryUi.Button("Counter", (_, _) => Open<BakeryShopForm>(), true),
            BakeryUi.Button("Production", (_, _) => Open<ProductionEntryForm>()),
            BakeryUi.Button("Stock & waste", (_, _) => Open<StockForm>()),
            products,
            BakeryUi.Button("Reports", (_, _) => Open<ReportsForm>()),
            close
        ]);

        view.Controls.Add(nav, 0, 1);
        view.Controls.Add(_totals, 0, 2);

        var panels = BakeryUi.Layout([-100], -40, -60);

        panels.Controls.Add(BakeryUi.Card("Stock to review", _low), 0, 0);
        panels.Controls.Add(BakeryUi.Card("Recent activity", _activity), 1, 0);

        view.Controls.Add(panels, 0, 3);

        Load += (_, _) => RefreshReport();

        BakeryUi.Page(this, "Bakery overview", view);

        StartPosition = FormStartPosition.CenterScreen;

        #endregion
    }

    private void Open<T>() where T : Form
    {
        #region Return to refreshed totals after the workflow closes

        using var scope = _scopes.CreateScope();
        var form = scope.ServiceProvider.GetRequiredService<T>();

        form.ShowDialog(this);

        RefreshReport();

        #endregion
    }

    private void RefreshReport()
    {
        #region Display daily metrics, low stock and the latest movements

        var result = _report.ShowDailyReport();

        if (this.ShowFailure(result))
            return;

        var report = result.RequireData();

        Text = "GoldenCrust Bakery — Bakery overview · " + report.Day;

        while (_totals.Controls.Count > 0)
            _totals.Controls[0].Dispose();

        var cells = new[]
        {
            "Sales  " + report.SalesMinor.Money(), $"Receipts  {report.ReceiptCount:N0}",
            $"Baked  {report.BakedUnits:N0}", $"Waste  {report.WasteUnits:N0}"
        };

        for (var index = 0; index < cells.Length; index++)
        {
            var label = BakeryUi.Section(cells[index]);
            label.BackColor = BakeryUi.Harvest;
            label.Padding = new Padding(6, 0, 0, 0);

            _totals.Controls.Add(label, index, 0);
        }

        _low.DataSource = report.LowStock.ToList();

        if (_low.Columns["OnHand"] is { } onHand)
            onHand.HeaderText = "On hand";

        _activity.DataSource = report.Activity.Take(5).Select(row => new RecentRow(row.Kind, row.Detail)).ToList();

        if (_activity.Columns["Detail"] is { } detail)
            detail.FillWeight = 175;

        #endregion
    }

    private sealed record RecentRow(string Activity, string Detail);
}
