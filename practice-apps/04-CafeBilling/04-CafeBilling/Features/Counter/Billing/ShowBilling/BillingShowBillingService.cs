namespace CafeBilling.Features.Counter.Billing;

public sealed record BillingMenu(IReadOnlyList<CafeVariant> Variants, bool IsClosed);

public sealed class BillingShowBillingService(CafeBillingDatabase database, TimeProvider clock)
{
    public Result<BillingMenu> ShowBilling()
    {
        #region Load the current catalog

        using var connection = database.OpenCafe();
        var day = CafeBusinessDay.From(clock.GetUtcNow());
        var closed = connection.ExecuteScalar<long>("SELECT COUNT(*) FROM CafeDayClose WHERE Day = @Day", day) != 0;

        return Result<BillingMenu>.Success(new(CafeCatalog.Read(connection), closed));

        #endregion
    }
}
