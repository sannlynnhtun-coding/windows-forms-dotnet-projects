using SpareParts.Shared.Database;

namespace SpareParts.Features.Business.SpareParts;

public sealed class SparePartsShowSparePartsService
{
    private readonly SparePartsDatabase _database;

    public SparePartsShowSparePartsService(SparePartsDatabase database)
    {
        _database = database;
    }

    public Result<ShowSparePartsResponse> ShowSpareParts(ShowSparePartsRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<SparePartsItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new SparePartsItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowSparePartsResponse>.Success(new ShowSparePartsResponse(items));
    }
}
