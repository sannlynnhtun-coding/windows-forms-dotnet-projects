using PettyCashReimbursement.Shared.Database;

namespace PettyCashReimbursement.Features.Enterprise.PettyCashReimbursement;

public sealed class PettyCashReimbursementShowPettyCashReimbursementService
{
    private readonly PettyCashReimbursementDatabase _database;

    public PettyCashReimbursementShowPettyCashReimbursementService(PettyCashReimbursementDatabase database)
    {
        _database = database;
    }

    public Result<ShowPettyCashReimbursementResponse> ShowPettyCashReimbursement(ShowPettyCashReimbursementRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<PettyCashReimbursementRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new PettyCashReimbursementRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowPettyCashReimbursementResponse>.Success(new ShowPettyCashReimbursementResponse(records));
    }
}
