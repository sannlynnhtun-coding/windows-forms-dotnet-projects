namespace BusinessPracticeSystem.Features.Business.SupermarketCheckout;

#region Immutable contracts

public sealed record SupermarketProduct(
    string ProductId,
    string Sku,
    string Name,
    string Unit,
    decimal Price,
    long Revision,
    decimal Available);

public sealed record SupermarketSaleLine(string ProductId, long PriceRevision, decimal Quantity);

public sealed record SupermarketReceiptLine(
    int Number,
    string ProductId,
    string Name,
    string Unit,
    decimal Quantity,
    decimal UnitPrice,
    decimal Total);

public sealed record SupermarketReceipt(
    string SaleId,
    DateOnly BusinessDate,
    string Currency,
    decimal Subtotal,
    decimal Tax,
    decimal Total,
    decimal Tender,
    decimal Change,
    IReadOnlyList<SupermarketReceiptLine> Lines);

public sealed record ShowSupermarketCheckoutRequest(string ScopeId);

public sealed record ShowSupermarketCheckoutResponse(
    string Currency,
    IReadOnlyList<SupermarketProduct> Products,
    IReadOnlyList<SupermarketReceipt> Receipts);

public sealed record CompleteSupermarketSaleRequest(
    string ScopeId,
    string OperationId,
    IReadOnlyList<SupermarketSaleLine> Lines,
    decimal TaxRate,
    decimal Tender,
    DateOnly BusinessDate);

public sealed record CompleteSupermarketSaleResponse(SupermarketReceipt Receipt);

#endregion
