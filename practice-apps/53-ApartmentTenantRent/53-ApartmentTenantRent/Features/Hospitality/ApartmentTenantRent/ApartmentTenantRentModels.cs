namespace ApartmentTenantRent.Features.Hospitality.ApartmentTenantRent;

public sealed record ApartmentTenantRentRecordDto(
    string RecordId,
    string Name,
    long ValueMinor,
    int Units);

public sealed record ShowApartmentTenantRentRequest;

public sealed record ShowApartmentTenantRentResponse(
    IReadOnlyList<ApartmentTenantRentRecordDto> Records);

public sealed record ExecuteApartmentTenantRentRequest(
    string RecordId,
    int Units);

public sealed record ExecuteApartmentTenantRentResponse(
    string LogId,
    string RecordId,
    int Units,
    long TotalMinor);
