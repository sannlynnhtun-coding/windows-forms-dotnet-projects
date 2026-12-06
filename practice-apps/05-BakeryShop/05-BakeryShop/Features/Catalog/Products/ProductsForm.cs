namespace BakeryShop.Features.Catalog.Products;

public sealed class ProductsForm : Form
{
    private readonly ProductsShowProductsService _show;

    private readonly ProductsSaveProductService _save;

    private readonly DataGridView _catalog = BakeryUi.Grid("Product catalog");

    private readonly TextBox _name = new()
    {
        MaxLength = 60
    };

    private readonly ComboBox _category = BakeryUi.Choice();

    private readonly TextBox _price = new();

    private readonly TextBox _shelf = new()
    {
        MaxLength = 80
    };

    private readonly CheckBox _active = new()
    {
        Text = "Available for sale",
        AutoSize = true
    };

    private readonly Label _status = BakeryUi.Feedback();

    private long? _productId;

    public ProductsForm(ProductsShowProductsService show, ProductsSaveProductService save)
    {
        #region Pair the owner catalog with a product editor

        _show = show;

        _save = save;

        var screen = BakeryUi.Layout([-100], -58, -42);
        var list = BakeryUi.Layout([64, -100]);
        var actions = BakeryUi.Flow(scroll: false);

        actions.Controls.AddRange(
            [
            BakeryUi.Button("New product", (_, _) => Edit(null)),
            BakeryUi.Button("Edit selected", (_, _) => EditSelection())
        ]);

        list.Controls.Add(actions, 0, 0);
        list.Controls.Add(_catalog, 0, 1);

        _catalog.CellDoubleClick += (_, args) =>
        {
            if (args.RowIndex >= 0)
                EditSelection();
        };

        screen.Controls.Add(BakeryUi.Card("Catalog", list), 0, 0);

        var fields = BakeryUi.Fields();

        _category.DataSource = BakeryCatalog.Categories;

        fields.AddField("Product name", _name);

        fields.AddField("Category", _category);

        fields.AddField("Unit price", _price);

        fields.AddField("Shelf-life note", _shelf);

        fields.Controls.AddRange([_active, BakeryUi.Button("Save product", (_, _) => Save(), true), _status]);

        screen.Controls.Add(BakeryUi.Card("Product details", fields), 1, 0);

        Load += (_, _) =>
        {
            RefreshProducts();

            Edit(null);
        };

        BakeryUi.Page(this, "Products", screen, new Size(1150, 775));

        #endregion
    }

    private void EditSelection()
    {
        if (_catalog.CurrentRow?.DataBoundItem is CatalogRow row)
            Edit(row.Entry);
    }

    private void Edit(BakeryProduct? product)
    {
        #region Set editor fields for a new or selected product

        _productId = product?.Id;

        _name.Text = product?.Name ?? "";

        _category.SelectedItem = product?.Category ?? BakeryCatalog.Categories[0];

        _price.Text = product is null ? "" : (product.PriceMinor / 100m).ToString("F2", CultureInfo.CurrentCulture);

        _shelf.Text = product?.ShelfLife ?? "";

        _active.Checked = product is null || product.Active == 1;

        _status.Text = product is null ? "New product" : "Editing " + product.Name;

        _name.Focus();

        #endregion
    }

    private void RefreshProducts()
    {
        var result = _show.ShowProducts();

        if (this.ShowFailure(result))
            return;

        _catalog.DataSource = result.RequireData().Select(product => new CatalogRow(product)).ToList();

        if (_catalog.Columns["Name"] is { } name)
            name.FillWeight = 165;
    }

    private void Save()
    {
        #region Save editable fields and refresh the catalog

        var result = _save.SaveProduct(
            new(
            _productId,
            _name.Text,
            (string?)_category.SelectedItem ?? "",
            _price.ReadMoney() ?? 0,
            _shelf.Text,
            _active.Checked));

        if (this.ShowFailure(result))
            return;

        var saved = result.RequireData();

        RefreshProducts();

        Edit(saved);

        _status.Text = saved.Name + " saved.";

        #endregion
    }

    private sealed class CatalogRow(BakeryProduct item)
    {
        internal BakeryProduct Entry => item;

        public string Name => item.Name;

        public string Category => item.Category;

        public string Price => item.PriceMinor.Money();

        public long Stock => item.Stock;

        public string Availability => item.Active == 1 ? "Available" : "Paused";
    }
}
