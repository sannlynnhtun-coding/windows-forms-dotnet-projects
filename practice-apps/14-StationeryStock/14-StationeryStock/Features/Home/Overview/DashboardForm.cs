using StationeryStock.Features.Home.Overview;

namespace StationeryStock.Features.Business.StationeryStock;

public sealed class DashboardForm : Form
{
    private readonly HomeShowOverviewService _overview;

    private readonly IServiceProvider _services;

    private readonly Label _operatorLabel = new();

    private readonly Label _salesKpi = new();

    private readonly Label _issuesKpi = new();

    private readonly Label _lowStockKpi = new();

    public DashboardForm(HomeShowOverviewService overview, IServiceProvider services)
    {
        _overview = overview;

        _services = services;

        Text = "PaperCraft Stationery — Dashboard";

        Width = 860;

        Height = 500;

        StartPosition = FormStartPosition.CenterScreen;

        BackColor = Color.FromArgb(248, 250, 252);

        Font = new Font("Segoe UI", 9.5f);

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.FromArgb(15, 23, 42)
        };
        var title = new Label
        {
            Text = "14 — Stationery Store Inventory System",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 15)
        };

        _operatorLabel.ForeColor = Color.FromArgb(110, 231, 183);
        _operatorLabel.AutoSize = true;
        _operatorLabel.Location = new Point(560, 19);

        header.Controls.AddRange(new Control[] { title, _operatorLabel });

        _salesKpi.Location = new Point(24, 84);
        _salesKpi.Size = new Size(240, 80);
        _salesKpi.BackColor = Color.White;
        _salesKpi.Padding = new Padding(12);
        _salesKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        _issuesKpi.Location = new Point(284, 84);
        _issuesKpi.Size = new Size(240, 80);
        _issuesKpi.BackColor = Color.White;
        _issuesKpi.Padding = new Padding(12);
        _issuesKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        _lowStockKpi.Location = new Point(544, 84);
        _lowStockKpi.Size = new Size(240, 80);
        _lowStockKpi.BackColor = Color.White;
        _lowStockKpi.Padding = new Padding(12);
        _lowStockKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        var posBtn = CreateNavButton("Stock Issue & Billing", new Point(24, 196), Color.FromArgb(5, 150, 105));
        posBtn.Click += (_, _) => _services.GetRequiredService<StationeryStockForm>().ShowDialog(this);

        var alertBtn = CreateNavButton("Low-Stock Reorder Alerts", new Point(284, 196), Color.FromArgb(79, 70, 229));
        alertBtn.Click += (_, _) => _services.GetRequiredService<StockAlertForm>().ShowDialog(this);

        Controls.AddRange(new Control[] { header, _salesKpi, _issuesKpi, _lowStockKpi, posBtn, alertBtn });

        var settingsBtn = CreateNavButton("Settings", new Point(24, 260), Color.FromArgb(51, 65, 85));
        settingsBtn.Click += (_, _) => _services.GetRequiredService<SettingsForm>().ShowDialog(this);

        Controls.Add(settingsBtn);

        Activated += (_, _) => RefreshKpis();
    }

    public void SetOperator(string fullName, string role) => _operatorLabel.Text = $"{fullName} ({role})";

    private void RefreshKpis()
    {
        var result = _overview.ShowOverview();

        if (result.Data is not { } summary)
        {
            MessageBox.Show(this, result.Error?.Reason ?? "The overview could not be loaded.");

            return;
        }

        _salesKpi.Text = $"Today's Revenue\n{summary.TotalRevenueMinor} minor";

        _issuesKpi.Text = $"Stock Issues\n{summary.IssuesCount}";

        _lowStockKpi.Text = $"Low Stock Alerts\n{summary.LowStockCount}";
    }

    private static Button CreateNavButton(string text, Point location, Color backColor) => new()
    {
        Text = text,
        Location = location,
        Size = new Size(240, 48),
        FlatStyle = FlatStyle.Flat,
        FlatAppearance =
        {
            BorderSize = 0
        },
        BackColor = backColor,
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 10f, FontStyle.Bold)
    };
}
