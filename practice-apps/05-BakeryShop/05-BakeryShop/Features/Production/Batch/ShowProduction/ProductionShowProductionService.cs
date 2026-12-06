namespace BakeryShop.Features.Production.Batch;

public sealed class ProductionShowProductionService(
    BakeryShopDatabase database,
    BakerySession session,
    TimeProvider clock)
{
    public Result<ProductionView> ShowProduction()
    {
        #region Read products and today's production entries

        if (!session.CanOperate)
            return Result<ProductionView>.Failure("SIGN_IN_REQUIRED", "Sign in to view production.");

        using var connection = database.Open();
        using var transaction = connection.BeginTransaction();
        var day = BakeryBusinessDay.From(clock.GetUtcNow());
        var goods = BakeryCatalog.ReadProducts(connection, transaction);
        var batches = connection
            .Query<StockMovement>(
            """
            SELECT * FROM BakeryMovement WHERE Kind='Production' AND RecordedUtc>=@StartUtc AND RecordedUtc<@EndUtc
            ORDER BY RecordedUtc DESC,Id
            """,
            day,
            transaction)
            .ToList();

        transaction.Commit();

        return Result<ProductionView>.Success(new(goods, batches));

        #endregion
    }
}
