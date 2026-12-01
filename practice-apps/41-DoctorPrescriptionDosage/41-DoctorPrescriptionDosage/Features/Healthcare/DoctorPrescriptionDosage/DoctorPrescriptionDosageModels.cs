namespace DoctorPrescriptionDosage.Features.Healthcare.DoctorPrescriptionDosage;

public sealed record DoctorPrescriptionDosageRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowDoctorPrescriptionDosageRequest;

public sealed record ShowDoctorPrescriptionDosageResponse(
    IReadOnlyList<DoctorPrescriptionDosageRecordDto> Records);

public sealed record ExecuteDoctorPrescriptionDosageRequest(
    string RecordId,
    int Units);

public sealed record ExecuteDoctorPrescriptionDosageResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
