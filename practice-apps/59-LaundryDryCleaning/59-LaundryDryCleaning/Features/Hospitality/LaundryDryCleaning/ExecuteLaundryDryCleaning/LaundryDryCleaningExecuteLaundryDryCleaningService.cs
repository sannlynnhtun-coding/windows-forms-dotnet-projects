namespace LaundryDryCleaning.Features.Hospitality.LaundryDryCleaning;

public sealed class LaundryDryCleaningExecuteLaundryDryCleaningService
{
    private readonly LaundryDryCleaningTask _task;

    public LaundryDryCleaningExecuteLaundryDryCleaningService(LaundryDryCleaningTask task)
    {
        _task = task;
    }

    public Result<ExecuteLaundryDryCleaningResponse> ExecuteLaundryDryCleaning(ExecuteLaundryDryCleaningRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
