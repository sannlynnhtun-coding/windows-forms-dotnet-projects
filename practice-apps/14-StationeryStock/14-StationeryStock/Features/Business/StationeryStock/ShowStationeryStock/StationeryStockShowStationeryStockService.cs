using StationeryStock.Shared.Database;

namespace StationeryStock.Features.Business.StationeryStock;

public sealed class StationeryStockShowStationeryStockService
{
    private readonly StationeryStockDatabase _database;

    public StationeryStockShowStationeryStockService(StationeryStockDatabase database)
    {
        _database = database;
    }

    public Result<ShowStationeryStockResponse> ShowStationeryStock(ShowStationeryStockRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<StationeryStockItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new StationeryStockItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowStationeryStockResponse>.Success(new ShowStationeryStockResponse(items));
    }
}
