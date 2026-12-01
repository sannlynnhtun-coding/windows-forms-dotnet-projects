using ScholarshipFinancialAid.Shared.Database;

namespace ScholarshipFinancialAid.Features.Education.ScholarshipFinancialAid;

public sealed class ScholarshipFinancialAidShowScholarshipFinancialAidService
{
    private readonly ScholarshipFinancialAidDatabase _database;

    public ScholarshipFinancialAidShowScholarshipFinancialAidService(ScholarshipFinancialAidDatabase database)
    {
        _database = database;
    }

    public Result<ShowScholarshipFinancialAidResponse> ShowScholarshipFinancialAid(ShowScholarshipFinancialAidRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<ScholarshipFinancialAidRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new ScholarshipFinancialAidRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowScholarshipFinancialAidResponse>.Success(new ShowScholarshipFinancialAidResponse(records));
    }
}
