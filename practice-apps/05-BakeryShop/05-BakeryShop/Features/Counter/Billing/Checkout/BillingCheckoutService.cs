namespace BakeryShop.Features.Counter.Billing;

public sealed class BillingCheckoutService(
    BakeryShopDatabase database,
    BakerySession session,
    TimeProvider clock,
    BillingCheckoutTask task)
{
    public Result<BakeryReceipt> Checkout(CheckoutRequest request)
    {
        #region Validate and normalize the payment request

        var validation = task.Validate(request, session);

        if (validation.IsFailure)
            return validation.ForwardFailure<BakeryReceipt, CheckoutInput>(nameof(Checkout));

        var input = validation.RequireData();

        #endregion

        #region Return an exact retry before checking the current drawer

        using var connection = database.Open();
        using var transaction = connection.BeginTransaction();
        var savedSale = task.FindReceipt(connection, transaction, input.Id);

        if (savedSale is not null)
        {
            if (savedSale.Sale.RequestHash != input.Hash)
                return Result<BakeryReceipt>.Failure(
                    "REPLAY_CHANGED",
                    "That payment request was already saved with different details.");

            return Result<BakeryReceipt>.Success(savedSale);
        }

        #endregion

        #region Confirm prices, stock and cash and commit the sale

        var plan = task.Prepare(connection, transaction, input, clock.GetUtcNow());

        if (plan.IsFailure)
            return plan.ForwardFailure<BakeryReceipt, CheckoutPlan>(nameof(Checkout));

        var result = task.Save(connection, transaction, plan.RequireData());

        if (result.IsFailure)
            return result;

        transaction.Commit();

        return result;

        #endregion
    }
}
