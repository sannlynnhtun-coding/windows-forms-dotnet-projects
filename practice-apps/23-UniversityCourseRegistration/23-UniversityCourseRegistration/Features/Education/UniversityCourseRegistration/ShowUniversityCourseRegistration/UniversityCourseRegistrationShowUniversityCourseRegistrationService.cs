using UniversityCourseRegistration.Shared.Database;

namespace UniversityCourseRegistration.Features.Education.UniversityCourseRegistration;

public sealed class UniversityCourseRegistrationShowUniversityCourseRegistrationService
{
    private readonly UniversityCourseRegistrationDatabase _database;

    public UniversityCourseRegistrationShowUniversityCourseRegistrationService(UniversityCourseRegistrationDatabase database)
    {
        _database = database;
    }

    public Result<ShowUniversityCourseRegistrationResponse> ShowUniversityCourseRegistration(ShowUniversityCourseRegistrationRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<UniversityCourseRegistrationRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new UniversityCourseRegistrationRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowUniversityCourseRegistrationResponse>.Success(new ShowUniversityCourseRegistrationResponse(records));
    }
}
