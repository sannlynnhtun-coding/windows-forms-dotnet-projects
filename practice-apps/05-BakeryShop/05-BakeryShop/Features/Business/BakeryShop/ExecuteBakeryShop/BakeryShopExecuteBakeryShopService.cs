namespace BakeryShop.Features.Business.BakeryShop;

public sealed class BakeryShopExecuteBakeryShopService
{
    private readonly BakeryShopTask _task;

    public BakeryShopExecuteBakeryShopService(BakeryShopTask task)
    {
        _task = task;
    }

    public Result<ExecuteBakeryShopResponse> ExecuteBakeryShop(ExecuteBakeryShopRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
