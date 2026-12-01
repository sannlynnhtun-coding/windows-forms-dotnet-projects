namespace AcademicReferenceCitation.Features.Education.AcademicReferenceCitation;

public sealed record AcademicReferenceCitationRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowAcademicReferenceCitationRequest;

public sealed record ShowAcademicReferenceCitationResponse(
    IReadOnlyList<AcademicReferenceCitationRecordDto> Records);

public sealed record ExecuteAcademicReferenceCitationRequest(
    string RecordId,
    int Units);

public sealed record ExecuteAcademicReferenceCitationResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
