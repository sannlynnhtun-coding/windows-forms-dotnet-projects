namespace WarehouseControl.Features.Home.Overview;

#region Data contracts

public sealed record OverviewResponse(long MovementsCount, long TotalValueMinor, int SkusCount);

#endregion
