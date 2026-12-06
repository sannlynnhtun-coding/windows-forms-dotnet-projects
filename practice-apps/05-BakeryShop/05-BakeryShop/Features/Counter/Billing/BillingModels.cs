namespace BakeryShop.Features.Counter.Billing;

#region Cash checkout contracts

public sealed record CartPick(long ProductId, long PriceMinor, int Quantity);

public sealed record CheckoutRequest(Guid RequestId, IReadOnlyList<CartPick> Items, long TenderedMinor);

public sealed record SaleLine(long ProductId, string Item, long PriceMinor, long Quantity);

public sealed record SaleHeader(
    string Id,
    string RequestHash,
    string Day,
    long TotalMinor,
    long TenderedMinor,
    string Operator,
    string PaidUtc);

public sealed record BakeryReceipt(SaleHeader Sale, IReadOnlyList<SaleLine> Lines)
{
    public long ChangeMinor => Sale.TenderedMinor - Sale.TotalMinor;
}

public sealed record CounterMenu(IReadOnlyList<BakeryProduct> Products, string Day, bool IsClosed);

internal sealed record CheckoutInput(string Id, CartPick[] Items, long TenderedMinor, string Operator, string Hash);

internal sealed record PlannedLine(SaleLine Line, long StockBefore);

internal sealed record CheckoutPlan(SaleHeader Sale, IReadOnlyList<PlannedLine> Lines);

#endregion
