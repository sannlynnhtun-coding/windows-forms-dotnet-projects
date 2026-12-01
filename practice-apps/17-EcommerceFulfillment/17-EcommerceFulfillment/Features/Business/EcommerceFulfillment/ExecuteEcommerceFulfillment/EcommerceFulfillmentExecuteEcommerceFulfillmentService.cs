namespace EcommerceFulfillment.Features.Business.EcommerceFulfillment;

public sealed class EcommerceFulfillmentExecuteEcommerceFulfillmentService
{
    private readonly EcommerceFulfillmentTask _task;

    public EcommerceFulfillmentExecuteEcommerceFulfillmentService(EcommerceFulfillmentTask task)
    {
        _task = task;
    }

    public Result<ExecuteEcommerceFulfillmentResponse> ExecuteEcommerceFulfillment(ExecuteEcommerceFulfillmentRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
