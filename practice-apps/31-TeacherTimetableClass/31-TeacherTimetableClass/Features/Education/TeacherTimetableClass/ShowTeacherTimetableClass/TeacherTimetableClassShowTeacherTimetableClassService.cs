using TeacherTimetableClass.Shared.Database;

namespace TeacherTimetableClass.Features.Education.TeacherTimetableClass;

public sealed class TeacherTimetableClassShowTeacherTimetableClassService
{
    private readonly TeacherTimetableClassDatabase _database;

    public TeacherTimetableClassShowTeacherTimetableClassService(TeacherTimetableClassDatabase database)
    {
        _database = database;
    }

    public Result<ShowTeacherTimetableClassResponse> ShowTeacherTimetableClass(ShowTeacherTimetableClassRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<TeacherTimetableClassRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new TeacherTimetableClassRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowTeacherTimetableClassResponse>.Success(new ShowTeacherTimetableClassResponse(records));
    }
}
