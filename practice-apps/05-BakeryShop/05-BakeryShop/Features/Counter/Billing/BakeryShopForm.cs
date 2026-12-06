using BakeryShop.Features.Counter.Billing;

namespace BakeryShop.Features.Business.BakeryShop;

public sealed class BakeryShopForm : Form
{
    private readonly BillingShowCounterService _show;

    private readonly IServiceScopeFactory _scopes;

    private readonly BakeryBanner _banner = new();

    private readonly TextBox _search = new()
    {
        PlaceholderText = "Search finished goods",
        AccessibleName = "Search finished goods",
        Width = 282
    };

    private readonly FlowLayoutPanel _filters = BakeryUi.Flow(scroll: false);

    private readonly FlowLayoutPanel _tiles = BakeryUi.Flow();

    private readonly DataGridView _cartView = BakeryUi.Grid("Current sale");

    private readonly Label _total = BakeryUi.Section("");

    private readonly Label _status = BakeryUi.Label("");

    private readonly Button _review;

    private readonly Button _less;

    private readonly Button _more;

    private readonly Dictionary<long, CartPick> _cart = [];

    private IReadOnlyList<BakeryProduct> _products = [];

    private string _category = "All goods";

    private bool _closed;

    private Guid _request;

    private long? _pendingTender;

    public BakeryShopForm(BillingShowCounterService show, IServiceScopeFactory scopes)
    {
        #region Arrange the image, menu and sale summary from the approved counter

        _show = show;

        _scopes = scopes;

        var counter = BakeryUi.Layout([-100], -66, -34);
        var menu = BakeryUi.Layout([152, 64, 48, -100]);
        menu.Margin = new Padding(0, 0, 13, 0);

        menu.Controls.Add(_banner, 0, 0);
        menu.Controls.Add(_filters, 0, 1);
        menu.Controls.Add(_search, 0, 2);
        menu.Controls.Add(_tiles, 0, 3);

        _filters.Controls.AddRange(
            new[] { "All goods" }
            .Concat(BakeryCatalog.Categories)
            .Select(
                name => BakeryUi.Button(
                name,
                (_, _) =>
            {
                _category = name;

                RenderMenu();
            }))
            .ToArray());

        _search.TextChanged += (_, _) => RenderMenu();

        var sale = BakeryUi.Layout([52, -100, 57, 51, 56, 59]);
        sale.BackColor = BakeryUi.Paper;
        sale.Padding = new Padding(13);

        sale.Controls.Add(BakeryUi.Section("Current sale"), 0, 0);
        sale.Controls.Add(_cartView, 0, 1);

        var quantities = BakeryUi.Layout([-100], -50, -50);

        _less = BakeryUi.Button("− Qty", (_, _) => AdjustSelection(-1));

        _more = BakeryUi.Button("+ Qty", (_, _) => AdjustSelection(1));

        _less.Dock = DockStyle.Fill;

        _more.Dock = DockStyle.Fill;

        quantities.Controls.Add(_less, 0, 0);
        quantities.Controls.Add(_more, 1, 0);

        sale.Controls.Add(quantities, 0, 2);

        _total.BackColor = BakeryUi.Harvest;
        _total.Padding = new Padding(8, 0, 0, 0);

        sale.Controls.Add(_total, 0, 3);
        sale.Controls.Add(_status, 0, 4);

        _review = BakeryUi.Button("Review cash payment", (_, _) => ReviewPayment(), true);
        _review.Dock = DockStyle.Fill;

        sale.Controls.Add(_review, 0, 5);

        counter.Controls.Add(menu, 0, 0);
        counter.Controls.Add(sale, 1, 0);

        Load += (_, _) =>
        {
            RefreshMenu();

            RenderCart();
        };

        _cartView.SelectionChanged += (_, _) => UpdateActions();

        FormClosing += ConfirmLeaving;

        BakeryUi.Page(this, "Bakery counter", counter, new Size(1220, 745), showTitle: false);

        #endregion
    }

    private void RefreshMenu()
    {
        #region Refresh prices, availability and whether the drawer is closed

        var result = _show.ShowCounter();

        if (this.ShowFailure(result))
            return;

        var menu = result.RequireData();

        _products = menu.Products;

        _closed = menu.IsClosed;

        _banner.ShowStatus(menu.Day + "  ·  " + (_closed ? "Drawer closed" : "Drawer open"));

        if (_closed)
            _status.Text = "Sales are locked for this date.";

        RenderMenu();

        #endregion
    }

    private void RenderMenu()
    {
        #region Render matching products with stock and sale prices

        foreach (var filter in _filters.Controls.OfType<Button>())
            filter.BackColor = filter.Text == _category ? BakeryUi.Harvest : BakeryUi.Paper;

        _tiles.SuspendLayout();

        while (_tiles.Controls.Count > 0)
            _tiles.Controls[0].Dispose();

        var matches = _products.Where(
            item => (_category == "All goods" || item.Category == _category)
            && item.Name.Contains(_search.Text.Trim(), StringComparison.OrdinalIgnoreCase));

        foreach (var item in matches)
        {
            var stock = item.Stock switch
            {
                0 => "Sold out",
                <= 3 => $"Low stock · {item.Stock:N0} left",
                _ => $"{item.Stock:N0} on hand"
            };
            var button = BakeryUi.Button($"{item.Name}\n{stock}\n{item.PriceMinor.Money()}", (_, _) => Change(item, 1));
            button.AccessibleName = $"Add {item.Name}";
            button.AutoSize = false;
            button.Size = new Size(260, 121);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Enabled = !_closed && !_pendingTender.HasValue && item.Stock > 0;

            _tiles.Controls.Add(button);
        }

        if (_tiles.Controls.Count == 0)
            _tiles.Controls.Add(
                new Label
                {
                    Text = "No matching goods.",
                    AutoSize = true
                });

        _tiles.ResumeLayout();

        #endregion
    }

