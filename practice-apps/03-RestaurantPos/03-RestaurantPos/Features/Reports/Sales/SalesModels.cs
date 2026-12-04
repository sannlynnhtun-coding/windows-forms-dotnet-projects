namespace RestaurantPos.Features.Reports.Sales;

#region Data contracts

public sealed record DailySales(DateOnly Day, IReadOnlyList<ReceiptRow> Receipts, long TotalMinor);

#endregion
