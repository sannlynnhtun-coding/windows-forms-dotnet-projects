namespace StationeryStock.Features.Business.StationeryStock;

public sealed record StationeryStockItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowStationeryStockRequest;

public sealed record ShowStationeryStockResponse(
    IReadOnlyList<StationeryStockItemDto> Items);

public sealed record ExecuteStationeryStockRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteStationeryStockResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
