namespace MobileImei.Features.Business.MobileImei;

public sealed record MobileImeiItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowMobileImeiRequest;

public sealed record ShowMobileImeiResponse(
    IReadOnlyList<MobileImeiItemDto> Items);

public sealed record ExecuteMobileImeiRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteMobileImeiResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
