using CustomRichText.Shared.Database;

namespace CustomRichText.Features.Utilities.CustomRichText;

public sealed class CustomRichTextShowCustomRichTextService
{
    private readonly CustomRichTextDatabase _database;

    public CustomRichTextShowCustomRichTextService(CustomRichTextDatabase database)
    {
        _database = database;
    }

    public Result<ShowCustomRichTextResponse> ShowCustomRichText(ShowCustomRichTextRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<CustomRichTextRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new CustomRichTextRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowCustomRichTextResponse>.Success(new ShowCustomRichTextResponse(records));
    }
}
