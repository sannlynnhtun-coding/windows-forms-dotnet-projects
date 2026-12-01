namespace HardwareBilling.Features.Business.HardwareBilling;

public sealed class HardwareBillingForm : Form
{
    private readonly HardwareBillingShowHardwareBillingService _showService;
    private readonly HardwareBillingCompleteHardwareSaleService _saleService;
    private readonly ListBox _itemsList = new();
    private readonly NumericUpDown _qtyInput = new();
    private readonly NumericUpDown _tenderInput = new();
    private readonly Button _completeButton = new();
    private readonly Label _statusLabel = new();

    public HardwareBillingForm(
        HardwareBillingShowHardwareBillingService showService,
        HardwareBillingCompleteHardwareSaleService saleService)
    {
        _showService = showService;
        _saleService = saleService;

        Text = "10 - Hardware Store Billing App";
        Width = 660;
        Height = 420;
        StartPosition = FormStartPosition.CenterScreen;

        _itemsList.Dock = DockStyle.Top;
        _itemsList.Height = 180;

        _qtyInput.DecimalPlaces = 2;
        _qtyInput.Minimum = 0.01m;
        _qtyInput.Maximum = 1000m;
        _qtyInput.Value = 1.00m;
        _qtyInput.Location = new Point(16, 200);

        _tenderInput.Minimum = 1;
        _tenderInput.Maximum = 1000000;
        _tenderInput.Value = 1000;
        _tenderInput.Location = new Point(160, 200);

        _completeButton.Text = "Complete Bill";
        _completeButton.Location = new Point(310, 198);
        _completeButton.Click += (_, _) => OnCompleteBill();

        _statusLabel.Location = new Point(16, 245);
        _statusLabel.Size = new Size(610, 120);

        Controls.AddRange(new Control[]
        {
            _itemsList,
            _qtyInput,
            _tenderInput,
            _completeButton,
            _statusLabel
        });

        Load += (_, _) => LoadItems();
    }

    private void LoadItems()
    {
        var result = _showService.ShowHardwareBilling(new ShowHardwareBillingRequest());
        if (result.IsFailure || result.Data is null)
        {
            _statusLabel.Text = result.Error?.Reason ?? "Failed to load hardware items.";
            return;
        }

        _itemsList.Items.Clear();
        foreach (var item in result.Data.Items)
            _itemsList.Items.Add($"{item.ItemId} | {item.Name} ({item.Unit}) | Price: {item.UnitPriceMinor} | Stock: {item.StockQuantity}");

        if (_itemsList.Items.Count > 0)
            _itemsList.SelectedIndex = 0;
    }

    private void OnCompleteBill()
    {
        if (_itemsList.SelectedItem is not string selected)
        {
            _statusLabel.Text = "Select an item first.";
            return;
        }

        var itemId = selected.Split('|')[0].Trim();
        var request = new CompleteHardwareSaleRequest(
            new[] { new HardwareBillLineInput(itemId, _qtyInput.Value) },
            (long)_tenderInput.Value);

        var result = _saleService.CompleteHardwareSale(request);
        if (result.IsFailure || result.Data is null)
        {
            _statusLabel.Text = $"Error: {result.Error?.Reason}";
            return;
        }

        var firstLine = result.Data.Lines[0];
        _statusLabel.Text =
            $"Bill {result.Data.SaleId} complete! {firstLine.Quantity} {firstLine.Unit} x {firstLine.UnitPriceMinor} = {result.Data.TotalMinor}, Change: {result.Data.ChangeMinor}";
        LoadItems();
    }
}
