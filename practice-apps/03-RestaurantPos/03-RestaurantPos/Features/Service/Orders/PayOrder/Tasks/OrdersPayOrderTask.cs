using RestaurantPos.Features.Service.Orders;

namespace RestaurantPos.Features.Service.Orders;

public sealed class OrdersPayOrderTask(TimeProvider clock)
{
    public Result<bool> Validate(PayOrderRequest request, PosSession session)
    {
        #region Validate the caller and request shape

        if (!session.IsSignedIn)
            return Result<bool>.Failure("SIGN_IN_REQUIRED", "Sign in to continue.");

        if (request.OrderId <= 0 || request.TenderedMinor is < 0 or > 1000000000000)
            return Result<bool>.Failure(
                "INVALID_CASH",
                "Enter a valid order and cash amount within the supported limit.");

        return Result<bool>.Success(true);

        #endregion
    }

    public Result<PaymentPlan> Check(IDbConnection connection, IDbTransaction transaction, PayOrderRequest request)
    {
        #region Check current business state

        var receipt = connection.QuerySingleOrDefault<ReceiptRow>(
            "SELECT * FROM RestaurantPayment WHERE OrderId=@OrderId",
            request,
            transaction);

        if (receipt is not null)
            return Result<PaymentPlan>.Success(new(receipt.TotalMinor, receipt));

        if (connection.ExecuteScalar<string>(
            "SELECT Status FROM RestaurantOrder WHERE Id=@OrderId",
            request,
            transaction) != "Open")
            return Result<PaymentPlan>.Failure("ORDER_CLOSED", "The order is missing or no longer open.");

        if (connection.ExecuteScalar<long>(
            "SELECT COUNT(*) FROM RestaurantLine WHERE OrderId=@OrderId AND Status='Draft'",
            request,
            transaction) > 0)
            return Result<PaymentPlan>.Failure(
                "DRAFT_ITEMS",
                "Send all new items to the kitchen before taking payment.");

        var total = connection.ExecuteScalar<long>(
            "SELECT COALESCE(SUM(PriceMinor*Quantity),0) FROM RestaurantLine WHERE OrderId=@OrderId AND Status<>'Voided'",
            request,
            transaction);

        if (total <= 0)
            return Result<PaymentPlan>.Failure("EMPTY_ORDER", "Add and send at least one item before checkout.");

        if (request.TenderedMinor < total)
            return Result<PaymentPlan>.Failure(
            "INSUFFICIENT_CASH",
            $"Cash is short by {(total - request.TenderedMinor) / 100m:N2}.");

        return Result<PaymentPlan>.Success(new(total, null));

        #endregion
    }

    public Result<ReceiptRow> Save(
        IDbConnection connection,
        IDbTransaction transaction,
        PayOrderRequest request,
        PaymentPlan state,
        PosSession session)
    {
        #region Apply this action without owning transaction progression

        if (state.Existing is not null)
            return Result<ReceiptRow>.Success(state.Existing);

        var receipt = new ReceiptRow(
            "R-" + Guid.NewGuid().ToString("N"),
            request.OrderId,
            state.TotalMinor,
            request.TenderedMinor,
            checked(request.TenderedMinor - state.TotalMinor),
            clock
            .GetUtcNow()
            .ToString(
            "O"));

        connection.Execute(
            "INSERT INTO RestaurantPayment(Id,OrderId,TotalMinor,TenderedMinor,ChangeMinor,PaidAt) VALUES(@Id,@OrderId,@TotalMinor,@TenderedMinor,@ChangeMinor,@PaidAt)",
            receipt,
            transaction);

        connection.Execute(
            "UPDATE RestaurantOrder SET Status='Paid',ClosedAt=@PaidAt WHERE Id=@OrderId",
            receipt,
            transaction);

        return Result<ReceiptRow>.Success(receipt);

        #endregion
    }
}
