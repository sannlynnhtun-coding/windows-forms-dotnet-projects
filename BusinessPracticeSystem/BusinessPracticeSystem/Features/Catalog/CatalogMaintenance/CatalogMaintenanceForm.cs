using BusinessPracticeSystem.Shared.Database;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Catalog.CatalogMaintenance;

public sealed partial class CatalogMaintenanceForm : Form
{
    #region Catalog presentation state

    private readonly IServiceProvider services;

    private readonly string scope;

    private readonly CancellationTokenSource lifetime = new();

    private string? selectedId;

    private long revision;

    private string productOperation = Guid.NewGuid().ToString();

    private string barcodeOperation = Guid.NewGuid().ToString();

    private bool binding;

    #endregion

    public CatalogMaintenanceForm(IServiceProvider services) : this(
        services,
        services
        .GetRequiredService<PracticeContext>()
        .Scope(
        1))
    {
    }

    public CatalogMaintenanceForm(IServiceProvider services, string scope)
    {
        #region Initialize catalog editing and binding

        this.services = services;
        this.scope = scope;

        InitializeComponent();

        Shown += async (_, _) => await LoadProducts();

        refresh.Click += async (_, _) => await LoadProducts();

        grid.SelectionChanged += (_, _) => SelectProduct();

        fresh.Click += (_, _) => NewProduct();

        save.Click += async (_, _) => await SavePracticeProduct();

        saveBarcode.Click += async (_, _) => await SavePracticeBarcode();

        FormClosed += (_, _) => lifetime.Cancel();

        foreach (var field in new TextBox[] { sku, productName, unit, category })
            field.TextChanged += (_, _) => InvalidateProductOperation();

        price.ValueChanged += (_, _) => InvalidateProductOperation();

        active.CheckedChanged += (_, _) => InvalidateProductOperation();

        barcode.TextChanged += (_, _) => barcodeOperation = Guid.NewGuid().ToString();

        #endregion
    }

    private void InvalidateProductOperation()
    {
        #region Start a new confirmed operation only when input changes

        if (!binding)
            productOperation = Guid.NewGuid().ToString();

        #endregion
    }

    private async Task LoadProducts()
    {
        #region Load scoped records outside the UI thread

        var request = new GetPracticeProductsRequest(scope, search.Text.Trim());
        var token = lifetime.Token;
        var result = await Task.Run(
            () => services
            .GetRequiredService<CatalogMaintenanceGetPracticeProductsService>()
            .GetPracticeProducts(
            request,
            token));

        if (IsDisposed)
            return;

        status.Text = result.Message;

        if (result.IsSuccess)
            grid.DataSource = result.Data.Products.ToList();

        #endregion
    }

    private void SelectProduct()
    {
        #region Bind the selected immutable product snapshot

        if (grid.CurrentRow?.DataBoundItem is not CatalogProductView product)
            return;

        binding = true;

        selectedId = product.ProductId;

        revision = product.Revision;

        sku.Text = product.Sku;

        productName.Text = product.Name;

        unit.Text = product.Unit;

        category.Text = product.Category;

        price.Value = Math.Min(price.Maximum, product.Price);

        active.Checked = product.Active;

        barcode.Text = "";

        binding = false;

        productOperation = Guid.NewGuid().ToString();

        #endregion
    }

    private void NewProduct()
    {
        #region Clear only the editor, not the stored catalog

        binding = true;

        selectedId = null;

        revision = 0;

        sku.Clear();

        productName.Clear();

        unit.Text = "unit";

        category.Clear();

        price.Value = 0;

        active.Checked = true;

        binding = false;

        productOperation = Guid.NewGuid().ToString();

        sku.Focus();

        #endregion
    }

    private async Task SavePracticeProduct()
    {
        #region Submit immutable input while retaining retry identity

        var request = new SavePracticeProductRequest(
            scope,
            productOperation,
            selectedId,
            revision,
            sku.Text,
            productName.Text,
            unit.Text,
            price.Value,
            category.Text,
            active.Checked);
        var token = lifetime.Token;

        save.Enabled = false;

        var result = await Task.Run(
            () => services
            .GetRequiredService<CatalogMaintenanceSavePracticeProductService>()
            .SavePracticeProduct(
            request,
            token));

        if (IsDisposed)
            return;

        save.Enabled = true;

        status.Text = result.Message;

        if (result.IsSuccess)
        {
            selectedId = result.Data.ProductId;

            revision = result.Data.Revision;

            productOperation = Guid.NewGuid().ToString();

            await LoadProducts();
        }

        #endregion
    }

    private async Task SavePracticeBarcode()
    {
        #region Save an exact text barcode through its owning action

        if (selectedId is null)
        {
            status.Text = "Select or save a product first.";

            return;
        }

        var request = new SavePracticeBarcodeRequest(scope, barcodeOperation, selectedId, barcode.Text);
        var token = lifetime.Token;

        saveBarcode.Enabled = false;

        var result = await Task.Run(
            () => services
            .GetRequiredService<CatalogMaintenanceSavePracticeBarcodeService>()
            .SavePracticeBarcode(
            request,
            token));

        if (IsDisposed)
            return;

        saveBarcode.Enabled = true;

        status.Text = result.Message;

        if (result.IsSuccess)
        {
            revision = result.Data.Revision;

            barcodeOperation = Guid.NewGuid().ToString();

            await LoadProducts();
        }

        #endregion
    }
}
