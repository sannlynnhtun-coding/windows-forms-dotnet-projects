namespace FitnessTrackingApp;

internal sealed class GoalSetGoalService(FitnessDatabase database)
{
    public Result<SetGoalResponse> SetGoal(SetGoalRequest request)
    {
        #region Validate the calorie target

        if (request.Calories <= 0)
            return Result<SetGoalResponse>.ValidationError("Please enter a positive calorie goal.");

        #endregion

        #region Save the calorie target and period for the current user

        using var connection = database.OpenConnection();
        var updated = connection.Execute(
            "UPDATE Users SET GoalCalories = @Calories, GoalPeriod = @Period WHERE Id = @UserId",
            request);

        if (updated == 0)
            return Result<SetGoalResponse>.NotFoundError("The account could not be found.");

        return Result<SetGoalResponse>.Success(
            new SetGoalResponse(request.Calories, request.Period),
            "Goal set successfully.");

        #endregion
    }
}
