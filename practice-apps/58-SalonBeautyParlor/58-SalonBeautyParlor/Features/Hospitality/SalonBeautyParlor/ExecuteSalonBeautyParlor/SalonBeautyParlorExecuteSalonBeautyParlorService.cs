namespace SalonBeautyParlor.Features.Hospitality.SalonBeautyParlor;

public sealed class SalonBeautyParlorExecuteSalonBeautyParlorService
{
    private readonly SalonBeautyParlorTask _task;

    public SalonBeautyParlorExecuteSalonBeautyParlorService(SalonBeautyParlorTask task)
    {
        _task = task;
    }

    public Result<ExecuteSalonBeautyParlorResponse> ExecuteSalonBeautyParlor(ExecuteSalonBeautyParlorRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
