namespace ElectronicsStock.Features.Catalog.Products;

internal sealed class ProductEditorForm : Form
{
    internal SaveProductResponse? Saved
    {
        get;
        private set;
    }

    internal ProductEditorForm(ProductsSaveProductService service, StockProduct? product)
    {
        #region Build and bind the product editor

        var heading = product is null ? "Add product" : "Edit product";

        TechHubUi.SetTheme(this, heading, new(640, 475));

        MinimumSize = new Size(540, 465);

        var body = TechHubUi.Stack(card: true);

        TechHubUi.AddRow(body, TechHubUi.Text(heading, 22, true));

        var name = new TextBox
        {
            MaxLength = 60,
            Text = product?.Name ?? ""
        };
        var sku = new TextBox
        {
            MaxLength = 24,
            Text = product?.Sku ?? "",
            ReadOnly = product is not null
        };
        var brand = new TextBox
        {
            MaxLength = 40,
            Text = product?.Brand ?? ""
        };
        var model = new TextBox
        {
            MaxLength = 40,
            Text = product?.Model ?? ""
        };
        var category = TechHubUi.Choices(StockRules.Categories);
        var tracking = TechHubUi.Choices(StockRules.TrackingTypes);
        var price = new NumericUpDown
        {
            DecimalPlaces = 2,
            Maximum = StockRules.MaximumPrice / 100m
        };
        var warranty = new TextBox
        {
            Text = (product?.WarrantyMonths ?? 0).ToString(CultureInfo.InvariantCulture)
        };
        var active = new CheckBox
        {
            AutoSize = true,
            Text = "Available for intake and sales",
            Checked = product?.Active != 0
        };
        var status = TechHubUi.Status();

        if (product is not null)
        {
            category.SelectedItem = product.Category;

            tracking.SelectedItem = product.Tracking;

            price.Value = product.PriceMinor / 100m;

        }

        var left = TechHubUi.Stack();
        var right = TechHubUi.Stack();

        TechHubUi.AddField(left, "Product name", name);

        TechHubUi.AddField(right, "SKU", sku);

        TechHubUi.AddField(left, "Brand", brand);

        TechHubUi.AddField(right, "Model", model);

        TechHubUi.AddField(left, "Category", category);

        TechHubUi.AddField(right, "Identifier type", tracking);

        TechHubUi.AddField(left, "Unit price", price);

        TechHubUi.AddField(right, "Warranty months", warranty);

        TechHubUi.AddRow(body, TechHubUi.Columns(50, left, right), SizeType.Absolute, 262);

        TechHubUi.AddRow(body, active);

        TechHubUi.AddRow(body, status);

        var cancel = TechHubUi.Button("Cancel");
        var save = TechHubUi.Button("Save product", primary: true);

        cancel.DialogResult = DialogResult.Cancel;

        CancelButton = cancel;

        AcceptButton = save;

        save.Click += (_, _) =>
        {
            if (!int.TryParse(warranty.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var months))
            {
                TechHubUi.SetStatus(status, "Enter a whole number of warranty months.", true);

                return;
            }

            var request = new SaveProductRequest(
                product is null,
                sku.Text,
                name.Text,
                brand.Text,
                model.Text,
                category.Text,
                tracking.Text,
                (long)(price.Value * 100m),
                months,
                active.Checked);
            var result = service.SaveProduct(request);

            if (result.Data is not { } saved)
            {
                TechHubUi.SetStatus(status, result.Error!.Reason, true);

                return;
            }

            Saved = saved;

            DialogResult = DialogResult.OK;
        };

        TechHubUi.AddRow(body, TechHubUi.Actions(cancel, save));

        Controls.Add(body);

        #endregion
    }
}
