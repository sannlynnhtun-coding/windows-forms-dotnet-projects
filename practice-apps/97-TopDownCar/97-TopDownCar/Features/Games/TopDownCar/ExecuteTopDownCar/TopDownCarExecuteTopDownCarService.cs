namespace TopDownCar.Features.Games.TopDownCar;

public sealed class TopDownCarExecuteTopDownCarService
{
    private readonly TopDownCarTask _task;

    public TopDownCarExecuteTopDownCarService(TopDownCarTask task)
    {
        _task = task;
    }

    public Result<ExecuteTopDownCarResponse> ExecuteTopDownCar(ExecuteTopDownCarRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
