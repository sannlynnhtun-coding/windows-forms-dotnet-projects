using RestaurantPos.Features.Service.Orders;

namespace RestaurantPos.Features.Service.Orders;

public sealed class OrdersAddItemTask
{
    public Result<bool> Validate(AddItemRequest request, PosSession session)
    {
        #region Validate the caller and request shape

        if (!session.IsSignedIn)
            return Result<bool>.Failure("SIGN_IN_REQUIRED", "Sign in to continue.");

        if (request.OrderId <= 0 || request.MenuId <= 0 || request.Quantity is < 1 or > 1000 || request.Notes is null
            || request.Notes.Length > 200)
            return Result<bool>.Failure(
                "INVALID_INPUT",
                "Choose an order and item, quantity 1-1,000, and notes up to 200 characters.");

        return Result<bool>.Success(true);

        #endregion
    }

    public Result<MenuRow> Check(IDbConnection connection, IDbTransaction transaction, AddItemRequest request)
    {
        #region Check current business state

        if (connection.ExecuteScalar<string>(
            "SELECT Status FROM RestaurantOrder WHERE Id=@OrderId",
            request,
            transaction) != "Open")
            return Result<MenuRow>.Failure("ORDER_CLOSED", "The order is missing or no longer open.");

        var item = connection.QuerySingleOrDefault<MenuRow>(
            "SELECT * FROM RestaurantMenu WHERE Id=@MenuId",
            request,
            transaction);

        if (item is null || item.Available != 1)
            return Result<MenuRow>.Failure("UNAVAILABLE", "This menu item is unavailable.");

        var total = connection.ExecuteScalar<long>(
            "SELECT COALESCE(SUM(PriceMinor*Quantity),0) FROM RestaurantLine WHERE OrderId=@OrderId AND Status<>'Voided'",
            request,
            transaction);

        if (checked(total + item.PriceMinor * request.Quantity) > 1000000000000)
            return Result<MenuRow>.Failure("TOTAL_LIMIT", "This order exceeds the supported total.");

        return Result<MenuRow>.Success(item);

        #endregion
    }

    public Result<ActionReply> Save(
        IDbConnection connection,
        IDbTransaction transaction,
        AddItemRequest request,
        MenuRow state,
        PosSession session)
    {
        #region Apply this action without owning transaction progression

        connection.Execute(
            "INSERT INTO RestaurantLine(OrderId,MenuId,Name,PriceMinor,Quantity,Notes,Status) VALUES(@OrderId,@MenuId,@Name,@PriceMinor,@Quantity,@Notes,'Draft')",
            new
            {
                request.OrderId,
                request.MenuId,
                state.Name,
                state.PriceMinor,
                request.Quantity,
                request.Notes
            },
            transaction);

        return Result<ActionReply>.Success(
            new(
            connection.ExecuteScalar<long>(
            "SELECT last_insert_rowid()",
            transaction: transaction),
            "Item added as draft."));

        #endregion
    }
}
