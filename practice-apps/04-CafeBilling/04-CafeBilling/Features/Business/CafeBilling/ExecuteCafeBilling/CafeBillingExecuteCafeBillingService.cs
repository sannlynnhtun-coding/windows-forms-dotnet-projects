namespace CafeBilling.Features.Business.CafeBilling;

public sealed class CafeBillingExecuteCafeBillingService
{
    private readonly CafeBillingTask _task;

    public CafeBillingExecuteCafeBillingService(CafeBillingTask task)
    {
        _task = task;
    }

    public Result<ExecuteCafeBillingResponse> ExecuteCafeBilling(ExecuteCafeBillingRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
