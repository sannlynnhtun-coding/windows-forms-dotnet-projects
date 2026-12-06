namespace ElectronicsStock.Features.Business.ElectronicsStock;

public sealed class DashboardForm : Form
{
    private readonly HomeShowOverviewService _overview;

    private readonly IServiceProvider _services;

    private readonly TechHubSession _session;

    private readonly TimeProvider _clock;

    private readonly Panel _workspace = new()
    {
        Dock = DockStyle.Fill,
        Padding = new Padding(22, 14, 22, 14)
    };

    private readonly Label _location = TechHubUi.Text("Overview", bold: true);

    private readonly Label _account = TechHubUi.Text("", color: TechHubUi.Muted);

    private readonly StoreMetrics _metrics = new();

    private readonly Label _status = TechHubUi.Status();

    private readonly DataGridView _activity = TechHubUi.Grid(
        ("Activity", 37),
        ("SKU", 18),
        ("Units", 13),
        ("Operator", 25),
        ("Receipt", 17));

    private readonly TableLayoutPanel _home;

    private readonly Dictionary<string, Button> _navigation = [];

    private readonly Dictionary<string, Form> _views = [];

    private Control? _current;

    private readonly Button _products;

    public DashboardForm(
        HomeShowOverviewService overview,
        IServiceProvider services,
        TechHubSession session,
        TimeProvider clock)
    {
        #region Build the TechHub workspace shell

        _overview = overview;

        _services = services;

        _session = session;

        _clock = clock;

        TechHubUi.SetTheme(this, "Overview", new(1230, 750));

        StartPosition = FormStartPosition.CenterScreen;

        MinimumSize = new Size(960, 660);

        var side = TechHubUi.Stack();
        side.AutoScroll = false;
        side.Dock = DockStyle.Left;
        side.Width = 192;
        side.BackColor = TechHubUi.Navy;
        side.Padding = new Padding(15, 18, 15, 14);

        var mark = TechHubUi.Text("TH", 12, true, TechHubUi.Navy);
        mark.BackColor = TechHubUi.Cyan;
        mark.Padding = new Padding(8, 6, 8, 6);

        var name = TechHubUi.Stack();

        TechHubUi.AddRow(name, TechHubUi.Text("TechHub", 15, true, Color.White));

        TechHubUi.AddRow(name, TechHubUi.Text("Electronics", color: Color.FromArgb(172, 190, 214)));

        TechHubUi.AddRow(side, TechHubUi.Columns(30, mark, name), SizeType.Absolute, 54);

        TechHubUi.AddRow(side, new Panel(), SizeType.Absolute, 25);

        AddNavigation(side, "Overview", ShowHome);

        AddNavigation(side, "Checkout", () => Open<CheckoutForm>("Checkout"));

        AddNavigation(side, "Receive stock", () => Open<ReceiveStockForm>("Receive stock"));

        AddNavigation(side, "Serial lookup", () => Open<SerialLookupForm>("Serial lookup"));

        _products = AddNavigation(side, "Products", () => Open<ProductsForm>("Products"));

        AddNavigation(side, "Reports", () => Open<ReportsForm>("Reports"));

        TechHubUi.AddRow(side, new Panel(), SizeType.Percent, 100);

        var practice = AddNavigation(side, "Practice tools", () => { });
        var menu = new ContextMenuStrip();

        menu.Items.Add("Practice records", null, (_, _) => OpenPractice<ElectronicsStockForm>());
        menu.Items.Add("Practice serial entry", null, (_, _) => OpenPractice<SerialEntryForm>());
        menu.Items.Add("Settings", null, (_, _) => OpenPractice<SettingsForm>());

        practice.ContextMenuStrip = menu;
        practice.Click += (_, _) => menu.Show(practice, new Point(0, practice.Height));

        side.Disposed += (_, _) => menu.Dispose();

        var top = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 55,
            ColumnCount = 3,
            BackColor = Color.White,
            Padding = new Padding(21, 9, 14, 6)
        };

