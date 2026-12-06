namespace ElectronicsStock.Features.Catalog.Products;

internal static class ProductValidation
{
    internal static Result<SaveProductRequest> Validate(SaveProductRequest request)
    {
        var item = request with
        {
            Sku = request.Sku.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            Brand = request.Brand.Trim(),
            Model = request.Model.Trim()
        };

        if (item.Sku.Length is < 1 or > 24 || item.Sku.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-')
            ||
            item.Name.Length is < 1 or > 60
            || item.Brand.Length is < 1 or > 40
            || item.Model.Length is < 1 or > 40
            ||
            !StockRules.Categories.Contains(item.Category)
            || !StockRules.TrackingTypes.Contains(item.Tracking)
            ||
            item.PriceMinor is < 0 or > StockRules.MaximumPrice
            || item.WarrantyMonths is < 0 or > 120)
            return Result<SaveProductRequest>.Failure(
                "PRODUCT",
                "Check the SKU, product details, unit price and warranty term.");

        return Result<SaveProductRequest>.Success(item);
    }
}
