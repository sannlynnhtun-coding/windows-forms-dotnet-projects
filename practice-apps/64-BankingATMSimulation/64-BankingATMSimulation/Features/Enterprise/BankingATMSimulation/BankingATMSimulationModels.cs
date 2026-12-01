namespace BankingATMSimulation.Features.Enterprise.BankingATMSimulation;

public sealed record BankingATMSimulationRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowBankingATMSimulationRequest;

public sealed record ShowBankingATMSimulationResponse(
    IReadOnlyList<BankingATMSimulationRecordDto> Records);

public sealed record ExecuteBankingATMSimulationRequest(
    string RecordId,
    int Units);

public sealed record ExecuteBankingATMSimulationResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
