namespace MobileImei.Features.Business.MobileImei;

public sealed class MobileImeiExecuteMobileImeiService
{
    private readonly MobileImeiTask _task;

    public MobileImeiExecuteMobileImeiService(MobileImeiTask task)
    {
        _task = task;
    }

    public Result<ExecuteMobileImeiResponse> ExecuteMobileImei(ExecuteMobileImeiRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
