namespace WarehouseControl.Features.Reports.History;

#region History contracts

public sealed record ShowHistoryRequest(string Search, MovementKind? Kind);

public sealed record ShowHistoryResponse(IReadOnlyList<PostedMovement> Movements);

#endregion
