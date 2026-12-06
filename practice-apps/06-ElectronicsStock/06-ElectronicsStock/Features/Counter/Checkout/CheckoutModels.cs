namespace ElectronicsStock.Features.Counter.Checkout;

#region Data contracts

public sealed record CheckoutPick(string Sku, string? Identifier, long Quantity, long PriceMinor);

public sealed record CheckoutRequest(Guid Attempt, IReadOnlyList<CheckoutPick> Lines, long CashMinor);

public sealed record ShowCheckoutResponse(IReadOnlyList<StockProduct> Products);

public sealed record ShowAvailableDevicesRequest(string Sku);

public sealed record ShowAvailableDevicesResponse(IReadOnlyList<string> Identifiers);

public sealed record ReceiptHeader(
    long Id,
    string Operator,
    string Day,
    long TotalMinor,
    long CashMinor,
    long ChangeMinor)
{
    public string Number => $"TH-{Id:D3}";
}

public sealed record ReceiptLine(
    string Sku,
    string Name,
    long PriceMinor,
    long Quantity,
    string Tracking,
    string? Identifier,
    long WarrantyMonths,
    string? WarrantyStart,
    string? WarrantyExpiry);

public sealed record CheckoutResponse(ReceiptHeader Receipt, IReadOnlyList<ReceiptLine> Lines);

internal sealed record CheckoutPlan(DateOnly Day, string PaidUtc, IReadOnlyList<ReceiptLine> Lines, long TotalMinor);

#endregion
