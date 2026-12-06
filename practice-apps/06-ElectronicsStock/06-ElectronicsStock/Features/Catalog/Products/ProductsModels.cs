namespace ElectronicsStock.Features.Catalog.Products;

#region Data contracts

public sealed record ShowProductsResponse(IReadOnlyList<StockProduct> Products);

public sealed record SaveProductRequest(
    bool IsNew,
    string Sku,
    string Name,
    string Brand,
    string Model,
    string Category,
    string Tracking,
    long PriceMinor,
    int WarrantyMonths,
    bool Active);

public sealed record SaveProductResponse(string Sku, string Name);

#endregion
