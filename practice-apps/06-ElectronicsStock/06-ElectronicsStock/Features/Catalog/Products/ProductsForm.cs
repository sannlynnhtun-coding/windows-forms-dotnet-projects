namespace ElectronicsStock.Features.Catalog.Products;

public sealed class ProductsForm : Form
{
    private readonly ProductsShowProductsService _show;

    private readonly ProductsSaveProductService _save;

    private readonly DataGridView _items = TechHubUi.Grid(
        ("Product", 30),
        ("SKU", 15),
        ("Tracking", 13),
        ("Warranty", 14),
        ("Price", 13),
        ("Status", 15));

    private readonly Label _status = TechHubUi.Status();

    public ProductsForm(ProductsShowProductsService show, ProductsSaveProductService save)
    {
        _show = show;

        _save = save;

        TechHubUi.SetTheme(this, "Products", new(1040, 660));

        var page = TechHubUi.Page("Products", "Manage catalog details, prices and warranty terms for future sales.");
        var card = TechHubUi.Stack(card: true);
        var add = TechHubUi.Button("Add product", primary: true);
        var edit = TechHubUi.Button("Edit product");
        edit.Enabled = false;

        _items.SelectionChanged += (_, _) => edit.Enabled = _items.CurrentRow?.Tag is StockProduct;

        add.Click += (_, _) => Edit(null);

        edit.Click += (_, _) =>
        {
            if (_items.CurrentRow?.Tag is StockProduct product)
                Edit(product);
        };

        _items.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && _items.Rows[e.RowIndex].Tag is StockProduct product)
                Edit(product);
        };

        TechHubUi.AddRow(card, TechHubUi.Actions(add, edit));

        TechHubUi.AddRow(card, _items, SizeType.Percent, 100);

        TechHubUi.AddRow(card, _status);

        TechHubUi.AddRow(page, TechHubUi.Card(card), SizeType.Percent, 100);

        Controls.Add(page);

        VisibleChanged += (_, _) =>
        {
            if (Visible)
                Reload();
        };
    }

    private void Reload()
    {
        _items.Rows.Clear();

        var result = _show.ShowProducts();

        if (result.Data is not { } data)
        {
            TechHubUi.SetStatus(_status, result.Error!.Reason, true);

            return;
        }

        foreach (var product in data.Products)
        {
            TechHubUi.GridRow(
                _items,
                product,
                $"{product.Name} · {product.Brand} {product.Model}",
                product.Sku,
                product.Tracking,
                product.WarrantyMonths == 0 ? "—" : $"{product.WarrantyMonths} mo",
                TechHubUi.Money(product.PriceMinor),
                product.Active == 1 ? "Active" : "Inactive");
        }
    }

    private void Edit(StockProduct? product)
    {
        using var editor = new ProductEditorForm(_save, product);

        if (editor.ShowDialog(this) != DialogResult.OK || editor.Saved is not { } saved)
            return;

        Reload();

        TechHubUi.SetStatus(_status, $"Saved {saved.Name} · {saved.Sku}.");
    }
}
