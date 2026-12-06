namespace BakeryShop.Features.Production.Batch;

#region Data contracts

public sealed record RecordProductionRequest(Guid RequestId, long ProductId, long Quantity);

public sealed record ProductionView(IReadOnlyList<BakeryProduct> Products, IReadOnlyList<StockMovement> Batches);

#endregion
