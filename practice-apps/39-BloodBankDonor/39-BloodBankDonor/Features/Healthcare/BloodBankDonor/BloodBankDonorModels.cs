namespace BloodBankDonor.Features.Healthcare.BloodBankDonor;

public sealed record BloodBankDonorRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowBloodBankDonorRequest;

public sealed record ShowBloodBankDonorResponse(
    IReadOnlyList<BloodBankDonorRecordDto> Records);

public sealed record ExecuteBloodBankDonorRequest(
    string RecordId,
    int Units);

public sealed record ExecuteBloodBankDonorResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
