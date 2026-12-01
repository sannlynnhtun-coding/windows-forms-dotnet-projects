namespace FlappyBird.Features.Games.FlappyBird;

public sealed class FlappyBirdExecuteFlappyBirdService
{
    private readonly FlappyBirdTask _task;

    public FlappyBirdExecuteFlappyBirdService(FlappyBirdTask task)
    {
        _task = task;
    }

    public Result<ExecuteFlappyBirdResponse> ExecuteFlappyBird(ExecuteFlappyBirdRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
