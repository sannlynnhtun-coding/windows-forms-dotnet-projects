namespace ParkingLotSlot.Features.Hospitality.ParkingLotSlot;

public sealed record ParkingLotSlotRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowParkingLotSlotRequest;

public sealed record ShowParkingLotSlotResponse(
    IReadOnlyList<ParkingLotSlotRecordDto> Records);

public sealed record ExecuteParkingLotSlotRequest(
    string RecordId,
    int Units);

public sealed record ExecuteParkingLotSlotResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
