namespace BusTicketBooking.Features.Hospitality.BusTicketBooking;

public sealed record BusTicketBookingRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowBusTicketBookingRequest;

public sealed record ShowBusTicketBookingResponse(
    IReadOnlyList<BusTicketBookingRecordDto> Records);

public sealed record ExecuteBusTicketBookingRequest(
    string RecordId,
    int Units);

public sealed record ExecuteBusTicketBookingResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
