using WholesaleDistribution.Shared.Database;

namespace WholesaleDistribution.Features.Business.WholesaleDistribution;

public sealed class WholesaleDistributionShowWholesaleDistributionService
{
    private readonly WholesaleDistributionDatabase _database;

    public WholesaleDistributionShowWholesaleDistributionService(WholesaleDistributionDatabase database)
    {
        _database = database;
    }

    public Result<ShowWholesaleDistributionResponse> ShowWholesaleDistribution(ShowWholesaleDistributionRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<WholesaleDistributionItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new WholesaleDistributionItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowWholesaleDistributionResponse>.Success(new ShowWholesaleDistributionResponse(items));
    }
}
