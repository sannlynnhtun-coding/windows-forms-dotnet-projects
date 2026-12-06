namespace FitnessTrackingApp;

#region Data contracts

internal sealed record RecordActivityRequest(
    int UserId,
    string ActivityName,
    string Intensity,
    int ActivityMetric,
    int DurationInMinutes);

internal sealed record RecordActivityResponse(double CaloriesBurned);

#endregion
