using MemoryCardMatching.Shared.Database;

namespace MemoryCardMatching.Features.Games.MemoryCardMatching;

public sealed class MemoryCardMatchingShowMemoryCardMatchingService
{
    private readonly MemoryCardMatchingDatabase _database;

    public MemoryCardMatchingShowMemoryCardMatchingService(MemoryCardMatchingDatabase database)
    {
        _database = database;
    }

    public Result<ShowMemoryCardMatchingResponse> ShowMemoryCardMatching(ShowMemoryCardMatchingRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<MemoryCardMatchingRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new MemoryCardMatchingRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowMemoryCardMatchingResponse>.Success(new ShowMemoryCardMatchingResponse(records));
    }
}
