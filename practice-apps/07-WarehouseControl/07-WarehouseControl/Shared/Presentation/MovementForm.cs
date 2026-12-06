namespace WarehouseControl.Shared.Presentation;

public abstract class MovementForm : Form
{
    private readonly InventoryCatalog _catalog;

    private readonly MovementKind _kind;

    private readonly ComboBox _product = DocklineUi.Choices();

    private readonly ComboBox _from = DocklineUi.Choices();

    private readonly ComboBox _to = DocklineUi.Choices();

    private readonly ComboBox _receiptType = DocklineUi.Choices("Purchase order", "Direct receipt");

    private readonly TextBox _quantity = new()
    {
        PlaceholderText = "0"
    };

    private readonly TextBox _reference = new()
    {
        MaxLength = 40
    };

    private readonly TextBox _reason = new()
    {
        Multiline = true,
        Height = 75,
        MaxLength = 140
    };

    private readonly DataGridView _balances = DocklineUi.Grid(
        "Balance preview",
        ("Location", 50),
        ("On hand", 23),
        ("After posting", 27));

    private readonly Label _feedback = DocklineUi.Text("");

    private readonly Label _productName = DocklineUi.Text("", color: DocklineUi.Muted);

    private readonly Button _reviewButton;

    private readonly string _reviewLabel;

    private readonly Control _entry;

    private TableLayoutPanel? _referenceField;

    private InventorySnapshot? _stock;

    private MovementReview? _pending;

    private bool _loading;

    protected MovementForm(
        InventoryCatalog catalog,
        MovementKind kind,
        string title,
        string entryTitle,
        string description)
    {
        #region Build the entry and balance review panels for this movement

        _catalog = catalog;

        _kind = kind;

        DocklineUi.Theme(this, title, new(990, 650));

        var page = DocklineUi.Page(title, description);
        var form = DocklineUi.Stack(card: true);

        _entry = form;

        DocklineUi.AddRow(form, DocklineUi.Text(entryTitle, 22, true));

        _product.DisplayMember = nameof(WarehouseProduct.Display);

        _from.DisplayMember = nameof(WarehouseLocation.Display);

        _to.DisplayMember = nameof(WarehouseLocation.Display);

        DocklineUi.AddRow(form, DocklineUi.Field("Product", _product));

        if (kind == MovementKind.Transfer)
        {
            DocklineUi.AddRow(
                form,
                DocklineUi.Columns(
                50,
                DocklineUi.Field("From location", _from),
                DocklineUi.Field("To location", _to)),
                SizeType.Absolute,
                68);
        }
        else if (kind == MovementKind.Receipt)
            DocklineUi.AddRow(form, DocklineUi.Field("To location", _to));
        else
            DocklineUi.AddRow(form, DocklineUi.Field(kind == MovementKind.Count ? "Location" : "From location", _from));

        var quantity = DocklineUi.Field(kind == MovementKind.Count ? "Observed count" : "Quantity", _quantity);

        if (kind == MovementKind.Receipt)
        {
            DocklineUi.AddRow(
                form,
                DocklineUi.Columns(50, quantity, DocklineUi.Field("Receipt type", _receiptType)),
                SizeType.Absolute,
                68);
        }
        else
            DocklineUi.AddRow(form, quantity);

        if (kind == MovementKind.Count)
            DocklineUi.AddRow(form, DocklineUi.Field("Adjustment reason", _reason));
        else
        {
            _referenceField = DocklineUi.Field("Reference", _reference);

            DocklineUi.AddRow(form, _referenceField);

            UpdateReference();
        }

        _reviewLabel = kind == MovementKind.Count ? "Review adjustment" : "Review movement";

        _reviewButton = DocklineUi.Button(_reviewLabel, primary: true);
        _reviewButton.Click += (_, _) => ReviewAndPost();

        DocklineUi.AddRow(form, DocklineUi.Actions(_reviewButton));

        DocklineUi.AddRow(form, _feedback);

        var summary = DocklineUi.Stack(card: true);

        DocklineUi.AddRow(summary, DocklineUi.Text("Balance preview", 22, true));

        DocklineUi.AddRow(summary, _productName);

        DocklineUi.RightAlign(_balances, 1, 2);

        DocklineUi.AddRow(summary, _balances, SizeType.Percent, 100);

        DocklineUi.AddRow(
            page,
            DocklineUi.Columns(53, DocklineUi.Card(form), DocklineUi.Card(summary)),
            SizeType.Percent,
            100);

        Controls.Add(page);

        foreach (var selector in new[] { _product, _from, _to })
            selector.SelectedIndexChanged += (_, _) => RenderBalances();

        _receiptType.SelectedIndexChanged += (_, _) => UpdateReference();

        VisibleChanged += (_, _) =>
        {
            if (Visible && _pending is null)
                Reload();
        };

        #endregion
    }

    protected abstract Result<MovementReview> Review(MovementDraft draft);

    protected abstract Result<PostedMovement> Post(MovementReview review);

