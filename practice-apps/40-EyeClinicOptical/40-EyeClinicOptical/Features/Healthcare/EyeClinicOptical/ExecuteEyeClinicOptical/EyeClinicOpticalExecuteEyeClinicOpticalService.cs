namespace EyeClinicOptical.Features.Healthcare.EyeClinicOptical;

public sealed class EyeClinicOpticalExecuteEyeClinicOpticalService
{
    private readonly EyeClinicOpticalTask _task;

    public EyeClinicOpticalExecuteEyeClinicOpticalService(EyeClinicOpticalTask task)
    {
        _task = task;
    }

    public Result<ExecuteEyeClinicOpticalResponse> ExecuteEyeClinicOptical(ExecuteEyeClinicOpticalRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
