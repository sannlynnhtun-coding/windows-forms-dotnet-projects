using GroceryScanner.Shared.Database;

namespace GroceryScanner.Features.Business.GroceryScanner;

public sealed class GroceryScannerShowGroceryScannerService
{
    private readonly GroceryScannerDatabase _database;

    public GroceryScannerShowGroceryScannerService(GroceryScannerDatabase database)
    {
        _database = database;
    }

    public Result<ShowGroceryScannerResponse> ShowGroceryScanner(ShowGroceryScannerRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<GroceryScannerItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new GroceryScannerItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowGroceryScannerResponse>.Success(new ShowGroceryScannerResponse(items));
    }
}
