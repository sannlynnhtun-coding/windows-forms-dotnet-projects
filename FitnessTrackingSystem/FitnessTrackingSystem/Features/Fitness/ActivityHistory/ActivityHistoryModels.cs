namespace FitnessTrackingApp;

#region Data contracts

internal sealed record ViewHistoryRequest(int UserId, string Period);

internal sealed record ViewHistoryResponse(DataTable Activities, double CaloriesBurned);

internal sealed record ResetHistoryRequest(int UserId);

internal sealed record ResetHistoryResponse(int RemovedCount);

#endregion
