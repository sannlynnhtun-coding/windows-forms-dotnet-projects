using SchoolBusRouting.Shared.Database;

namespace SchoolBusRouting.Features.Education.SchoolBusRouting;

public sealed class SchoolBusRoutingShowSchoolBusRoutingService
{
    private readonly SchoolBusRoutingDatabase _database;

    public SchoolBusRoutingShowSchoolBusRoutingService(SchoolBusRoutingDatabase database)
    {
        _database = database;
    }

    public Result<ShowSchoolBusRoutingResponse> ShowSchoolBusRouting(ShowSchoolBusRoutingRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<SchoolBusRoutingRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new SchoolBusRoutingRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowSchoolBusRoutingResponse>.Success(new ShowSchoolBusRoutingResponse(records));
    }
}
