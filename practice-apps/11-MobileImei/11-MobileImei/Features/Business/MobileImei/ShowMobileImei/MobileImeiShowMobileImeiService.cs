using MobileImei.Shared.Database;

namespace MobileImei.Features.Business.MobileImei;

public sealed class MobileImeiShowMobileImeiService
{
    private readonly MobileImeiDatabase _database;

    public MobileImeiShowMobileImeiService(MobileImeiDatabase database)
    {
        _database = database;
    }

    public Result<ShowMobileImeiResponse> ShowMobileImei(ShowMobileImeiRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<MobileImeiItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new MobileImeiItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowMobileImeiResponse>.Success(new ShowMobileImeiResponse(items));
    }
}
