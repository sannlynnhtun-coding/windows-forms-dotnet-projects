namespace BakeryShop.Features.Owner.DayClose;

public sealed class DayCloseCloseDayService(
    BakeryShopDatabase database,
    BakerySession session,
    TimeProvider clock,
    DayCloseTask task)
{
    public Result<DrawerClose> CloseDay(CloseDayRequest request)
    {
        #region Require owner confirmation and a valid counted amount

        if (!session.IsOwner)
            return Result<DrawerClose>.Failure("OWNER_REQUIRED", "Owner access is required to close the drawer.");

        if (request.CountedMinor is < 0 or > BakeryLimits.MaximumTender)
            return Result<DrawerClose>.Failure("INVALID_CASH", "Enter counted cash within the supported range.");

        #endregion

        #region Return a saved close or reconcile the live drawer totals

        using var connection = database.Open();
        using var transaction = connection.BeginTransaction();
        var saved = connection.QuerySingleOrDefault<DrawerClose>(
            "SELECT * FROM BakeryDayClose WHERE Day=@Day",
            new
            {
                request.Day
            },
            transaction);

        if (saved is not null)
            return saved.CountedMinor == request.CountedMinor && saved.ExpectedMinor == request.ExpectedMinor
                ? Result<DrawerClose>.Success(saved)
                : Result<DrawerClose>.Failure("ALREADY_CLOSED", "This drawer already has a saved close.");

        var result = task.Prepare(connection, transaction, request, session.Name, clock.GetUtcNow());

        if (result.IsFailure)
            return result;

        var close = result.RequireData();

        connection.Execute(
            "INSERT INTO BakeryDayClose VALUES(@Day,@ExpectedMinor,@CountedMinor,@DifferenceMinor,@Operator,@ClosedUtc)",
            close,
            transaction);

        transaction.Commit();

        return result;

        #endregion
    }
}
