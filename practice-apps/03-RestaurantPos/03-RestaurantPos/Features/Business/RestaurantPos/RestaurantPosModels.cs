namespace RestaurantPos.Features.Business.RestaurantPos;

public sealed record RestaurantPosItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowRestaurantPosRequest;

public sealed record ShowRestaurantPosResponse(
    IReadOnlyList<RestaurantPosItemDto> Items);

public sealed record ExecuteRestaurantPosRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteRestaurantPosResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
