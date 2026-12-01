namespace HangmanWordGuessing.Features.Games.HangmanWordGuessing;

public sealed class HangmanWordGuessingExecuteHangmanWordGuessingService
{
    private readonly HangmanWordGuessingTask _task;

    public HangmanWordGuessingExecuteHangmanWordGuessingService(HangmanWordGuessingTask task)
    {
        _task = task;
    }

    public Result<ExecuteHangmanWordGuessingResponse> ExecuteHangmanWordGuessing(ExecuteHangmanWordGuessingRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
