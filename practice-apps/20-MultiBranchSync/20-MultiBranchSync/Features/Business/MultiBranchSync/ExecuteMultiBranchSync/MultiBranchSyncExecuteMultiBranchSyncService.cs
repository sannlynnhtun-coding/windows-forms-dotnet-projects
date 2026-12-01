namespace MultiBranchSync.Features.Business.MultiBranchSync;

public sealed class MultiBranchSyncExecuteMultiBranchSyncService
{
    private readonly MultiBranchSyncTask _task;

    public MultiBranchSyncExecuteMultiBranchSyncService(MultiBranchSyncTask task)
    {
        _task = task;
    }

    public Result<ExecuteMultiBranchSyncResponse> ExecuteMultiBranchSync(ExecuteMultiBranchSyncRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
