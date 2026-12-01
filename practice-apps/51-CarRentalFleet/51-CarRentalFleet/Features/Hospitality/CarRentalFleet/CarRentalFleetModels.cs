namespace CarRentalFleet.Features.Hospitality.CarRentalFleet;

public sealed record CarRentalFleetRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowCarRentalFleetRequest;

public sealed record ShowCarRentalFleetResponse(
    IReadOnlyList<CarRentalFleetRecordDto> Records);

public sealed record ExecuteCarRentalFleetRequest(
    string RecordId,
    int Units);

public sealed record ExecuteCarRentalFleetResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
