using MeetingRoomBooking.Shared.Database;

namespace MeetingRoomBooking.Features.Enterprise.MeetingRoomBooking;

public sealed class MeetingRoomBookingShowMeetingRoomBookingService
{
    private readonly MeetingRoomBookingDatabase _database;

    public MeetingRoomBookingShowMeetingRoomBookingService(MeetingRoomBookingDatabase database)
    {
        _database = database;
    }

    public Result<ShowMeetingRoomBookingResponse> ShowMeetingRoomBooking(ShowMeetingRoomBookingRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<MeetingRoomBookingRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new MeetingRoomBookingRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowMeetingRoomBookingResponse>.Success(new ShowMeetingRoomBookingResponse(records));
    }
}
