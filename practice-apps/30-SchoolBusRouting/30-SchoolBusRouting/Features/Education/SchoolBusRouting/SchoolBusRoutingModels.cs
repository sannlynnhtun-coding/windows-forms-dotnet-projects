namespace SchoolBusRouting.Features.Education.SchoolBusRouting;

public sealed record SchoolBusRoutingRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowSchoolBusRoutingRequest;

public sealed record ShowSchoolBusRoutingResponse(
    IReadOnlyList<SchoolBusRoutingRecordDto> Records);

public sealed record ExecuteSchoolBusRoutingRequest(
    string RecordId,
    int Units);

public sealed record ExecuteSchoolBusRoutingResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
