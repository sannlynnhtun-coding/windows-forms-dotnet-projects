using RestaurantPos.Shared.Database;

namespace RestaurantPos.Features.Catalog.Menu;

public sealed class MenuSaveMenuService(RestaurantPosDatabase database, PosSession session, MenuSaveMenuTask task)
{
    public Result<MenuSaveReply> SaveMenu(SaveMenuRequest request)
    {
        #region Validate input and session

        Trace.TraceInformation("MenuSaveMenuService.SaveMenu Id: {0}", request.Id);

        var validationResult = task.Validate(request, session);

        Trace.TraceInformation("MenuSaveMenuService.SaveMenu Validate: {0}", validationResult.IsSuccess);

        if (validationResult.IsFailure)
        {
            Trace.TraceWarning(
                "MenuSaveMenuService.SaveMenu failure: {0} - {1}",
                validationResult.Error.Code,
                validationResult.Error.Reason);

            return Result<MenuSaveReply>.Failure(validationResult.Error.Code, validationResult.Error.Reason);
        }

        #endregion

        #region Check business rules within the transaction

        using var connection = database.OpenRestaurant();
        using var transaction = connection.BeginTransaction();
        var checkResult = task.Check(connection, transaction, request);

        Trace.TraceInformation("MenuSaveMenuService.SaveMenu Check: {0}", checkResult.IsSuccess);

        if (checkResult.IsFailure)
        {
            Trace.TraceWarning(
                "MenuSaveMenuService.SaveMenu failure: {0} - {1}",
                checkResult.Error.Code,
                checkResult.Error.Reason);

            return Result<MenuSaveReply>.Failure(checkResult.Error.Code, checkResult.Error.Reason);
        }

        var state = checkResult.Data;

        if (state is null)
            throw new InvalidOperationException("The business check returned no state.");

        #endregion

        #region Persist and commit only after success

        var saveResult = task.Save(connection, transaction, request, state, session);

        Trace.TraceInformation("MenuSaveMenuService.SaveMenu Save: {0}", saveResult.IsSuccess);

        if (saveResult.IsFailure)
            return saveResult;

        transaction.Commit();

        return saveResult;

        #endregion
    }
}
