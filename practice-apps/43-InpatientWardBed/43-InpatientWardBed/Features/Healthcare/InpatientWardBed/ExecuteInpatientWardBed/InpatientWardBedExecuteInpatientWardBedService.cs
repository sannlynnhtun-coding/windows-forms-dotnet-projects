namespace InpatientWardBed.Features.Healthcare.InpatientWardBed;

public sealed class InpatientWardBedExecuteInpatientWardBedService
{
    private readonly InpatientWardBedTask _task;

    public InpatientWardBedExecuteInpatientWardBedService(InpatientWardBedTask task)
    {
        _task = task;
    }

    public Result<ExecuteInpatientWardBedResponse> ExecuteInpatientWardBed(ExecuteInpatientWardBedRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
