namespace HealthInsuranceClaim.Features.Healthcare.HealthInsuranceClaim;

public sealed record HealthInsuranceClaimRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowHealthInsuranceClaimRequest;

public sealed record ShowHealthInsuranceClaimResponse(
    IReadOnlyList<HealthInsuranceClaimRecordDto> Records);

public sealed record ExecuteHealthInsuranceClaimRequest(
    string RecordId,
    int Units);

public sealed record ExecuteHealthInsuranceClaimResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
