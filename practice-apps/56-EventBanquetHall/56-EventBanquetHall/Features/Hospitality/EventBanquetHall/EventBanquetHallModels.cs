namespace EventBanquetHall.Features.Hospitality.EventBanquetHall;

public sealed record EventBanquetHallRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowEventBanquetHallRequest;

public sealed record ShowEventBanquetHallResponse(
    IReadOnlyList<EventBanquetHallRecordDto> Records);

public sealed record ExecuteEventBanquetHallRequest(
    string RecordId,
    int Units);

public sealed record ExecuteEventBanquetHallResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
