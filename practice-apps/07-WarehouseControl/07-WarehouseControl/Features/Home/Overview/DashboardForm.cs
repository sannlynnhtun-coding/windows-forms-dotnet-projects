namespace WarehouseControl.Features.Business.WarehouseControl;

public sealed class DashboardForm : Form
{
    private readonly HomeShowOverviewService _overview;

    private readonly IServiceProvider _services;

    private readonly WarehouseSession _session;

    private readonly TimeProvider _clock;

    private readonly Panel _workspace = new()
    {
        Dock = DockStyle.Fill,
        Padding = new Padding(21, 15, 21, 15)
    };

    private readonly Label _location = DocklineUi.Text("Overview", bold: true);

    private readonly Label _operator = DocklineUi.Text("", color: DocklineUi.Muted);

    private readonly Label _status = DocklineUi.Text("");

    private readonly Label _recentStatus = DocklineUi.Text("", color: DocklineUi.Muted);

    private readonly Label[] _metrics = new Label[4];

    private readonly DataGridView _balances = DocklineUi.Grid(
        "Stock by location",
        ("Location", 41),
        ("Product", 43),
        ("On hand", 16));

    private readonly DataGridView _activity = DocklineUi.Grid(
        "Recent movements",
        ("Movement", 35),
        ("Product", 38),
        ("Quantity", 27));

    private readonly DataGridView _lowStock = DocklineUi.Grid(
        "Low stock",
        ("Product", 55),
        ("On hand", 23),
        ("Threshold", 22));

    private readonly Dictionary<string, Button> _navigation = [];

    private readonly Dictionary<string, Form> _views = [];

    private readonly Control _home;

    private Control? _current;

    public DashboardForm(
        HomeShowOverviewService overview,
        IServiceProvider services,
        WarehouseSession session,
        TimeProvider clock)
    {
        #region Create the sidebar, workspace header and overview

        _overview = overview;

        _services = services;

        _session = session;

        _clock = clock;

        DocklineUi.Theme(this, "Overview", new(1220, 750));

        MinimumSize = new Size(970, 660);

        StartPosition = FormStartPosition.CenterScreen;

        var side = BuildNavigation();
        var top = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 54,
            ColumnCount = 3,
            BackColor = DocklineUi.Paper,
            Padding = new Padding(21, 8, 13, 6)
        };

        top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _location.Anchor = AnchorStyles.Left;

        _operator.Anchor = AnchorStyles.Right;

        var signOut = DocklineUi.Button("Sign out");
        signOut.Click += (_, _) =>
        {
            SignOutRequested = true;

            Close();
        };

        top.Controls.Add(_location, 0, 0);
        top.Controls.Add(_operator, 1, 0);
        top.Controls.Add(signOut, 2, 0);

        _home = BuildOverview();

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

        _operator.Text = $"{DocklineUi.Date(WarehouseRules.BusinessDate(_clock.GetUtcNow()))}   ·   {fullName}   ·   {role}";

