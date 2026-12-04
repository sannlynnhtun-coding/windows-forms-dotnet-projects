using RestaurantPos.Shared.Database;

namespace RestaurantPos.Features.Service.Orders;

public sealed class OrdersGetOrderService(RestaurantPosDatabase database)
{
    public Result<OrderView> GetOrder(long orderId)
    {
        #region Read the immutable order snapshots

        using var connection = database.OpenRestaurant();
        using var transaction = connection.BeginTransaction();
        var order = connection.QuerySingleOrDefault<OrderRow>(
            "SELECT Id,TableId,Status,OpenedAt FROM RestaurantOrder WHERE Id=@orderId",
            new
            {
                orderId
            },
            transaction);

        if (order is null)
            return Result<OrderView>.Failure("NOT_FOUND", "Order was not found.");

        var lines = connection
            .Query<LineRow>(
            "SELECT * FROM RestaurantLine WHERE OrderId=@orderId ORDER BY Id",
            new
            {
                orderId
            },
            transaction)
            .ToList();
        var total = lines.Where(line => line.Status != "Voided").Sum(line => checked(line.PriceMinor * line.Quantity));

        transaction.Commit();

        return Result<OrderView>.Success(new(order, lines, total));

        #endregion
    }
}
