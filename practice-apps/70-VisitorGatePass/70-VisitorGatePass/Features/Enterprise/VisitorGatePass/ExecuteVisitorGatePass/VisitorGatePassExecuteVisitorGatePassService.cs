namespace VisitorGatePass.Features.Enterprise.VisitorGatePass;

public sealed class VisitorGatePassExecuteVisitorGatePassService
{
    private readonly VisitorGatePassTask _task;

    public VisitorGatePassExecuteVisitorGatePassService(VisitorGatePassTask task)
    {
        _task = task;
    }

    public Result<ExecuteVisitorGatePassResponse> ExecuteVisitorGatePass(ExecuteVisitorGatePassRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
