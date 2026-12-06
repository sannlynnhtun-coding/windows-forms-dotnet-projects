namespace CafeBilling.Features.Counter.Billing;

#region Data contracts

public sealed record CartSelection(long VariantId, int Quantity, long PriceMinor);

public sealed record CheckoutRequest(Guid RequestId, IReadOnlyList<CartSelection> Cart, long TenderedMinor);

public sealed record ReceiptLine(long VariantId, string Product, string Size, long PriceMinor, long Quantity);

public sealed record CashReceipt(
    string Id,
    long TotalMinor,
    long TenderedMinor,
    string PaidUtc,
    IReadOnlyList<ReceiptLine> Lines)
{
    public long ChangeMinor => TenderedMinor - TotalMinor;
}

#endregion
