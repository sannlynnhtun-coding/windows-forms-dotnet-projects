namespace HardwareBilling.Features.Home.Overview;

#region Data contracts

public sealed record OverviewResponse(long SalesCount, long TotalRevenueMinor, int ItemsCount);

#endregion
