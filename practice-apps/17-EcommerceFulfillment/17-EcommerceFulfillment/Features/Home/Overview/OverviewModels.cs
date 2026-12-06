namespace EcommerceFulfillment.Features.Home.Overview;

#region Data contracts

public sealed record OverviewResponse(long OpsCount, long TotalValueMinor, int ItemsCount);

#endregion
