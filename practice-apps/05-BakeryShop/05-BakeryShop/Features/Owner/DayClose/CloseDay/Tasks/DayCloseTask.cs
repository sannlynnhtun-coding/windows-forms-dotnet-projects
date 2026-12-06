namespace BakeryShop.Features.Owner.DayClose;

public sealed class DayCloseTask
{
    internal Result<DrawerClose> Prepare(
        IDbConnection connection,
        IDbTransaction transaction,
        CloseDayRequest request,
        string owner,
        DateTimeOffset now)
    {
        #region Reject a stale day or total and calculate the final variance

        var day = BakeryBusinessDay.From(now);

        if (request.Day != day.Day)
            return Result<DrawerClose>.Failure("DAY_CHANGED", "The business date changed. Review the refreshed drawer.");

        var expected = day.ExpectedCash(connection, transaction);

        if (expected != request.ExpectedMinor)
            return Result<DrawerClose>.Failure("SALES_CHANGED", "Sales changed. Review the refreshed drawer totals.");

        return Result<DrawerClose>.Success(
            new(
            day.Day,
            expected,
            request.CountedMinor,
            request.CountedMinor - expected,
            owner,
            BakeryBusinessDay.Timestamp(now)));

        #endregion
    }
}
