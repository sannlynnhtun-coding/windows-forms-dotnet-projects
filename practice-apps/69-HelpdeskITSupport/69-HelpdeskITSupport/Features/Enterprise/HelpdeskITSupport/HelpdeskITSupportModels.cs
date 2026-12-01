namespace HelpdeskITSupport.Features.Enterprise.HelpdeskITSupport;

public sealed record HelpdeskITSupportRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowHelpdeskITSupportRequest;

public sealed record ShowHelpdeskITSupportResponse(
    IReadOnlyList<HelpdeskITSupportRecordDto> Records);

public sealed record ExecuteHelpdeskITSupportRequest(
    string RecordId,
    int Units);

public sealed record ExecuteHelpdeskITSupportResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