    private void Reload()
    {
        #region Refresh current balances and active choices for the form

        try
        {
            var read = _catalog.Read();

            if (read.Data is not { } snapshot)
            {
                _reviewButton.Enabled = false;

                DocklineUi.Status(_feedback, read.Error!.Reason, true);

                return;
            }

            _stock = snapshot;

            _loading = true;

            try
            {
                var products = snapshot.Products.Where(product => product.Active).ToArray();
                var bins = snapshot.Locations.Where(bin => bin.Active).ToArray();

                SelectProduct(products);

                SetLocations(_from, bins, _kind == MovementKind.Transfer ? "RCV-01" : "A-01");

                SetLocations(_to, bins, _kind == MovementKind.Receipt ? "RCV-01" : "A-01");

                _reviewButton.Enabled = products.Length > 0 && bins.Length > 0;
            }
            finally
            {
                _loading = false;
            }

            RenderBalances();

            DocklineUi.Status(
                _feedback,
                _reviewButton.Enabled ? "" : "Activate a product and a location before posting.");
        }
        catch (SqliteException error)
        {
            _reviewButton.Enabled = false;

            _balances.Rows.Clear();

            DocklineUi.StorageError(_feedback, "Load movement", error);
        }

        #endregion
    }

    private void SelectProduct(WarehouseProduct[] products)
    {
        var selected = (_product.SelectedItem as WarehouseProduct)?.Sku ?? "SEAL-48";

        _product.Items.Clear();

        _product.Items.AddRange(products);

        _product.SelectedItem = products.FirstOrDefault(item => item.Sku == selected) ?? products.FirstOrDefault();
    }

    private static void SetLocations(ComboBox combo, WarehouseLocation[] bins, string defaultCode)
    {
        var selected = (combo.SelectedItem as WarehouseLocation)?.Code ?? defaultCode;

        combo.Items.Clear();

        combo.Items.AddRange(bins);

        combo.SelectedItem = bins.FirstOrDefault(bin => bin.Code == selected) ?? bins.FirstOrDefault();
    }

    private void UpdateReference()
    {
        if (_referenceField is null)
            return;

        var name = _kind == MovementKind.Issue ? "Order reference" :
            _kind == MovementKind.Receipt && _receiptType.SelectedIndex == 0 ? "Purchase order reference" : "Reference (optional)";

        _referenceField.Controls.OfType<Label>().Single().Text = name;

        _reference.AccessibleName = name;
    }

    private void RenderBalances(MovementReview? review = null)
    {
        if (_loading)
            return;

        _balances.Rows.Clear();

        var product = _product.SelectedItem as WarehouseProduct;

        _productName.Text = product?.Display ?? "Choose a product to see its balance.";

        if (_stock is null || product is null)
            return;

        var selected = _kind switch
        {
            MovementKind.Receipt => new[] { _to.SelectedItem },
            MovementKind.Transfer => new[] { _from.SelectedItem, _to.SelectedItem },
            _ => new[] { _from.SelectedItem }
        };

        foreach (var bin in selected.OfType<WarehouseLocation>().Distinct())
        {
            var current = _stock.Balances.FirstOrDefault(row => row.Bin == bin.Code && row.Sku == product.Sku)?.Quantity ?? 0;
            var change = review?.Changes.FirstOrDefault(row => row.Bin == bin.Code);

            DocklineUi.Row(
                _balances,
                null,
                bin.Display,
                DocklineUi.Number(change?.Before ?? current),
                change is null ? "—" : DocklineUi.Number(change.After));
        }

        _balances.ClearSelection();
    }

    private void ReviewAndPost()
    {
        #region Review the selected movement or retry an unconfirmed posting

        if (_pending is { } pending)
        {
            PostMovement(pending);

            return;
        }

        var draft = new MovementDraft(
            (_product.SelectedItem as WarehouseProduct)?.Sku ?? "",
            (_from.SelectedItem as WarehouseLocation)?.Code,
            (_to.SelectedItem as WarehouseLocation)?.Code,
            _quantity.Text,
            _receiptType.SelectedIndex == 0,
            _reference.Text,
            _reason.Text);

        try
        {
            var reviewed = Review(draft);

            if (reviewed.Data is not { } movement)
            {
                DocklineUi.Status(_feedback, reviewed.Error!.Reason, true);

                return;
            }

            DocklineUi.Status(_feedback, "");

            RenderBalances(movement);

            using var dialog = new ReviewMovementForm(movement);
            var action = dialog.ShowDialog(this);

            RenderBalances();

            if (action == DialogResult.OK)
                PostMovement(movement);
        }
        catch (SqliteException error)
        {
            DocklineUi.StorageError(_feedback, "Review movement", error);
        }

        #endregion
    }

    private void PostMovement(MovementReview movement)
    {
        #region Save the reviewed attempt and show its resulting balances

        try
        {
            var result = Post(movement);

            SetPending(null);

            if (result.Data is not { } posted)
            {
                Reload();

                DocklineUi.Status(_feedback, result.Error!.Reason, true);

                return;
            }

            _quantity.Clear();

            _reference.Clear();

            _reason.Clear();

            Reload();

            var balances = string.Join(
                " · ",
                posted.Changes.Select(
                change =>
                $"{change.Bin} now has {DocklineUi.Number(change.After)} pcs"));

            DocklineUi.Status(_feedback, $"{DocklineUi.Kind(posted.Kind)} {posted.Number} posted. {balances}.");
        }
        catch (SqliteException error)
        {
            Trace.TraceError(
                "Post movement {0} could not be confirmed. Turso error {1}",
                movement.OperationKey,
                error.SqliteErrorCode);

            SetPending(movement);

            DocklineUi.Status(_feedback, "Posting could not be confirmed. Retry the same movement.", true);
        }

        #endregion
    }

    private void SetPending(MovementReview? movement)
    {
        _pending = movement;

        // Keep the original attempt and its inputs available after an ambiguous database error.
        foreach (Control field in _entry.Controls)
        {
            if (field is TableLayoutPanel)
                field.Enabled = movement is null;
        }

        _reviewButton.Text = movement is null ? _reviewLabel : "Retry posting";
    }
}
