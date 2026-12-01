namespace PharmacyStock.Features.Business.PharmacyStock;

public sealed record PharmacyStockItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowPharmacyStockRequest;

public sealed record ShowPharmacyStockResponse(
    IReadOnlyList<PharmacyStockItemDto> Items);

public sealed record ExecutePharmacyStockRequest(
    string ItemId,
    int Quantity);

public sealed record ExecutePharmacyStockResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
