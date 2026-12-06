using MobileImei.Features.Home.Overview;

namespace MobileImei.Features.Business.MobileImei;

public sealed class DashboardForm : Form
{
    private readonly HomeShowOverviewService _overview;

    private readonly IServiceProvider _services;

    private readonly Label _operatorLabel = new();

    private readonly Label _salesKpi = new();

    private readonly Label _imeiSoldKpi = new();

    private readonly Label _phonesKpi = new();

    public DashboardForm(HomeShowOverviewService overview, IServiceProvider services)
    {
        _overview = overview;

        _services = services;

        Text = "CellVault IMEI POS — Dashboard";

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
            Text = "11 — Mobile Shop Inventory & IMEI Tracker",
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

        _imeiSoldKpi.Location = new Point(284, 84);
        _imeiSoldKpi.Size = new Size(240, 80);
        _imeiSoldKpi.BackColor = Color.White;
        _imeiSoldKpi.Padding = new Padding(12);
        _imeiSoldKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        _phonesKpi.Location = new Point(544, 84);
        _phonesKpi.Size = new Size(240, 80);
        _phonesKpi.BackColor = Color.White;
        _phonesKpi.Padding = new Padding(12);
        _phonesKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        var posBtn = CreateNavButton("IMEI Sale & Lookup", new Point(24, 196), Color.FromArgb(5, 150, 105));
        posBtn.Click += (_, _) => _services.GetRequiredService<MobileImeiForm>().ShowDialog(this);

        var imeiBtn = CreateNavButton("IMEI Stock-In Entry", new Point(284, 196), Color.FromArgb(79, 70, 229));
        imeiBtn.Click += (_, _) => _services.GetRequiredService<ImeiEntryForm>().ShowDialog(this);

        Controls.AddRange(new Control[] { header, _salesKpi, _imeiSoldKpi, _phonesKpi, posBtn, imeiBtn });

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

        _imeiSoldKpi.Text = $"IMEIs Sold\n{summary.SalesCount}";

        _phonesKpi.Text = $"Phone Models\n{summary.PhonesCount}";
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
