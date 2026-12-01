namespace LANChatFile.Features.Utilities.LANChatFile;

public sealed record LANChatFileRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowLANChatFileRequest;

public sealed record ShowLANChatFileResponse(
    IReadOnlyList<LANChatFileRecordDto> Records);

public sealed record ExecuteLANChatFileRequest(
    string RecordId,
    int Units);

public sealed record ExecuteLANChatFileResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
