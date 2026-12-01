namespace ResortSpaBooking.Features.Hospitality.ResortSpaBooking;

public sealed class ResortSpaBookingExecuteResortSpaBookingService
{
    private readonly ResortSpaBookingTask _task;

    public ResortSpaBookingExecuteResortSpaBookingService(ResortSpaBookingTask task)
    {
        _task = task;
    }

    public Result<ExecuteResortSpaBookingResponse> ExecuteResortSpaBooking(ExecuteResortSpaBookingRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
