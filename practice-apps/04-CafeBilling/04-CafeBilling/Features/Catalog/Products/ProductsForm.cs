namespace CafeBilling.Features.Catalog.Products;

public sealed class ProductsForm : Form
{
    private readonly ProductsShowProductsService _show;

    private readonly ProductsSaveVariantService _save;

    private readonly DataGridView _grid = CafeLook.Grid();

    private readonly TextBox _price = new()
    {
        Width = 115,
        AccessibleName = "Unit price"
    };

    private readonly CheckBox _available = new()
    {
        Text = "Available for sale",
        AutoSize = true
    };

    private readonly Label _status = new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft
    };

    private readonly Button _saveButton;

    public ProductsForm(ProductsShowProductsService show, ProductsSaveVariantService save)
    {
        #region Edit the price and availability of the selected size

        _show = show;

        _save = save;

        var panel = new TableLayoutPanel
        {
            RowCount = 3,
            ColumnCount = 1
        };

        panel.RowStyles.Add(new(SizeType.Percent, 100));
        panel.RowStyles.Add(new(SizeType.Absolute, 56));
        panel.RowStyles.Add(new(SizeType.Absolute, 38));

        var editor = CafeLook.Flow();

        _saveButton = CafeLook.Button("Save size", (_, _) => Save(), true);

        editor.Controls.AddRange(
            [new Label
        {
            Text = "Unit price",
            AutoSize = true
        }, _price, _available, _saveButton]);

        panel.Controls.Add(_grid, 0, 0);
        panel.Controls.Add(editor, 0, 1);
        panel.Controls.Add(_status, 0, 2);

        _grid.SelectionChanged += (_, _) => ReadSelection();

        _price.TextChanged += (_, _) => UpdateSave();

        Load += (_, _) => RefreshProducts();

        CafeLook.Apply(this, "Products", panel, new Size(750, 520));

        #endregion
    }

    private void RefreshProducts(long? selected = null)
    {
        #region Keep the selected variant after refreshing the grid

        var result = _show.ShowProducts();

        if (this.ShowCafeFailure(result))
            return;

        _grid.DataSource = result.RequireData().Select(variant => new ProductRow(variant)).ToList();

        if (selected.HasValue)
            foreach (DataGridViewRow row in _grid.Rows)
                if (row.DataBoundItem is ProductRow item && item.Variant.Id == selected)
                    _grid.CurrentCell = row.Cells["Product"];

        ReadSelection();

        #endregion
    }

    private void ReadSelection()
    {
        #region Load the chosen variant in the editor

        if (_grid.CurrentRow?.DataBoundItem is ProductRow row)
        {
            _price.Text = (row.Variant.PriceMinor / 100m).ToString("F2", CultureInfo.CurrentCulture);

            _available.Checked = row.Variant.Available == 1;
        }

        UpdateSave();

        #endregion
    }

    private void UpdateSave() => _saveButton.Enabled =
        _grid.CurrentRow?.DataBoundItem is ProductRow && _price.ReadCafeAmount() is > 0 and <= 100_000_000;

    private void Save()
    {
        #region Save through the owner-only product workflow

        if (_grid.CurrentRow?.DataBoundItem is not ProductRow row || _price.ReadCafeAmount() is not long price)
            return;

        var result = _save.SaveVariant(new(row.Variant.Id, price, _available.Checked));

        if (this.ShowCafeFailure(result))
            return;

        RefreshProducts(row.Variant.Id);

        _status.Text = row.Product + " " + row.Size + " saved.";

        #endregion
    }

    private sealed class ProductRow(CafeVariant variant)
    {
        internal CafeVariant Variant => variant;

        public string Product => variant.Product;

        public string Category => variant.Category;

        public string Size => variant.Size;

        public string Price => variant.PriceMinor.CafeMoney();

        public string Availability => variant.Available == 1 ? "Available" : "Paused";
    }
}
