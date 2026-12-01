namespace WholesaleDistribution.Features.Business.WholesaleDistribution;

public sealed class WholesaleDistributionForm : Form
{
    private readonly WholesaleDistributionShowWholesaleDistributionService _showService;
    private readonly WholesaleDistributionExecuteWholesaleDistributionService _executeService;
    private readonly ListBox _itemsList = new();
    private readonly NumericUpDown _qtyInput = new();
    private readonly Button _actionButton = new();
    private readonly Label _statusLabel = new();

    public WholesaleDistributionForm(
        WholesaleDistributionShowWholesaleDistributionService showService,
        WholesaleDistributionExecuteWholesaleDistributionService executeService)
    {
        _showService = showService;
        _executeService = executeService;

        Text = "08 - Wholesale Distribution Management";
        Width = 640;
        Height = 400;
        StartPosition = FormStartPosition.CenterScreen;

        _itemsList.Dock = DockStyle.Top;
        _itemsList.Height = 180;

        _qtyInput.Minimum = 1;
        _qtyInput.Maximum = 1000;
        _qtyInput.Value = 1;
        _qtyInput.Location = new Point(16, 200);

        _actionButton.Text = "Dispatch Order";
        _actionButton.Location = new Point(160, 198);
        _actionButton.Width = 140;
        _actionButton.Click += (_, _) => OnExecute();

        _statusLabel.Location = new Point(16, 245);
        _statusLabel.Size = new Size(590, 100);

        Controls.AddRange(new Control[]
        {
            _itemsList,
            _qtyInput,
            _actionButton,
            _statusLabel
        });

        Load += (_, _) => LoadItems();
    }

    private void LoadItems()
    {
        var result = _showService.ShowWholesaleDistribution(new ShowWholesaleDistributionRequest());
        if (result.IsFailure || result.Data is null)
        {
            _statusLabel.Text = result.Error?.Reason ?? "Failed to load items.";
            return;
        }

        _itemsList.Items.Clear();
        foreach (var item in result.Data.Items)
            _itemsList.Items.Add($"{item.ItemId} | {item.Name} | Price: {item.UnitPriceMinor} | Qty: {item.Quantity}");

        if (_itemsList.Items.Count > 0)
            _itemsList.SelectedIndex = 0;
    }

    private void OnExecute()
    {
        if (_itemsList.SelectedItem is not string selected)
        {
            _statusLabel.Text = "Select an item first.";
            return;
        }

        var itemId = selected.Split('|')[0].Trim();
        var result = _executeService.ExecuteWholesaleDistribution(new ExecuteWholesaleDistributionRequest(itemId, (int)_qtyInput.Value));
        if (result.IsFailure || result.Data is null)
        {
            _statusLabel.Text = $"Error: {result.Error?.Reason}";
            return;
        }

        _statusLabel.Text = $"Completed {result.Data.OperationId}! Total: {result.Data.TotalMinor}";
        LoadItems();
    }
}
