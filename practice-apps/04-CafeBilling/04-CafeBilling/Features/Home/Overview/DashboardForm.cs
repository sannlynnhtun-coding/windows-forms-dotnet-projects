using CafeBilling.Features.Catalog.Products;
using CafeBilling.Features.Home.Overview;

namespace CafeBilling.Features.Business.CafeBilling;

public sealed class DashboardForm : Form
{
    private readonly HomeShowOverviewService _overview;

    private readonly Label _summary = new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
        BackColor = CafeLook.Apricot,
        Padding = new Padding(
        12)
    };

    private readonly Label _popular = new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft
    };

    private readonly DataGridView _receipts = CafeLook.Grid();

    public DashboardForm(HomeShowOverviewService overview, CafeSession session, IServiceProvider services)
    {
        #region Show settled sales and navigate to dedicated screens

        _overview = overview;

        var panel = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 5
        };

        panel.RowStyles.Add(new(SizeType.Absolute, 33));
        panel.RowStyles.Add(new(SizeType.Absolute, 58));
        panel.RowStyles.Add(new(SizeType.Absolute, 76));
        panel.RowStyles.Add(new(SizeType.Absolute, 42));
        panel.RowStyles.Add(new(SizeType.Percent, 100));

        var navigation = CafeLook.Flow();
        var products = CafeLook.Button("Products", (_, _) => Open<ProductsForm>(services));
        var dayClose = CafeLook.Button("Day close", (_, _) => Open<DayCloseForm>(services));

        products.Enabled = session.IsOwner;

        dayClose.Enabled = session.IsOwner;

        navigation.Controls.AddRange(
            [
            CafeLook.Button("Start sale", (_, _) => Open<CafeBillingForm>(services), true),
            products,
            dayClose,
            CafeLook.Button("Settings", (_, _) => Open<SettingsForm>(services)),
            CafeLook.Button("Refresh sales", (_, _) => RefreshSales()),
            CafeLook.Button("Sign out", (_, _) => Close())
        ]);

        panel.Controls.Add(
            new Label
            {
                Text = session.Name + " · " + session.Role,
                Dock = DockStyle.Fill
            },
            0,
            0);
        panel.Controls.Add(navigation, 0, 1);

        _summary.Font = new Font("Segoe UI", 13, FontStyle.Bold);

        panel.Controls.Add(_summary, 0, 2);
        panel.Controls.Add(_popular, 0, 3);

        _receipts.AccessibleName = "Today's receipts";

        panel.Controls.Add(_receipts, 0, 4);

        Load += (_, _) => RefreshSales();

        CafeLook.Apply(this, "RoastHouse Café dashboard", panel);

        StartPosition = FormStartPosition.CenterScreen;

        #endregion
    }

    private void Open<T>(IServiceProvider services) where T : Form
    {
        #region Return to refreshed sales after closing a feature

        using var form = services.GetRequiredService<T>();

        form.ShowDialog(this);

        RefreshSales();

        #endregion
    }

    private void RefreshSales()
    {
        #region Display the current business day's sales and products

        var result = _overview.ShowOverview();

        if (this.ShowCafeFailure(result))
            return;

        var daily = result.RequireData();

        _summary.Text = $"{daily.Day}     ·     Today's sales {daily.TotalMinor.CafeMoney()}     ·     Receipts {daily.Receipts.Count}";

        _popular.Text = daily.Popular.Count == 0
            ? "Top products will appear after the first sale."
            : "Top products   " + string.Join("  ·  ", daily.Popular.Select(item => $"{item.Product} ({item.Units})"));

        _receipts.DataSource = daily
            .Receipts
            .Select(
            receipt => new ReceiptRow(
            "C-" + receipt.Id,
            receipt.TotalMinor.CafeMoney(),
            receipt.TenderedMinor.CafeMoney(),
            (receipt.TenderedMinor - receipt.TotalMinor).CafeMoney()))
            .ToList();

        if (_receipts.Columns["Receipt"] is { } receiptColumn)
            receiptColumn.FillWeight = 230;

        #endregion
    }

    private sealed record ReceiptRow(string Receipt, string Total, string Cash, string Change);
}
