namespace StudentInformationAdmission.Features.Education.StudentInformationAdmission;

public sealed record StudentInformationAdmissionRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowStudentInformationAdmissionRequest;

public sealed record ShowStudentInformationAdmissionResponse(
    IReadOnlyList<StudentInformationAdmissionRecordDto> Records);

public sealed record ExecuteStudentInformationAdmissionRequest(
    string RecordId,
    int Units);

public sealed record ExecuteStudentInformationAdmissionResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
