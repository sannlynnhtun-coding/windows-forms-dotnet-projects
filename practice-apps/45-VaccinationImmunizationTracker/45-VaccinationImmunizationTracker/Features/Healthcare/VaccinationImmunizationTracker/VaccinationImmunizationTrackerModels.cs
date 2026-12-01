namespace VaccinationImmunizationTracker.Features.Healthcare.VaccinationImmunizationTracker;

public sealed record VaccinationImmunizationTrackerRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowVaccinationImmunizationTrackerRequest;

public sealed record ShowVaccinationImmunizationTrackerResponse(
    IReadOnlyList<VaccinationImmunizationTrackerRecordDto> Records);

public sealed record ExecuteVaccinationImmunizationTrackerRequest(
    string RecordId,
    int Units);

public sealed record ExecuteVaccinationImmunizationTrackerResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
