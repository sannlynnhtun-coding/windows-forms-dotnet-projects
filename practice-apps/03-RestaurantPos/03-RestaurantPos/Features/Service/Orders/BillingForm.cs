using RestaurantPos.Features.Service.Orders;

namespace RestaurantPos.Features.Business.RestaurantPos;

public sealed class BillingForm : Form
{
    private readonly OrdersGetOrderService _read;

    private readonly OrdersPayOrderService _pay;

    private readonly Label _summary = new()
    {
        Dock = DockStyle.Top,
        Height = 100
    };

    private readonly NumericUpDown _cash = new()
    {
        DecimalPlaces = 2,
        Maximum = 10000000000m,
        ThousandsSeparator = true,
        Width = 300
    };

    private readonly Label _change = new()
    {
        AutoSize = true,
        Margin = new Padding(12)
    };

    private long _total;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public long OrderId
    {
        get;
        set;
    }

    public BillingForm(OrdersGetOrderService read, OrdersPayOrderService pay)
    {
        _read = read;

        _pay = pay;

        this.ApplyBistroTheme("Cash payment");

        Size = new Size(650, 520);

        MinimumSize = new Size(600, 480);

        var content = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            Padding = new Padding(
            16)
        };

        content.Controls.Add(
            new Label
            {
                Text = "Cash received",
                AutoSize = true
            });
        content.Controls.Add(_cash);
        content.Controls.Add(_change);
        content.Controls.Add("Confirm cash payment".BistroButton((_, _) => Pay(), true));
        content.Controls.Add("Back to order".BistroButton((_, _) => Close()));

        Controls.Add(content);
        Controls.Add(_summary);

        content.BringToFront();

        _cash.ValueChanged += (_, _) => _change.Text = (long)(_cash.Value * 100) >= _total
            ? "Change: " + ((long)(_cash.Value * 100) - _total).Money()
            : "Cash shortfall: " + (_total - (long)(_cash.Value * 100)).Money();

        Load += (_, _) =>
        {
            var result = _read.GetOrder(OrderId);

            if (this.ShowFailure(result) || result.Data is not { } data)
                return;

            _total = data.TotalMinor;

            _summary.Text = $"Order #{OrderId}\nTotal due: {_total.Money()}\nCash only · tax 0%";

            _cash.Value = _total / 100m;
        };
    }

    private void Pay()
    {
        var result = _pay.PayOrder(new(OrderId, checked((long)(_cash.Value * 100))));

        if (this.ShowFailure(result) || result.Data is not { } receipt)
            return;

        MessageBox.Show(
            this,
            $"Receipt {receipt.Id}\nOrder #{receipt.OrderId}\nPaid: {receipt.TotalMinor.Money()}\nCash: {receipt.TenderedMinor.Money()}\nChange: {receipt.ChangeMinor.Money()}\nTable released.",
            "Payment recorded");

        DialogResult = DialogResult.OK;

        Close();
    }
}
