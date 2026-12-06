namespace BakeryShop.Shared.Reporting;

#region Shared daily activity data

internal sealed record DailyActivityEntry(string Kind, string Detail, string Operator, string RecordedUtc);

internal sealed record DailyStockAlert(string Item, string OnHand);

internal sealed record DailyActivitySnapshot(
    string Day,
    long SalesMinor,
    long ReceiptCount,
    long BakedUnits,
    long WasteUnits,
    IReadOnlyList<DailyActivityEntry> Activity,
    IReadOnlyList<DailyStockAlert> LowStock);

#endregion
