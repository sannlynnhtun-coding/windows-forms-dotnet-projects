namespace BakeryShop.Features.Home.Overview;

#region Overview data contracts

public sealed record OverviewActivityRow(string Activity, string Detail);

public sealed record OverviewStockRow(string Item, string OnHand);

public sealed record HomeOverview(
    string Day,
    long SalesMinor,
    long ReceiptCount,
    long BakedUnits,
    long WasteUnits,
    IReadOnlyList<OverviewActivityRow> RecentActivity,
    IReadOnlyList<OverviewStockRow> LowStock);

#endregion
