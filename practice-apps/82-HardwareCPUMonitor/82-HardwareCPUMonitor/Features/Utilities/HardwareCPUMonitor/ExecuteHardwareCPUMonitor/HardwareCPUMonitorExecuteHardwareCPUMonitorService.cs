namespace HardwareCPUMonitor.Features.Utilities.HardwareCPUMonitor;

public sealed class HardwareCPUMonitorExecuteHardwareCPUMonitorService
{
    private readonly HardwareCPUMonitorTask _task;

    public HardwareCPUMonitorExecuteHardwareCPUMonitorService(HardwareCPUMonitorTask task)
    {
        _task = task;
    }

    public Result<ExecuteHardwareCPUMonitorResponse> ExecuteHardwareCPUMonitor(ExecuteHardwareCPUMonitorRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
