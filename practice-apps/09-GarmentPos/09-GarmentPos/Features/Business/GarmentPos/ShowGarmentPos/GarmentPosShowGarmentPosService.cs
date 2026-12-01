using GarmentPos.Shared.Database;

namespace GarmentPos.Features.Business.GarmentPos;

public sealed class GarmentPosShowGarmentPosService
{
    private readonly GarmentPosDatabase _database;

    public GarmentPosShowGarmentPosService(GarmentPosDatabase database)
    {
        _database = database;
    }

    public Result<ShowGarmentPosResponse> ShowGarmentPos(ShowGarmentPosRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<GarmentPosItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new GarmentPosItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowGarmentPosResponse>.Success(new ShowGarmentPosResponse(items));
    }
}
