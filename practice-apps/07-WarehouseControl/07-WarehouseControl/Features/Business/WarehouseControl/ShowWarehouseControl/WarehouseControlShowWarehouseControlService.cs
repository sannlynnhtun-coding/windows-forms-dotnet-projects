using WarehouseControl.Shared.Database;

namespace WarehouseControl.Features.Business.WarehouseControl;

public sealed class WarehouseControlShowWarehouseControlService
{
    private readonly WarehouseControlDatabase _database;

    public WarehouseControlShowWarehouseControlService(WarehouseControlDatabase database)
    {
        _database = database;
    }

    public Result<ShowWarehouseControlResponse> ShowWarehouseControl(ShowWarehouseControlRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<WarehouseControlItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new WarehouseControlItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowWarehouseControlResponse>.Success(new ShowWarehouseControlResponse(items));
    }
}
