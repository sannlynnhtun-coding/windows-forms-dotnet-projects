namespace FitnessTrackingApp;

internal sealed class ActivityHistoryResetHistoryService(FitnessDatabase database)
{
    public Result<ResetHistoryResponse> ResetHistory(ResetHistoryRequest request)
    {
        #region Remove all activity and reset the stored total in one transaction

        using var connection = database.OpenConnection();
        using var transaction = connection.BeginTransaction();

        connection.Execute("UPDATE Users SET TotalCaloriesBurned = 0 WHERE Id = @UserId", request, transaction);

        var removed = connection.Execute("DELETE FROM Activities WHERE UserId = @UserId", request, transaction);

        transaction.Commit();

        return Result<ResetHistoryResponse>.Success(
            new ResetHistoryResponse(removed),
            "Successfully deleted activities and reset progress!");

        #endregion
    }
}
