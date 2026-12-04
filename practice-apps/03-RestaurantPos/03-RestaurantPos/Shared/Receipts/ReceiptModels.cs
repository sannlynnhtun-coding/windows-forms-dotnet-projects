namespace RestaurantPos.Shared.Receipts;

#region Data contracts

public sealed record ReceiptRow(
    string Id,
    long OrderId,
    long TotalMinor,
    long TenderedMinor,
    long ChangeMinor,
    string PaidAt);

#endregion
