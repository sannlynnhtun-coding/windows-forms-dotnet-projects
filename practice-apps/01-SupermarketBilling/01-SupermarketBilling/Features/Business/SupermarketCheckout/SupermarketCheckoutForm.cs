using SupermarketBilling.Shared.Database;

namespace SupermarketBilling.Features.Business.SupermarketCheckout;

public sealed class SupermarketCheckoutForm : Form
{
    private readonly SupermarketDatabase _database;
    private readonly SupermarketCheckoutShowSupermarketCheckoutService _showService;
    private readonly SupermarketCheckoutCompleteSupermarketSaleService _executeService;
    private readonly DataGridView _grid = new();
    private readonly DataGridView _logGrid = new();
    private readonly TextBox _searchBox = new();
    private readonly TextBox _barcodeBox = new();
    private readonly TextBox _newNameBox = new();
    private readonly NumericUpDown _newValueInput = new();
    private readonly NumericUpDown _newUnitsInput = new();
    private readonly Button _addButton = new();
    private readonly NumericUpDown _unitsInput = new();
    private readonly ComboBox _paymentMethodBox = new();
    private readonly NumericUpDown _tenderInput = new();
    private readonly Button _actionButton = new();
    private readonly Label _selectedLabel = new();
    private readonly Label _summaryLabel = new();
    private readonly Label _statusLabel = new();
    private List<(string Id, string Sku, string Name, long Value, int Qty)> _rows = new();

    public SupermarketCheckoutForm(
        SupermarketDatabase database,
        SupermarketCheckoutShowSupermarketCheckoutService showService,
        SupermarketCheckoutCompleteSupermarketSaleService executeService)
    {
        _database = database;
        _showService = showService;
        _executeService = executeService;

        Text = "01 - Supermarket Billing & POS System (MVP)";
        Width = 1040;
        Height = 680;
        MinimumSize = new Size(860, 560);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(241, 245, 249);
        Font = new Font("Segoe UI", 9.5f);

        #region Header bar

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(16, 10, 16, 10)
        };
        var headerTitle = new Label
        {
            Text = "01 — Supermarket Billing & POS System",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(16, 15)
        };
        _summaryLabel.ForeColor = Color.FromArgb(110, 231, 183);
        _summaryLabel.AutoSize = true;
        _summaryLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _summaryLabel.Location = new Point(650, 19);
        _summaryLabel.Text = "Turso SQLite • Ready";
        header.Controls.AddRange(new Control[] { headerTitle, _summaryLabel });

        #endregion

        #region Right action and product panel

        var rightPanel = new Panel
        {
            Dock = DockStyle.Right,
            Width = 310,
            BackColor = Color.White,
            Padding = new Padding(16)
        };

        var addTitle = new Label
        {
            Text = "Add Product (Manager)",
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Location = new Point(16, 14),
            AutoSize = true
        };
        _newNameBox.PlaceholderText = "Product name...";
        _newNameBox.Location = new Point(16, 42);
        _newNameBox.Width = 276;

        _newValueInput.Minimum = 1;
        _newValueInput.Maximum = 1000000;
        _newValueInput.Value = 150;
        _newValueInput.Location = new Point(16, 74);
        _newValueInput.Width = 134;

        _newUnitsInput.Minimum = 1;
        _newUnitsInput.Maximum = 10000;
        _newUnitsInput.Value = 10;
        _newUnitsInput.Location = new Point(158, 74);
        _newUnitsInput.Width = 134;

        _addButton.Text = "Add Product";
        _addButton.Location = new Point(16, 106);
        _addButton.Size = new Size(276, 32);
        _addButton.FlatStyle = FlatStyle.Flat;
        _addButton.FlatAppearance.BorderSize = 0;
        _addButton.BackColor = Color.FromArgb(30, 41, 59);
        _addButton.ForeColor = Color.White;
        _addButton.Click += (_, _) => OnAddRecord();

