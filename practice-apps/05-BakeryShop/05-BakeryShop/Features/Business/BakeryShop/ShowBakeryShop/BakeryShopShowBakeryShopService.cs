using BakeryShop.Shared.Database;

namespace BakeryShop.Features.Business.BakeryShop;

public sealed class BakeryShopShowBakeryShopService
{
    private readonly BakeryShopDatabase _database;

    public BakeryShopShowBakeryShopService(BakeryShopDatabase database)
    {
        _database = database;
    }

    public Result<ShowBakeryShopResponse> ShowBakeryShop(ShowBakeryShopRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<BakeryShopItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new BakeryShopItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowBakeryShopResponse>.Success(new ShowBakeryShopResponse(items));
    }
}
