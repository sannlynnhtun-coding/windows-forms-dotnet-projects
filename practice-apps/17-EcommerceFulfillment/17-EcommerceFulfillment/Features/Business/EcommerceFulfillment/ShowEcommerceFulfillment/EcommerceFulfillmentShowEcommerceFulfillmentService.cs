using EcommerceFulfillment.Shared.Database;

namespace EcommerceFulfillment.Features.Business.EcommerceFulfillment;

public sealed class EcommerceFulfillmentShowEcommerceFulfillmentService
{
    private readonly EcommerceFulfillmentDatabase _database;

    public EcommerceFulfillmentShowEcommerceFulfillmentService(EcommerceFulfillmentDatabase database)
    {
        _database = database;
    }

    public Result<ShowEcommerceFulfillmentResponse> ShowEcommerceFulfillment(ShowEcommerceFulfillmentRequest request)
    {
        #region Load items from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ItemId, Name, UnitPriceMinor, Quantity FROM PracticeItem ORDER BY Name;";

        var items = new List<EcommerceFulfillmentItemDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new EcommerceFulfillmentItemDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowEcommerceFulfillmentResponse>.Success(new ShowEcommerceFulfillmentResponse(items));
    }
}
