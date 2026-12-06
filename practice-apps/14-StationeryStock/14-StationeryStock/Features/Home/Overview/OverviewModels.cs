namespace StationeryStock.Features.Home.Overview;

#region Data contracts

public sealed record OverviewResponse(long IssuesCount, long TotalRevenueMinor, int LowStockCount);

#endregion
