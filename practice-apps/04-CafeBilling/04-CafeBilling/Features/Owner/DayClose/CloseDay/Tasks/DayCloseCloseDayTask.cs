namespace CafeBilling.Features.Owner.DayClose;

public sealed class DayCloseCloseDayTask
{
    internal Result<bool> Validate(CloseDayRequest request, CafeSession session)
    {
        #region Verify owner role and counted cash range

        if (!session.IsOwner)
            return Result<bool>.Failure("OWNER_REQUIRED", "Owner access is required to close the day.");

        if (request.CountedMinor is < 0 or > 1_000_000_000_000)
            return Result<bool>.Failure("INVALID_CASH", "Enter counted cash within the supported range.");

        return Result<bool>.Success(true);

        #endregion
    }

    internal Result<DrawerClose> Check(
        IDbConnection connection,
        IDbTransaction transaction,
        CloseDayRequest request,
        CafeSession session,
        DateTimeOffset now)
    {
        #region Revalidate the preview and calculate the final variance

        var day = CafeBusinessDay.From(now);

        if (request.Day != day.Day)
            return Result<DrawerClose>.Failure("DAY_CHANGED", "The business date changed. Refresh the drawer totals.");

        if (connection.ExecuteScalar<long>("SELECT COUNT(*) FROM CafeDayClose WHERE Day=@Day", day, transaction) != 0)
            return Result<DrawerClose>.Failure("ALREADY_CLOSED", "This business day is already closed.");

        var expected = day.ReadExpected(connection, transaction);

        if (expected != request.ExpectedMinor)
            return Result<DrawerClose>.Failure("SALES_CHANGED", "Sales changed. Review the refreshed drawer totals.");

        return Result<DrawerClose>.Success(
            new(
            day.Day,
            expected,
            request.CountedMinor,
            checked(request.CountedMinor - expected),
            session.Name,
            now.UtcDateTime.ToString("O", CultureInfo.InvariantCulture)));

        #endregion
    }

    internal Result<DrawerClose> Save(IDbConnection connection, IDbTransaction transaction, DrawerClose close)
    {
        #region Save the single immutable close record

        connection.Execute(
            """
            INSERT INTO CafeDayClose(Day,ExpectedMinor,CountedMinor,DifferenceMinor,Operator,ClosedUtc)
            VALUES(@Day,@ExpectedMinor,@CountedMinor,@DifferenceMinor,@Operator,@ClosedUtc)
            """,
            close,
            transaction);

        return Result<DrawerClose>.Success(close);

        #endregion
    }
}
