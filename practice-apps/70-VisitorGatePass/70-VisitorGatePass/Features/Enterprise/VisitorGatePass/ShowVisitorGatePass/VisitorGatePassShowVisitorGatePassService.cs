using VisitorGatePass.Shared.Database;

namespace VisitorGatePass.Features.Enterprise.VisitorGatePass;

public sealed class VisitorGatePassShowVisitorGatePassService
{
    private readonly VisitorGatePassDatabase _database;

    public VisitorGatePassShowVisitorGatePassService(VisitorGatePassDatabase database)
    {
        _database = database;
    }

    public Result<ShowVisitorGatePassResponse> ShowVisitorGatePass(ShowVisitorGatePassRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<VisitorGatePassRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new VisitorGatePassRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowVisitorGatePassResponse>.Success(new ShowVisitorGatePassResponse(records));
    }
}
