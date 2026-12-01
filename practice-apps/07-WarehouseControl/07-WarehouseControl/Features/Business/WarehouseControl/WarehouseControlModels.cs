namespace WarehouseControl.Features.Business.WarehouseControl;

public sealed record WarehouseControlItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowWarehouseControlRequest;

public sealed record ShowWarehouseControlResponse(
    IReadOnlyList<WarehouseControlItemDto> Items);

public sealed record ExecuteWarehouseControlRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteWarehouseControlResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
