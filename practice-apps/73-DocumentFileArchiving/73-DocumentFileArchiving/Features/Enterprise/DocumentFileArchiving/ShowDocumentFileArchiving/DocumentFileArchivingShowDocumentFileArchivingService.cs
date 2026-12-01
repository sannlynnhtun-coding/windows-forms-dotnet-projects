using DocumentFileArchiving.Shared.Database;

namespace DocumentFileArchiving.Features.Enterprise.DocumentFileArchiving;

public sealed class DocumentFileArchivingShowDocumentFileArchivingService
{
    private readonly DocumentFileArchivingDatabase _database;

    public DocumentFileArchivingShowDocumentFileArchivingService(DocumentFileArchivingDatabase database)
    {
        _database = database;
    }

    public Result<ShowDocumentFileArchivingResponse> ShowDocumentFileArchiving(ShowDocumentFileArchivingRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<DocumentFileArchivingRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new DocumentFileArchivingRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowDocumentFileArchivingResponse>.Success(new ShowDocumentFileArchivingResponse(records));
    }
}
