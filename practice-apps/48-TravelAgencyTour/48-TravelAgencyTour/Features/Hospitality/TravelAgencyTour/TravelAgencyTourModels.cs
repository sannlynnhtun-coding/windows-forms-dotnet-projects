namespace TravelAgencyTour.Features.Hospitality.TravelAgencyTour;

public sealed record TravelAgencyTourRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowTravelAgencyTourRequest;

public sealed record ShowTravelAgencyTourResponse(
    IReadOnlyList<TravelAgencyTourRecordDto> Records);

public sealed record ExecuteTravelAgencyTourRequest(
    string RecordId,
    int Units);

public sealed record ExecuteTravelAgencyTourResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
