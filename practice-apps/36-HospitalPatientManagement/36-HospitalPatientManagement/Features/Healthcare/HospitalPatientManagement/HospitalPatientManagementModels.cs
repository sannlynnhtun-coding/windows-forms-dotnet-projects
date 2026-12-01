namespace HospitalPatientManagement.Features.Healthcare.HospitalPatientManagement;

public sealed record HospitalPatientManagementRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowHospitalPatientManagementRequest;

public sealed record ShowHospitalPatientManagementResponse(
    IReadOnlyList<HospitalPatientManagementRecordDto> Records);

public sealed record ExecuteHospitalPatientManagementRequest(
    string RecordId,
    int Units);

public sealed record ExecuteHospitalPatientManagementResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
