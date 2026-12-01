namespace JewelryBilling.Features.Business.JewelryBilling;

public sealed record JewelryBillingItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowJewelryBillingRequest;

public sealed record ShowJewelryBillingResponse(
    IReadOnlyList<JewelryBillingItemDto> Items);

public sealed record ExecuteJewelryBillingRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteJewelryBillingResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
