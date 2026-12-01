using AlumniDirectoryEvent.Shared.Database;

namespace AlumniDirectoryEvent.Features.Education.AlumniDirectoryEvent;

public sealed class AlumniDirectoryEventShowAlumniDirectoryEventService
{
    private readonly AlumniDirectoryEventDatabase _database;

    public AlumniDirectoryEventShowAlumniDirectoryEventService(AlumniDirectoryEventDatabase database)
    {
        _database = database;
    }

    public Result<ShowAlumniDirectoryEventResponse> ShowAlumniDirectoryEvent(ShowAlumniDirectoryEventRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<AlumniDirectoryEventRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new AlumniDirectoryEventRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowAlumniDirectoryEventResponse>.Success(new ShowAlumniDirectoryEventResponse(records));
    }
}
