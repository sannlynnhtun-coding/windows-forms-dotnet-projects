using CinemaTicketSeat.Shared.Database;

namespace CinemaTicketSeat.Features.Hospitality.CinemaTicketSeat;

public sealed class CinemaTicketSeatShowCinemaTicketSeatService
{
    private readonly CinemaTicketSeatDatabase _database;

    public CinemaTicketSeatShowCinemaTicketSeatService(CinemaTicketSeatDatabase database)
    {
        _database = database;
    }

    public Result<ShowCinemaTicketSeatResponse> ShowCinemaTicketSeat(ShowCinemaTicketSeatRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<CinemaTicketSeatRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new CinemaTicketSeatRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowCinemaTicketSeatResponse>.Success(new ShowCinemaTicketSeatResponse(records));
    }
}
