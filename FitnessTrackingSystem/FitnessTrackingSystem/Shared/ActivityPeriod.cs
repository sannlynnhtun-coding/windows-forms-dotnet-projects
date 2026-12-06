namespace FitnessTrackingApp.Shared;

internal static class ActivityPeriod
{
    public static (string Clause, (string Name, object Value)[] Parameters) ForUser(
        FitnessDatabase database,
        int userId,
        string goalPeriod)
    {
        #region Bind the current user and the optional activity date range

        if (!GoalPeriodHelper.TryGetDateRange(goalPeriod, out var start, out var end))
            return ("", [("userId", userId)]);

        return (
            " AND ActivityDate >= @startDate AND ActivityDate < @endDate",
            [("userId", userId), ("startDate", database.ActivityDate(start)), ("endDate", database.ActivityDate(end))]);

        #endregion
    }
}
