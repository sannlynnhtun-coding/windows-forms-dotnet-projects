namespace DiagnosticLabPathology.Features.Healthcare.DiagnosticLabPathology;

public sealed record DiagnosticLabPathologyRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowDiagnosticLabPathologyRequest;

public sealed record ShowDiagnosticLabPathologyResponse(
    IReadOnlyList<DiagnosticLabPathologyRecordDto> Records);

public sealed record ExecuteDiagnosticLabPathologyRequest(
    string RecordId,
    int Units);

public sealed record ExecuteDiagnosticLabPathologyResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
