using BookstoreSales.Shared.Database;

namespace BookstoreSales.Features.Business.BookstoreSales;

public sealed class BookstoreSalesShowBookstoreSalesService
{
    private readonly BookstoreSalesDatabase _database;

    public BookstoreSalesShowBookstoreSalesService(BookstoreSalesDatabase database)
    {
        _database = database;
    }

    public Result<ShowBookstoreSalesResponse> ShowBookstoreSales(ShowBookstoreSalesRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<BookstoreSalesItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new BookstoreSalesItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowBookstoreSalesResponse>.Success(new ShowBookstoreSalesResponse(items));
    }
}
