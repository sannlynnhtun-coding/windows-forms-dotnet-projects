namespace ResortSpaBooking.Features.Hospitality.ResortSpaBooking;

public sealed record ResortSpaBookingRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowResortSpaBookingRequest;

public sealed record ShowResortSpaBookingResponse(
    IReadOnlyList<ResortSpaBookingRecordDto> Records);

public sealed record ExecuteResortSpaBookingRequest(
    string RecordId,
    int Units);

public sealed record ExecuteResortSpaBookingResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
