using RestaurantPos.Shared.Database;

namespace RestaurantPos.Features.Service.Orders;

public sealed class OrdersShowOrdersService(RestaurantPosDatabase database)
{
    public Result<WorkspaceView> ShowOrders()
    {
        #region Load the floor and menu without mixing in legacy stock records

        using var connection = database.OpenRestaurant();
        var tables = connection.Query<TableRow>("SELECT * FROM RestaurantTable ORDER BY Id").ToList();
        var menu = MenuCatalogReader.Read(connection);
        var orders = connection
            .Query<OrderRow>(
            "SELECT Id,TableId,Status,OpenedAt FROM RestaurantOrder WHERE Status='Open' ORDER BY Id")
            .ToList();

        return Result<WorkspaceView>.Success(new(tables, menu, orders));

        #endregion
    }
}
