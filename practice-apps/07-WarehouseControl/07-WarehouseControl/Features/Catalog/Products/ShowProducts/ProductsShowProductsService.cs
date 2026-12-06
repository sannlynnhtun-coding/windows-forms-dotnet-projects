namespace WarehouseControl.Features.Catalog.Products;

public sealed class ProductsShowProductsService(InventoryCatalog catalog, WarehouseSession session)
{
    public Result<IReadOnlyList<WarehouseProduct>> ShowProducts()
    {
        if (!session.IsManager)
            return Result<IReadOnlyList<WarehouseProduct>>.Failure("ROLE", "Only Managers can maintain products.");

        var result = catalog.Read();

        if (result.Data is not { } stock)
            return Result<IReadOnlyList<WarehouseProduct>>.Failure(result.Error!.Code, result.Error.Reason);

        return Result<IReadOnlyList<WarehouseProduct>>.Success(stock.Products);
    }
}
