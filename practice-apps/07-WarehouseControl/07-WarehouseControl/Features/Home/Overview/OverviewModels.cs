namespace WarehouseControl.Features.Home.Overview;

#region Overview contracts

public sealed record OverviewResponse(InventorySnapshot Stock, IReadOnlyList<PostedMovement> Recent);

#endregion
