namespace MeetingRoomBooking.Features.Enterprise.MeetingRoomBooking;

public sealed record MeetingRoomBookingRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowMeetingRoomBookingRequest;

public sealed record ShowMeetingRoomBookingResponse(
    IReadOnlyList<MeetingRoomBookingRecordDto> Records);

public sealed record ExecuteMeetingRoomBookingRequest(
    string RecordId,
    int Units);

public sealed record ExecuteMeetingRoomBookingResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
