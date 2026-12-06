namespace CafeBilling.Features.Owner.DayClose;

public sealed class DayCloseShowDayCloseService(CafeBillingDatabase database, CafeSession session, TimeProvider clock)
{
    public Result<DrawerPreview> ShowDayClose()
    {
        #region Read the current drawer and any existing close

        if (!session.IsOwner)
            return Result<DrawerPreview>.Failure("OWNER_REQUIRED", "Owner access is required to view day close.");

        var day = CafeBusinessDay.From(clock.GetUtcNow());
        using var connection = database.OpenCafe();
        using var transaction = connection.BeginTransaction();
        var existing = connection.QuerySingleOrDefault<DrawerClose>(
            "SELECT * FROM CafeDayClose WHERE Day=@Day",
            day,
            transaction);
        var expected = existing?.ExpectedMinor ?? day.ReadExpected(connection, transaction);

        transaction.Commit();

        return Result<DrawerPreview>.Success(new(day.Day, expected, existing));

        #endregion
    }
}
