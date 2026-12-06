namespace CafeBilling.Features.Owner.DayClose;

public sealed class DayCloseCloseDayService(
    CafeBillingDatabase database,
    CafeSession session,
    TimeProvider clock,
    DayCloseCloseDayTask task)
{
    public Result<DrawerClose> CloseDay(CloseDayRequest request)
    {
        #region Validate the close request

        var validation = task.Validate(request, session);

        if (validation.IsFailure)
            return validation.ForwardFailure<DrawerClose, bool>("CloseDay", "Validate");

        #endregion

        #region Check the preview and capture the final balance

        using var connection = database.OpenCafe();
        using var transaction = connection.BeginTransaction();
        var check = task.Check(connection, transaction, request, session, clock.GetUtcNow());

        if (check.IsFailure)
            return check.ForwardFailure<DrawerClose, DrawerClose>("CloseDay", "Check");

        #endregion

        #region Record and commit the drawer close

        var saved = task.Save(connection, transaction, check.RequireData());

        if (saved.IsFailure)
            return saved.ForwardFailure<DrawerClose, DrawerClose>("CloseDay", "Save");

        transaction.Commit();

        Trace.TraceInformation("CloseDay committed business date {0}", saved.RequireData().Day);

        return saved;

        #endregion
    }
}