        top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _location.Anchor = AnchorStyles.Left;

        _account.Anchor = AnchorStyles.Right;

        var signOut = TechHubUi.Button("Sign out");
        signOut.Click += (_, _) =>
        {
            SignOutRequested = true;

            Close();
        };

        top.Controls.Add(_location, 0, 0);
        top.Controls.Add(_account, 1, 0);
        top.Controls.Add(signOut, 2, 0);

        _home = TechHubUi.Page("Store overview", "See today’s sales and check stock before opening an order.");

        TechHubUi.AddRow(_home, _metrics, SizeType.Absolute, 96);

        var recent = TechHubUi.Stack(card: true);

        TechHubUi.AddRow(recent, TechHubUi.Text("Recent activity", 16, true));

        TechHubUi.AddRow(recent, _activity, SizeType.Percent, 100);

        TechHubUi.AddRow(recent, _status);

        TechHubUi.AddRow(_home, TechHubUi.Card(recent), SizeType.Percent, 100);

        _workspace.Controls.Add(_home);

        Controls.Add(_workspace);
        Controls.Add(top);
        Controls.Add(side);

        Shown += (_, _) => ShowHome();

        #endregion
    }

    public bool SignOutRequested
    {
        get;
        private set;
    }

    public void SetOperator(string fullName, string role)
    {
        _session.SignIn(fullName, role);

        _products.Visible = _session.IsManager;

        _account.Text = $"{TechHubUi.Date(StoreDay.From(_clock.GetUtcNow()))}    ·    {fullName}    ·    {role}";
    }

    private Button AddNavigation(TableLayoutPanel side, string caption, Action open)
    {
        var button = TechHubUi.Button(caption);
        button.Dock = DockStyle.Fill;
        button.Margin = new Padding(0, 0, 0, 6);
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.BackColor = TechHubUi.Navy;
        button.ForeColor = Color.White;

        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 52, 84);

        button.Click += (_, _) => open();

        _navigation.Add(caption, button);

        TechHubUi.AddRow(side, button);

        return button;
    }

    private void Open<T>(string name) where T : Form
    {
        if (name == "Products" && !_session.IsManager)
            return;

        if (!_views.TryGetValue(name, out var view))
        {
            view = _services.GetRequiredService<T>();
            view.TopLevel = false;
            view.FormBorderStyle = FormBorderStyle.None;
            view.Dock = DockStyle.Fill;

            _workspace.Controls.Add(view);

            _views.Add(name, view);
        }

        ShowPage(name, view);
    }

    private void OpenPractice<T>() where T : Form
    {
        using var form = _services.GetRequiredService<T>();

        form.ShowDialog(this);
    }

    private void ShowPage(string name, Control next)
    {
        if (_current != next)
            _current?.Hide();

        _current = next;

        _current.Show();

        _current.BringToFront();

        _location.Text = $"Workspace  /  {name}";

        Text = $"TechHub Electronics — {name}";

        foreach (var (caption, button) in _navigation)
        {
            button.ForeColor = caption == name ? TechHubUi.Cyan : Color.White;
            button.BackColor = caption == name ? Color.FromArgb(34, 52, 84) : TechHubUi.Navy;
        }
    }

    private void ShowHome()
    {
        ShowPage("Overview", _home);

        _activity.Rows.Clear();

        var result = _overview.ShowOverview();

        _metrics.Set(result.Data?.Snapshot);

        if (result.Data?.Snapshot is not { } data)
        {
            TechHubUi.SetStatus(_status, result.Error!.Reason, true);

            return;
        }

        foreach (var row in data.Activity)
        {
            TechHubUi.GridRow(
                _activity,
                null,
                row.Event,
                row.Sku,
                Math.Abs(row.Quantity),
                row.Operator,
                row.SaleId is { } id ? $"TH-{id:D3}" : "—");
        }

        TechHubUi.SetStatus(_status, data.Activity.Count == 0 ? "No activity for this business date." : "");

        _activity.ClearSelection();
    }
}
