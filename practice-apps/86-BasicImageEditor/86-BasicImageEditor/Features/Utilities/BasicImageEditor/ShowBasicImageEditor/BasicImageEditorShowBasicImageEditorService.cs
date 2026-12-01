using BasicImageEditor.Shared.Database;

namespace BasicImageEditor.Features.Utilities.BasicImageEditor;

public sealed class BasicImageEditorShowBasicImageEditorService
{
    private readonly BasicImageEditorDatabase _database;

    public BasicImageEditorShowBasicImageEditorService(BasicImageEditorDatabase database)
    {
        _database = database;
    }

    public Result<ShowBasicImageEditorResponse> ShowBasicImageEditor(ShowBasicImageEditorRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<BasicImageEditorRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new BasicImageEditorRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowBasicImageEditorResponse>.Success(new ShowBasicImageEditorResponse(records));
    }
}
