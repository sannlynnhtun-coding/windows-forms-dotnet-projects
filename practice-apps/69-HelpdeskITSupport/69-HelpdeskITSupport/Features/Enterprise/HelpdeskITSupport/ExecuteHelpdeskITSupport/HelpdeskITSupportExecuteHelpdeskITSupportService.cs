namespace HelpdeskITSupport.Features.Enterprise.HelpdeskITSupport;

public sealed class HelpdeskITSupportExecuteHelpdeskITSupportService
{
    private readonly HelpdeskITSupportTask _task;

    public HelpdeskITSupportExecuteHelpdeskITSupportService(HelpdeskITSupportTask task)
    {
        _task = task;
    }

    public Result<ExecuteHelpdeskITSupportResponse> ExecuteHelpdeskITSupport(ExecuteHelpdeskITSupportRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
