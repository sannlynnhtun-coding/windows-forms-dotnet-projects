namespace HardwareBilling.Features.Business.HardwareBilling;

public sealed record HardwareItemDto(
    string ItemId,
    string Sku,
    string Name,
    string Unit,
    bool IsWholeUnit,
    long UnitPriceMinor,
    decimal StockQuantity);

public sealed record ShowHardwareBillingRequest;

public sealed record ShowHardwareBillingResponse(
    IReadOnlyList<HardwareItemDto> Items);

public sealed record HardwareBillLineInput(
    string ItemId,
    decimal Quantity);

public sealed record CompleteHardwareSaleRequest(
    IReadOnlyList<HardwareBillLineInput> Lines,
    long TenderMinor);

public sealed record HardwareReceiptLineDto(
    string ItemId,
    string ItemName,
    string Unit,
    long UnitPriceMinor,
    decimal Quantity,
    long LineTotalMinor);

public sealed record CompleteHardwareSaleResponse(
    string SaleId,
    long TotalMinor,
    long TenderMinor,
    long ChangeMinor,
    IReadOnlyList<HardwareReceiptLineDto> Lines);
