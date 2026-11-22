using BusinessPracticeSystem.Shared.Stock;

namespace BusinessPracticeSystem.Features.Business.HardwareBilling;

#region Immutable hardware workflow contracts

public sealed record HardwareProduct(
    string ProductId,
    string Sku,
    string Name,
    string Unit,
    decimal Price,
    long Revision,
    decimal Available);

public sealed record HardwareSaleLine(string ProductId, long PriceRevision, decimal Quantity);

public sealed record ShowHardwareBillingRequest(string ScopeId);

public sealed record ShowHardwareBillingResponse(
    IReadOnlyList<HardwareProduct> Products,
    IReadOnlyList<SaleReceipt> Receipts);

public sealed record CompleteHardwareSaleRequest(
    string ScopeId,
    string OperationId,
    IReadOnlyList<HardwareSaleLine> Lines,
    decimal TaxRate,
    decimal Tender,
    DateOnly BusinessDate);

public sealed record CompleteHardwareSaleResponse(SaleReceipt Receipt);

#endregion
