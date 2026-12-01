namespace VeterinaryClinicPatient.Features.Healthcare.VeterinaryClinicPatient;

public sealed record VeterinaryClinicPatientRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowVeterinaryClinicPatientRequest;

public sealed record ShowVeterinaryClinicPatientResponse(
    IReadOnlyList<VeterinaryClinicPatientRecordDto> Records);

public sealed record ExecuteVeterinaryClinicPatientRequest(
    string RecordId,
    int Units);

public sealed record ExecuteVeterinaryClinicPatientResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
