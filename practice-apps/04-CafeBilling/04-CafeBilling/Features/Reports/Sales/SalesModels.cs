namespace CafeBilling.Features.Reports.Sales;

#region Data contracts

public sealed record PopularProduct(string Product, long Units);

public sealed record DailyReceipt(string Id, long TotalMinor, long TenderedMinor, string PaidUtc);

public sealed record DailySales(
    string Day,
    long TotalMinor,
    IReadOnlyList<DailyReceipt> Receipts,
    IReadOnlyList<PopularProduct> Popular);

#endregion
