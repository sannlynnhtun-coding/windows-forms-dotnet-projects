namespace BakeryShop.Features.Inventory.Stock;

public sealed class StockShowStockService(BakeryShopDatabase database, BakerySession session)
{
    public Result<StockView> ShowStock()
    {
        #region Read finished goods and ingredients in the same snapshot

        if (!session.CanOperate)
            return Result<StockView>.Failure("SIGN_IN_REQUIRED", "Sign in to view stock.");

        using var connection = database.Open();
        using var transaction = connection.BeginTransaction();
        var view = new StockView(
            BakeryCatalog.ReadProducts(connection, transaction),
            BakeryCatalog.ReadIngredients(
            connection,
            transaction));

        transaction.Commit();

        return Result<StockView>.Success(view);

        #endregion
    }
}
