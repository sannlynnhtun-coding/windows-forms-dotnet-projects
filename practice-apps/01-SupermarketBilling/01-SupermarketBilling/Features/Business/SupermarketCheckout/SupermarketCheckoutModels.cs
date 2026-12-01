namespace SupermarketBilling.Features.Business.SupermarketCheckout;

public sealed record SupermarketProductDto(
    string ProductId,
    string Sku,
    string Name,
    long UnitPriceMinor,
    int StockQty);

public sealed record ShowSupermarketCheckoutRequest;

public sealed record ShowSupermarketCheckoutResponse(
    IReadOnlyList<SupermarketProductDto> Products);

public sealed record CartLineInput(
    string ProductId,
    int Quantity);

public sealed record CompleteSupermarketSaleRequest(
    IReadOnlyList<CartLineInput> Lines,
    long TenderMinor);

public sealed record ReceiptLineDto(
    string ProductId,
    string ProductName,
    long UnitPriceMinor,
    int Quantity,
    long LineTotalMinor);

public sealed record CompleteSupermarketSaleResponse(
    string SaleId,
    long TotalMinor,
    long TenderMinor,
    long ChangeMinor,
    IReadOnlyList<ReceiptLineDto> Lines);
