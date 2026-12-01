namespace ScientificProgrammerCalculator.Features.Utilities.ScientificProgrammerCalculator;

public sealed record ScientificProgrammerCalculatorRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowScientificProgrammerCalculatorRequest;

public sealed record ShowScientificProgrammerCalculatorResponse(
    IReadOnlyList<ScientificProgrammerCalculatorRecordDto> Records);

public sealed record ExecuteScientificProgrammerCalculatorRequest(
    string RecordId,
    int Units);

public sealed record ExecuteScientificProgrammerCalculatorResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
