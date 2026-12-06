namespace CafeBilling.Features.Catalog.Products;

public sealed class ProductsSaveVariantTask
{
    internal Result<bool> Validate(SaveVariantRequest request, CafeSession session)
    {
        #region Check owner and variant price limits

        if (!session.IsOwner)
            return Result<bool>.Failure("OWNER_REQUIRED", "Owner access is required to change products.");

        if (request.VariantId <= 0 || request.PriceMinor is < 1 or > 100_000_000)
            return Result<bool>.Failure("INVALID_VARIANT", "Select a size and enter a price from 0.01 to 1,000,000.00.");

        return Result<bool>.Success(true);

        #endregion
    }

    internal Result<bool> Save(IDbConnection connection, SaveVariantRequest request)
    {
        #region Update one existing variant atomically

        var affected = connection.Execute(
            """
            UPDATE CafeVariant SET PriceMinor=@PriceMinor,Available=@Available WHERE Id=@VariantId
            """,
            new
            {
                request.VariantId,
                request.PriceMinor,
                Available = request.Available ? 1 : 0
            });

        if (affected != 1)
            return Result<bool>.Failure("NOT_FOUND", "This size is no longer in the catalog.");

        return Result<bool>.Success(true);

        #endregion
    }
}
