namespace CustomerRelationshipManagement.Features.Enterprise.CustomerRelationshipManagement;

public sealed class CustomerRelationshipManagementForm : Form
{
    private readonly CustomerRelationshipManagementShowCustomerRelationshipManagementService _showService;
    private readonly CustomerRelationshipManagementExecuteCustomerRelationshipManagementService _executeService;
    private readonly ListBox _recordsList = new();
    private readonly NumericUpDown _unitsInput = new();
    private readonly Button _actionButton = new();
    private readonly Label _statusLabel = new();

    public CustomerRelationshipManagementForm(
        CustomerRelationshipManagementShowCustomerRelationshipManagementService showService,
        CustomerRelationshipManagementExecuteCustomerRelationshipManagementService executeService)
    {
        _showService = showService;
        _executeService = executeService;

        Text = "68 - Customer Relationship Management (CRM)";
        Width = 640;
        Height = 400;
        StartPosition = FormStartPosition.CenterScreen;

        _recordsList.Dock = DockStyle.Top;
        _recordsList.Height = 180;

        _unitsInput.Minimum = 1;
        _unitsInput.Maximum = 1000;
        _unitsInput.Value = 1;
        _unitsInput.Location = new Point(16, 200);

        _actionButton.Text = "Run Action";
        _actionButton.Location = new Point(160, 198);
        _actionButton.Width = 140;
        _actionButton.Click += (_, _) => OnExecute();

        _statusLabel.Location = new Point(16, 245);
        _statusLabel.Size = new Size(590, 100);

        Controls.AddRange(new Control[]
        {
            _recordsList,
            _unitsInput,
            _actionButton,
            _statusLabel
        });

        Load += (_, _) => LoadRecords();
    }

    private void LoadRecords()
    {
        var result = _showService.ShowCustomerRelationshipManagement(new ShowCustomerRelationshipManagementRequest());
        if (result.IsFailure || result.Data is null)
        {
            _statusLabel.Text = result.Error?.Reason ?? "Failed to load records.";
            return;
        }

        _recordsList.Items.Clear();
        foreach (var rec in result.Data.Records)
            _recordsList.Items.Add($"{rec.RecordId} | {rec.Name} | Value: {rec.ValueMinor} | Units: {rec.Units}");

        if (_recordsList.Items.Count > 0)
            _recordsList.SelectedIndex = 0;
    }

    private void OnExecute()
    {
        if (_recordsList.SelectedItem is not string selected)
        {
            _statusLabel.Text = "Select a record first.";
            return;
        }

        var recordId = selected.Split('|')[0].Trim();
        var result = _executeService.ExecuteCustomerRelationshipManagement(new ExecuteCustomerRelationshipManagementRequest(recordId, (int)_unitsInput.Value));
        if (result.IsFailure || result.Data is null)
        {
            _statusLabel.Text = $"Error: {result.Error?.Reason}";
            return;
        }

        _statusLabel.Text = $"Completed {result.Data.LogId}! Total: {result.Data.TotalMinor}";
        LoadRecords();
    }
}
