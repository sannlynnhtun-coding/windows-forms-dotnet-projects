using SupermarketBilling.Features.Home.Overview;

namespace SupermarketBilling.Features.Business.SupermarketCheckout;

public sealed class DashboardForm : Form
{
    private readonly HomeShowOverviewService _overview;

    private readonly IServiceProvider _services;

    private readonly Label _operatorLabel = new();

    private readonly Label _salesKpi = new();

    private readonly Label _billsKpi = new();

    private readonly Label _lowStockKpi = new();

    public DashboardForm(HomeShowOverviewService overview, IServiceProvider services)
    {
        _overview = overview;

        _services = services;

        Text = "FreshMart POS — Store Dashboard";

        Width = 860;

        Height = 520;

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
            Text = "FreshMart POS — Store Overview",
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

        _billsKpi.Location = new Point(284, 84);
        _billsKpi.Size = new Size(240, 80);
        _billsKpi.BackColor = Color.White;
        _billsKpi.Padding = new Padding(12);
        _billsKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        _lowStockKpi.Location = new Point(544, 84);
        _lowStockKpi.Size = new Size(240, 80);
        _lowStockKpi.BackColor = Color.White;
        _lowStockKpi.Padding = new Padding(12);
        _lowStockKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        var posBtn = CreateNavButton("Open POS Register", new Point(24, 196), Color.FromArgb(5, 150, 105));
        posBtn.Click += (_, _) => _services.GetRequiredService<SupermarketCheckoutForm>().ShowDialog(this);

        var invBtn = CreateNavButton("Products & Inventory", new Point(284, 196), Color.FromArgb(30, 41, 59));
        invBtn.Click += (_, _) => _services.GetRequiredService<ProductListForm>().ShowDialog(this);

        var repBtn = CreateNavButton("Daily Sales & Stock Reports", new Point(544, 196), Color.FromArgb(79, 70, 229));
        repBtn.Click += (_, _) => _services.GetRequiredService<ReportsForm>().ShowDialog(this);

        Controls.AddRange(
            new Control[]
        {
            header,
            _salesKpi,
            _billsKpi,
            _lowStockKpi,
            posBtn,
            invBtn,
            repBtn
        });

        var settingsBtn = CreateNavButton("Settings", new Point(24, 260), Color.FromArgb(51, 65, 85));
        settingsBtn.Click += (_, _) => _services.GetRequiredService<SettingsForm>().ShowDialog(this);

        Controls.Add(settingsBtn);

        Activated += (_, _) => RefreshKpis();
    }

    public void SetOperator(string fullName, string role)
    {
        _operatorLabel.Text = $"{fullName} ({role})";
    }

    private void RefreshKpis()
    {
        var result = _overview.ShowOverview();

        if (result.Data is not { } summary)
        {
            MessageBox.Show(this, result.Error?.Reason ?? "The overview could not be loaded.");

            return;
        }

        _salesKpi.Text = $"Today's Revenue\n{summary.TotalRevenueMinor} minor";

        _billsKpi.Text = $"Bills Completed\n{summary.SalesCount}";

        _lowStockKpi.Text = $"Low Stock Alerts\n{summary.LowStockCount}";
    }

    private static Button CreateNavButton(string text, Point location, Color backColor)
    {
        return new Button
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
}
