using RestaurantPos.Features.Service.Orders;

namespace RestaurantPos.Features.Service.Orders;

public sealed class OrdersOpenOrderTask(TimeProvider clock)
{
    public Result<bool> Validate(OpenOrderRequest request, PosSession session)
    {
        #region Validate the caller and request shape

        if (!session.IsSignedIn)
            return Result<bool>.Failure("SIGN_IN_REQUIRED", "Sign in to continue.");

        if (request.TableId <= 0)
            return Result<bool>.Failure("INVALID_TABLE", "Select a valid table or counter.");

        return Result<bool>.Success(true);

        #endregion
    }

    public Result<OpenPlan> Check(IDbConnection connection, IDbTransaction transaction, OpenOrderRequest request)
    {
        #region Check current business state

        if (request.TableId is not null
            && connection.ExecuteScalar<long>(
            "SELECT COUNT(*) FROM RestaurantTable WHERE Id=@TableId",
            request,
            transaction) == 0)
            return Result<OpenPlan>.Failure("NOT_FOUND", "Table was not found.");

        var existing = request.TableId is null ? null : connection.QuerySingleOrDefault<OrderRow>(
            "SELECT Id,TableId,Status,OpenedAt FROM RestaurantOrder WHERE TableId=@TableId AND Status='Open'",
            request,
            transaction);

        return Result<OpenPlan>.Success(new(existing));

        #endregion
    }

    public Result<OrderRow> Save(
        IDbConnection connection,
        IDbTransaction transaction,
        OpenOrderRequest request,
        OpenPlan state,
        PosSession session)
    {
        #region Apply this action without owning transaction progression

        if (state.Existing is not null)
            return Result<OrderRow>.Success(state.Existing);

        var now = clock.GetUtcNow().ToString("O");

        connection.Execute(
            "INSERT INTO RestaurantOrder(TableId,Status,OpenedAt) VALUES(@TableId,'Open',@now)",
            new
            {
                request.TableId,
                now
            },
            transaction);

        var id = connection.ExecuteScalar<long>("SELECT last_insert_rowid()", transaction: transaction);

        return Result<OrderRow>.Success(new(id, request.TableId, "Open", now));

        #endregion
    }
}
