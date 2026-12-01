using HardwareBilling.Shared.Database;

namespace HardwareBilling.Features.Business.HardwareBilling;

public sealed class HardwareBillingShowHardwareBillingService
{
    private readonly HardwareDatabase _database;

    public HardwareBillingShowHardwareBillingService(HardwareDatabase database)
    {
        _database = database;
    }

    public Result<ShowHardwareBillingResponse> ShowHardwareBilling(ShowHardwareBillingRequest request)
    {
        #region Load hardware items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Sku, Name, Unit, IsWholeUnit, UnitPriceMinor, StockScaled FROM HardwareItem ORDER BY Name;";

        var items = new List<HardwareItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new HardwareItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetInt64(4) == 1,
                reader.GetInt64(5),
                reader.GetInt64(6) / 1000m));
        }

        #endregion

        return Result<ShowHardwareBillingResponse>.Success(
            new ShowHardwareBillingResponse(items));
    }
}
