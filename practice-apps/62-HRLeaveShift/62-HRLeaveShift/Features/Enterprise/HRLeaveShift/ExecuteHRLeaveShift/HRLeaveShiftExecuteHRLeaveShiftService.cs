namespace HRLeaveShift.Features.Enterprise.HRLeaveShift;

public sealed class HRLeaveShiftExecuteHRLeaveShiftService
{
    private readonly HRLeaveShiftTask _task;

    public HRLeaveShiftExecuteHRLeaveShiftService(HRLeaveShiftTask task)
    {
        _task = task;
    }

    public Result<ExecuteHRLeaveShiftResponse> ExecuteHRLeaveShift(ExecuteHRLeaveShiftRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
