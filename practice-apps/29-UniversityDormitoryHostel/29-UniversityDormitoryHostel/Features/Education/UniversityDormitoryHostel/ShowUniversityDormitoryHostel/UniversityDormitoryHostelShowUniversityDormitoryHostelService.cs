using UniversityDormitoryHostel.Shared.Database;

namespace UniversityDormitoryHostel.Features.Education.UniversityDormitoryHostel;

public sealed class UniversityDormitoryHostelShowUniversityDormitoryHostelService
{
    private readonly UniversityDormitoryHostelDatabase _database;

    public UniversityDormitoryHostelShowUniversityDormitoryHostelService(UniversityDormitoryHostelDatabase database)
    {
        _database = database;
    }

    public Result<ShowUniversityDormitoryHostelResponse> ShowUniversityDormitoryHostel(ShowUniversityDormitoryHostelRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<UniversityDormitoryHostelRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new UniversityDormitoryHostelRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowUniversityDormitoryHostelResponse>.Success(new ShowUniversityDormitoryHostelResponse(records));
    }
}
