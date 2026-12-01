namespace VendorProcurement.Features.Business.VendorProcurement;

public sealed record VendorProcurementItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowVendorProcurementRequest;

public sealed record ShowVendorProcurementResponse(
    IReadOnlyList<VendorProcurementItemDto> Items);

public sealed record ExecuteVendorProcurementRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteVendorProcurementResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
