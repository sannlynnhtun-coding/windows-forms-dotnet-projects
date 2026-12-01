namespace BatchFileRenamer.Features.Utilities.BatchFileRenamer;

public sealed class BatchFileRenamerExecuteBatchFileRenamerService
{
    private readonly BatchFileRenamerTask _task;

    public BatchFileRenamerExecuteBatchFileRenamerService(BatchFileRenamerTask task)
    {
        _task = task;
    }

    public Result<ExecuteBatchFileRenamerResponse> ExecuteBatchFileRenamer(ExecuteBatchFileRenamerRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
