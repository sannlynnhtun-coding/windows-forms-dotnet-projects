using ClipboardHistoryManager.Shared.Database;

namespace ClipboardHistoryManager.Features.Utilities.ClipboardHistoryManager;

public sealed class ClipboardHistoryManagerShowClipboardHistoryManagerService
{
    private readonly ClipboardHistoryManagerDatabase _database;

    public ClipboardHistoryManagerShowClipboardHistoryManagerService(ClipboardHistoryManagerDatabase database)
    {
        _database = database;
    }

    public Result<ShowClipboardHistoryManagerResponse> ShowClipboardHistoryManager(ShowClipboardHistoryManagerRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<ClipboardHistoryManagerRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new ClipboardHistoryManagerRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowClipboardHistoryManagerResponse>.Success(new ShowClipboardHistoryManagerResponse(records));
    }
}
