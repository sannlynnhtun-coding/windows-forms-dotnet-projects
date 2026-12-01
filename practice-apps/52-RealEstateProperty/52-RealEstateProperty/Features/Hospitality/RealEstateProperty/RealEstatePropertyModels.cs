namespace RealEstateProperty.Features.Hospitality.RealEstateProperty;

public sealed record RealEstatePropertyRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowRealEstatePropertyRequest;

public sealed record ShowRealEstatePropertyResponse(
    IReadOnlyList<RealEstatePropertyRecordDto> Records);

public sealed record ExecuteRealEstatePropertyRequest(
    string RecordId,
    int Units);

public sealed record ExecuteRealEstatePropertyResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
