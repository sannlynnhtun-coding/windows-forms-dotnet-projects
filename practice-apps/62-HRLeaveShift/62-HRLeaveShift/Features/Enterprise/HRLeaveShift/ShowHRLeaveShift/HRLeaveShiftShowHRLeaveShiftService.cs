using HRLeaveShift.Shared.Database;

namespace HRLeaveShift.Features.Enterprise.HRLeaveShift;

public sealed class HRLeaveShiftShowHRLeaveShiftService
{
    private readonly HRLeaveShiftDatabase _database;

    public HRLeaveShiftShowHRLeaveShiftService(HRLeaveShiftDatabase database)
    {
        _database = database;
    }

    public Result<ShowHRLeaveShiftResponse> ShowHRLeaveShift(ShowHRLeaveShiftRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<HRLeaveShiftRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new HRLeaveShiftRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowHRLeaveShiftResponse>.Success(new ShowHRLeaveShiftResponse(records));
    }
}
