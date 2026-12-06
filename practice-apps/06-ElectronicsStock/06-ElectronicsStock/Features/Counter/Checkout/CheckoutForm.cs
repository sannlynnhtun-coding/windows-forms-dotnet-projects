namespace ElectronicsStock.Features.Counter.Checkout;

public sealed class CheckoutForm : Form
{
    private readonly CheckoutShowCheckoutService _catalog;

    private readonly CheckoutShowAvailableDevicesService _devices;

    private readonly CheckoutCompleteSaleService _sale;

    private readonly DataGridView _products = TechHubUi.Grid(("Product", 42), ("Available", 16), ("Price", 19));

    private readonly DataGridView _lines = TechHubUi.Grid(("Item", 40), ("Device / qty", 38), ("Amount", 22));

    private readonly TextBox _search = new()
    {
        PlaceholderText = "Search name, model or SKU"
    };

    private readonly ComboBox _category = TechHubUi.Choices(["All categories", .. StockRules.Categories]);

    private readonly Label _count = TechHubUi.Text("0 items", color: TechHubUi.Muted);

    private readonly Label _total = TechHubUi.Text("0.00", 20, true);

    private readonly Label _status = TechHubUi.Status();

    private readonly Button _increase = TechHubUi.Button("+");

    private readonly Button _decrease = TechHubUi.Button("−");

    private readonly Button _remove = TechHubUi.Button("Remove");

    private readonly Button _payment = TechHubUi.Button("Take cash payment", primary: true);

    private readonly List<DraftLine> _cart = [];

    private IReadOnlyList<StockProduct> _items = [];

    private CheckoutRequest? _pendingPayment;

