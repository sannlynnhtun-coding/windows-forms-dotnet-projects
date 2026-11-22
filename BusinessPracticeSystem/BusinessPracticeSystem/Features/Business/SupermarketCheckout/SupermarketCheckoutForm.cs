using Shared;
using System.Globalization;
using System.Text;
using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Presentation;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.SupermarketCheckout;

public sealed partial class SupermarketCheckoutForm : Form
{
    #region Checkout presentation and retry state

    private readonly IServiceProvider services;

    private readonly PracticeDatabase database;

    private readonly List<CartView> cart = new();

    private readonly CancellationTokenSource lifetime = new();

    private CancellationTokenSource? paymentCancellation;

    private string operationId = Guid.NewGuid().ToString();

    private CompleteSupermarketSaleRequest? pending;

    private bool blockedConfirmation;

    private bool busy;

    #endregion

    public SupermarketCheckoutForm(IServiceProvider services)
    {
        #region Initialize the complete checkout workflow

        this.services = services;

        database = services.GetRequiredService<PracticeDatabase>();

        InitializeComponent();

        workspace.Text = "Workspace: " + database.Context.Workspace + "  |  USD  |  Synthetic cash/tender practice";

        businessDate.Value = database.Context.BusinessDate.ToDateTime(TimeOnly.MinValue);

        Shown += async (_, _) => await StartCheckout();

        add.Click += (_, _) => AddItem();

        remove.Click += (_, _) => RemoveItem();

        refresh.Click += async (_, _) => await RefreshCheckout();

        catalog.Click += async (_, _) => await OpenCatalog();

        setup.Click += async (_, _) =>
        {
            services.GetRequiredService<PracticeNavigation>().ShowSetup(database.Context.Workspace, this);

            await RefreshCheckout();
        };

        pay.Click += async (_, _) => await CompleteSupermarketSale();

        cancel.Click += (_, _) => paymentCancellation?.Cancel();

        receiptHistory.SelectedIndexChanged += (_, _) => ShowSelectedReceipt();

        tender.ValueChanged += (_, _) => InputChanged();

        tax.ValueChanged += (_, _) => InputChanged();

        businessDate.ValueChanged += (_, _) => InputChanged();

        FormClosed += (_, _) =>
        {
            lifetime.Cancel();

            paymentCancellation?.Cancel();
        };

        #endregion
    }

    private async Task StartCheckout()
    {
        #region Recover pending confirmation without automatically resubmitting

        await RefreshCheckout();

        var retained = await Task.Run(() => SupermarketSubmissionState.Load(database));

        if (IsDisposed)
            return;

        if (retained.IsError)
        {
            blockedConfirmation = true;

            status.Text = retained.Message;
        }
        else if (retained.Data is not null)
        {
            pending = retained.Data;

            status.Text = "A previous payment needs confirmation. Click Retry confirmation before starting another sale.";
        }

        SetControls();

        #endregion
    }

    private async Task RefreshCheckout()
    {
        #region Read product snapshots and saved receipts off the UI thread

        if (busy)
            return;

        var token = lifetime.Token;
        var request = new ShowSupermarketCheckoutRequest(database.Context.Scope(1));
        var result = await Task.Run(
            () => services
            .GetRequiredService<SupermarketCheckoutShowSupermarketCheckoutService>()
            .ShowSupermarketCheckout(
            request,
            token));

        if (IsDisposed)
            return;

        status.Text = result.Message;

        if (result.IsSuccess)
        {
            products.DataSource = result.Data.Products.ToList();
            products.DisplayMember = nameof(SupermarketProduct.Name);

            receiptHistory.DataSource = result.Data.Receipts.Select(receipt => new ReceiptView(receipt)).ToList();
            receiptHistory.DisplayMember = nameof(ReceiptView.Label);
        }

        #endregion
    }

    private void AddItem()
    {
        #region Bind the chosen quantity and its price revision to the cart

        if (products.SelectedItem is not SupermarketProduct product || pending is not null)
            return;

        var existing = cart.FindIndex(
            line => line.Product.ProductId == product.ProductId
            && line.Product.Revision == product.Revision);

        if (existing >= 0)
            cart[existing] = cart[existing] with
            {
                Quantity = cart[existing].Quantity + quantity.Value
            };
        else
            cart.Add(new(product, quantity.Value));

        InputChanged();

        RefreshCart();

        #endregion
    }

    private void RemoveItem()
    {
        #region Remove only the selected presentation cart row

        if (cartGrid.CurrentRow?.DataBoundItem is not CartView line || pending is not null)
            return;

        cart.Remove(line);

        InputChanged();

        RefreshCart();

        #endregion
    }

    private void InputChanged()
    {
        #region Confirm new input with a new operation identity

        if (pending is null && !busy)
            operationId = Guid.NewGuid().ToString();

        #endregion
    }

    private void RefreshCart()
    {
        #region Rebind immutable cart rows without writing business state

        cartGrid.DataSource = cart.ToList();

        cartSummary.Text = $"{cart.Count} line(s) - estimated subtotal USD {cart.Sum(line => line.LineTotal ?? 0):0.00}";

        #endregion
    }

    private async Task CompleteSupermarketSale()
    {
        #region Capture one immutable payment request and keep its retry identity

        if (busy || blockedConfirmation)
            return;

        var request = pending ?? new CompleteSupermarketSaleRequest(
            database.Context.Scope(1),
            operationId,
            cart
                .Select(line => new SupermarketSaleLine(line.Product.ProductId, line.Product.Revision, line.Quantity))
                .ToArray(),
            tax.Value,
            tender.Value,
            DateOnly.FromDateTime(businessDate.Value));

        pending = request;

        paymentCancellation = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);

