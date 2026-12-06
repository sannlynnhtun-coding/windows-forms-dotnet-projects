using CustomerRelationshipManagement.Features.Home.Overview;

namespace CustomerRelationshipManagement.Features.Enterprise.CustomerRelationshipManagement;

public sealed class DashboardForm : Form
{
    private readonly HomeShowOverviewService _overview;

    private readonly IServiceProvider _services;

    private readonly Label _operatorLabel = new();

    private readonly Label _valKpi = new();

    private readonly Label _opsKpi = new();

    private readonly Label _recKpi = new();

    public DashboardForm(HomeShowOverviewService overview, IServiceProvider services)
    {
        _overview = overview;

        _services = services;

        Text = "68 — Customer Relationship Management (CRM) Dashboard";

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
        var labelTitle = new Label
        {
            Text = "68 — Customer Relationship Management (CRM)",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 15)
        };

        _operatorLabel.ForeColor = Color.FromArgb(110, 231, 183);
        _operatorLabel.AutoSize = true;
        _operatorLabel.Location = new Point(560, 19);

        header.Controls.AddRange(new Control[] { labelTitle, _operatorLabel });

        _valKpi.Location = new Point(24, 84);
        _valKpi.Size = new Size(240, 80);
        _valKpi.BackColor = Color.White;
        _valKpi.Padding = new Padding(12);
        _valKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        _opsKpi.Location = new Point(284, 84);
        _opsKpi.Size = new Size(240, 80);
        _opsKpi.BackColor = Color.White;
        _opsKpi.Padding = new Padding(12);
        _opsKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        _recKpi.Location = new Point(544, 84);
        _recKpi.Size = new Size(240, 80);
        _recKpi.BackColor = Color.White;
        _recKpi.Padding = new Padding(12);
        _recKpi.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        var mainBtn = CreateNavButton("Open Workspace", new Point(24, 196), Color.FromArgb(5, 150, 105));
        mainBtn.Click += (_, _) => _services.GetRequiredService<CustomerRelationshipManagementForm>().ShowDialog(this);

        var repBtn = CreateNavButton("Activity & History Report", new Point(284, 196), Color.FromArgb(79, 70, 229));
        repBtn.Click += (_, _) => _services.GetRequiredService<HistoryReportForm>().ShowDialog(this);

        Controls.AddRange(new Control[] { header, _valKpi, _opsKpi, _recKpi, mainBtn, repBtn });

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

        _valKpi.Text = $"Total Value\n{summary.TotalValueMinor} minor";

        _opsKpi.Text = $"Operations\n{summary.OpsCount}";

        _recKpi.Text = $"Active Records\n{summary.RecordsCount}";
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
