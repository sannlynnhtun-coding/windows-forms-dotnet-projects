namespace FitnessTrackingApp;

#region Data contracts

internal sealed record ViewProgressRequest(int UserId);

internal sealed record ViewProgressResponse(User User, DataTable ActivityTotals, double CaloriesBurned);

#endregion
