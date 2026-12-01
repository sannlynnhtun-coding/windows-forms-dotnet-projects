namespace UniversityCourseRegistration.Features.Education.UniversityCourseRegistration;

public sealed record UniversityCourseRegistrationRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowUniversityCourseRegistrationRequest;

public sealed record ShowUniversityCourseRegistrationResponse(
    IReadOnlyList<UniversityCourseRegistrationRecordDto> Records);

public sealed record ExecuteUniversityCourseRegistrationRequest(
    string RecordId,
    int Units);

public sealed record ExecuteUniversityCourseRegistrationResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
