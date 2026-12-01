using RestaurantPos.Shared.Database;

namespace RestaurantPos.Features.Business.RestaurantPos;

public sealed class RestaurantPosShowRestaurantPosService
{
    private readonly RestaurantPosDatabase _database;

    public RestaurantPosShowRestaurantPosService(RestaurantPosDatabase database)
    {
        _database = database;
    }

    public Result<ShowRestaurantPosResponse> ShowRestaurantPos(ShowRestaurantPosRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<RestaurantPosItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new RestaurantPosItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowRestaurantPosResponse>.Success(new ShowRestaurantPosResponse(items));
    }
}
