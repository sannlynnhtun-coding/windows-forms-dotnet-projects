namespace AlumniDirectoryEvent.Features.Education.AlumniDirectoryEvent;

public sealed record AlumniDirectoryEventRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowAlumniDirectoryEventRequest;

public sealed record ShowAlumniDirectoryEventResponse(
    IReadOnlyList<AlumniDirectoryEventRecordDto> Records);

public sealed record ExecuteAlumniDirectoryEventRequest(
    string RecordId,
    int Units);

public sealed record ExecuteAlumniDirectoryEventResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
