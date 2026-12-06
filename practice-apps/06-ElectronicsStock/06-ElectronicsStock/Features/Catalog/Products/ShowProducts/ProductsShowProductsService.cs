namespace ElectronicsStock.Features.Catalog.Products;

public sealed class ProductsShowProductsService(StockCatalog catalog, TechHubSession session)
{
    public Result<ShowProductsResponse> ShowProducts()
    {
        if (!session.IsManager)
            return Result<ShowProductsResponse>.Failure("ROLE", "Products maintenance requires a manager.");

        try
        {
            return Result<ShowProductsResponse>.Success(new(catalog.Read(includeInactive: true)));
        }
        catch (SqliteException error)
        {
            Trace.TraceError("ShowProducts failed. Provider code {0}", error.SqliteErrorCode);

            return Result<ShowProductsResponse>.Failure("CATALOG", "The product catalog could not be loaded.");
        }
    }
}
