namespace PettyCashReimbursement.Features.Enterprise.PettyCashReimbursement;

public sealed record PettyCashReimbursementRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowPettyCashReimbursementRequest;

public sealed record ShowPettyCashReimbursementResponse(
    IReadOnlyList<PettyCashReimbursementRecordDto> Records);

public sealed record ExecutePettyCashReimbursementRequest(
    string RecordId,
    int Units);

public sealed record ExecutePettyCashReimbursementResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
