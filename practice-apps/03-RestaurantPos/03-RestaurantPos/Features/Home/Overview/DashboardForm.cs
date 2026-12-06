using RestaurantPos.Features.Home.Overview;
using RestaurantPos.Features.Reports.Sales;

namespace RestaurantPos.Features.Business.RestaurantPos;

public sealed class DashboardForm : Form
{
    private readonly IServiceProvider _services;

    private readonly HomeShowOverviewService _overview;

    private readonly TimeProvider _clock;

    private readonly Label _operator = new()
    {
        Dock = DockStyle.Top,
        Height = 45
    };

    private readonly Label _summary = new()
    {
        Dock = DockStyle.Top,
        Height = 100,
        Font = new Font("Segoe UI", 18f, FontStyle.Bold)
    };

    public DashboardForm(
        IServiceProvider services,
        HomeShowOverviewService overview,
        TimeProvider clock,
        PosSession session)
    {
        _services = services;

        _overview = overview;

        _clock = clock;

        this.ApplyBistroTheme("Service desk");

        var navigation = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(10)
        };

        navigation.Controls.Add("Tables & orders".BistroButton((_, _) => Open<TableLayoutForm>(), true));
        navigation.Controls.Add("Kitchen queue".BistroButton((_, _) => Open<KitchenDisplayForm>()));

        var menu = "Menu management".BistroButton((_, _) => Open<MenuManagementForm>());
        menu.Enabled = session.IsManager;

        navigation.Controls.Add(menu);
        navigation.Controls.Add("Daily report".BistroButton((_, _) => Open<ReportsForm>()));
        navigation.Controls.Add("Settings".BistroButton((_, _) => Open<SettingsForm>()));

        Controls.Add(navigation);
        Controls.Add(_summary);
        Controls.Add(_operator);

        navigation.BringToFront();

        Activated += (_, _) => RefreshSales();
    }

    public void SetOperator(string fullName, string role) => _operator.Text = fullName + " · " + role + " · Local practice session";

    private void RefreshSales()
    {
        var day = DateOnly.FromDateTime(_clock.GetUtcNow().ToOffset(TimeSpan.FromMinutes(390)).Date);
        var result = _overview.ShowOverview(day);

        if (this.ShowFailure(result) || result.Data is not { } data)
            return;

        _summary.Text = $"Today's settled sales   {data.TotalMinor.Money()}\n{data.ReceiptCount} paid order(s) · Asia/Rangoon";
    }

    private void Open<T>() where T : Form
    {
        using var form = _services.GetRequiredService<T>();

        form.ShowDialog(this);

        RefreshSales();
    }
}
