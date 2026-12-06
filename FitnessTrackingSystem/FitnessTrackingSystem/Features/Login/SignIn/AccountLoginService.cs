namespace FitnessTrackingApp;

internal sealed class AccountLoginService(FitnessDatabase database)
{
    public Result<LoginResponse> Login(LoginRequest request)
    {
        #region Load the matching account and initialize its goal

        using var connection = database.OpenConnection();
        const string query = """
            SELECT Id, Username, GoalCalories, TotalCaloriesBurned, GoalPeriod
            FROM Users
            WHERE Username = @Username AND Password = @Password
            """;
        var user = connection.QuerySingleOrDefault<User>(query, request);

        if (user is null)
            return Result<LoginResponse>.InvalidDataError("Invalid username or password.");

        user.GoalPeriod = GoalPeriodHelper.Normalize(user.GoalPeriod);

        return Result<LoginResponse>.Success(new LoginResponse(user));

        #endregion
    }
}
