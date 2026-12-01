using CustomerRelationshipManagement.Shared.Database;

namespace CustomerRelationshipManagement.Features.Enterprise.CustomerRelationshipManagement;

public sealed class CustomerRelationshipManagementForm : Form
{
    private readonly CustomerRelationshipManagementDatabase _database;
    private readonly CustomerRelationshipManagementShowCustomerRelationshipManagementService _showService;
    private readonly CustomerRelationshipManagementExecuteCustomerRelationshipManagementService _executeService;
    private readonly DataGridView _grid = new();
    private readonly DataGridView _logGrid = new();
    private readonly TextBox _searchBox = new();
    private readonly TextBox _newNameBox = new();
    private readonly NumericUpDown _newValueInput = new();
    private readonly NumericUpDown _newUnitsInput = new();
    private readonly Button _addButton = new();
    private readonly NumericUpDown _unitsInput = new();
    private readonly Button _actionButton = new();
    private readonly Label _selectedLabel = new();
    private readonly Label _statusLabel = new();
    private List<(string Id, string Name, long Value, decimal Qty)> _rows = new();

    public CustomerRelationshipManagementForm(
        CustomerRelationshipManagementDatabase database,
        CustomerRelationshipManagementShowCustomerRelationshipManagementService showService,
        CustomerRelationshipManagementExecuteCustomerRelationshipManagementService executeService)
    {
        _database = database;
        _showService = showService;
        _executeService = executeService;

        Text = "68 - Customer Relationship Management (CRM)";
        Width = 980;
        Height = 640;
        MinimumSize = new Size(800, 520);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(241, 245, 249);
        Font = new Font("Segoe UI", 9.5f);

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(16, 10, 16, 10)
        };
        var headerTitle = new Label
        {
            Text = "68 - Customer Relationship Management (CRM)",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(16, 15)
        };
        var badge = new Label
        {
            Text = "Turso SQLite • End-User MVP",
            ForeColor = Color.FromArgb(110, 231, 183),
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(760, 19)
        };
        header.Controls.AddRange(new Control[] { headerTitle, badge });

        var rightPanel = new Panel
        {
            Dock = DockStyle.Right,
            Width = 300,
            BackColor = Color.White,
            Padding = new Padding(16)
        };

        var addTitle = new Label
        {
            Text = "Add New Record",
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Location = new Point(16, 14),
            AutoSize = true
        };
        _newNameBox.PlaceholderText = "Record name...";
        _newNameBox.Location = new Point(16, 42);
        _newNameBox.Width = 266;

        _newValueInput.Minimum = 1;
        _newValueInput.Maximum = 1000000;
        _newValueInput.Value = 150;
        _newValueInput.Location = new Point(16, 74);
        _newValueInput.Width = 128;

        _newUnitsInput.Minimum = 1;
        _newUnitsInput.Maximum = 10000;
        _newUnitsInput.Value = 10;
        _newUnitsInput.Location = new Point(154, 74);
        _newUnitsInput.Width = 128;

        _addButton.Text = "Add Record";
        _addButton.Location = new Point(16, 106);
        _addButton.Size = new Size(266, 32);
        _addButton.FlatStyle = FlatStyle.Flat;
        _addButton.FlatAppearance.BorderSize = 0;
        _addButton.BackColor = Color.FromArgb(30, 41, 59);
        _addButton.ForeColor = Color.White;
        _addButton.Click += (_, _) => OnAddRecord();

        var actionTitle = new Label
        {
            Text = "Execute Action",
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Location = new Point(16, 158),
            AutoSize = true
        };

        _selectedLabel.Text = "Selected: None";
        _selectedLabel.Location = new Point(16, 186);
        _selectedLabel.Size = new Size(266, 36);
        _selectedLabel.ForeColor = Color.FromArgb(71, 85, 105);

        _unitsInput.Minimum = 1;
        _unitsInput.Maximum = 10000;
        _unitsInput.Value = 1;
        _unitsInput.Location = new Point(16, 228);
        _unitsInput.Width = 266;

        _actionButton.Text = "Run Action";
        _actionButton.Location = new Point(16, 264);
        _actionButton.Size = new Size(266, 36);
        _actionButton.FlatStyle = FlatStyle.Flat;
        _actionButton.FlatAppearance.BorderSize = 0;
        _actionButton.BackColor = Color.FromArgb(79, 70, 229);
        _actionButton.ForeColor = Color.White;
        _actionButton.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _actionButton.Click += (_, _) => OnExecute();

        _statusLabel.Location = new Point(16, 316);
        _statusLabel.Size = new Size(266, 120);
        _statusLabel.ForeColor = Color.FromArgb(71, 85, 105);
        _statusLabel.Text = "Select a record and click Run Action.";

        rightPanel.Controls.AddRange(new Control[]
        {
            addTitle,
            _newNameBox,
            _newValueInput,
            _newUnitsInput,
            _addButton,
            actionTitle,
            _selectedLabel,
            _unitsInput,
            _actionButton,
            _statusLabel
        });

        var leftPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16)
        };

        _searchBox.Dock = DockStyle.Top;
        _searchBox.PlaceholderText = "Filter records...";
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

        Load += (_, _) => LoadRecords();
    }

    private void LoadRecords()
    {
        var result = _showService.ShowCustomerRelationshipManagement(new ShowCustomerRelationshipManagementRequest());
        if (result.IsFailure || result.Data is null)
        {
            SetStatus(result.Error?.Reason ?? "Failed to load records.", true);
            return;
        }

        _rows = result.Data.Records
            .Select(x => (x.RecordId, x.Name, x.ValueMinor, (decimal)x.Units))
            .ToList();

        RenderGrid();
        LoadLogs();
    }

    private void LoadLogs()
    {
        var logs = _database.GetRecentLogs()
            .Select(l => new { l.LogId, l.RecordId, l.Units, l.TotalMinor, l.CreatedAtUtc })
            .ToList();
        _logGrid.DataSource = logs;
    }

    private void RenderGrid()
    {
        var filter = _searchBox.Text.Trim();
        var filtered = _rows
            .Where(r => filter.Length == 0 || r.Name.Contains(filter, StringComparison.OrdinalIgnoreCase) || r.Id.Contains(filter, StringComparison.OrdinalIgnoreCase))
            .Select(r => new { r.Id, r.Name, ValueMinor = r.Value, Available = r.Qty })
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
            SetStatus("Enter a record name.", true);
            return;
        }

        _database.AddRecord(name, (long)_newValueInput.Value, (int)_newUnitsInput.Value);
        _newNameBox.Text = string.Empty;
        SetStatus($"Added record '{name}'.", false);
        LoadRecords();
    }

    private void OnExecute()
    {
        if (_grid.CurrentRow?.Cells["Id"]?.Value is not string selectedId)
        {
            SetStatus("Select a record first.", true);
            return;
        }

        var result = _executeService.ExecuteCustomerRelationshipManagement(new ExecuteCustomerRelationshipManagementRequest(selectedId, (int)_unitsInput.Value));
        if (result.IsFailure || result.Data is null)
        {
            SetStatus($"Error: {result.Error?.Reason}", true);
            return;
        }
        SetStatus($"Committed {result.Data.LogId}! Total: {result.Data.TotalMinor}", false);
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
