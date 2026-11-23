namespace BusinessPracticeSystem.Features.Business.StationeryStock;

#region Immutable stationery workflow contracts

public sealed record StationeryProduct(
    string ProductId,
    string Sku,
    string Name,
    string Unit,
    decimal OnHand,
    decimal Available,
    decimal? ReorderLevel,
    long Revision,
    bool Active)
{
    public bool LowStock => Active && ReorderLevel is decimal level && Available < level;
}

public sealed record StationeryMovement(
    string OperationId,
    string ProductId,
    string Reference,
    decimal Quantity,
    decimal Balance);

public sealed record ShowStationeryStockRequest(string ScopeId, string Search = "");

public sealed record ShowStationeryStockResponse(IReadOnlyList<StationeryProduct> Products);

public sealed record SetStationeryReorderLevelRequest(
    string ScopeId,
    string OperationId,
    string ProductId,
    long ExpectedRevision,
    decimal ReorderLevel);

public sealed record SetStationeryReorderLevelResponse(string ProductId, decimal ReorderLevel, long Revision);

public sealed record ReceiveStationeryStockRequest(
    string ScopeId,
    string OperationId,
    string ProductId,
    decimal Quantity,
    string Reference);

public sealed record ReceiveStationeryStockResponse(StationeryMovement Movement);

public sealed record IssueStationeryStockRequest(
    string ScopeId,
    string OperationId,
    string ProductId,
    decimal Quantity,
    string Reference);

public sealed record IssueStationeryStockResponse(StationeryMovement Movement);

public sealed record GetStationeryLowStockRequest(string ScopeId);

public sealed record GetStationeryLowStockResponse(IReadOnlyList<StationeryProduct> Products);

#endregion
