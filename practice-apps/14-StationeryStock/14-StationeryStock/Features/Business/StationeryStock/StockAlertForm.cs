using StationeryStock.Shared.Database;

namespace StationeryStock.Features.Business.StationeryStock;

public sealed class StockAlertForm : Form
{
    private readonly StationeryStockShowStationeryStockService _showService;
    private readonly DataGridView _grid = new();
    private readonly Label _summaryLabel = new();

    public StockAlertForm(StationeryStockShowStationeryStockService showService)
    {
        _showService = showService;

        Text = "PaperCraft Stationery — Low-Stock Reorder Alerts";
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
        Load += (_, _) => LoadAlerts();
    }

    private void LoadAlerts()
    {
        var result = _showService.ShowStationeryStock(new ShowStationeryStockRequest());
        if (result.IsSuccess && result.Data is not null)
        {
            var low = result.Data.Items.Where(i => i.Quantity <= 5).ToList();
            _summaryLabel.Text = $"Low-Stock Items (Quantity <= 5): {low.Count}";
            _grid.DataSource = low;
        }
    }
}
