using RestaurantPos.Shared.Database;

namespace RestaurantPos.Features.Business.RestaurantPos;

public sealed class KitchenDisplayForm : Form
{
    private readonly RestaurantPosDatabase _database;
    private readonly DataGridView _grid = new();
    private readonly Label _summaryLabel = new();

    public KitchenDisplayForm(RestaurantPosDatabase database)
    {
        _database = database;

        Text = "Bistro POS — Kitchen Display";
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
        Load += (_, _) => LoadTickets();
    }

    private void LoadTickets()
    {
        var summary = _database.GetDailySummary();
        _summaryLabel.Text = $"Orders: {summary.OrdersCount}   |   Revenue: {summary.TotalRevenueMinor} minor   |   Menu Items: {summary.MenuItemsCount}";
        _grid.DataSource = _database.GetRecentLogs()
            .Select(l => new { l.LogId, l.RecordId, l.Units, l.TotalMinor, l.CreatedAtUtc })
            .ToList();
    }
}
