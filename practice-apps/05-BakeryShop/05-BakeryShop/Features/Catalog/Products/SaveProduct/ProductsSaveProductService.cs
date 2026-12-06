namespace BakeryShop.Features.Catalog.Products;

public sealed class ProductsSaveProductService(BakeryShopDatabase database, BakerySession session)
{
    public Result<BakeryProduct> SaveProduct(SaveProductRequest request)
    {
        #region Validate owner access, fields and product identity

        if (!session.IsOwner)
            return Result<BakeryProduct>.Failure("OWNER_REQUIRED", "Owner access is required to maintain products.");

        var name = request.Name?.Trim();
        var shelfLife = request.ShelfLife?.Trim();

        if (name.IsNullOrEmpty() || name.Length > 60 || shelfLife.IsNullOrEmpty() || shelfLife.Length > 80
            || !BakeryCatalog.Categories.Contains(request.Category)
            || request.PriceMinor is < 1 or > BakeryLimits.MaximumPrice)
            return Result<BakeryProduct>.Failure(
                "INVALID_PRODUCT",
                "Enter a name, category, positive price and shelf-life note.");

        using var connection = database.Open();
        using var transaction = connection.BeginTransaction();
        var duplicates = connection.ExecuteScalar<long>(
            "SELECT COUNT(*) FROM BakeryProduct WHERE Name=@name AND (@Id IS NULL OR Id<>@Id)",
            new
            {
                name,
                request.Id
            },
            transaction);

        if (duplicates > 0)
            return Result<BakeryProduct>.Failure("DUPLICATE_PRODUCT", "A product already uses that name.");

        #endregion

        #region Save editable fields while preserving on-hand stock

        var values = new
        {
            request.Id,
            Name = name,
            request.Category,
            request.PriceMinor,
            ShelfLife = shelfLife,
            Active = request.Active ? 1 : 0
        };
        var item = request.Id.HasValue
            ? connection.QuerySingleOrDefault<BakeryProduct>(
                """
                UPDATE BakeryProduct SET Name=@Name,Category=@Category,PriceMinor=@PriceMinor,ShelfLife=@ShelfLife,Active=@Active
                WHERE Id=@Id RETURNING *
                """,
                values,
                transaction)
            : connection.QuerySingle<BakeryProduct>(
                """
                INSERT INTO BakeryProduct(Name,Category,PriceMinor,ShelfLife,Stock,Active)
                VALUES(@Name,@Category,@PriceMinor,@ShelfLife,0,@Active) RETURNING *
                """,
                values,
                transaction);

        if (item is null)
            return Result<BakeryProduct>.Failure("ITEM_MISSING", "The selected product is unavailable.");

        transaction.Commit();

        return Result<BakeryProduct>.Success(item);

        #endregion
    }
}
