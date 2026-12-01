namespace WholesaleDistribution.Features.Business.WholesaleDistribution;

public sealed class WholesaleDistributionExecuteWholesaleDistributionService
{
    private readonly WholesaleDistributionTask _task;

    public WholesaleDistributionExecuteWholesaleDistributionService(WholesaleDistributionTask task)
    {
        _task = task;
    }

    public Result<ExecuteWholesaleDistributionResponse> ExecuteWholesaleDistribution(ExecuteWholesaleDistributionRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
