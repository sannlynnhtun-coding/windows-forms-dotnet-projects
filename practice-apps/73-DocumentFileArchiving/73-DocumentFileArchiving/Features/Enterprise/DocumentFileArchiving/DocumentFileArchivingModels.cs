namespace DocumentFileArchiving.Features.Enterprise.DocumentFileArchiving;

public sealed record DocumentFileArchivingRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowDocumentFileArchivingRequest;

public sealed record ShowDocumentFileArchivingResponse(
    IReadOnlyList<DocumentFileArchivingRecordDto> Records);

public sealed record ExecuteDocumentFileArchivingRequest(
    string RecordId,
    int Units);

public sealed record ExecuteDocumentFileArchivingResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
