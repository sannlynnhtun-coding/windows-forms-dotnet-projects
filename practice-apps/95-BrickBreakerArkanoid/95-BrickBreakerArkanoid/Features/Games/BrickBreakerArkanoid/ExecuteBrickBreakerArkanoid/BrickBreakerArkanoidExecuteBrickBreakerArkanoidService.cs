namespace BrickBreakerArkanoid.Features.Games.BrickBreakerArkanoid;

public sealed class BrickBreakerArkanoidExecuteBrickBreakerArkanoidService
{
    private readonly BrickBreakerArkanoidTask _task;

    public BrickBreakerArkanoidExecuteBrickBreakerArkanoidService(BrickBreakerArkanoidTask task)
    {
        _task = task;
    }

    public Result<ExecuteBrickBreakerArkanoidResponse> ExecuteBrickBreakerArkanoid(ExecuteBrickBreakerArkanoidRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
