using WarehouseControl.Features.Home.Overview;

namespace WarehouseControl.Features.Business.WarehouseControl;

public sealed class DashboardForm : Form
{
    private readonly HomeShowOverviewService _overview;

    private readonly IServiceProvider _services;

    private readonly Label _operatorLabel = new();

    private readonly Label _valueKpi = new();

    private readonly Label _movesKpi = new();

    private readonly Label _skusKpi = new();

    public DashboardForm(HomeShowOverviewService overview, IServiceProvider services)
    {
        _overview = overview;

        _services = services;

        Text = "LogiCore WMS — Dashboard";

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
            Text = "07 — Warehouse Stock Control System",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 15)
        };

        _operatorLabel.ForeColor = Color.FromArgb(110, 231, 183);
        _operatorLabel.AutoSize = true;
        _operatorLabel.Location = new Point(560, 19);

        header.Controls.AddRange(new Control[] { title, _operatorLabel });

        _valueKpi.Location = new Point(24, 84);
        _valueKpi.Size = new Size(240, 80);
        _valueKpi.BackColor = Color.White;
        _valueKpi.Padding = new Padding(12);
        _valueKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        _movesKpi.Location = new Point(284, 84);
        _movesKpi.Size = new Size(240, 80);
        _movesKpi.BackColor = Color.White;
        _movesKpi.Padding = new Padding(12);
        _movesKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        _skusKpi.Location = new Point(544, 84);
        _skusKpi.Size = new Size(240, 80);
        _skusKpi.BackColor = Color.White;
        _skusKpi.Padding = new Padding(12);
        _skusKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        var issueBtn = CreateNavButton("Stock Issue & Dispatch", new Point(24, 196), Color.FromArgb(5, 150, 105));
        issueBtn.Click += (_, _) => _services.GetRequiredService<WarehouseControlForm>().ShowDialog(this);

        var grnBtn = CreateNavButton("Inbound Goods Receipt", new Point(284, 196), Color.FromArgb(79, 70, 229));
        grnBtn.Click += (_, _) => _services.GetRequiredService<GoodsReceiptForm>().ShowDialog(this);

        Controls.AddRange(new Control[] { header, _valueKpi, _movesKpi, _skusKpi, issueBtn, grnBtn });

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

        _valueKpi.Text = $"Issued Value\n{summary.TotalValueMinor} minor";

        _movesKpi.Text = $"Movements\n{summary.MovementsCount}";

        _skusKpi.Text = $"Active SKUs\n{summary.SkusCount}";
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
