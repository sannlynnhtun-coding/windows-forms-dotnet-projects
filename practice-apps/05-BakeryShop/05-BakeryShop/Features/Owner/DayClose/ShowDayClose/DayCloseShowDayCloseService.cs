namespace BakeryShop.Features.Owner.DayClose;

public sealed class DayCloseShowDayCloseService(BakeryShopDatabase database, BakerySession session, TimeProvider clock)
{
    public Result<DrawerPreview> ShowDayClose()
    {
        #region Load the current Rangoon day and cash drawer state together

        if (!session.IsOwner)
            return Result<DrawerPreview>.Failure("OWNER_REQUIRED", "Owner access is required to review the drawer.");

        using var connection = database.Open();
        using var transaction = connection.BeginTransaction();
        var day = BakeryBusinessDay.From(clock.GetUtcNow());
        var saved = connection.QuerySingleOrDefault<DrawerClose>(
            "SELECT * FROM BakeryDayClose WHERE Day=@Day",
            day,
            transaction);
        var expected = saved?.ExpectedMinor ?? day.ExpectedCash(connection, transaction);

        transaction.Commit();

        return Result<DrawerPreview>.Success(new(day.Day, expected, saved));

        #endregion
    }
}
