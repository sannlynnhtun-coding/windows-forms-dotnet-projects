namespace ElectronicsStock.Features.Business.ElectronicsStock;

public sealed record ElectronicsStockItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowElectronicsStockRequest;

public sealed record ShowElectronicsStockResponse(
    IReadOnlyList<ElectronicsStockItemDto> Items);

public sealed record ExecuteElectronicsStockRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteElectronicsStockResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
