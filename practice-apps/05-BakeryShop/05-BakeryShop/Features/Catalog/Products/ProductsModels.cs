namespace BakeryShop.Features.Catalog.Products;

#region Data contracts

public sealed record SaveProductRequest(
    long? Id,
    string Name,
    string Category,
    long PriceMinor,
    string ShelfLife,
    bool Active);

#endregion
