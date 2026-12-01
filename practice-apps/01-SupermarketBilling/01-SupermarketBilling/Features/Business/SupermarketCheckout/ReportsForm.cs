using SupermarketBilling.Shared.Database;

namespace SupermarketBilling.Features.Business.SupermarketCheckout;

public sealed class ReportsForm : Form
{
    private readonly SupermarketDatabase _database;
    private readonly DataGridView _salesGrid = new();
    private readonly Label _summaryLabel = new();

    public ReportsForm(SupermarketDatabase database)
    {
        _database = database;

        Text = "FreshMart POS — Daily Sales & Stock Reports";
        Width = 820;
        Height = 480;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI", 9.5f);

        _summaryLabel.Dock = DockStyle.Top;
        _summaryLabel.Height = 48;
        _summaryLabel.Padding = new Padding(16, 12, 16, 12);
        _summaryLabel.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        _summaryLabel.BackColor = Color.White;

        _salesGrid.Dock = DockStyle.Fill;
        _salesGrid.ReadOnly = true;
        _salesGrid.AllowUserToAddRows = false;
        _salesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _salesGrid.BackgroundColor = Color.White;
        _salesGrid.RowHeadersVisible = false;

        Controls.Add(_salesGrid);
        Controls.Add(_summaryLabel);

        Load += (_, _) => LoadReport();
    }

    private void LoadReport()
    {
        var summary = _database.GetDailySummary();
        _summaryLabel.Text = $"Bills: {summary.SalesCount}   |   Gross Revenue: {summary.TotalRevenueMinor} minor   |   Low Stock Items: {summary.LowStockCount}";
        _salesGrid.DataSource = _database.GetRecentLogs()
            .Select(l => new { l.LogId, l.TotalMinor, l.CreatedAtUtc })
            .ToList();
    }
}
