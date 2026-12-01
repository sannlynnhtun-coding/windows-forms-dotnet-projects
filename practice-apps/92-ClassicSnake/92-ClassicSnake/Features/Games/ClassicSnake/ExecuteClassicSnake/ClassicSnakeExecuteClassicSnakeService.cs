namespace ClassicSnake.Features.Games.ClassicSnake;

public sealed class ClassicSnakeExecuteClassicSnakeService
{
    private readonly ClassicSnakeTask _task;

    public ClassicSnakeExecuteClassicSnakeService(ClassicSnakeTask task)
    {
        _task = task;
    }

    public Result<ExecuteClassicSnakeResponse> ExecuteClassicSnake(ExecuteClassicSnakeRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
