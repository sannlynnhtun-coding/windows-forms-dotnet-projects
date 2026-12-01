using AutomatedExamQuiz.Shared.Database;

namespace AutomatedExamQuiz.Features.Education.AutomatedExamQuiz;

public sealed class AutomatedExamQuizShowAutomatedExamQuizService
{
    private readonly AutomatedExamQuizDatabase _database;

    public AutomatedExamQuizShowAutomatedExamQuizService(AutomatedExamQuizDatabase database)
    {
        _database = database;
    }

    public Result<ShowAutomatedExamQuizResponse> ShowAutomatedExamQuiz(ShowAutomatedExamQuizRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<AutomatedExamQuizRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new AutomatedExamQuizRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowAutomatedExamQuizResponse>.Success(new ShowAutomatedExamQuizResponse(records));
    }
}
