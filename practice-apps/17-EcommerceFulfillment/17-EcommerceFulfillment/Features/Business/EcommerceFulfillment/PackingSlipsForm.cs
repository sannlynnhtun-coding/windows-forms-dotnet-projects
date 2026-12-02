using EcommerceFulfillment.Shared.Database;

namespace EcommerceFulfillment.Features.Business.EcommerceFulfillment;

public sealed class PackingSlipsForm : Form
{
    private readonly EcommerceFulfillmentDatabase _database;
    private readonly DataGridView _grid = new();
    private readonly Label _summaryLabel = new();

    public PackingSlipsForm(EcommerceFulfillmentDatabase database)
    {
        _database = database;

        Text = "ShipFlow Fulfillment — Packing Slips & Shipped";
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
        Load += (_, _) => LoadHistory();
    }

    private void LoadHistory()
    {
        var summary = _database.GetDailySummary();
        _summaryLabel.Text = $"Operations: {summary.OpsCount}   |   Total Value: {summary.TotalValueMinor} minor   |   Records: {summary.ItemsCount}";
        _grid.DataSource = _database.GetRecentLogs()
            .Select(l => new { l.LogId, l.RecordId, l.Units, l.TotalMinor, l.CreatedAtUtc })
            .ToList();
    }
}
