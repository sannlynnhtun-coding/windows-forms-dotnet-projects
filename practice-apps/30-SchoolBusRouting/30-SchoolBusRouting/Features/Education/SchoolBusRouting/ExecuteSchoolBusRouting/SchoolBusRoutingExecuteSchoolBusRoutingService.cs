namespace SchoolBusRouting.Features.Education.SchoolBusRouting;

public sealed class SchoolBusRoutingExecuteSchoolBusRoutingService
{
    private readonly SchoolBusRoutingTask _task;

    public SchoolBusRoutingExecuteSchoolBusRoutingService(SchoolBusRoutingTask task)
    {
        _task = task;
    }

    public Result<ExecuteSchoolBusRoutingResponse> ExecuteSchoolBusRouting(ExecuteSchoolBusRoutingRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
