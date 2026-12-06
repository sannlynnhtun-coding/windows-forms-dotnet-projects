namespace CafeBilling.Features.Counter.Billing;

public sealed class BillingCheckoutService(
    CafeBillingDatabase database,
    CafeSession session,
    TimeProvider clock,
    BillingCheckoutTask task)
{
    public Result<CashReceipt> Checkout(CheckoutRequest request)
    {
        #region Validate and snapshot the request

        var validation = task.Validate(request, session);

        if (validation.IsFailure)
            return validation.ForwardFailure<CashReceipt, CheckoutInput>("Checkout", "Validate");

        #endregion

        #region Check business rules within the sale transaction

        using var connection = database.OpenCafe();
        using var transaction = connection.BeginTransaction();
        var input = validation.RequireData();
        var check = task.Check(connection, transaction, input, clock.GetUtcNow());

        if (check.IsFailure)
            return check.ForwardFailure<CashReceipt, CheckoutPlan>("Checkout", "Check");

        #endregion

        #region Persist and commit the sale before returning a receipt

        var save = task.Save(connection, transaction, input, check.RequireData());

        if (save.IsFailure)
            return save.ForwardFailure<CashReceipt, CashReceipt>("Checkout", "Save");

        transaction.Commit();

        Trace.TraceInformation("Checkout committed or replayed receipt {0}", save.RequireData().Id);

        return save;

        #endregion
    }
}
