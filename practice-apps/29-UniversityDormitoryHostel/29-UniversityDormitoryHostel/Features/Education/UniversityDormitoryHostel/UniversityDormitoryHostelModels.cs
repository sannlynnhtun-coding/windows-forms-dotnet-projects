namespace UniversityDormitoryHostel.Features.Education.UniversityDormitoryHostel;

public sealed record UniversityDormitoryHostelRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowUniversityDormitoryHostelRequest;

public sealed record ShowUniversityDormitoryHostelResponse(
    IReadOnlyList<UniversityDormitoryHostelRecordDto> Records);

public sealed record ExecuteUniversityDormitoryHostelRequest(
    string RecordId,
    int Units);

public sealed record ExecuteUniversityDormitoryHostelResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
