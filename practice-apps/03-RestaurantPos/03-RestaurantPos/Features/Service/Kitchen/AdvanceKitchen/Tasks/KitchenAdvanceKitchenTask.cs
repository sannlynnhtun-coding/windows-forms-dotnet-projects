namespace RestaurantPos.Features.Service.Kitchen;

public sealed class KitchenAdvanceKitchenTask
{
    public Result<bool> Validate(AdvanceKitchenRequest request, PosSession session)
    {
        #region Validate the caller and request shape

        if (!session.IsSignedIn)
            return Result<bool>.Failure("SIGN_IN_REQUIRED", "Sign in to continue.");

        if (request.LineId <= 0 || request.ExpectedStatus is not ("Sent" or "Preparing" or "Ready"))
            return Result<bool>.Failure("INVALID_STATE", "Select a kitchen item in Sent, Preparing, or Ready state.");

        return Result<bool>.Success(true);

        #endregion
    }

    public Result<KitchenAdvanceState> Check(
        IDbConnection connection,
        IDbTransaction transaction,
        AdvanceKitchenRequest request)
    {
        #region Check current business state

        var status = connection.ExecuteScalar<string>(
            "SELECT Status FROM RestaurantLine WHERE Id=@LineId",
            request,
            transaction);

        if (status != request.ExpectedStatus)
            return Result<KitchenAdvanceState>.Failure(
            "STALE_TICKET",
            "This ticket changed. Refresh the queue.");

        var next = status switch
        {
            "Sent" => "Preparing",
            "Preparing" => "Ready",
            _ => "Served"
        };

        return Result<KitchenAdvanceState>.Success(new(request.LineId, next));

        #endregion
    }

    public Result<KitchenAdvanceReply> Save(
        IDbConnection connection,
        IDbTransaction transaction,
        AdvanceKitchenRequest request,
        KitchenAdvanceState state,
        PosSession session)
    {
        #region Apply this action without owning transaction progression

        connection.Execute("UPDATE RestaurantLine SET Status=@Status WHERE Id=@Id", state, transaction);

        return Result<KitchenAdvanceReply>.Success(new(state.Id, "Kitchen item marked " + state.Status + "."));

        #endregion
    }
}
