using RestaurantPos.Shared.Database;
using RestaurantPos.Features.Service.Orders;

namespace RestaurantPos.Features.Service.Orders;

public sealed class OrdersCancelOrderService(
    RestaurantPosDatabase database,
    PosSession session,
    OrdersCancelOrderTask task)
{
    public Result<ActionReply> CancelOrder(CancelOrderRequest request)
    {
        #region Validate input and session

        Trace.TraceInformation("OrdersCancelOrderService.CancelOrder OrderId: {0}", request.OrderId);

        var validationResult = task.Validate(request, session);

        Trace.TraceInformation("OrdersCancelOrderService.CancelOrder Validate: {0}", validationResult.IsSuccess);

        if (validationResult.IsFailure)
        {
            Trace.TraceWarning(
                "OrdersCancelOrderService.CancelOrder failure: {0} - {1}",
                validationResult.Error.Code,
                validationResult.Error.Reason);

            return Result<ActionReply>.Failure(validationResult.Error.Code, validationResult.Error.Reason);
        }

        #endregion

        #region Check business rules within the transaction

        using var connection = database.OpenRestaurant();
        using var transaction = connection.BeginTransaction();
        var checkResult = task.Check(connection, transaction, request);

        Trace.TraceInformation("OrdersCancelOrderService.CancelOrder Check: {0}", checkResult.IsSuccess);

        if (checkResult.IsFailure)
        {
            Trace.TraceWarning(
                "OrdersCancelOrderService.CancelOrder failure: {0} - {1}",
                checkResult.Error.Code,
                checkResult.Error.Reason);

            return Result<ActionReply>.Failure(checkResult.Error.Code, checkResult.Error.Reason);
        }

        var state = checkResult.Data;

        if (state is null)
            throw new InvalidOperationException("The business check returned no state.");

        #endregion

        #region Persist and commit only after success

        var saveResult = task.Save(connection, transaction, request, state, session);

        Trace.TraceInformation("OrdersCancelOrderService.CancelOrder Save: {0}", saveResult.IsSuccess);

        if (saveResult.IsFailure)
            return saveResult;

        transaction.Commit();

        return saveResult;

        #endregion
    }
}