    public CheckoutForm(
        CheckoutShowCheckoutService catalog,
        CheckoutShowAvailableDevicesService devices,
        CheckoutCompleteSaleService sale)
    {
        #region Build the catalog and persistent sale summary

        _catalog = catalog;

        _devices = devices;

        _sale = sale;

        TechHubUi.SetTheme(this, "Serial checkout", new(1040, 660));

        var page = TechHubUi.Stack();

        TechHubUi.AddRow(
            page,
            new TechHubBanner("Serial checkout", "Assign the device identifier, then collect payment."),
            SizeType.Absolute,
            146);

        var catalogPanel = TechHubUi.Stack(card: true);

        TechHubUi.AddRow(catalogPanel, TechHubUi.Text("Product catalog", 16, true));

        TechHubUi.AddRow(catalogPanel, TechHubUi.Text("Browse stock by product, model or SKU.", color: TechHubUi.Muted));

        var searchField = TechHubUi.Stack();
        var categoryField = TechHubUi.Stack();

        TechHubUi.AddField(searchField, "Find product", _search);

        TechHubUi.AddField(categoryField, "Category", _category);

        TechHubUi.AddRow(catalogPanel, TechHubUi.Columns(68, searchField, categoryField), SizeType.Absolute, 65);

        _products.AccessibleName = "Product catalog";

        _products.Columns.Add(
            new DataGridViewButtonColumn
            {
                HeaderText = "Action",
                FlatStyle = FlatStyle.Flat,
                MinimumWidth = 92,
                FillWeight = 26
            });

        _products.CellContentClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 3 && _products.Rows[e.RowIndex].Tag is StockProduct product)
                AddProduct(product);
        };

        TechHubUi.AddRow(catalogPanel, _products, SizeType.Percent, 100);

        var salePanel = TechHubUi.Stack(card: true);

        _lines.AccessibleName = "Current sale items";

        _lines.Columns[1].MinimumWidth = 118;

        TechHubUi.AddRow(salePanel, TechHubUi.Text("Current sale", 16, true));

        TechHubUi.AddRow(salePanel, _count);

        TechHubUi.AddRow(salePanel, _lines, SizeType.Percent, 100);

        _increase.AccessibleName = "Increase quantity";

        _decrease.AccessibleName = "Decrease quantity";

        TechHubUi.AddRow(salePanel, TechHubUi.Actions(_decrease, _increase, _remove));

        TechHubUi.AddRow(salePanel, TechHubUi.Text("Total due", 10, true));

        TechHubUi.AddRow(salePanel, _total);

        _payment.Dock = DockStyle.Fill;

        TechHubUi.AddRow(salePanel, _payment);

        TechHubUi.AddRow(
            page,
            TechHubUi.Columns(62, TechHubUi.Card(catalogPanel), TechHubUi.Card(salePanel)),
            SizeType.Percent,
            100);

        TechHubUi.AddRow(page, _status);

        Controls.Add(page);

        _search.TextChanged += (_, _) => RenderCatalog();

        _category.SelectedIndexChanged += (_, _) => RenderCatalog();

        _lines.SelectionChanged += (_, _) => UpdateActions();

        _increase.Click += (_, _) => ChangeQuantity(1);

        _decrease.Click += (_, _) => ChangeQuantity(-1);

        _remove.Click += (_, _) => RemoveSelection();

        _payment.Click += (_, _) => TakePayment();

        VisibleChanged += (_, _) =>
        {
            if (Visible)
                ReloadCatalog();
        };

        RenderCart();

        #endregion
    }

    private void ReloadCatalog()
    {
        var result = _catalog.ShowCheckout();

        if (result.Data is not { } response)
        {
            _items = [];

            RenderCatalog();

            TechHubUi.SetStatus(_status, result.Error!.Reason, true);

            return;
        }

        _items = response.Products;

        RenderCatalog();
    }

    private void RenderCatalog()
    {
        _products.Rows.Clear();

        var query = _search.Text.Trim();

        foreach (var product in _items)
        {
            if (_category.SelectedIndex > 0 && !Equals(product.Category, _category.SelectedItem))
                continue;

            if (!new[] { product.Name, product.Sku, product.Brand, product.Model }
                .Any(value => value.Contains(query, StringComparison.OrdinalIgnoreCase)))
                continue;

            var action = product.Available == 0 ? "Out of stock" : product.Tracking == "None" ? "Add to sale" : "Assign device";

            TechHubUi.GridRow(
                _products,
                product,
                $"{product.Name}  ·  {product.Sku}",
                product.Available,
                TechHubUi.Money(product.PriceMinor),
                _pendingPayment is null ? action : "Payment pending");
        }

        _products.ClearSelection();
    }

    private void AddProduct(StockProduct product)
    {
        if (_pendingPayment is not null)
            return;

        if (product.Available == 0)
        {
            TechHubUi.SetStatus(_status, "This product is out of stock.", true);

            return;
        }

        if (product.Tracking == "None")
        {
            var existing = _cart.Find(line => line.Product.Sku == product.Sku && line.Identifier is null);

            if (existing is not null)
            {
                SetQuantity(existing, existing.Quantity + 1);

                return;
            }
        }

        if (_cart.Count >= 100)
        {
            TechHubUi.SetStatus(_status, "This sale already has 100 lines.", true);

            return;
        }

        string? identifier = null;

        if (product.Tracking != "None")
        {
            var result = _devices.ShowAvailableDevices(new(product.Sku));

            if (result.Data is not { } response)
            {
                TechHubUi.SetStatus(_status, result.Error!.Reason, true);

                return;
            }

            var reserved = _cart
                .Where(line => line.Product.Sku == product.Sku)
                .Select(line => line.Identifier)
                .OfType<string>();
            var choices = response.Identifiers.Except(reserved, StringComparer.Ordinal).ToList();

            if (choices.Count == 0)
            {
                TechHubUi.SetStatus(_status, "No unassigned devices are available for this product.", true);

                return;
            }

            using var picker = new AssignDeviceForm(product, choices);

            if (picker.ShowDialog(this) != DialogResult.OK || picker.Identifier is not { } selected)
                return;

            identifier = selected;
        }

        var added = new DraftLine(product, identifier, 1);

        _cart.Add(added);

        TechHubUi.SetStatus(_status, "");

        RenderCart(added);
    }

    private long TotalMinor => _cart.Sum(line => line.Quantity * line.Product.PriceMinor);

    private DraftLine? Selection => _lines.CurrentRow?.Tag as DraftLine;

    private void RenderCart(DraftLine? selected = null)
    {
        _lines.Rows.Clear();

        foreach (var line in _cart)
        {
            TechHubUi.GridRow(
                _lines,
                line,
                line.Product.Name,
                line.Identifier ?? line.Quantity.ToString(),
                TechHubUi.Money(line.Quantity * line.Product.PriceMinor));

            if (ReferenceEquals(line, selected))
                _lines.CurrentCell = _lines.Rows[^1].Cells[0];
        }

        var count = _cart.Sum(line => line.Quantity);

        _count.Text = count == 1 ? "1 item" : $"{count} items";

        _total.Text = TechHubUi.Money(TotalMinor);

        UpdateActions();
    }

    private void UpdateActions()
    {
        var line = Selection;
        var canEdit = _pendingPayment is null;

        _remove.Enabled = canEdit && line is not null;

        _decrease.Enabled = canEdit && line is { Identifier: null };

        _increase.Enabled = canEdit && line is { Identifier: null }
            && line.Quantity < Math.Min(
            line.Product.Available,
            1000);

        _payment.Enabled = _cart.Count > 0;
        _payment.Text = canEdit ? "Take cash payment" : "Retry cash payment";
    }

    private void ChangeQuantity(long step)
    {
        if (_pendingPayment is null && Selection is { Identifier: null } line)
            SetQuantity(line, line.Quantity + step);
    }

    private void SetQuantity(DraftLine line, long quantity)
    {
        if (quantity > Math.Min(line.Product.Available, 1000))
        {
            TechHubUi.SetStatus(_status, "The requested quantity exceeds available stock or the sale limit.", true);

            return;
        }

        if (quantity < 1)
            _cart.Remove(line);
        else
            line.Quantity = quantity;

        TechHubUi.SetStatus(_status, "");

        RenderCart(line);
    }

    private void RemoveSelection()
    {
        if (_pendingPayment is not null || Selection is not { } line)
            return;

        _cart.Remove(line);

        TechHubUi.SetStatus(_status, "");

        RenderCart();
    }

    private void TakePayment()
    {
        #region Keep one attempt while retrying and refresh a rejected draft

        if (_cart.Count == 0)
            return;

        var picks = _cart
            .Select(
            line => new CheckoutPick(
            line.Product.Sku,
            line.Identifier,
            line.Quantity,
            line.Product.PriceMinor))
            .ToArray();
        using var payment = new CashPaymentForm(_sale, picks, TotalMinor, _pendingPayment);
        var outcome = payment.ShowDialog(this);

        _pendingPayment = payment.PendingPayment;

        if (payment.CartChanged)
        {
            RefreshDraft();

            return;
        }

        if (outcome == DialogResult.OK && payment.Receipt is { } receipt)
        {
            _cart.Clear();

            ReloadCatalog();

            TechHubUi.SetStatus(_status, $"Sale {receipt.Receipt.Number} recorded.");

            RenderCart();

            using var confirmation = new ReceiptForm(receipt);

            confirmation.ShowDialog(this);

            return;
        }

        RenderCatalog();

        RenderCart();

        if (_pendingPayment is not null)
            TechHubUi.SetStatus(
                _status,
                "Payment confirmation is pending. Use Retry cash payment to check the same attempt.",
                true);

        #endregion
    }

    private void RefreshDraft()
    {
        var result = _catalog.ShowCheckout();

        if (result.Data is not { } response)
        {
            TechHubUi.SetStatus(_status, result.Error!.Reason, true);

            return;
        }

        var refreshed = new List<DraftLine>();

        foreach (var line in _cart)
        {
            var product = response.Products.FirstOrDefault(item => item.Sku == line.Product.Sku);

            if (product is null || product.Available == 0 || product.Tracking != line.Product.Tracking)
                continue;

            if (line.Identifier is not null)
            {
                var availability = _devices.ShowAvailableDevices(new(product.Sku));

                if (availability.Data is not { } devices)
                {
                    TechHubUi.SetStatus(_status, availability.Error!.Reason, true);

                    return;
                }

                if (!devices.Identifiers.Contains(line.Identifier, StringComparer.Ordinal))
                    continue;
            }

            refreshed.Add(new(product, line.Identifier, Math.Min(line.Quantity, product.Available)));
        }

        _items = response.Products;

        _cart.Clear();

        _cart.AddRange(refreshed);

        RenderCatalog();

        RenderCart();

        TechHubUi.SetStatus(_status, "Stock or prices changed. Review the updated sale before taking payment.", true);
    }

    private sealed class DraftLine(StockProduct product, string? identifier, long quantity)
    {
        internal StockProduct Product
        {
            get;
        } = product;

        internal string? Identifier
        {
            get;
        } = identifier;

        internal long Quantity
        {
            get;
            set;
        } = quantity;
    }
}
