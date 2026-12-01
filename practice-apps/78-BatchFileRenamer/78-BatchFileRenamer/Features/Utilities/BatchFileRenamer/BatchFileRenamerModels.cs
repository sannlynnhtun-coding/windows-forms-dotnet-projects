namespace BatchFileRenamer.Features.Utilities.BatchFileRenamer;

public sealed record BatchFileRenamerRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowBatchFileRenamerRequest;

public sealed record ShowBatchFileRenamerResponse(
    IReadOnlyList<BatchFileRenamerRecordDto> Records);

public sealed record ExecuteBatchFileRenamerRequest(
    string RecordId,
    int Units);

public sealed record ExecuteBatchFileRenamerResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