        foreach (var name in new[] { "Cycle count", "Products", "Locations" })
            _navigation[name].Visible = _session.IsManager;
    }

    private TableLayoutPanel BuildNavigation()
    {
        #region Add role-aware warehouse navigation and keep the practice tools accessible

        var side = DocklineUi.Stack();
        side.AutoScroll = false;
        side.Dock = DockStyle.Left;
        side.Width = 193;
        side.Padding = new Padding(13, 20, 13, 13);
        side.BackColor = DocklineUi.Pine;

        var symbol = DocklineUi.Text("▤", 20, true);
        symbol.BackColor = DocklineUi.Amber;
        symbol.Padding = new Padding(8, 4, 8, 4);

        var brand = DocklineUi.Stack();

        DocklineUi.AddRow(brand, DocklineUi.Text("DOCKLINE", 19, true, DocklineUi.Paper));

        DocklineUi.AddRow(brand, DocklineUi.Text("Warehouse control", 11, color: Color.FromArgb(190, 203, 192)));

        DocklineUi.AddRow(side, DocklineUi.Columns(29, symbol, brand), SizeType.Absolute, 60);

        AddNavigation(side, "Overview", ShowHome);

        AddNavigationHeading(side, "MOVEMENTS");

        AddNavigation(side, "Receive goods", () => Open<ReceiveGoodsForm>("Receive goods"));

        AddNavigation(side, "Transfer stock", () => Open<TransferStockForm>("Transfer stock"));

        AddNavigation(side, "Issue stock", () => Open<IssueStockForm>("Issue stock"));

        AddNavigation(side, "Cycle count", () => Open<CycleCountForm>("Cycle count", managerOnly: true));

        AddNavigationHeading(side, "INVENTORY");

        AddNavigation(side, "Stock by location", () => Open<StockReportForm>("Stock by location"));

        AddNavigation(side, "Movement history", () => Open<MovementHistoryForm>("Movement history"));

        AddNavigation(side, "Products", () => Open<ProductsForm>("Products", managerOnly: true));

        AddNavigation(side, "Locations", () => Open<LocationsForm>("Locations", managerOnly: true));

        DocklineUi.AddRow(side, new Panel(), SizeType.Percent, 100);

        var tools = new ContextMenuStrip();

        tools.Items.Add("Practice dispatch", null, (_, _) => OpenPractice<WarehouseControlForm>());
        tools.Items.Add("Practice goods receipt", null, (_, _) => OpenPractice<GoodsReceiptForm>());
        tools.Items.Add("Settings", null, (_, _) => OpenPractice<SettingsForm>());

        var practice = AddNavigation(side, "Practice tools", () => { });
        practice.ContextMenuStrip = tools;
        practice.Click += (_, _) => tools.Show(practice, new Point(0, practice.Height));

        side.Disposed += (_, _) => tools.Dispose();

        DocklineUi.AddRow(side, DocklineUi.Text("Main warehouse", 12, true, Color.FromArgb(190, 203, 192)));

        return side;

        #endregion
    }

    private static void AddNavigationHeading(TableLayoutPanel side, string text)
    {
        var title = DocklineUi.Text(text, 10, true, Color.FromArgb(190, 203, 192));
        title.Margin = new Padding(6, 7, 0, 2);

        DocklineUi.AddRow(side, title);
    }

    private Button AddNavigation(TableLayoutPanel side, string title, Action open)
    {
        var item = DocklineUi.Button(title);
        item.Dock = DockStyle.Fill;
        item.TextAlign = ContentAlignment.MiddleLeft;
        item.Margin = new Padding(0, 0, 0, 2);
        item.BackColor = DocklineUi.Pine;
        item.ForeColor = DocklineUi.Paper;

        item.FlatAppearance.BorderSize = 0;
        item.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 68, 58);

        item.Click += (_, _) => open();

        _navigation.Add(title, item);

        DocklineUi.AddRow(side, item, SizeType.Absolute, 36);

        return item;
    }

    private Control BuildOverview()
    {
        #region Translate the approved overview panels to native controls

        var overview = DocklineUi.Stack();
        var receive = DocklineUi.Button("Receive goods", primary: true);
        receive.AccessibleName = "Start goods receipt";
        receive.Click += (_, _) => Open<ReceiveGoodsForm>("Receive goods");

        var transfer = DocklineUi.Button("Transfer stock");
        transfer.AccessibleName = "Start stock transfer";
        transfer.Click += (_, _) => Open<TransferStockForm>("Transfer stock");

        DocklineUi.AddRow(
            overview,
            new DocklineBanner(
            "Warehouse overview",
            "See what’s on hand and where to move it next.",
            receive,
            transfer),
            SizeType.Absolute,
            151);

        var metrics = new TableLayoutPanel
        {
            ColumnCount = 4,
            RowCount = 1,
            Dock = DockStyle.Fill
        };
        var labels = new[] { "Units on hand", "Active products", "Active locations", "Low-stock SKUs" };

        for (var index = 0; index < labels.Length; index++)
        {
            var metric = DocklineUi.Stack(card: true);
            metric.Padding = new Padding(12, 10, 8, 5);

            DocklineUi.AddRow(metric, DocklineUi.Text(labels[index], 13, color: DocklineUi.Muted));

            var value = DocklineUi.Text("—", 25, true, index == 3 ? DocklineUi.Warning : DocklineUi.Ink);

            _metrics[index] = value;

            DocklineUi.AddRow(metric, value);

            metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            metrics.Controls.Add(DocklineUi.Card(metric), index, 0);
        }

        DocklineUi.AddRow(overview, metrics, SizeType.Absolute, 81);

        var stock = DocklineUi.Stack(card: true);
        var allStock = DocklineUi.Button("View all stock");
        allStock.Click += (_, _) => Open<StockReportForm>("Stock by location");

        DocklineUi.AddRow(stock, DocklineUi.Actions(DocklineUi.Text("Stock by location", 22, true), allStock));

        DocklineUi.RightAlign(_balances, 2);

        DocklineUi.AddRow(stock, _balances, SizeType.Percent, 100);

        var rail = DocklineUi.Stack();
        var recent = DocklineUi.Stack(card: true);
        var history = DocklineUi.Button("History");
        history.Click += (_, _) => Open<MovementHistoryForm>("Movement history");

        DocklineUi.AddRow(recent, DocklineUi.Actions(DocklineUi.Text("Recent movements", 22, true), history));

        DocklineUi.AddRow(recent, _recentStatus);

        DocklineUi.RightAlign(_activity, 2);

        DocklineUi.AddRow(recent, _activity, SizeType.Percent, 100);

        DocklineUi.AddRow(rail, DocklineUi.Card(recent), SizeType.Percent, 57);

        var low = DocklineUi.Stack(card: true);

        DocklineUi.AddRow(low, DocklineUi.Text("Low stock", 22, true));

        DocklineUi.AddRow(
            low,
            DocklineUi.Text(
            "Products at or below their reorder threshold",
            12,
            color: DocklineUi.Muted));

        DocklineUi.RightAlign(_lowStock, 1, 2);

        DocklineUi.AddRow(low, _lowStock, SizeType.Percent, 100);

        DocklineUi.AddRow(rail, DocklineUi.Card(low), SizeType.Percent, 43);

        DocklineUi.AddRow(overview, DocklineUi.Columns(57, DocklineUi.Card(stock), rail), SizeType.Percent, 100);

        DocklineUi.AddRow(overview, _status);

        return overview;

        #endregion
    }

    private void Open<T>(string title, bool managerOnly = false) where T : Form
    {
        if (managerOnly && !_session.IsManager)
            return;

        if (!_views.TryGetValue(title, out var form))
        {
            form = _services.GetRequiredService<T>();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            _workspace.Controls.Add(form);

            _views.Add(title, form);
        }

        ShowPage(title, form);
    }

    private void OpenPractice<T>() where T : Form
    {
        using var form = _services.GetRequiredService<T>();

        form.ShowDialog(this);
    }

    private void ShowPage(string title, Control next)
    {
        if (_current != next)
            _current?.Hide();

        _current = next;

        next.Show();

        next.BringToFront();

        _location.Text = $"Warehouse  /  {title}";

        Text = $"Dockline Warehouse — {title}";

        foreach (var (name, button) in _navigation)
        {
            button.BackColor = name == title ? Color.FromArgb(53, 68, 58) : DocklineUi.Pine;
            button.ForeColor = name == title ? DocklineUi.Amber : DocklineUi.Paper;
        }
    }

    private void ShowHome()
    {
        #region Show totals, latest transactions and products at the threshold

        ShowPage("Overview", _home);

        _balances.Rows.Clear();

        _activity.Rows.Clear();

        _lowStock.Rows.Clear();

        _recentStatus.Text = "";

        foreach (var value in _metrics)
            value.Text = "—";

        try
        {
            var result = _overview.ShowOverview();

            if (result.Data is not { } summary)
            {
                DocklineUi.Status(_status, result.Error!.Reason, true);

                return;
            }

            var low = summary
                .Stock
                .Products
                .Where(product => product.IsLow)
                .OrderBy(product => product.OnHand)
                .ThenBy(product => product.Name)
                .ToArray();

            _metrics[0].Text = DocklineUi.Number(summary.Stock.Balances.Sum(balance => balance.Quantity));

            _metrics[1].Text = DocklineUi.Number(summary.Stock.Products.Count(product => product.Active));

            _metrics[2].Text = DocklineUi.Number(summary.Stock.Locations.Count(bin => bin.Active));

            _metrics[3].Text = DocklineUi.Number(low.Length);

            foreach (var item in summary.Stock.Balances.Take(5))
            {
                DocklineUi.Row(
                    _balances,
                    null,
                    $"{item.Bin} · {item.Location}",
                    $"{item.Product} · {item.Sku}",
                    DocklineUi.Number(item.Quantity));
            }

            foreach (var movement in summary.Recent)
            {
                DocklineUi.Row(
                    _activity,
                    null,
                    $"{movement.Number} · {DocklineUi.Kind(movement.Kind)}",
                    movement.Product,
                    DocklineUi.Number(movement.Quantity));
            }

            foreach (var item in low.Take(5))
                DocklineUi.Row(
                    _lowStock,
                    null,
                    item.Display,
                    DocklineUi.Number(item.OnHand),
                    DocklineUi.Number(
                    item.Threshold));

            _recentStatus.Text = summary.Recent.Count == 0 ? "No movements posted yet." : "";

            DocklineUi.Status(_status, "");

            _activity.ClearSelection();

            _balances.ClearSelection();

            _lowStock.ClearSelection();
        }
        catch (SqliteException error)
        {
            DocklineUi.StorageError(_status, "ShowOverview", error);
        }

        #endregion
    }
}
