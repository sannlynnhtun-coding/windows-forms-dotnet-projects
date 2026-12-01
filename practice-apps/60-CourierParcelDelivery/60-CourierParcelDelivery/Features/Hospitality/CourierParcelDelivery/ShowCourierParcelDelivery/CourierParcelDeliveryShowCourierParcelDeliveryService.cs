using CourierParcelDelivery.Shared.Database;

namespace CourierParcelDelivery.Features.Hospitality.CourierParcelDelivery;

public sealed class CourierParcelDeliveryShowCourierParcelDeliveryService
{
    private readonly CourierParcelDeliveryDatabase _database;

    public CourierParcelDeliveryShowCourierParcelDeliveryService(CourierParcelDeliveryDatabase database)
    {
        _database = database;
    }

    public Result<ShowCourierParcelDeliveryResponse> ShowCourierParcelDelivery(ShowCourierParcelDeliveryRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<CourierParcelDeliveryRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new CourierParcelDeliveryRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowCourierParcelDeliveryResponse>.Success(new ShowCourierParcelDeliveryResponse(records));
    }
}
