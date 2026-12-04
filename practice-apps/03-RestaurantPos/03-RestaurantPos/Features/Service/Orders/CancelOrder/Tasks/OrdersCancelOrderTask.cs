using RestaurantPos.Features.Service.Orders;

namespace RestaurantPos.Features.Service.Orders;

public sealed class OrdersCancelOrderTask(TimeProvider clock)
{
    public Result<bool> Validate(CancelOrderRequest request, PosSession session)
    {
        #region Validate the caller and request shape

        if (!session.IsSignedIn)
            return Result<bool>.Failure("SIGN_IN_REQUIRED", "Sign in to continue.");

        if (request.OrderId <= 0)
            return Result<bool>.Failure("INVALID_ORDER", "Select an order.");

        return Result<bool>.Success(true);

        #endregion
    }

    public Result<OperationState> Check(
        IDbConnection connection,
        IDbTransaction transaction,
        CancelOrderRequest request)
    {
        #region Check current business state

        var status = connection.ExecuteScalar<string>(
            "SELECT Status FROM RestaurantOrder WHERE Id=@OrderId",
            request,
            transaction);

        if (status != "Open")
            return Result<OperationState>.Failure("ORDER_CLOSED", "The order is missing or no longer open.");

        if (connection.ExecuteScalar<long>(
            "SELECT COUNT(*) FROM RestaurantLine WHERE OrderId=@OrderId AND Status<>'Voided'",
            request,
            transaction) > 0)
            return Result<OperationState>.Failure("HAS_ITEMS", "Only an empty or fully voided order can be cancelled.");

        return Result<OperationState>.Success(new(request.OrderId, status));

        #endregion
    }

    public Result<ActionReply> Save(
        IDbConnection connection,
        IDbTransaction transaction,
        CancelOrderRequest request,
        OperationState state,
        PosSession session)
    {
        #region Apply this action without owning transaction progression

        connection.Execute(
            "UPDATE RestaurantOrder SET Status='Cancelled',ClosedAt=@now WHERE Id=@OrderId",
            new
            {
                request.OrderId,
                now = clock
            .GetUtcNow()
            .ToString(
            "O")
            },
            transaction);

        return Result<ActionReply>.Success(new(request.OrderId, "Order cancelled; table released."));

        #endregion
    }
}
