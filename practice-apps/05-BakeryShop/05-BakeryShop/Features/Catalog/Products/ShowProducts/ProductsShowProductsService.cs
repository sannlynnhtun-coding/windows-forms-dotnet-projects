namespace BakeryShop.Features.Catalog.Products;

public sealed class ProductsShowProductsService(BakeryShopDatabase database, BakerySession session)
{
    public Result<IReadOnlyList<BakeryProduct>> ShowProducts()
    {
        #region Read owner product maintenance rows

        if (!session.IsOwner)
            return Result<IReadOnlyList<BakeryProduct>>.Failure(
                "OWNER_REQUIRED",
                "Owner access is required to maintain products.");

        using var connection = database.Open();

        return Result<IReadOnlyList<BakeryProduct>>.Success(BakeryCatalog.ReadProducts(connection));

        #endregion
    }
}
