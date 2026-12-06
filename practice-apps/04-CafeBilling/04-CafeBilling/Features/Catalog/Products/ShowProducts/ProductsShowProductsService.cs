namespace CafeBilling.Features.Catalog.Products;

public sealed class ProductsShowProductsService(CafeBillingDatabase database, CafeSession session)
{
    public Result<IReadOnlyList<CafeVariant>> ShowProducts()
    {
        #region Read the owner catalog

        if (!session.IsOwner)
            return Result<IReadOnlyList<CafeVariant>>.Failure(
                "OWNER_REQUIRED",
                "Owner access is required to manage products.");

        using var connection = database.OpenCafe();

        return Result<IReadOnlyList<CafeVariant>>.Success(CafeCatalog.Read(connection));

        #endregion
    }
}
