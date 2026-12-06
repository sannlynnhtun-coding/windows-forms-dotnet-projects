namespace WholesaleDistribution.Features.Home.Overview;

#region Data contracts

public sealed record OverviewResponse(long OrdersCount, long TotalRevenueMinor, int SkusCount);

#endregion
