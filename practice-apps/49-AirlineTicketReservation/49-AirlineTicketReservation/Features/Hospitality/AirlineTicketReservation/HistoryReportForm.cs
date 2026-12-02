using AirlineTicketReservation.Shared.Database;

namespace AirlineTicketReservation.Features.Hospitality.AirlineTicketReservation;

public sealed class HistoryReportForm : Form
{
    private readonly AirlineTicketReservationDatabase _database;
    private readonly DataGridView _grid = new();
    private readonly Label _summaryLabel = new();

    public HistoryReportForm(AirlineTicketReservationDatabase database)
    {
        _database = database;

        Text = "49 — Airline Ticket Reservation Desktop App History Report";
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
        _summaryLabel.Text = $"Operations: {summary.OpsCount}   |   Total Value: {summary.TotalValueMinor} minor   |   Records: {summary.RecordsCount}";
        _grid.DataSource = _database.GetRecentLogs()
            .Select(l => new { l.LogId, l.RecordId, l.Units, l.TotalMinor, l.CreatedAtUtc })
            .ToList();
    }
}