    private void Change(BakeryProduct item, int delta)
    {
        #region Adjust a draft within the visible stock and cart limits

        if (_closed || _pendingTender.HasValue)
            return;

        _cart.TryGetValue(item.Id, out var line);

        var qty = (line?.Quantity ?? 0) + delta;

        if (qty > item.Stock || qty > 1000 || (line is null && _cart.Count >= 100))
        {
            _status.Text = "The sale has reached the available stock or quantity limit.";

            return;
        }

        if (qty <= 0)
            _cart.Remove(item.Id);
        else
            _cart[item.Id] = new(item.Id, line?.PriceMinor ?? item.PriceMinor, qty);

        _status.Text = "";

        RenderCart(item.Id);

        #endregion
    }

    private void AdjustSelection(int delta)
    {
        if (_cartView.CurrentRow?.DataBoundItem is CartRow selected
            && _products.FirstOrDefault(item => item.Id == selected.Id) is { } item)
            Change(item, delta);
    }

    private void RenderCart(long? selected = null)
    {
        #region Keep the sale total and selected item visible after updates

        var names = _products.ToDictionary(item => item.Id, item => item.Name);

        _cartView.DataSource = _cart
            .Values
            .Select(
            line => new CartRow(
            line.ProductId,
            names.GetValueOrDefault(line.ProductId, "Unavailable"),
            line.Quantity,
            (line.PriceMinor * line.Quantity).Money()))
            .ToList();

        if (_cartView.Columns["Id"] is { } id)
            id.Visible = false;

        if (_cartView.Columns["Item"] is { } itemColumn)
            itemColumn.FillWeight = 180;

        if (selected.HasValue)
            foreach (DataGridViewRow row in _cartView.Rows)
                if (row.DataBoundItem is CartRow item && item.Id == selected)
                    _cartView.CurrentCell = row.Cells["Item"];

        _total.Text = "Total due  " + _cart.Values.Sum(line => line.PriceMinor * line.Quantity).Money();

        UpdateActions();

        #endregion
    }

    private void UpdateActions()
    {
        var adjustable = !_closed && !_pendingTender.HasValue && _cartView.CurrentRow?.DataBoundItem is CartRow;

        _less.Enabled = adjustable;

        _more.Enabled = adjustable;

        _review.Enabled = _cart.Count != 0 && (!_closed || _pendingTender.HasValue);
        _review.Text = _pendingTender.HasValue ? "Retry pending payment" : "Review cash payment";
    }

    private void ReviewPayment()
    {
        #region Take payment and carry the exact request across an uncertain result

        if (!_pendingTender.HasValue)
            _request = Guid.NewGuid();

        using var scope = _scopes.CreateScope();
        var payment = scope.ServiceProvider.GetRequiredService<CashPaymentForm>();

        payment.BeginSale(_request, _cart.Values.ToArray(), _pendingTender);

        if (payment.ShowDialog(this) == DialogResult.OK)
        {
            _cart.Clear();

            _pendingTender = null;

            RefreshMenu();

            _status.Text = "Sale recorded.";
        }
        else
        {
            _pendingTender = payment.PendingTender;

            if (_pendingTender.HasValue)
                _status.Text = "Retry the same payment before editing the sale.";
            else if (payment.FailureCode == "CART_CHANGED")
                RefreshCart();
            else if (payment.FailureCode == "DAY_CLOSED")
                RefreshMenu();
        }

        RenderMenu();

        RenderCart();

        #endregion
    }

    private void RefreshCart()
    {
        #region Keep current items and require another review before payment

        RefreshMenu();

        var current = _products.ToDictionary(item => item.Id);

        foreach (var id in _cart.Keys.ToArray())
        {
            if (current.TryGetValue(id, out var item) && item.Stock > 0)
                _cart[id] = new(id, item.PriceMinor, (int)Math.Min(item.Stock, _cart[id].Quantity));
            else
                _cart.Remove(id);
        }

        _status.Text = _closed ? "Sales are locked for this date." : "Prices or stock changed. Review the refreshed sale.";

        #endregion
    }

    private void ConfirmLeaving(object? sender, FormClosingEventArgs e)
    {
        if (_pendingTender.HasValue && e.CloseReason == CloseReason.UserClosing)
            e.Cancel = MessageBox.Show(
                this,
                "The sale may already be recorded. Leave checkout without retrying this payment?",
                "Payment outcome uncertain",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes;
    }

    private sealed record CartRow(long Id, string Item, int Qty, string Total);
}
