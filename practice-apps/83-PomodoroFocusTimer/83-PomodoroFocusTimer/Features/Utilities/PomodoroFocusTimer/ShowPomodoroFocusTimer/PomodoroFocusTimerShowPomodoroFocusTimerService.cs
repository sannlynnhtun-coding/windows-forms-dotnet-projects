using PomodoroFocusTimer.Shared.Database;

namespace PomodoroFocusTimer.Features.Utilities.PomodoroFocusTimer;

public sealed class PomodoroFocusTimerShowPomodoroFocusTimerService
{
    private readonly PomodoroFocusTimerDatabase _database;

    public PomodoroFocusTimerShowPomodoroFocusTimerService(PomodoroFocusTimerDatabase database)
    {
        _database = database;
    }

    public Result<ShowPomodoroFocusTimerResponse> ShowPomodoroFocusTimer(ShowPomodoroFocusTimerRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<PomodoroFocusTimerRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new PomodoroFocusTimerRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowPomodoroFocusTimerResponse>.Success(new ShowPomodoroFocusTimerResponse(records));
    }
}
