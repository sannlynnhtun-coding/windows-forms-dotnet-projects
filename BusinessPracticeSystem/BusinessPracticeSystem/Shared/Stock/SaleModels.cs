namespace BusinessPracticeSystem.Shared.Stock;

#region Independent reusable sale-posting capability contracts

public sealed record PostingLine(
    StockKey Stock,
    long PriceRevision,
    decimal Quantity,
    bool WholeUnits,
    decimal? OverridePrice = null,
    long ChargesMinor = 0,
    string SerialValue = "");

public sealed record PostingRequest(
    string ScopeId,
    string OperationId,
    DateOnly BusinessDate,
    decimal TaxRate,
    decimal Tender,
    IReadOnlyList<PostingLine> Lines,
    string BranchId = "");

public sealed record SaleReceiptLine(
    int Number,
    string ProductId,
    string Name,
    string Unit,
    decimal Quantity,
    decimal UnitPrice,
    decimal Total,
    string VariantKey = "",
    string BatchKey = "",
    string SerialValue = "",
    string BinKey = "",
    decimal Charges = 0);

public sealed record SaleReceipt(
    string SaleId,
    DateOnly BusinessDate,
    string Currency,
    decimal Subtotal,
    decimal Tax,
    decimal Total,
    decimal Tender,
    decimal Change,
    IReadOnlyList<SaleReceiptLine> Lines);

public sealed record SaleDaySummary(int Count, decimal Revenue, IReadOnlyList<string> References);

#endregion
