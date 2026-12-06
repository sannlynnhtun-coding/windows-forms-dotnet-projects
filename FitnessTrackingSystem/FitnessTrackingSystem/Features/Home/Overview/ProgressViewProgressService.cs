namespace FitnessTrackingApp;

internal sealed class ProgressViewProgressService(FitnessDatabase database)
{
    public Result<ViewProgressResponse> ViewProgress(ViewProgressRequest request)
    {
        #region Read the current goal and activity totals for its period

        using var connection = database.OpenConnection();
        var user = connection.QuerySingleOrDefault<User>(
            "SELECT Id, Username, GoalCalories, TotalCaloriesBurned, GoalPeriod FROM Users WHERE Id = @UserId",
            request);

        if (user is null)
            return Result<ViewProgressResponse>.NotFoundError("The account could not be found.");

        user.GoalPeriod = GoalPeriodHelper.Normalize(user.GoalPeriod);

        var dateFilter = ActivityPeriod.ForUser(database, user.Id, user.GoalPeriod);
        var totals = TursoDatabase.TursoDb.ReadTable(
            connection,
            null,
            $"""
            SELECT ActivityName, COALESCE(SUM(CaloriesBurned), 0) AS TotalCaloriesBurned
            FROM Activities
            WHERE UserId = @userId{dateFilter.Clause}
            GROUP BY ActivityName
            """,
            dateFilter.Parameters);
        var calories = totals.Rows.Cast<DataRow>().Sum(row => Convert.ToDouble(row["TotalCaloriesBurned"]));

        return Result<ViewProgressResponse>.Success(new ViewProgressResponse(user, totals, calories));

        #endregion
    }
}
