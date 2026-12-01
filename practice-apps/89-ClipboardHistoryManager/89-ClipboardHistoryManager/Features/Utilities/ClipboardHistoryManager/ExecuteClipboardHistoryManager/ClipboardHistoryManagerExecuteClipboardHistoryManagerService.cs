namespace ClipboardHistoryManager.Features.Utilities.ClipboardHistoryManager;

public sealed class ClipboardHistoryManagerExecuteClipboardHistoryManagerService
{
    private readonly ClipboardHistoryManagerTask _task;

    public ClipboardHistoryManagerExecuteClipboardHistoryManagerService(ClipboardHistoryManagerTask task)
    {
        _task = task;
    }

    public Result<ExecuteClipboardHistoryManagerResponse> ExecuteClipboardHistoryManager(ExecuteClipboardHistoryManagerRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
