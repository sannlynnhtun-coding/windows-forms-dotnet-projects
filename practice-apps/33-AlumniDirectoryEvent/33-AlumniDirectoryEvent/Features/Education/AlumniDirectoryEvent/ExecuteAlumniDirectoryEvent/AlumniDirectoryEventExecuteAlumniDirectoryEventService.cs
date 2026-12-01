namespace AlumniDirectoryEvent.Features.Education.AlumniDirectoryEvent;

public sealed class AlumniDirectoryEventExecuteAlumniDirectoryEventService
{
    private readonly AlumniDirectoryEventTask _task;

    public AlumniDirectoryEventExecuteAlumniDirectoryEventService(AlumniDirectoryEventTask task)
    {
        _task = task;
    }

    public Result<ExecuteAlumniDirectoryEventResponse> ExecuteAlumniDirectoryEvent(ExecuteAlumniDirectoryEventRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
