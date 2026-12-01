using LocalFileEncryption.Shared.Database;

namespace LocalFileEncryption.Features.Utilities.LocalFileEncryption;

public sealed class LocalFileEncryptionShowLocalFileEncryptionService
{
    private readonly LocalFileEncryptionDatabase _database;

    public LocalFileEncryptionShowLocalFileEncryptionService(LocalFileEncryptionDatabase database)
    {
        _database = database;
    }

    public Result<ShowLocalFileEncryptionResponse> ShowLocalFileEncryption(ShowLocalFileEncryptionRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<LocalFileEncryptionRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new LocalFileEncryptionRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowLocalFileEncryptionResponse>.Success(new ShowLocalFileEncryptionResponse(records));
    }
}
