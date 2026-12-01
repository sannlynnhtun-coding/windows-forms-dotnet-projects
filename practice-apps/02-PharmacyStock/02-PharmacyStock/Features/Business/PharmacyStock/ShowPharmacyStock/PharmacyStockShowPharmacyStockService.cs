using PharmacyStock.Shared.Database;

namespace PharmacyStock.Features.Business.PharmacyStock;

public sealed class PharmacyStockShowPharmacyStockService
{
    private readonly PharmacyStockDatabase _database;

    public PharmacyStockShowPharmacyStockService(PharmacyStockDatabase database)
    {
        _database = database;
    }

    public Result<ShowPharmacyStockResponse> ShowPharmacyStock(ShowPharmacyStockRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<PharmacyStockItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new PharmacyStockItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowPharmacyStockResponse>.Success(new ShowPharmacyStockResponse(items));
    }
}
