namespace EcommerceFulfillment.Features.Business.EcommerceFulfillment;

public sealed record EcommerceFulfillmentItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowEcommerceFulfillmentRequest;

public sealed record ShowEcommerceFulfillmentResponse(
    IReadOnlyList<EcommerceFulfillmentItemDto> Items);

public sealed record ExecuteEcommerceFulfillmentRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteEcommerceFulfillmentResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
