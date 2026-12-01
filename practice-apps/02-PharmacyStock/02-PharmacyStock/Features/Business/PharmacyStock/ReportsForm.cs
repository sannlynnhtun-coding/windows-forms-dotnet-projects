using PharmacyStock.Shared.Database;

namespace PharmacyStock.Features.Business.PharmacyStock;

public sealed class ReportsForm : Form
{
    private readonly PharmacyStockDatabase _database;
    private readonly DataGridView _grid = new();
    private readonly Label _summaryLabel = new();

    public ReportsForm(PharmacyStockDatabase database)
    {
        _database = database;

        Text = "MediCare Pharmacy — Sales & Expiry Reports";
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

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.RowHeadersVisible = false;

        Controls.Add(_grid);
        Controls.Add(_summaryLabel);
        Load += (_, _) => LoadReport();
    }

    private void LoadReport()
    {
        var summary = _database.GetDailySummary();
        _summaryLabel.Text = $"Dispensed: {summary.SalesCount}   |   Revenue: {summary.TotalRevenueMinor} minor   |   Low Stock: {summary.LowStockCount}";
        _grid.DataSource = _database.GetRecentLogs()
            .Select(l => new { l.LogId, l.RecordId, l.Units, l.TotalMinor, l.CreatedAtUtc })
            .ToList();
    }
}
