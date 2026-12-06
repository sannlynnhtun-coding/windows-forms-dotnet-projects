namespace ElectronicsStock.Features.Counter.Checkout;

internal sealed class CashPaymentForm : Form
{
    private readonly CheckoutCompleteSaleService _service;

    private readonly IReadOnlyList<CheckoutPick> _picks;

    private readonly long _total;

    private readonly Guid _attempt;

    private readonly TextBox _cash = new()
    {
        PlaceholderText = "0.00"
    };

    private readonly Label _change = TechHubUi.Text("Change due  0.00", 15, true);

    private readonly Label _status = TechHubUi.Status();

    private readonly Button _pay = TechHubUi.Button("Complete sale", primary: true);

    internal CashPaymentForm(
        CheckoutCompleteSaleService service,
        IReadOnlyList<CheckoutPick> picks,
        long total,
        CheckoutRequest? pending)
    {
        #region Build the cash tender and change screen

        _service = service;

        _picks = picks;

        _total = total;

        PendingPayment = pending;

        _attempt = pending?.Attempt ?? Guid.NewGuid();

        TechHubUi.SetTheme(this, "Cash payment", new(500, 315));

        FormBorderStyle = FormBorderStyle.FixedDialog;

        MinimizeBox = MaximizeBox = false;

        var body = TechHubUi.Stack(card: true);

        TechHubUi.AddRow(body, TechHubUi.Text("Cash payment", 22, true));

        TechHubUi.AddRow(body, TechHubUi.Text($"Amount due  {TechHubUi.Money(total)}", 16, true));

        TechHubUi.AddField(body, "Cash received", _cash);

        TechHubUi.AddRow(body, _change);

        TechHubUi.AddRow(body, _status);

        var cancel = TechHubUi.Button("Cancel");
        cancel.DialogResult = DialogResult.Cancel;

        _cash.TextChanged += (_, _) => UpdateTender();

        _pay.Click += (_, _) => CompleteSale();

        AcceptButton = _pay;

        CancelButton = cancel;

        TechHubUi.AddRow(body, TechHubUi.Actions(cancel, _pay));

        Controls.Add(body);

        if (pending is not null)
        {
            _cash.Text = (pending.CashMinor / 100m).ToString("0.00", CultureInfo.InvariantCulture);
            _cash.ReadOnly = true;

            _pay.Text = "Retry payment";
        }

        UpdateTender();

        #endregion
    }

    internal CheckoutRequest? PendingPayment
    {
        get;
        private set;
    }

    internal CheckoutResponse? Receipt
    {
        get;
        private set;
    }

    internal bool CartChanged
    {
        get;
        private set;
    }

    private long? Tender()
    {
        var text = _cash.Text.Trim();

        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var cash)
            ||
            cash > CheckoutValidation.MaximumCash / 100m
            || cash != decimal.Round(cash, 2))
            return null;

        return (long)(cash * 100m);
    }

    private void UpdateTender()
    {
        var cash = Tender();

        _pay.Enabled = cash >= _total;

        _change.Text = $"Change due  {TechHubUi.Money(Math.Max(0, (cash ?? 0) - _total))}";

        var message = cash is null
            ? "Enter cash with up to two decimal places."
            : cash < _total ? $"Cash is short by {TechHubUi.Money(_total - cash.Value)}." : "";

        TechHubUi.SetStatus(_status, _cash.Text.IsNullOrEmpty() ? "" : message, message.Length > 0);
    }

    private void CompleteSale()
    {
        #region Submit or retry the same payment

        if (Tender() is not { } cash || cash < _total)
            return;

        var request = PendingPayment ?? new CheckoutRequest(_attempt, _picks, cash);
        var result = _service.CompleteSale(request);

        if (result.Data is { } receipt)
        {
            PendingPayment = null;

            Receipt = receipt;

            DialogResult = DialogResult.OK;

            return;
        }

        var error = result.Error!;

        if (error.Code == "CART_CHANGED")
        {
            PendingPayment = null;

            CartChanged = true;

            DialogResult = DialogResult.Retry;

            return;
        }

        if (error.Code == "SALE_WRITE")
        {
            PendingPayment = request;

            _cash.ReadOnly = true;

            _pay.Text = "Retry payment";
        }

        TechHubUi.SetStatus(_status, error.Reason, true);

        #endregion
    }
}
