namespace BakeryShop.Features.Business.BakeryShop;

public sealed record BakeryShopItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowBakeryShopRequest;

public sealed record ShowBakeryShopResponse(
    IReadOnlyList<BakeryShopItemDto> Items);

public sealed record ExecuteBakeryShopRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteBakeryShopResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
