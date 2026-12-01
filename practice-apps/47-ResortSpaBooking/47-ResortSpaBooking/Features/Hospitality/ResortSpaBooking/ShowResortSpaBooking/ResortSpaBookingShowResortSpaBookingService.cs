using ResortSpaBooking.Shared.Database;

namespace ResortSpaBooking.Features.Hospitality.ResortSpaBooking;

public sealed class ResortSpaBookingShowResortSpaBookingService
{
    private readonly ResortSpaBookingDatabase _database;

    public ResortSpaBookingShowResortSpaBookingService(ResortSpaBookingDatabase database)
    {
        _database = database;
    }

    public Result<ShowResortSpaBookingResponse> ShowResortSpaBooking(ShowResortSpaBookingRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<ResortSpaBookingRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new ResortSpaBookingRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowResortSpaBookingResponse>.Success(new ShowResortSpaBookingResponse(records));
    }
}
