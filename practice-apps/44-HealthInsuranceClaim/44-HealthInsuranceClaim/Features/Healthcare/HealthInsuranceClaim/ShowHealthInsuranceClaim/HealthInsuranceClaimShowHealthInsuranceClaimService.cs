using HealthInsuranceClaim.Shared.Database;

namespace HealthInsuranceClaim.Features.Healthcare.HealthInsuranceClaim;

public sealed class HealthInsuranceClaimShowHealthInsuranceClaimService
{
    private readonly HealthInsuranceClaimDatabase _database;

    public HealthInsuranceClaimShowHealthInsuranceClaimService(HealthInsuranceClaimDatabase database)
    {
        _database = database;
    }

    public Result<ShowHealthInsuranceClaimResponse> ShowHealthInsuranceClaim(ShowHealthInsuranceClaimRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<HealthInsuranceClaimRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new HealthInsuranceClaimRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowHealthInsuranceClaimResponse>.Success(new ShowHealthInsuranceClaimResponse(records));
    }
}
