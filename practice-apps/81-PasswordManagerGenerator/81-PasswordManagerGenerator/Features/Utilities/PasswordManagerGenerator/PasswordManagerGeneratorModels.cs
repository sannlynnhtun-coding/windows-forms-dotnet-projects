namespace PasswordManagerGenerator.Features.Utilities.PasswordManagerGenerator;

public sealed record PasswordManagerGeneratorRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowPasswordManagerGeneratorRequest;

public sealed record ShowPasswordManagerGeneratorResponse(
    IReadOnlyList<PasswordManagerGeneratorRecordDto> Records);

public sealed record ExecutePasswordManagerGeneratorRequest(
    string RecordId,
    int Units);

public sealed record ExecutePasswordManagerGeneratorResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
