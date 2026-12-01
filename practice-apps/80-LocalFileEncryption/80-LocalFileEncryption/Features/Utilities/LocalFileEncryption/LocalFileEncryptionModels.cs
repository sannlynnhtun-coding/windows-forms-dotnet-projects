namespace LocalFileEncryption.Features.Utilities.LocalFileEncryption;

public sealed record LocalFileEncryptionRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowLocalFileEncryptionRequest;

public sealed record ShowLocalFileEncryptionResponse(
    IReadOnlyList<LocalFileEncryptionRecordDto> Records);

public sealed record ExecuteLocalFileEncryptionRequest(
    string RecordId,
    int Units);

public sealed record ExecuteLocalFileEncryptionResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
