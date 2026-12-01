namespace MemoryCardMatching.Features.Games.MemoryCardMatching;

public sealed class MemoryCardMatchingExecuteMemoryCardMatchingService
{
    private readonly MemoryCardMatchingTask _task;

    public MemoryCardMatchingExecuteMemoryCardMatchingService(MemoryCardMatchingTask task)
    {
        _task = task;
    }

    public Result<ExecuteMemoryCardMatchingResponse> ExecuteMemoryCardMatching(ExecuteMemoryCardMatchingRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
