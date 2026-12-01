namespace DentalClinicAppointment.Features.Healthcare.DentalClinicAppointment;

public sealed record DentalClinicAppointmentRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowDentalClinicAppointmentRequest;

public sealed record ShowDentalClinicAppointmentResponse(
    IReadOnlyList<DentalClinicAppointmentRecordDto> Records);

public sealed record ExecuteDentalClinicAppointmentRequest(
    string RecordId,
    int Units);

public sealed record ExecuteDentalClinicAppointmentResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
