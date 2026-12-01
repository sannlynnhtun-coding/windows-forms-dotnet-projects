using StudentGradingReport.Shared.Database;

namespace StudentGradingReport.Features.Education.StudentGradingReport;

public sealed class StudentGradingReportShowStudentGradingReportService
{
    private readonly StudentGradingReportDatabase _database;

    public StudentGradingReportShowStudentGradingReportService(StudentGradingReportDatabase database)
    {
        _database = database;
    }

    public Result<ShowStudentGradingReportResponse> ShowStudentGradingReport(ShowStudentGradingReportRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<StudentGradingReportRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new StudentGradingReportRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowStudentGradingReportResponse>.Success(new ShowStudentGradingReportResponse(records));
    }
}
