namespace FitnessTrackingApp;

internal sealed class ActivityHistoryViewHistoryService(FitnessDatabase database)
{
    public Result<ViewHistoryResponse> ViewHistory(ViewHistoryRequest request)
    {
        #region Read the selected period's activity history and total

        using var connection = database.OpenConnection();
        var dateFilter = ActivityPeriod.ForUser(database, request.UserId, request.Period);
        var activities = TursoDatabase.TursoDb.ReadTable(
            connection,
            null,
            $"""
            SELECT ActivityDate, ActivityName, Metric1, Metric2, Metric3, CaloriesBurned
            FROM Activities
            WHERE UserId = @userId{dateFilter.Clause}
            ORDER BY ActivityDate DESC, Id DESC
            """,
            dateFilter.Parameters);
        var calories = activities
            .Rows
            .Cast<DataRow>()
            .Sum(row => row.IsNull("CaloriesBurned") ? 0 : Convert.ToDouble(row["CaloriesBurned"]));

        return Result<ViewHistoryResponse>.Success(new ViewHistoryResponse(activities, calories));

        #endregion
    }
}
