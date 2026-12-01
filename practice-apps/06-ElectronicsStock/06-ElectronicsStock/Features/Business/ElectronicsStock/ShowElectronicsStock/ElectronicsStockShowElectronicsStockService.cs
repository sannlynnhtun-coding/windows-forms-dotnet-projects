using ElectronicsStock.Shared.Database;

namespace ElectronicsStock.Features.Business.ElectronicsStock;

public sealed class ElectronicsStockShowElectronicsStockService
{
    private readonly ElectronicsStockDatabase _database;

    public ElectronicsStockShowElectronicsStockService(ElectronicsStockDatabase database)
    {
        _database = database;
    }

    public Result<ShowElectronicsStockResponse> ShowElectronicsStock(ShowElectronicsStockRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<ElectronicsStockItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new ElectronicsStockItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowElectronicsStockResponse>.Success(new ShowElectronicsStockResponse(items));
    }
}
