using SchoolManagement.Shared.Database;

namespace SchoolManagement.Features.Education.SchoolManagement;

public sealed class SchoolManagementShowSchoolManagementService
{
    private readonly SchoolManagementDatabase _database;

    public SchoolManagementShowSchoolManagementService(SchoolManagementDatabase database)
    {
        _database = database;
    }

    public Result<ShowSchoolManagementResponse> ShowSchoolManagement(ShowSchoolManagementRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<SchoolManagementRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new SchoolManagementRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowSchoolManagementResponse>.Success(new ShowSchoolManagementResponse(records));
    }
}
