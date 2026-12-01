namespace GarmentPos.Features.Business.GarmentPos;

public sealed record GarmentPosItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowGarmentPosRequest;

public sealed record ShowGarmentPosResponse(
    IReadOnlyList<GarmentPosItemDto> Items);

public sealed record ExecuteGarmentPosRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteGarmentPosResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
