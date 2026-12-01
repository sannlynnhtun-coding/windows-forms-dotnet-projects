namespace InvoiceGenerator.Features.Business.InvoiceGenerator;

public sealed record InvoiceGeneratorItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowInvoiceGeneratorRequest;

public sealed record ShowInvoiceGeneratorResponse(
    IReadOnlyList<InvoiceGeneratorItemDto> Items);

public sealed record ExecuteInvoiceGeneratorRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteInvoiceGeneratorResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
