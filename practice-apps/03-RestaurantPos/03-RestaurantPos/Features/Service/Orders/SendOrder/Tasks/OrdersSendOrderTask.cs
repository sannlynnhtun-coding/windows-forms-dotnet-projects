using RestaurantPos.Features.Service.Orders;

namespace RestaurantPos.Features.Service.Orders;

public sealed class OrdersSendOrderTask
{
    public Result<bool> Validate(SendOrderRequest request, PosSession session)
    {
        #region Validate the caller and request shape

        if (!session.IsSignedIn)
            return Result<bool>.Failure("SIGN_IN_REQUIRED", "Sign in to continue.");

        if (request.OrderId <= 0)
            return Result<bool>.Failure("INVALID_ORDER", "Select an order.");

        return Result<bool>.Success(true);

        #endregion
    }

    public Result<OperationState> Check(IDbConnection connection, IDbTransaction transaction, SendOrderRequest request)
    {
        #region Check current business state

        var status = connection.ExecuteScalar<string>(
            "SELECT Status FROM RestaurantOrder WHERE Id=@OrderId",
            request,
            transaction);

        if (status != "Open")
            return Result<OperationState>.Failure("ORDER_CLOSED", "The order is missing or no longer open.");

        return Result<OperationState>.Success(new(request.OrderId, status));

        #endregion
    }

    public Result<ActionReply> Save(
        IDbConnection connection,
        IDbTransaction transaction,
        SendOrderRequest request,
        OperationState state,
        PosSession session)
    {
        #region Apply this action without owning transaction progression

        var count = connection.Execute(
            "UPDATE RestaurantLine SET Status='Sent' WHERE OrderId=@OrderId AND Status='Draft'",
            request,
            transaction);

        return Result<ActionReply>.Success(new(request.OrderId, $"{count} new kitchen item(s) sent."));

        #endregion
    }
}
