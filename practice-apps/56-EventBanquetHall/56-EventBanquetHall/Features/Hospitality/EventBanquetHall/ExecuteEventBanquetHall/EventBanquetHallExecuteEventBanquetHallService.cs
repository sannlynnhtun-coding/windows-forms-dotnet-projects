namespace EventBanquetHall.Features.Hospitality.EventBanquetHall;

public sealed class EventBanquetHallExecuteEventBanquetHallService
{
    private readonly EventBanquetHallTask _task;

    public EventBanquetHallExecuteEventBanquetHallService(EventBanquetHallTask task)
    {
        _task = task;
    }

    public Result<ExecuteEventBanquetHallResponse> ExecuteEventBanquetHall(ExecuteEventBanquetHallRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
