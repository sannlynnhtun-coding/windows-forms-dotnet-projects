namespace AccountingLedgerBookkeeping.Features.Enterprise.AccountingLedgerBookkeeping;

public sealed record AccountingLedgerBookkeepingRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowAccountingLedgerBookkeepingRequest;

public sealed record ShowAccountingLedgerBookkeepingResponse(
    IReadOnlyList<AccountingLedgerBookkeepingRecordDto> Records);

public sealed record ExecuteAccountingLedgerBookkeepingRequest(
    string RecordId,
    int Units);

public sealed record ExecuteAccountingLedgerBookkeepingResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
