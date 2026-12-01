namespace SQLDatabaseBackup.Features.Utilities.SQLDatabaseBackup;

public sealed class SQLDatabaseBackupExecuteSQLDatabaseBackupService
{
    private readonly SQLDatabaseBackupTask _task;

    public SQLDatabaseBackupExecuteSQLDatabaseBackupService(SQLDatabaseBackupTask task)
    {
        _task = task;
    }

    public Result<ExecuteSQLDatabaseBackupResponse> ExecuteSQLDatabaseBackup(ExecuteSQLDatabaseBackupRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
