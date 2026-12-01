using JewelryBilling.Shared.Database;

namespace JewelryBilling.Features.Business.JewelryBilling;

public sealed class JewelryBillingShowJewelryBillingService
{
    private readonly JewelryBillingDatabase _database;

    public JewelryBillingShowJewelryBillingService(JewelryBillingDatabase database)
    {
        _database = database;
    }

    public Result<ShowJewelryBillingResponse> ShowJewelryBilling(ShowJewelryBillingRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<JewelryBillingItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new JewelryBillingItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowJewelryBillingResponse>.Success(new ShowJewelryBillingResponse(items));
    }
}