        var actionTitle = new Label
        {
            Text = "Fast Billing / POS",
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Location = new Point(16, 156),
            AutoSize = true
        };

        _barcodeBox.PlaceholderText = "Scan barcode / SKU + Enter...";
        _barcodeBox.Location = new Point(16, 184);
        _barcodeBox.Width = 276;
        _barcodeBox.KeyDown += OnBarcodeKeyDown;

        _selectedLabel.Text = "Selected: None";
        _selectedLabel.Location = new Point(16, 216);
        _selectedLabel.Size = new Size(276, 32);
        _selectedLabel.ForeColor = Color.FromArgb(71, 85, 105);

        _unitsInput.Minimum = 1;
        _unitsInput.Maximum = 10000;
        _unitsInput.Value = 1;
        _unitsInput.Location = new Point(16, 252);
        _unitsInput.Width = 134;

        _paymentMethodBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _paymentMethodBox.Items.AddRange(new object[] { "Cash", "Card", "UPI" });
        _paymentMethodBox.SelectedIndex = 0;
        _paymentMethodBox.Location = new Point(158, 252);
        _paymentMethodBox.Width = 134;

        _tenderInput.Minimum = 1;
        _tenderInput.Maximum = 10000000;
        _tenderInput.Value = 5000;
        _tenderInput.Location = new Point(16, 286);
        _tenderInput.Width = 276;

        _actionButton.Text = "Complete Sale";
        _actionButton.Location = new Point(16, 320);
        _actionButton.Size = new Size(276, 38);
        _actionButton.FlatStyle = FlatStyle.Flat;
        _actionButton.FlatAppearance.BorderSize = 0;
        _actionButton.BackColor = Color.FromArgb(79, 70, 229);
        _actionButton.ForeColor = Color.White;
        _actionButton.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _actionButton.Click += (_, _) => OnExecute();

        _statusLabel.Location = new Point(16, 372);
        _statusLabel.Size = new Size(276, 160);
        _statusLabel.ForeColor = Color.FromArgb(71, 85, 105);
        _statusLabel.Text = "Scan a barcode or select a product and click Complete Sale.";

        rightPanel.Controls.AddRange(new Control[]
        {
            addTitle,
            _newNameBox,
            _newValueInput,
            _newUnitsInput,
            _addButton,
            actionTitle,
            _barcodeBox,
            _selectedLabel,
            _unitsInput,
            _paymentMethodBox,
            _tenderInput,
            _actionButton,
            _statusLabel
        });

        #endregion

        #region Left catalog and sales log panel

