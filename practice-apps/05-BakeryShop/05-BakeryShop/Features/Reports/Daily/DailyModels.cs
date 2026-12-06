namespace BakeryShop.Features.Reports.Daily;

#region Data contracts

public sealed record BakeryActivity(string Kind, string Detail, string Operator, string RecordedUtc);

public sealed record LowStockRow(string Item, string OnHand);

public sealed record BakeryDayReport(
    string Day,
    long SalesMinor,
    long ReceiptCount,
    long BakedUnits,
    long WasteUnits,
    IReadOnlyList<BakeryActivity> Activity,
    IReadOnlyList<LowStockRow> LowStock);

#endregion
