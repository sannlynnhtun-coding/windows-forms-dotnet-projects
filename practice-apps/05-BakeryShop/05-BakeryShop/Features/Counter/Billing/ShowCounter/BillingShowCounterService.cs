namespace BakeryShop.Features.Counter.Billing;

public sealed class BillingShowCounterService(BakeryShopDatabase database, BakerySession session, TimeProvider clock)
{
    public Result<CounterMenu> ShowCounter()
    {
        #region Load sellable goods and the current drawer status

        if (!session.CanOperate)
            return Result<CounterMenu>.Failure("SIGN_IN_REQUIRED", "Sign in to open the counter.");

        using var connection = database.Open();
        var day = BakeryBusinessDay.From(clock.GetUtcNow());
        var closed = connection.ExecuteScalar<long>("SELECT COUNT(*) FROM BakeryDayClose WHERE Day=@Day", day) != 0;
        var goods = BakeryCatalog.ReadProducts(connection).Where(item => item.Active == 1).ToList();

        return Result<CounterMenu>.Success(new(goods, day.Day, closed));

        #endregion
    }
}
