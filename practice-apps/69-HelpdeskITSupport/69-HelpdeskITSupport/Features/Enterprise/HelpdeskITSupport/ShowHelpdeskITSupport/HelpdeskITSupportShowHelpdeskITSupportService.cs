using HelpdeskITSupport.Shared.Database;

namespace HelpdeskITSupport.Features.Enterprise.HelpdeskITSupport;

public sealed class HelpdeskITSupportShowHelpdeskITSupportService
{
    private readonly HelpdeskITSupportDatabase _database;

    public HelpdeskITSupportShowHelpdeskITSupportService(HelpdeskITSupportDatabase database)
    {
        _database = database;
    }

    public Result<ShowHelpdeskITSupportResponse> ShowHelpdeskITSupport(ShowHelpdeskITSupportRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<HelpdeskITSupportRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new HelpdeskITSupportRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowHelpdeskITSupportResponse>.Success(new ShowHelpdeskITSupportResponse(records));
    }
}
