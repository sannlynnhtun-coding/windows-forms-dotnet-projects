namespace ScreenRecorderScreenshot.Features.Utilities.ScreenRecorderScreenshot;

public sealed class ScreenRecorderScreenshotExecuteScreenRecorderScreenshotService
{
    private readonly ScreenRecorderScreenshotTask _task;

    public ScreenRecorderScreenshotExecuteScreenRecorderScreenshotService(ScreenRecorderScreenshotTask task)
    {
        _task = task;
    }

    public Result<ExecuteScreenRecorderScreenshotResponse> ExecuteScreenRecorderScreenshot(ExecuteScreenRecorderScreenshotRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
