using RestaurantPos.Shared.Database;

namespace RestaurantPos.Features.Service.Kitchen;

public sealed class KitchenAdvanceKitchenService(
    RestaurantPosDatabase database,
    PosSession session,
    KitchenAdvanceKitchenTask task)
{
    public Result<KitchenAdvanceReply> AdvanceKitchen(AdvanceKitchenRequest request)
    {
        #region Validate input and session

        Trace.TraceInformation("KitchenAdvanceKitchenService.AdvanceKitchen LineId: {0}", request.LineId);

        var validationResult = task.Validate(request, session);

        Trace.TraceInformation("KitchenAdvanceKitchenService.AdvanceKitchen Validate: {0}", validationResult.IsSuccess);

        if (validationResult.IsFailure)
        {
            Trace.TraceWarning(
                "KitchenAdvanceKitchenService.AdvanceKitchen failure: {0} - {1}",
                validationResult.Error.Code,
                validationResult.Error.Reason);

            return Result<KitchenAdvanceReply>.Failure(validationResult.Error.Code, validationResult.Error.Reason);
        }

        #endregion

        #region Check business rules within the transaction

        using var connection = database.OpenRestaurant();
        using var transaction = connection.BeginTransaction();
        var checkResult = task.Check(connection, transaction, request);

        Trace.TraceInformation("KitchenAdvanceKitchenService.AdvanceKitchen Check: {0}", checkResult.IsSuccess);

        if (checkResult.IsFailure)
        {
            Trace.TraceWarning(
                "KitchenAdvanceKitchenService.AdvanceKitchen failure: {0} - {1}",
                checkResult.Error.Code,
                checkResult.Error.Reason);

            return Result<KitchenAdvanceReply>.Failure(checkResult.Error.Code, checkResult.Error.Reason);
        }

        var state = checkResult.Data;

        if (state is null)
            throw new InvalidOperationException("The business check returned no state.");

        #endregion

        #region Persist and commit only after success

        var saveResult = task.Save(connection, transaction, request, state, session);

        Trace.TraceInformation("KitchenAdvanceKitchenService.AdvanceKitchen Save: {0}", saveResult.IsSuccess);

        if (saveResult.IsFailure)
            return saveResult;

        transaction.Commit();

        return saveResult;

        #endregion
    }
}
