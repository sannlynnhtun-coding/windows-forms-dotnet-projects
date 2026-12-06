namespace CafeBilling.Features.Business.CafeBilling;

public sealed class CafeBillingForm : Form
{
    private readonly BillingShowBillingService _read;

    private readonly IServiceProvider _services;

    private readonly TextBox _search = new()
    {
        PlaceholderText = "Search menu",
        AccessibleName = "Search menu",
        Width = 200
    };

    private readonly FlowLayoutPanel _categories = CafeLook.Flow();

    private readonly FlowLayoutPanel _menu = CafeLook.Flow();

    private readonly DataGridView _cartView = CafeLook.Grid();

    private readonly Button _review;

    private readonly Label _total = new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft
    };

    private readonly Label _status = new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft
    };

    private readonly Dictionary<long, CartSelection> _cart = [];

    private IReadOnlyList<CafeVariant> _catalog = [];

    private string _category = "All";

    private Guid _requestId;

    private long? _pendingTender;

    private bool _dayClosed;

    public CafeBillingForm(BillingShowBillingService read, IServiceProvider services)
    {
        #region Present menu tiles next to the persistent cart

        _read = read;

        _services = services;

        _review = CafeLook.Button("Review cash payment", (_, _) => ReviewPayment(), true);
        _review.Dock = DockStyle.Fill;

        var content = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 2
        };

        content.ColumnStyles.Add(new(SizeType.Percent, 100));
        content.ColumnStyles.Add(new(SizeType.Absolute, 340));

        content.RowStyles.Add(new(SizeType.Percent, 100));
        content.RowStyles.Add(new(SizeType.Absolute, 44));

        var catalogPanel = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(
            0,
            0,
            12,
            0)
        };

        catalogPanel.RowStyles.Add(new(SizeType.Absolute, 100));
        catalogPanel.RowStyles.Add(new(SizeType.Percent, 100));

        catalogPanel.Controls.Add(_categories, 0, 0);
        catalogPanel.Controls.Add(_menu, 0, 1);

        var cartPanel = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 5,
            Dock = DockStyle.Fill,
            BackColor = CafeLook.Paper,
            Padding = new Padding(
            12)
        };

        cartPanel.RowStyles.Add(new(SizeType.Absolute, 39));
        cartPanel.RowStyles.Add(new(SizeType.Percent, 100));
        cartPanel.RowStyles.Add(new(SizeType.Absolute, 70));
        cartPanel.RowStyles.Add(new(SizeType.Absolute, 36));
        cartPanel.RowStyles.Add(new(SizeType.Absolute, 50));

        var actions = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 1,
            Dock = DockStyle.Fill
        };

        actions.ColumnStyles.Add(new(SizeType.Percent, 50));
        actions.ColumnStyles.Add(new(SizeType.Percent, 50));

        var remove = CafeLook.Button("− Qty", (_, _) => ChangeQuantity(-1));
        var add = CafeLook.Button("+ Qty", (_, _) => ChangeQuantity(1));

        remove.AutoSize = false;

        add.AutoSize = false;

        remove.MinimumSize = Size.Empty;

        add.MinimumSize = Size.Empty;

        remove.Margin = new Padding(2);

        add.Margin = new Padding(2);

        remove.Dock = DockStyle.Fill;

        add.Dock = DockStyle.Fill;

        actions.Controls.Add(remove, 0, 0);
        actions.Controls.Add(add, 1, 0);

        cartPanel.Controls.Add(
            new Label
            {
                Text = "Current sale",
                Dock = DockStyle.Fill,
                Font = new Font(
            "Segoe UI",
            13,
            FontStyle.Bold)
            },
            0,
            0);
        cartPanel.Controls.Add(_cartView, 0, 1);
        cartPanel.Controls.Add(actions, 0, 2);
        cartPanel.Controls.Add(_total, 0, 3);
        cartPanel.Controls.Add(_review, 0, 4);

        content.Controls.Add(catalogPanel, 0, 0);
        content.Controls.Add(cartPanel, 1, 0);
        content.Controls.Add(_status, 0, 1);

        content.SetColumnSpan(_status, 2);

        _search.TextChanged += (_, _) => RenderMenu();

        FormClosing += (_, e) =>
        {
            if (_pendingTender.HasValue && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = MessageBox.Show(
                    this,
                    "The sale may already be recorded. Leave checkout and lose the ability to retry this request?",
                    "Payment outcome uncertain",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes;
            }
        };

        Load += (_, _) =>
        {
            RefreshCatalog();

            RenderCart();
        };

        CafeLook.Apply(this, "Counter billing", content);

        #endregion
    }

    private void RefreshCatalog()
    {
        #region Populate searchable variant choices

        var result = _read.ShowBilling();

        if (this.ShowCafeFailure(result))
            return;

        var menu = result.RequireData();

        _catalog = menu.Variants;

        _dayClosed = menu.IsClosed;

        if (_dayClosed)
            _status.Text = "Today is closed. New sales are locked.";

        foreach (var button in _categories.Controls.OfType<Button>().ToArray())
            button.Dispose();

        _categories.Controls.Clear();

        _categories.Controls.Add(_search);

        foreach (var category in _catalog.Select(item => item.Category).Distinct().Prepend("All"))
        {
            var choice = CafeLook.Button(
                category,
                (_, _) =>
            {
                _category = category;

                foreach (var button in _categories.Controls.OfType<Button>())
                    button.BackColor = button.Text == category ? CafeLook.Apricot : CafeLook.Paper;

                RenderMenu();
            });
            choice.BackColor = category == _category ? CafeLook.Apricot : CafeLook.Paper;

            _categories.Controls.Add(choice);
        }

        RenderMenu();

        #endregion
    }

    private void RenderMenu()
    {
        #region Render only the matching menu tiles

        while (_menu.Controls.Count > 0)
            _menu.Controls[0].Dispose();

        var groups = _catalog
            .Where(
                item => (_category == "All" || item.Category == _category)
                && item.Product.Contains(_search.Text.Trim(), StringComparison.OrdinalIgnoreCase))
            .GroupBy(
                item => new
                {
                    item.Product,
                    item.Category
                });

        foreach (var group in groups)
        {
            var choices = group.ToArray();
            var tile = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = choices.Length + 1,
                Size = new Size(298, 52 + choices.Length * 48),
                BackColor = CafeLook.Paper,
                Padding = new Padding(8),
                Margin = new Padding(0, 0, 6, 8)
            };

            tile.RowStyles.Add(new(SizeType.Percent, 100f / tile.RowCount));

            var title = new Label
            {
                Text = group.Key.Product,
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            tile.Controls.Add(title, 0, 0);

            for (var index = 0; index < choices.Length; index++)
            {
                var item = choices[index];
                var size = CafeLook.Button(item.Size + "  ·  " + item.PriceMinor.CafeMoney(), (_, _) => Add(item));
                size.AccessibleName = item.Product + " " + item.Size;
                size.Enabled = item.Available == 1 && !_dayClosed;
                size.Font = new Font("Segoe UI", 9);
                size.AutoSize = false;
                size.MinimumSize = Size.Empty;
                size.Margin = new Padding(2);
                size.Padding = Padding.Empty;
                size.Dock = DockStyle.Fill;

                tile.RowStyles.Add(new(SizeType.Percent, 100f / tile.RowCount));

                tile.Controls.Add(size, 0, index + 1);
            }

            _menu.Controls.Add(tile);
        }

        if (_menu.Controls.Count == 0)
            _menu.Controls.Add(
                new Label
                {
                    Text = "No matching items.",
                    AutoSize = true
                });

        #endregion
    }

    private void Add(CafeVariant item)
    {
        #region Update the draft cart within supported limits

        if (_pendingTender.HasValue)
        {
            _status.Text = "Retry the pending payment before editing the cart.";

            return;
        }

        var quantity = _cart.TryGetValue(item.Id, out var line) ? line.Quantity : 0;

        if (quantity >= 1000 || (quantity == 0 && _cart.Count >= 100))
        {
            _status.Text = "The cart has reached its quantity limit.";

            return;
        }

        _cart[item.Id] = new(item.Id, quantity + 1, item.PriceMinor);

        _status.Text = item.Product + " " + item.Size + " added.";

        RenderCart();

        #endregion
    }

    private void ChangeQuantity(int delta)
    {
        #region Adjust or remove a selected draft line

        if (_pendingTender.HasValue || _cartView.CurrentRow?.DataBoundItem is not CartDisplay selected)
            return;

        var line = _cart[selected.Id];
        var quantity = line.Quantity + delta;

        if (quantity == 0)
            _cart.Remove(selected.Id);
        else if (quantity <= 1000)
            _cart[selected.Id] = line with
            {
                Quantity = quantity
            };

        RenderCart(selected.Id);

        #endregion
    }

    private void RenderCart(long? selectedId = null)
    {
        #region Show the current draft and its total

        var catalog = _catalog.ToDictionary(item => item.Id);

        _cartView.DataSource = _cart
            .Values
            .Select(
            line =>
        {
            var item = catalog[line.VariantId];

            return new CartDisplay(
                item.Id,
                item.Product + " " + item.Size,
                line.Quantity,
                (line.PriceMinor * line.Quantity).CafeMoney());
        })
            .ToList();

        if (_cartView.Columns["Id"] is { } id)
            id.Visible = false;

        if (_cartView.Columns["Item"] is { } itemColumn)
            itemColumn.FillWeight = 175;

        if (selectedId.HasValue)
            foreach (DataGridViewRow row in _cartView.Rows)
                if (row.DataBoundItem is CartDisplay line && line.Id == selectedId)
                    _cartView.CurrentCell = row.Cells["Item"];

        var amount = _cart.Values.Sum(line => line.PriceMinor * line.Quantity);

        _total.Text = "Total  " + amount.CafeMoney();

        _review.Enabled = _cart.Count > 0 && (!_dayClosed || _pendingTender.HasValue);
        _review.Text = _pendingTender.HasValue ? "Retry pending payment" : "Review cash payment";

        #endregion
    }

    private void ReviewPayment()
    {
        #region Finish checkout or refresh a stale cart

        if (!_pendingTender.HasValue)
            _requestId = Guid.NewGuid();

        using var payment = _services.GetRequiredService<CashPaymentForm>();

        payment.SetSale(_requestId, _cart.Values.ToArray(), _pendingTender);

        if (payment.ShowDialog(this) == DialogResult.OK)
        {
            _pendingTender = null;

            _cart.Clear();

            _status.Text = "Sale recorded. Ready for the next order.";
        }
        else
        {
            _pendingTender = payment.PendingTender();

            var failure = payment.FailureCode();

            if (_pendingTender.HasValue)
                _status.Text = "Payment outcome is uncertain. Retry the pending payment.";
            else if (failure == "DAY_CLOSED")
                RefreshCatalog();
            else if (failure == "CART_CHANGED")
            {
                RefreshCatalog();

                var current = _catalog.ToDictionary(item => item.Id);

                foreach (var id in _cart.Keys.ToArray())
                {
                    if (current.TryGetValue(id, out var item) && item.Available == 1)
                        _cart[id] = _cart[id] with
                        {
                            PriceMinor = item.PriceMinor
                        };
                    else
                        _cart.Remove(id);
                }

                _status.Text = "Cart refreshed. Review prices and availability before retrying.";
            }
        }

        RenderCart();

        #endregion
    }

    private sealed record CartDisplay(long Id, string Item, int Qty, string Total);
}
