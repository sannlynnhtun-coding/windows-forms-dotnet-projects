namespace HotelRoomReservation.Features.Hospitality.HotelRoomReservation;

public sealed record HotelRoomReservationRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowHotelRoomReservationRequest;

public sealed record ShowHotelRoomReservationResponse(
    IReadOnlyList<HotelRoomReservationRecordDto> Records);

public sealed record ExecuteHotelRoomReservationRequest(
    string RecordId,
    int Units);

public sealed record ExecuteHotelRoomReservationResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
