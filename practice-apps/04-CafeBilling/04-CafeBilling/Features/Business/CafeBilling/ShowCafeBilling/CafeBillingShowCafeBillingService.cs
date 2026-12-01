using CafeBilling.Shared.Database;

namespace CafeBilling.Features.Business.CafeBilling;

public sealed class CafeBillingShowCafeBillingService
{
    private readonly CafeBillingDatabase _database;

    public CafeBillingShowCafeBillingService(CafeBillingDatabase database)
    {
        _database = database;
    }

    public Result<ShowCafeBillingResponse> ShowCafeBilling(ShowCafeBillingRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<CafeBillingItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new CafeBillingItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowCafeBillingResponse>.Success(new ShowCafeBillingResponse(items));
    }
}
