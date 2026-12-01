namespace CinemaTicketSeat.Features.Hospitality.CinemaTicketSeat;

public sealed record CinemaTicketSeatRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowCinemaTicketSeatRequest;

public sealed record ShowCinemaTicketSeatResponse(
    IReadOnlyList<CinemaTicketSeatRecordDto> Records);

public sealed record ExecuteCinemaTicketSeatRequest(
    string RecordId,
    int Units);

public sealed record ExecuteCinemaTicketSeatResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