        var leftPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16)
        };

        _searchBox.Dock = DockStyle.Top;
        _searchBox.PlaceholderText = "Filter products by ID, SKU, or name...";
        _searchBox.TextChanged += (_, _) => RenderGrid();

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        _grid.RowHeadersVisible = false;
        _grid.SelectionChanged += (_, _) => UpdateSelectionLabel();

        _logGrid.Dock = DockStyle.Bottom;
        _logGrid.Height = 160;
        _logGrid.ReadOnly = true;
        _logGrid.AllowUserToAddRows = false;
        _logGrid.AllowUserToDeleteRows = false;
        _logGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _logGrid.BackgroundColor = Color.White;
        _logGrid.BorderStyle = BorderStyle.None;
        _logGrid.RowHeadersVisible = false;

        leftPanel.Controls.Add(_grid);
        leftPanel.Controls.Add(_logGrid);
        leftPanel.Controls.Add(_searchBox);

        Controls.Add(leftPanel);
        Controls.Add(rightPanel);
        Controls.Add(header);

        #endregion

        Load += (_, _) => LoadRecords();
    }

    private void OnBarcodeKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
            return;

        e.SuppressKeyPress = true;
        var code = _barcodeBox.Text.Trim();
        if (code.IsNullOrEmpty())
            return;

        var match = _rows.FirstOrDefault(r =>
            r.Sku.Equals(code, StringComparison.OrdinalIgnoreCase)
            || r.Id.Equals(code, StringComparison.OrdinalIgnoreCase));

        if (match.Id is null)
        {
            SetStatus($"Barcode/SKU '{code}' not found.", true);
            return;
        }

        for (var i = 0; i < _grid.Rows.Count; i++)
        {
            if (_grid.Rows[i].Cells["Id"].Value as string == match.Id)
            {
                _grid.CurrentCell = _grid.Rows[i].Cells[0];
                break;
            }
        }

        _barcodeBox.Clear();
        SetStatus($"Selected {match.Name} ({match.Sku}).", false);
    }

    private void LoadRecords()
    {
        var result = _showService.ShowSupermarketCheckout(new ShowSupermarketCheckoutRequest());
        if (result.IsFailure || result.Data is null)
        {
            SetStatus(result.Error?.Reason ?? "Failed to load products.", true);
            return;
        }

        _rows = result.Data.Products
            .Select(x => (x.ProductId, x.Sku, x.Name, x.UnitPriceMinor, x.StockQty))
            .ToList();

        var summary = _database.GetDailySummary();
        _summaryLabel.Text = $"Sales: {summary.SalesCount} | Revenue: {summary.TotalRevenueMinor} | Low Stock: {summary.LowStockCount}";

        RenderGrid();
        LoadLogs();
    }

    private void LoadLogs()
    {
        var logs = _database.GetRecentLogs()
            .Select(l => new { l.LogId, l.TotalMinor, l.CreatedAtUtc })
            .ToList();
        _logGrid.DataSource = logs;
    }

    private void RenderGrid()
    {
        var filter = _searchBox.Text.Trim();
        var filtered = _rows
            .Where(r => filter.Length == 0
                || r.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)
                || r.Sku.Contains(filter, StringComparison.OrdinalIgnoreCase)
                || r.Id.Contains(filter, StringComparison.OrdinalIgnoreCase))
            .Select(r => new { r.Id, r.Sku, r.Name, ValueMinor = r.Value, Available = r.Qty })
            .ToList();

        _grid.DataSource = filtered;
        UpdateSelectionLabel();
    }

    private void UpdateSelectionLabel()
    {
        if (_grid.CurrentRow?.Cells["Id"]?.Value is string id && _grid.CurrentRow?.Cells["Name"]?.Value is string name)
            _selectedLabel.Text = $"Selected: {id} — {name}";
        else
            _selectedLabel.Text = "Selected: None";
    }

    private void OnAddRecord()
    {
        var name = _newNameBox.Text.Trim();
        if (name.IsNullOrEmpty())
        {
            SetStatus("Enter a product name.", true);
            return;
        }

        _database.AddRecord(name, (long)_newValueInput.Value, (int)_newUnitsInput.Value);
        _newNameBox.Text = string.Empty;
        SetStatus($"Added product '{name}'.", false);
        LoadRecords();
    }

    private void OnExecute()
    {
        if (_grid.CurrentRow?.Cells["Id"]?.Value is not string selectedId)
        {
            SetStatus("Select a product first.", true);
            return;
        }

        var request = new CompleteSupermarketSaleRequest(
            new[] { new CartLineInput(selectedId, (int)_unitsInput.Value) },
            (long)_tenderInput.Value);

        var result = _executeService.CompleteSupermarketSale(request);
        if (result.IsFailure || result.Data is null)
        {
            SetStatus($"Error: {result.Error?.Reason}", true);
            return;
        }

        var method = _paymentMethodBox.SelectedItem?.ToString() ?? "Cash";
        SetStatus(
            $"Receipt {result.Data.SaleId} ({method})\nTotal: {result.Data.TotalMinor} | Tender: {result.Data.TenderMinor} | Change: {result.Data.ChangeMinor}",
            false);
        LoadRecords();
    }

    private void SetStatus(string message, bool isError)
    {
        _statusLabel.ForeColor = isError
            ? Color.FromArgb(190, 18, 60)
            : Color.FromArgb(4, 120, 87);
        _statusLabel.Text = message;
    }
}
