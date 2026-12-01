namespace VendorProcurement.Features.Business.VendorProcurement;

public sealed class VendorProcurementExecuteVendorProcurementService
{
    private readonly VendorProcurementTask _task;

    public VendorProcurementExecuteVendorProcurementService(VendorProcurementTask task)
    {
        _task = task;
    }

    public Result<ExecuteVendorProcurementResponse> ExecuteVendorProcurement(ExecuteVendorProcurementRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
