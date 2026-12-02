using RestaurantPos.Shared.Database;

namespace RestaurantPos.Features.Business.RestaurantPos;

public sealed class DashboardForm : Form
{
    private readonly RestaurantPosDatabase _database;
    private readonly IServiceProvider _services;
    private readonly Label _operatorLabel = new();
    private readonly Label _salesKpi = new();
    private readonly Label _ordersKpi = new();
    private readonly Label _menuKpi = new();

    public DashboardForm(RestaurantPosDatabase database, IServiceProvider services)
    {
        _database = database;
        _services = services;

        Text = "Bistro POS — Dashboard";
        Width = 860;
        Height = 500;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI", 9.5f);

        var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(15, 23, 42) };
        var title = new Label
        {
            Text = "03 — Restaurant Point of Sale (POS)",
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

        _ordersKpi.Location = new Point(284, 84);
        _ordersKpi.Size = new Size(240, 80);
        _ordersKpi.BackColor = Color.White;
        _ordersKpi.Padding = new Padding(12);
        _ordersKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        _menuKpi.Location = new Point(544, 84);
        _menuKpi.Size = new Size(240, 80);
        _menuKpi.BackColor = Color.White;
        _menuKpi.Padding = new Padding(12);
        _menuKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        var posBtn = CreateNavButton("Table Order & Billing POS", new Point(24, 196), Color.FromArgb(5, 150, 105));
        posBtn.Click += (_, _) => _services.GetRequiredService<RestaurantPosForm>().ShowDialog(this);

        var menuBtn = CreateNavButton("Menu Management", new Point(284, 196), Color.FromArgb(30, 41, 59));
        menuBtn.Click += (_, _) => _services.GetRequiredService<MenuManagementForm>().ShowDialog(this);

        var kdsBtn = CreateNavButton("Kitchen Display", new Point(544, 196), Color.FromArgb(79, 70, 229));
        kdsBtn.Click += (_, _) => _services.GetRequiredService<KitchenDisplayForm>().ShowDialog(this);

        Controls.AddRange(new Control[] { header, _salesKpi, _ordersKpi, _menuKpi, posBtn, menuBtn, kdsBtn });
        var settingsBtn = CreateNavButton("Settings", new Point(24, 260), Color.FromArgb(51, 65, 85));
        settingsBtn.Click += (_, _) => _services.GetRequiredService<SettingsForm>().ShowDialog(this);
        Controls.Add(settingsBtn);

        Activated += (_, _) => RefreshKpis();
    }

    public void SetOperator(string fullName, string role) => _operatorLabel.Text = $"{fullName} ({role})";

    private void RefreshKpis()
    {
        var summary = _database.GetDailySummary();
        _salesKpi.Text = $"Today's Revenue\n{summary.TotalRevenueMinor} minor";
        _ordersKpi.Text = $"Orders Completed\n{summary.OrdersCount}";
        _menuKpi.Text = $"Menu Items\n{summary.MenuItemsCount}";
    }

    private static Button CreateNavButton(string text, Point location, Color backColor) => new()
    {
        Text = text,
        Location = location,
        Size = new Size(240, 48),
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0 },
        BackColor = backColor,
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 10f, FontStyle.Bold)
    };
}
