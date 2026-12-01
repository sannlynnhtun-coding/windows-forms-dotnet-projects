namespace JewelryBilling.Features.Business.JewelryBilling;

public sealed class JewelryBillingExecuteJewelryBillingService
{
    private readonly JewelryBillingTask _task;

    public JewelryBillingExecuteJewelryBillingService(JewelryBillingTask task)
    {
        _task = task;
    }

    public Result<ExecuteJewelryBillingResponse> ExecuteJewelryBilling(ExecuteJewelryBillingRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
