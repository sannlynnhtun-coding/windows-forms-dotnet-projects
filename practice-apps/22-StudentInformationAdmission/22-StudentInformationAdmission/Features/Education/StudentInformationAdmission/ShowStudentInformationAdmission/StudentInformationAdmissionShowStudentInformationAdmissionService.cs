using StudentInformationAdmission.Shared.Database;

namespace StudentInformationAdmission.Features.Education.StudentInformationAdmission;

public sealed class StudentInformationAdmissionShowStudentInformationAdmissionService
{
    private readonly StudentInformationAdmissionDatabase _database;

    public StudentInformationAdmissionShowStudentInformationAdmissionService(StudentInformationAdmissionDatabase database)
    {
        _database = database;
    }

    public Result<ShowStudentInformationAdmissionResponse> ShowStudentInformationAdmission(ShowStudentInformationAdmissionRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<StudentInformationAdmissionRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new StudentInformationAdmissionRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowStudentInformationAdmissionResponse>.Success(new ShowStudentInformationAdmissionResponse(records));
    }
}
