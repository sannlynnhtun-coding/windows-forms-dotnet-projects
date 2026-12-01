namespace SchoolManagement.Features.Education.SchoolManagement;

public sealed record SchoolManagementRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowSchoolManagementRequest;

public sealed record ShowSchoolManagementResponse(
    IReadOnlyList<SchoolManagementRecordDto> Records);

public sealed record ExecuteSchoolManagementRequest(
    string RecordId,
    int Units);

public sealed record ExecuteSchoolManagementResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
