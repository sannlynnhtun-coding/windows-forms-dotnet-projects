using EventBanquetHall.Shared.Database;

namespace EventBanquetHall.Features.Hospitality.EventBanquetHall;

public sealed class EventBanquetHallShowEventBanquetHallService
{
    private readonly EventBanquetHallDatabase _database;

    public EventBanquetHallShowEventBanquetHallService(EventBanquetHallDatabase database)
    {
        _database = database;
    }

    public Result<ShowEventBanquetHallResponse> ShowEventBanquetHall(ShowEventBanquetHallRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<EventBanquetHallRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new EventBanquetHallRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowEventBanquetHallResponse>.Success(new ShowEventBanquetHallResponse(records));
    }
}
