using ScreenRecorderScreenshot.Shared.Database;

namespace ScreenRecorderScreenshot.Features.Utilities.ScreenRecorderScreenshot;

public sealed class ScreenRecorderScreenshotShowScreenRecorderScreenshotService
{
    private readonly ScreenRecorderScreenshotDatabase _database;

    public ScreenRecorderScreenshotShowScreenRecorderScreenshotService(ScreenRecorderScreenshotDatabase database)
    {
        _database = database;
    }

    public Result<ShowScreenRecorderScreenshotResponse> ShowScreenRecorderScreenshot(ShowScreenRecorderScreenshotRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<ScreenRecorderScreenshotRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new ScreenRecorderScreenshotRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowScreenRecorderScreenshotResponse>.Success(new ShowScreenRecorderScreenshotResponse(records));
    }
}
