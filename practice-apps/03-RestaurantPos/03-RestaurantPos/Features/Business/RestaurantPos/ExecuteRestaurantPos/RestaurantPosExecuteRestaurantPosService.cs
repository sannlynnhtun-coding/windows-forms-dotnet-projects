namespace RestaurantPos.Features.Business.RestaurantPos;

public sealed class RestaurantPosExecuteRestaurantPosService
{
    private readonly RestaurantPosTask _task;

    public RestaurantPosExecuteRestaurantPosService(RestaurantPosTask task)
    {
        _task = task;
    }

    public Result<ExecuteRestaurantPosResponse> ExecuteRestaurantPos(ExecuteRestaurantPosRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
