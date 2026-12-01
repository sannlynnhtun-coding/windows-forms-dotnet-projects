using BusTicketBooking.Shared.Database;

namespace BusTicketBooking.Features.Hospitality.BusTicketBooking;

public sealed class BusTicketBookingShowBusTicketBookingService
{
    private readonly BusTicketBookingDatabase _database;

    public BusTicketBookingShowBusTicketBookingService(BusTicketBookingDatabase database)
    {
        _database = database;
    }

    public Result<ShowBusTicketBookingResponse> ShowBusTicketBooking(ShowBusTicketBookingRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<BusTicketBookingRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new BusTicketBookingRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowBusTicketBookingResponse>.Success(new ShowBusTicketBookingResponse(records));
    }
}
