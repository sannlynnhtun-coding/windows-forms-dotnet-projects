namespace SpareParts.Features.Business.SpareParts;

public sealed record SparePartsItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowSparePartsRequest;

public sealed record ShowSparePartsResponse(
    IReadOnlyList<SparePartsItemDto> Items);

public sealed record ExecuteSparePartsRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteSparePartsResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
