namespace BakeryShop.Features.Counter.Billing;

public sealed class CashPaymentForm : Form
{
    private readonly BillingCheckoutService _checkout;

    private readonly TextBox _tender = new();

    private readonly Label _total = BakeryUi.Section("");

    private readonly Label _feedback = BakeryUi.Feedback();

    private readonly DataGridView _receiptLines = BakeryUi.Grid("Receipt items");

    private readonly Button _record;

    private readonly Button _back;

    private Guid _request;

    private IReadOnlyList<CartPick> _items = [];

    private long _due;

    private bool _completed;

    public long? PendingTender
    {
        get;
        private set;
    }

    public string? FailureCode
    {
        get;
        private set;
    }

    public CashPaymentForm(BillingCheckoutService checkout)
    {
        #region Show tender entry and a separate receipt state

        _checkout = checkout;

        var view = BakeryUi.Layout([48, 200, 67, -100]);

        _total.BackColor = BakeryUi.Harvest;
        _total.Padding = new Padding(9, 0, 0, 0);

        view.Controls.Add(_total, 0, 0);

        var fields = BakeryUi.Fields();

        fields.AddField("Cash received", _tender);

        _feedback.MaximumSize = new Size(560, 0);

        fields.Controls.Add(_feedback);

        view.Controls.Add(fields, 0, 1);

        _receiptLines.Visible = false;

        view.Controls.Add(_receiptLines, 0, 3);

        var actions = BakeryUi.Flow(scroll: false);

        _back = BakeryUi.Button("Back to sale", (_, _) => Close());

        _record = BakeryUi.Button("Record cash sale", (_, _) => Record(), true);

        actions.Controls.AddRange([_back, _record]);

        view.Controls.Add(actions, 0, 2);

        AcceptButton = _record;

        _tender.TextChanged += (_, _) => UpdateChange();

        FormClosing += (_, _) =>
        {
            if (_completed)
                DialogResult = DialogResult.OK;
        };

        Shown += (_, _) => _tender.Focus();

        BakeryUi.Page(this, "Cash payment", view, new Size(680, 645));

        #endregion
    }

    public void BeginSale(Guid request, IReadOnlyList<CartPick> items, long? pending)
    {
        #region Resume the exact tender when the last result is uncertain

        _request = request;

        _items = items;

        PendingTender = pending;

        _due = items.Sum(item => item.PriceMinor * item.Quantity);

        _total.Text = "Total due  " + _due.Money();

        if (pending.HasValue)
            _tender.Text = (pending.Value / 100m).ToString("F2", CultureInfo.CurrentCulture);

        UpdateChange();

        #endregion
    }

    private void UpdateChange()
    {
        #region Enable cash recording only when the tender covers the due amount

        _tender.ReadOnly = _completed || PendingTender.HasValue;

        var tender = PendingTender ?? _tender.ReadMoney();

        _record.Enabled = !_completed && FailureCode is null && tender >= _due;
        _record.Text = PendingTender.HasValue ? "Retry same sale" : "Record cash sale";

        if (PendingTender.HasValue)
            _feedback.Text = "The payment outcome is uncertain. Retry with the same cash amount.";
        else
            _feedback.Text = tender switch
            {
                null => "Enter cash received to two decimal places.",
                long value when value < _due => "Cash shortfall " + (_due - value).Money(),
                long value => "Change " + (value - _due).Money()
            };

        #endregion
    }

    private void Record()
    {
        #region Commit or recover a receipt without creating a duplicate

        if (_completed || FailureCode is not null || (PendingTender ?? _tender.ReadMoney()) is not long tender
            || tender < _due)
            return;

        Result<BakeryReceipt> result;

        try
        {
            result = _checkout.Checkout(new(_request, _items, tender));
        }
        catch (Exception ex) when (ex.IsStorageError())
        {
            Trace.TraceWarning("Payment outcome uncertain for {0}: {1}", _request, ex.GetType().Name);

            PendingTender = tender;

            UpdateChange();

            return;
        }

        PendingTender = null;

        if (result.IsFailure)
        {
            FailureCode = result.Error.Code;

            _record.Enabled = false;

            _feedback.Text = result.Error.Reason;

            return;
        }

        var receipt = result.RequireData();

        _completed = true;

        _tender.ReadOnly = true;

        _record.Visible = false;

        _back.Text = "Done";

        AcceptButton = _back;

        _feedback.Text = $"Paid {receipt.Sale.TotalMinor.Money()} · Change {receipt.ChangeMinor.Money()}\nReceipt GC-{receipt.Sale.Id}";

        _receiptLines.DataSource = receipt
            .Lines
            .Select(
            line =>
            new ReceiptRow(line.Item, line.Quantity, (line.Quantity * line.PriceMinor).Money()))
            .ToList();
        _receiptLines.Visible = true;

        _back.Focus();

        #endregion
    }

    private sealed record ReceiptRow(string Item, long Qty, string Amount);
}
