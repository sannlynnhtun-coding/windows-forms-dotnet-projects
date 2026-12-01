namespace PomodoroFocusTimer.Features.Utilities.PomodoroFocusTimer;

public sealed class PomodoroFocusTimerExecutePomodoroFocusTimerService
{
    private readonly PomodoroFocusTimerTask _task;

    public PomodoroFocusTimerExecutePomodoroFocusTimerService(PomodoroFocusTimerTask task)
    {
        _task = task;
    }

    public Result<ExecutePomodoroFocusTimerResponse> ExecutePomodoroFocusTimer(ExecutePomodoroFocusTimerRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
