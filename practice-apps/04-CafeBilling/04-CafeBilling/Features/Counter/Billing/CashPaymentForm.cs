namespace CafeBilling.Features.Counter.Billing;

public sealed class CashPaymentForm : Form
{
    private readonly BillingCheckoutService _checkout;

    private readonly TextBox _cash = new()
    {
        Width = 260,
        AccessibleName = "Cash received"
    };

    private readonly Label _feedback = new()
    {
        AutoSize = true,
        MaximumSize = new Size(415, 0)
    };

    private readonly Button _pay;

    private readonly Button _back;

    private Guid _requestId;

    private IReadOnlyList<CartSelection> _cart = [];

    private long _total;

    private long? _pendingTender;

    private string? _failureCode;

    private bool _recorded;

    public CashPaymentForm(BillingCheckoutService checkout)
    {
        #region Lay out cash entry and receipt feedback

        _checkout = checkout;

        var panel = CafeLook.Flow();
        panel.FlowDirection = FlowDirection.TopDown;
        panel.WrapContents = false;

        var total = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 15, FontStyle.Bold)
        };

        _pay = CafeLook.Button("Record cash sale", (_, _) => Pay(), true);

        _back = CafeLook.Button("Back to sale", (_, _) => Close());

        FormClosing += (_, _) =>
        {
            if (_recorded)
                DialogResult = DialogResult.OK;
        };

        panel.Controls.Add(total);
        panel.Controls.Add(
            new Label
            {
                Text = "Cash received",
                AutoSize = true
            });
        panel.Controls.Add(_cash);
        panel.Controls.Add(_feedback);
        panel.Controls.Add(_pay);
        panel.Controls.Add(_back);

        AcceptButton = _pay;

        _cash.TextChanged += (_, _) => RefreshCash();

        Load += (_, _) =>
        {
            total.Text = "Total due " + _total.CafeMoney();

            RefreshCash();
        };

        CafeLook.Apply(this, "Cash payment", panel, new Size(565, 475));

        #endregion
    }

    public void SetSale(Guid id, IReadOnlyList<CartSelection> cart, long? pendingTender)
    {
        #region Retain the exact request if a previous attempt is uncertain

        _requestId = id;

        _cart = cart;

        _total = cart.Sum(line => line.PriceMinor * line.Quantity);

        _pendingTender = pendingTender;

        if (pendingTender is long tender)
            _cash.Text = (tender / 100m).ToString("F2", CultureInfo.CurrentCulture);

        #endregion
    }

    public long? PendingTender() => _pendingTender;

    public string? FailureCode() => _failureCode;

    private void RefreshCash()
    {
        #region Validate tender and show the expected change

        _cash.ReadOnly = _pendingTender.HasValue;

        var cash = _cash.ReadCafeAmount();

        _pay.Enabled = !_recorded && cash.HasValue && cash.Value >= _total
            && _failureCode is not ("DAY_CLOSED" or "CART_CHANGED" or "REPLAY_CHANGED");

        if (_pendingTender.HasValue)
        {
            _pay.Text = "Retry same sale";

            _feedback.Text = "The last result is uncertain. Retry with the same cash amount.";

            return;
        }

        _feedback.Text = cash switch
        {
            null => "Enter cash received.",
            long tender when tender < _total => "Cash shortfall: " + (_total - tender).CafeMoney(),
            long tender => "Change: " + (tender - _total).CafeMoney()
        };

        #endregion
    }

    private void Pay()
    {
        #region Record or recover exactly one receipt

        var tender = _pendingTender ?? _cash.ReadCafeAmount();

        if (tender is not long amount || amount < _total)
            return;

        Result<CashReceipt> result;

        try
        {
            result = _checkout.Checkout(new(_requestId, _cart, amount));
        }
        catch (Exception ex)
        when (ex is Turso.Data.Sqlite.SqliteException or IOException or UnauthorizedAccessException)
        {
            Trace.TraceWarning("Checkout outcome uncertain for {0}: {1}", _requestId, ex.GetType().Name);

            _pendingTender = amount;

            RefreshCash();

            return;
        }

        _pendingTender = null;

        if (result.IsFailure)
        {
            _failureCode = result.Error.Code;

            _cash.ReadOnly = false;

            _pay.Text = "Record cash sale";

            _feedback.Text = result.Error.Reason;

            if (_failureCode is "DAY_CLOSED" or "CART_CHANGED" or "REPLAY_CHANGED")
                _pay.Enabled = false;

            return;
        }

        var receipt = result.RequireData();

        _recorded = true;

        _failureCode = null;

        _cash.ReadOnly = true;

        _pay.Enabled = false;
        _pay.Visible = false;

        _back.Text = "Done";

        _feedback.Text = $"Paid {receipt.TotalMinor.CafeMoney()} · Cash {receipt.TenderedMinor.CafeMoney()}\nChange: {receipt.ChangeMinor.CafeMoney()}\nReceipt C-{receipt.Id}";

        AcceptButton = _back;

        _back.Focus();

        #endregion
    }
}
