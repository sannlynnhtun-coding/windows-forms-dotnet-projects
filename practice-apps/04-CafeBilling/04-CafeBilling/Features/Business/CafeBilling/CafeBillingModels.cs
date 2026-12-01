namespace CafeBilling.Features.Business.CafeBilling;

public sealed record CafeBillingItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowCafeBillingRequest;

public sealed record ShowCafeBillingResponse(
    IReadOnlyList<CafeBillingItemDto> Items);

public sealed record ExecuteCafeBillingRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteCafeBillingResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
