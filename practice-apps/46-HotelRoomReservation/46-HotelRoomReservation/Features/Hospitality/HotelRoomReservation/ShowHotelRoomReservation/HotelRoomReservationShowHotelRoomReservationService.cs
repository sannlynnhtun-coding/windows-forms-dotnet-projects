using HotelRoomReservation.Shared.Database;

namespace HotelRoomReservation.Features.Hospitality.HotelRoomReservation;

public sealed class HotelRoomReservationShowHotelRoomReservationService
{
    private readonly HotelRoomReservationDatabase _database;

    public HotelRoomReservationShowHotelRoomReservationService(HotelRoomReservationDatabase database)
    {
        _database = database;
    }

    public Result<ShowHotelRoomReservationResponse> ShowHotelRoomReservation(ShowHotelRoomReservationRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<HotelRoomReservationRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new HotelRoomReservationRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowHotelRoomReservationResponse>.Success(new ShowHotelRoomReservationResponse(records));
    }
}
