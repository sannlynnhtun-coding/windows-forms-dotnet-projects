namespace FitnessTrackingApp;

internal sealed class ActivityRecordActivityService(FitnessDatabase database)
{
    private static readonly Dictionary<string, (double Normal, double Moderate, double Intense)> ActivityIntensities = new()
    {
        ["Swimming"] = (4.5, 5.8, 9.8),
        ["Dancing"] = (3.0, 4.5, 7.8),
        ["Rope Jump"] = (8.8, 10.0, 12.0),
        ["Bicycling"] = (4.0, 6.8, 12.0),
        ["Running"] = (6.0, 9.8, 11.0),
        ["Walking"] = (2.0, 4.0, 5.0)
    };

    public Result<RecordActivityResponse> RecordActivity(RecordActivityRequest request)
    {
        #region Validate metrics and calculate calories for the selected intensity

        if (request.ActivityMetric <= 0 || request.DurationInMinutes <= 0)
            return Result<RecordActivityResponse>.ValidationError(
                "Please enter positive numbers for the activity metric and duration.");

        if (!ActivityIntensities.TryGetValue(request.ActivityName, out var intensity))
            return Result<RecordActivityResponse>.ValidationError("Please choose an activity.");

        double metValue = request.Intensity switch
        {
            "Normal" => intensity.Normal,
            "Moderate" => intensity.Moderate,
            "Intense" => intensity.Intense,
            _ => 0
        };

        if (metValue == 0)
            return Result<RecordActivityResponse>.ValidationError("Please choose an intensity.");

        double calories = request.DurationInMinutes * (metValue * 3.5 * 60) / 200;

        #endregion

        #region Save the activity and total together

        using var connection = database.OpenConnection();
        using var transaction = connection.BeginTransaction();
        var updated = connection.Execute(
            "UPDATE Users SET TotalCaloriesBurned = COALESCE(TotalCaloriesBurned, 0) + @calories WHERE Id = @UserId",
            new
            {
                request.UserId,
                calories
            },
            transaction);

        if (updated == 0)
            return Result<RecordActivityResponse>.NotFoundError("The account could not be found.");

        connection.Execute(
            """
            INSERT INTO Activities (UserId, ActivityName, Metric1, Metric2, Metric3, CaloriesBurned, ActivityDate)
            VALUES (@UserId, @ActivityName, @metValue, @ActivityMetric, @DurationInMinutes, @calories, @activityDate)
            """,
            new
            {
                request.UserId,
                request.ActivityName,
                metValue,
                request.ActivityMetric,
                request.DurationInMinutes,
                calories,
                activityDate = database.ActivityDate(DateTime.Now)
            },
            transaction);

        transaction.Commit();

        return Result<RecordActivityResponse>.Success(
            new RecordActivityResponse(calories),
            "Activity recorded successfully!");

        #endregion
    }
}
