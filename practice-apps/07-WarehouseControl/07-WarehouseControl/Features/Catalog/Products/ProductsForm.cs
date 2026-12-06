namespace WarehouseControl.Features.Catalog.Products;

public sealed class ProductsForm(ProductsShowProductsService show, ProductsSaveProductService save)
    : DirectoryForm(
        "Products",
        "product",
        "Maintain stock codes, descriptions and low-stock thresholds.",
        products: true)
{
    protected override Result<IReadOnlyList<DirectoryRow>> ReadDirectory()
    {
        var result = show.ShowProducts();

        if (result.Data is not { } entries)
            return Result<IReadOnlyList<DirectoryRow>>.Failure(result.Error!.Code, result.Error.Reason);

        return Result<IReadOnlyList<DirectoryRow>>.Success(
            entries
            .Select(
            entry =>
            new DirectoryRow(entry.Sku, entry.Name, entry.Threshold, entry.OnHand, entry.Active))
            .ToArray());
    }

    protected override Result<string> SaveRecord(bool isNew, string code, string name, string threshold, bool active) =>
        save.SaveProduct(new(isNew, code, name, threshold, active));
}
