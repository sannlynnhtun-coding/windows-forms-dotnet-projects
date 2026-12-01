using AirlineTicketReservation.Shared.Database;

namespace AirlineTicketReservation.Features.Hospitality.AirlineTicketReservation;

public sealed class AirlineTicketReservationShowAirlineTicketReservationService
{
    private readonly AirlineTicketReservationDatabase _database;

    public AirlineTicketReservationShowAirlineTicketReservationService(AirlineTicketReservationDatabase database)
    {
        _database = database;
    }

    public Result<ShowAirlineTicketReservationResponse> ShowAirlineTicketReservation(ShowAirlineTicketReservationRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<AirlineTicketReservationRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new AirlineTicketReservationRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowAirlineTicketReservationResponse>.Success(new ShowAirlineTicketReservationResponse(records));
    }
}
