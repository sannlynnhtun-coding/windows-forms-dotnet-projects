namespace WarehouseControl.Features.Business.WarehouseControl;

public sealed class WarehouseControlExecuteWarehouseControlService
{
    private readonly WarehouseControlTask _task;

    public WarehouseControlExecuteWarehouseControlService(WarehouseControlTask task)
    {
        _task = task;
    }

    public Result<ExecuteWarehouseControlResponse> ExecuteWarehouseControl(ExecuteWarehouseControlRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
