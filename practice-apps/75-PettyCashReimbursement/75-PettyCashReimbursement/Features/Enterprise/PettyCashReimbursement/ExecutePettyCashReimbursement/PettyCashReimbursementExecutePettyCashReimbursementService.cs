namespace PettyCashReimbursement.Features.Enterprise.PettyCashReimbursement;

public sealed class PettyCashReimbursementExecutePettyCashReimbursementService
{
    private readonly PettyCashReimbursementTask _task;

    public PettyCashReimbursementExecutePettyCashReimbursementService(PettyCashReimbursementTask task)
    {
        _task = task;
    }

    public Result<ExecutePettyCashReimbursementResponse> ExecutePettyCashReimbursement(ExecutePettyCashReimbursementRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
