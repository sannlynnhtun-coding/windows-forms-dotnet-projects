namespace AirlineTicketReservation.Features.Hospitality.AirlineTicketReservation;

public sealed record AirlineTicketReservationRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowAirlineTicketReservationRequest;

public sealed record ShowAirlineTicketReservationResponse(
    IReadOnlyList<AirlineTicketReservationRecordDto> Records);

public sealed record ExecuteAirlineTicketReservationRequest(
    string RecordId,
    int Units);

public sealed record ExecuteAirlineTicketReservationResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
