using RestaurantPos.Features.Service.Orders;

namespace RestaurantPos.Features.Service.Orders;

public sealed class OrdersVoidItemTask(TimeProvider clock)
{
    public Result<bool> Validate(VoidItemRequest request, PosSession session)
    {
        #region Validate the caller and request shape

        if (!session.IsSignedIn)
            return Result<bool>.Failure("SIGN_IN_REQUIRED", "Sign in to continue.");

        if (!session.IsManager)
            return Result<bool>.Failure("MANAGER_REQUIRED", "Manager access is required.");

        if (request.LineId <= 0 || request.Reason.IsNullOrEmpty() || request.Reason.Length > 200)
            return Result<bool>.Failure(
                "REASON_REQUIRED",
                "Select a draft item and provide a reason up to 200 characters.");

        return Result<bool>.Success(true);

        #endregion
    }

    public Result<LineRow> Check(IDbConnection connection, IDbTransaction transaction, VoidItemRequest request)
    {
        #region Check current business state

        var line = connection.QuerySingleOrDefault<LineRow>(
            "SELECT * FROM RestaurantLine WHERE Id=@LineId",
            request,
            transaction);

        if (line is null || line.Status != "Draft")
            return Result<LineRow>.Failure("NOT_DRAFT", "Only a draft item can be voided.");

        if (connection.ExecuteScalar<string>("SELECT Status FROM RestaurantOrder WHERE Id=@OrderId", line, transaction) != "Open")
            return Result<LineRow>.Failure("ORDER_CLOSED", "Only an open order can be changed.");

        return Result<LineRow>.Success(line);

        #endregion
    }

    public Result<ActionReply> Save(
        IDbConnection connection,
        IDbTransaction transaction,
        VoidItemRequest request,
        LineRow state,
        PosSession session)
    {
        #region Apply this action without owning transaction progression

        connection.Execute(
            "INSERT INTO RestaurantVoid(LineId,Reason,OperatorName,VoidedAt) VALUES(@LineId,@Reason,@operatorName,@now)",
            new
            {
                request.LineId,
                Reason = request.Reason.Trim(),
                operatorName = session.Name,
                now = clock
            .GetUtcNow()
            .ToString(
            "O")
            },
            transaction);

        connection.Execute("UPDATE RestaurantLine SET Status='Voided' WHERE Id=@LineId", request, transaction);

        return Result<ActionReply>.Success(new(request.LineId, "Draft item voided and audited."));

        #endregion
    }
}
