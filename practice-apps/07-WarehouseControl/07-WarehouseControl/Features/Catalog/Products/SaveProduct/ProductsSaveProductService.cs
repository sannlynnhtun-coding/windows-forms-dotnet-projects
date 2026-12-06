namespace WarehouseControl.Features.Catalog.Products;

public sealed class ProductsSaveProductService(WarehouseControlDatabase database, WarehouseSession session)
{
    public Result<string> SaveProduct(SaveProductRequest request)
    {
        #region Validate product details and guard the stock relationship

        if (!session.IsManager)
            return Result<string>.Failure("ROLE", "Only Managers can maintain products.");

        var sku = WarehouseRules.Normalize(request.Sku);
        var name = request.Name.Trim();

        if (!WarehouseRules.IsCode(sku) || name.Length is < 1 or > 60)
            return Result<string>.Failure("PRODUCT", "Enter a valid SKU and a product name.");

        if (!WarehouseRules.ReadQuantity(request.Threshold, out var threshold))
            return Result<string>.Failure("THRESHOLD", "Enter a whole low-stock threshold from 0 to 1,000,000.");

        using var connection = database.Open();
        using var transaction = WarehouseControlDatabase.BeginWarehouseWrite(connection);
        var product = InventoryCatalog.ReadProducts(connection, transaction).SingleOrDefault(entry => entry.Sku == sku);

        if (request.IsNew && product is not null)
            return Result<string>.Failure("DUPLICATE", "That SKU already exists.");

        if (!request.IsNew && product is null)
            return Result<string>.Failure("NOT_FOUND", "That product no longer exists.");

        if (!request.Active && product is { OnHand: > 0 })
            return Result<string>.Failure("HAS_STOCK", "Issue the remaining stock before deactivating this product.");

        #endregion

        #region Save the product under its original SKU

        var sql = request.IsNew
            ? "INSERT INTO DocklineProduct (Sku,Name,Threshold,Active) VALUES (@sku,@name,@threshold,@active)"
            : "UPDATE DocklineProduct SET Name=@name,Threshold=@threshold,Active=@active WHERE Sku=@sku";

        connection.Execute(
            TursoDb.CreateCommand(
            transaction,
            sql,
            [("sku", sku), ("name", name), ("threshold", threshold), ("active", request.Active)]));

        transaction.Commit();

        Trace.TraceInformation("SaveProduct saved {0}", sku);

        return Result<string>.Success(sku);

        #endregion
    }
}
