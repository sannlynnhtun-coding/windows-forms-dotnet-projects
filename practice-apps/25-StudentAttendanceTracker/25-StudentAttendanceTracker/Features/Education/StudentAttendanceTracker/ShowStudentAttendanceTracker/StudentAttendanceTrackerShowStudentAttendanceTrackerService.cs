using StudentAttendanceTracker.Shared.Database;

namespace StudentAttendanceTracker.Features.Education.StudentAttendanceTracker;

public sealed class StudentAttendanceTrackerShowStudentAttendanceTrackerService
{
    private readonly StudentAttendanceTrackerDatabase _database;

    public StudentAttendanceTrackerShowStudentAttendanceTrackerService(StudentAttendanceTrackerDatabase database)
    {
        _database = database;
    }

    public Result<ShowStudentAttendanceTrackerResponse> ShowStudentAttendanceTracker(ShowStudentAttendanceTrackerRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<StudentAttendanceTrackerRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new StudentAttendanceTrackerRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowStudentAttendanceTrackerResponse>.Success(new ShowStudentAttendanceTrackerResponse(records));
    }
}
