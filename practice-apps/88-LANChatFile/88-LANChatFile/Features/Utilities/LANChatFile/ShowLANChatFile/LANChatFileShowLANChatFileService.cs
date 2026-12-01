using LANChatFile.Shared.Database;

namespace LANChatFile.Features.Utilities.LANChatFile;

public sealed class LANChatFileShowLANChatFileService
{
    private readonly LANChatFileDatabase _database;

    public LANChatFileShowLANChatFileService(LANChatFileDatabase database)
    {
        _database = database;
    }

    public Result<ShowLANChatFileResponse> ShowLANChatFile(ShowLANChatFileRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<LANChatFileRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new LANChatFileRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowLANChatFileResponse>.Success(new ShowLANChatFileResponse(records));
    }
}
