namespace ElectronicsStock.Features.Catalog.Products;

public sealed class ProductsSaveProductService(ElectronicsStockDatabase database, TechHubSession session)
{
    public Result<SaveProductResponse> SaveProduct(SaveProductRequest request)
    {
        #region Validate the operator and product details

        if (!session.IsManager)
            return Result<SaveProductResponse>.Failure("ROLE", "Products maintenance requires a manager.");

        var validation = ProductValidation.Validate(request);

        if (validation.Data is not { } item)
            return Result<SaveProductResponse>.Failure(validation.Error!.Code, validation.Error.Reason);

        #endregion

        #region Apply the SKU and tracking rules and save the catalog row

        try
        {
            using var connection = database.Open();
            using var transaction = connection.BeginTransaction();
            var existing = StockCatalog.Find(connection, transaction, item.Sku);

            if (item.IsNew && existing is not null)
                return Result<SaveProductResponse>.Failure("DUPLICATE", "That SKU already exists.");

            if (!item.IsNew && existing is null)
                return Result<SaveProductResponse>.Failure("NOT_FOUND", "That SKU is no longer in the catalog.");

            if (existing is not null && existing.Tracking != item.Tracking)
            {
                var history = connection.ExecuteScalar<int>(
                    TursoDb.CreateCommand(
                    transaction,
                    """
                    SELECT EXISTS(SELECT 1 FROM TechHubMovement WHERE Sku=@sku)
                    """,
                    [("sku", item.Sku)]));

                if (history != 0)
                    return Result<SaveProductResponse>.Failure(
                        "TRACKING",
                        "The tracking type cannot change after stock or sales activity.");
            }

            var command = item.IsNew ? """
                INSERT INTO TechHubProduct (Sku,Name,Brand,Model,Category,Tracking,PriceMinor,WarrantyMonths,Active,BulkStock)
                    VALUES (@sku,@name,@brand,@model,@category,@tracking,@price,@warranty,@active,0)
                """ : """
                UPDATE TechHubProduct SET Name=@name,Brand=@brand,Model=@model,Category=@category,Tracking=@tracking,
                    PriceMinor=@price,WarrantyMonths=@warranty,Active=@active WHERE Sku=@sku
                """;

            connection.Execute(
                TursoDb.CreateCommand(
                transaction,
                command,
                [
                ("sku", item.Sku), ("name", item.Name), ("brand", item.Brand), ("model", item.Model),
                ("category", item.Category), ("tracking", item.Tracking), ("price", item.PriceMinor),
                ("warranty", item.WarrantyMonths), ("active", item.Active)
            ]));

            transaction.Commit();

            Trace.TraceInformation("SaveProduct saved SKU {0}", item.Sku);

            return Result<SaveProductResponse>.Success(new(item.Sku, item.Name));
        }
        catch (SqliteException error)
        {
            Trace.TraceError("SaveProduct failed for SKU {0}. Provider code {1}", item.Sku, error.SqliteErrorCode);

            return Result<SaveProductResponse>.Failure(
                "CATALOG_WRITE",
                "The product could not be saved. Refresh the catalog before trying again.");
        }

        #endregion
    }
}