        var token = paymentCancellation.Token;

        busy = true;

        SetControls();

        status.Text = "Confirming payment...";

        var result = await Task.Run(
            () =>
        {
            var saved = SupermarketSubmissionState.Save(database, request);

            return saved.IsSuccess
                ? services
                    .GetRequiredService<SupermarketCheckoutCompleteSupermarketSaleService>()
                    .CompleteSupermarketSale(
                    request,
                    token)
                : Result<CompleteSupermarketSaleResponse>.FromError(saved);
        });

        if (IsDisposed)
            return;

        busy = false;

        paymentCancellation.Dispose();

        paymentCancellation = null;

        status.Text = result.Message;

        #endregion

        #region Present completion or keep the exact request for an uncertain retry

        if (result.IsSuccess)
        {
            ShowReceipt(result.Data.Receipt);

            pending = null;

            cart.Clear();

            operationId = Guid.NewGuid().ToString();

            RefreshCart();
        }
        else if (!result.IsSystemError)
        {
            pending = null;

            if (result.IsInvalidData
                && MessageBox.Show(
                this,
                result.Message + " Refresh cart prices for a new confirmed attempt?",
                "Confirm changed input",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                await RefreshCheckout();

                var latest = (products.DataSource as List<SupermarketProduct>) ?? new();

                for (var index = 0; index < cart.Count; index++)
                {
                    var product = latest.FirstOrDefault(item => item.ProductId == cart[index].Product.ProductId);

                    if (product is not null)
                        cart[index] = cart[index] with
                        {
                            Product = product
                        };
                }

                operationId = Guid.NewGuid().ToString();

                RefreshCart();
            }
        }

        if (pending is null)
        {
            try
            {
                SupermarketSubmissionState.Clear(database);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                status.Text += " Pending confirmation retained; reopening can recover its original result.";
            }
        }

        SetControls();

        if (result.IsSuccess)
        {
            await RefreshCheckout();

            status.Text = result.Message;
        }

        #endregion
    }

    private async Task OpenCatalog()
    {
        #region Navigate through the shared presentation owner

        if (busy || pending is not null)
            return;

        services.GetRequiredService<PracticeNavigation>().ShowCatalog(
            database.Context.Workspace,
            database.Context.Scope(
            1),
            this);

        await RefreshCheckout();

        #endregion
    }

    private void SetControls()
    {
        #region Prevent changed input from replacing an uncertain payment

        var editable = !busy && pending is null && !blockedConfirmation;

        foreach (var control in new Control[] { products, quantity, add, remove, catalog, setup, tender, tax, businessDate })
            control.Enabled = editable;

        pay.Enabled = !busy && !blockedConfirmation;
        pay.Text = pending is null ? "Record payment" : "Retry confirmation";

        cancel.Enabled = busy;

        refresh.Enabled = !busy;

        #endregion
    }

    private void ShowSelectedReceipt()
    {
        #region Display saved historical data selected by the user

        if (receiptHistory.SelectedItem is ReceiptView view)
            ShowReceipt(view.Receipt);

        #endregion
    }

    private void ShowReceipt(SupermarketReceipt receipt)
    {
        #region Format the immutable receipt for display

        var output = new StringBuilder();

        output.AppendLine("SUPERMARKET RECEIPT");

        output.AppendLine(receipt.SaleId);

        output.AppendLine(receipt.BusinessDate.ToString("yyyy-MM-dd") + "  " + receipt.Currency);

        output.AppendLine(new string('-', 42));

        foreach (var line in receipt.Lines)
        {
            output.AppendLine(line.Name);

            output.AppendLine($"  {line.Quantity:0.###} {line.Unit} x {line.UnitPrice:0.00##} = {line.Total:0.00}");
        }

        output.AppendLine(new string('-', 42));

        output.AppendLine($"Subtotal   {receipt.Subtotal:0.00}");

        output.AppendLine($"Tax        {receipt.Tax:0.00}");

        output.AppendLine($"TOTAL      {receipt.Total:0.00}");

        output.AppendLine($"Tender     {receipt.Tender:0.00}");

        output.AppendLine($"Change     {receipt.Change:0.00}");

        receiptText.Text = output.ToString();

        #endregion
    }

    private sealed record CartView(SupermarketProduct Product, decimal Quantity)
    {
        #region Cart presentation fields

        public string Sku => Product.Sku;

        public string Name => Product.Name;

        public string Unit => Product.Unit;

        public decimal UnitPrice => Product.Price;

        public decimal? LineTotal
        {
            get
            {
                var quantity = Quantity.QuantityScaled(false);
                var price = Product.Price.PriceScaled();

                if (quantity.IsError || price.IsError)
                    return null;

                var amount = quantity.Data.Value.LineMinor(price.Data.Value);

                return amount.IsSuccess ? amount.Data.Value / 100m : null;
            }
        }

        #endregion
    }

    private sealed record ReceiptView(SupermarketReceipt Receipt)
    {
        #region Receipt selector presentation

        public string Label => $"{Receipt.BusinessDate:yyyy-MM-dd}  {Receipt.Total:0.00} {Receipt.Currency}  {Receipt.SaleId[..8]}";

        #endregion
    }
}
