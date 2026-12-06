namespace FitnessTrackingApp;

#region Data contracts

internal sealed record SetGoalRequest(int UserId, int Calories, string Period);

internal sealed record SetGoalResponse(int Calories, string Period);

#endregion
