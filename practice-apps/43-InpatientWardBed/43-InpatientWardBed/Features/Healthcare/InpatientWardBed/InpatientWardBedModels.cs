namespace InpatientWardBed.Features.Healthcare.InpatientWardBed;

public sealed record InpatientWardBedRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowInpatientWardBedRequest;

public sealed record ShowInpatientWardBedResponse(
    IReadOnlyList<InpatientWardBedRecordDto> Records);

public sealed record ExecuteInpatientWardBedRequest(
    string RecordId,
    int Units);

public sealed record ExecuteInpatientWardBedResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
