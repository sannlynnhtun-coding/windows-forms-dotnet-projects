using AccountingLedgerBookkeeping.Shared.Database;

namespace AccountingLedgerBookkeeping.Features.Enterprise.AccountingLedgerBookkeeping;

public sealed class AccountingLedgerBookkeepingShowAccountingLedgerBookkeepingService
{
    private readonly AccountingLedgerBookkeepingDatabase _database;

    public AccountingLedgerBookkeepingShowAccountingLedgerBookkeepingService(AccountingLedgerBookkeepingDatabase database)
    {
        _database = database;
    }

    public Result<ShowAccountingLedgerBookkeepingResponse> ShowAccountingLedgerBookkeeping(ShowAccountingLedgerBookkeepingRequest request)
    {
        #region Load records from Turso database

        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT RecordId, Name, ValueMinor, Units FROM PracticeRecord ORDER BY Name;";

        var records = new List<AccountingLedgerBookkeepingRecordDto>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new AccountingLedgerBookkeepingRecordDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt64(2),
                reader.GetInt32(3)));
        }

        #endregion

        return Result<ShowAccountingLedgerBookkeepingResponse>.Success(new ShowAccountingLedgerBookkeepingResponse(records));
    }
}
