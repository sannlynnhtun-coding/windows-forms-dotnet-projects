using RestaurantPos.Shared.Database;

namespace RestaurantPos.Features.Service.Kitchen;

public sealed class KitchenShowKitchenService(RestaurantPosDatabase database)
{
    public Result<IReadOnlyList<KitchenTicket>> ShowKitchen()
    {
        #region Load sent tickets including paid orders still being prepared

        using var connection = database.OpenRestaurant();
        using var reader = connection.ExecuteReader(
            """
            SELECT l.Id,l.OrderId,COALESCE(t.Name,'Counter') AS Location,l.Name,l.Quantity,l.Notes,l.Status
            FROM RestaurantLine l JOIN RestaurantOrder o ON o.Id=l.OrderId
            LEFT JOIN RestaurantTable t ON t.Id=o.TableId
            WHERE l.Status IN ('Sent','Preparing','Ready') ORDER BY l.Id
            """);
        var tickets = new List<KitchenTicket>();

        while (reader.Read())
            tickets.Add(
                new(
                reader.GetInt64(0),
                reader.GetInt64(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetInt64(4),
                reader.GetString(5),
                reader.GetString(6)));

        return Result<IReadOnlyList<KitchenTicket>>.Success(tickets);

        #endregion
    }
}
