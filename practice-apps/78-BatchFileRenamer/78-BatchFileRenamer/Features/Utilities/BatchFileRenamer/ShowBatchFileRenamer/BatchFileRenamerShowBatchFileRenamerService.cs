using BatchFileRenamer.Shared.Database;

namespace BatchFileRenamer.Features.Utilities.BatchFileRenamer;

public sealed class BatchFileRenamerShowBatchFileRenamerService
{
    private readonly BatchFileRenamerDatabase _database;

    public BatchFileRenamerShowBatchFileRenamerService(BatchFileRenamerDatabase database)
    {
        _database = database;
    }

    public Result<ShowBatchFileRenamerResponse> ShowBatchFileRenamer(ShowBatchFileRenamerRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<BatchFileRenamerRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new BatchFileRenamerRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowBatchFileRenamerResponse>.Success(new ShowBatchFileRenamerResponse(records));
    }
}
