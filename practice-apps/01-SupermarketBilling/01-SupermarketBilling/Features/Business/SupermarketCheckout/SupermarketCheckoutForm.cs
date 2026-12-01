namespace SupermarketBilling.Features.Business.SupermarketCheckout;

public sealed class SupermarketCheckoutForm : Form
{
    private readonly SupermarketCheckoutShowSupermarketCheckoutService _showService;
    private readonly SupermarketCheckoutCompleteSupermarketSaleService _saleService;
    private readonly ListBox _productsList = new();
    private readonly NumericUpDown _qtyInput = new();
    private readonly NumericUpDown _tenderInput = new();
    private readonly Button _completeButton = new();
    private readonly Label _statusLabel = new();

    public SupermarketCheckoutForm(
        SupermarketCheckoutShowSupermarketCheckoutService showService,
        SupermarketCheckoutCompleteSupermarketSaleService saleService)
    {
        _showService = showService;
        _saleService = saleService;

        Text = "01 - Supermarket Billing & POS System";
        Width = 640;
        Height = 420;
        StartPosition = FormStartPosition.CenterScreen;

        _productsList.Dock = DockStyle.Top;
        _productsList.Height = 180;

        _qtyInput.Minimum = 1;
        _qtyInput.Maximum = 1000;
        _qtyInput.Value = 1;
        _qtyInput.Location = new Point(16, 200);

        _tenderInput.Minimum = 1;
        _tenderInput.Maximum = 1000000;
        _tenderInput.Value = 500;
        _tenderInput.Location = new Point(160, 200);

        _completeButton.Text = "Complete Sale";
        _completeButton.Location = new Point(310, 198);
        _completeButton.Click += (_, _) => OnCompleteSale();

        _statusLabel.Location = new Point(16, 245);
        _statusLabel.Size = new Size(590, 120);

        Controls.AddRange(new Control[]
        {
            _productsList,
            _qtyInput,
            _tenderInput,
            _completeButton,
            _statusLabel
        });

        Load += (_, _) => LoadProducts();
    }

    private void LoadProducts()
    {
        var result = _showService.ShowSupermarketCheckout(new ShowSupermarketCheckoutRequest());
        if (result.IsFailure || result.Data is null)
        {
            _statusLabel.Text = result.Error?.Reason ?? "Failed to load products.";
            return;
        }

        _productsList.Items.Clear();
        foreach (var p in result.Data.Products)
            _productsList.Items.Add($"{p.ProductId} | {p.Name} | Price: {p.UnitPriceMinor} | Stock: {p.StockQty}");

        if (_productsList.Items.Count > 0)
            _productsList.SelectedIndex = 0;
    }

    private void OnCompleteSale()
    {
        if (_productsList.SelectedItem is not string selected)
        {
            _statusLabel.Text = "Select a product first.";
            return;
        }

        var productId = selected.Split('|')[0].Trim();
        var request = new CompleteSupermarketSaleRequest(
            new[] { new CartLineInput(productId, (int)_qtyInput.Value) },
            (long)_tenderInput.Value);

        var result = _saleService.CompleteSupermarketSale(request);
        if (result.IsFailure || result.Data is null)
        {
            _statusLabel.Text = $"Error: {result.Error?.Reason}";
            return;
        }

        _statusLabel.Text =
            $"Sale {result.Data.SaleId} complete! Total: {result.Data.TotalMinor}, Tender: {result.Data.TenderMinor}, Change: {result.Data.ChangeMinor}";
        LoadProducts();
    }
}
