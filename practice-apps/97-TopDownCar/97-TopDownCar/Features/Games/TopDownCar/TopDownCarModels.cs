namespace TopDownCar.Features.Games.TopDownCar;

public sealed record TopDownCarRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowTopDownCarRequest;

public sealed record ShowTopDownCarResponse(
    IReadOnlyList<TopDownCarRecordDto> Records);

public sealed record ExecuteTopDownCarRequest(
    string RecordId,
    int Units);

public sealed record ExecuteTopDownCarResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
