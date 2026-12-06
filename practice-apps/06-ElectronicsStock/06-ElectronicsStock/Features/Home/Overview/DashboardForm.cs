using ElectronicsStock.Features.Home.Overview;

namespace ElectronicsStock.Features.Business.ElectronicsStock;

public sealed class DashboardForm : Form
{
    private readonly HomeShowOverviewService _overview;

    private readonly IServiceProvider _services;

    private readonly Label _operatorLabel = new();

    private readonly Label _salesKpi = new();

    private readonly Label _unitsKpi = new();

    private readonly Label _skusKpi = new();

    public DashboardForm(HomeShowOverviewService overview, IServiceProvider services)
    {
        _overview = overview;

        _services = services;

        Text = "TechHub Electronics — Dashboard";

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
            Text = "06 — Electronics Store Inventory Tracker",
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

        _unitsKpi.Location = new Point(284, 84);
        _unitsKpi.Size = new Size(240, 80);
        _unitsKpi.BackColor = Color.White;
        _unitsKpi.Padding = new Padding(12);
        _unitsKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        _skusKpi.Location = new Point(544, 84);
        _skusKpi.Size = new Size(240, 80);
        _skusKpi.BackColor = Color.White;
        _skusKpi.Padding = new Padding(12);
        _skusKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        var posBtn = CreateNavButton("Serial Assignment & Billing", new Point(24, 196), Color.FromArgb(5, 150, 105));
        posBtn.Click += (_, _) => _services.GetRequiredService<ElectronicsStockForm>().ShowDialog(this);

        var serialBtn = CreateNavButton("Serial Number Entry", new Point(284, 196), Color.FromArgb(79, 70, 229));
        serialBtn.Click += (_, _) => _services.GetRequiredService<SerialEntryForm>().ShowDialog(this);

        Controls.AddRange(new Control[] { header, _salesKpi, _unitsKpi, _skusKpi, posBtn, serialBtn });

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

        _unitsKpi.Text = $"Units Sold\n{summary.SalesCount}";

        _skusKpi.Text = $"Catalog SKUs\n{summary.UnitsCount}";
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
