namespace PharmacyStock.Features.Business.PharmacyStock;

public sealed class PharmacyStockExecutePharmacyStockService
{
    private readonly PharmacyStockTask _task;

    public PharmacyStockExecutePharmacyStockService(PharmacyStockTask task)
    {
        _task = task;
    }

    public Result<ExecutePharmacyStockResponse> ExecutePharmacyStock(ExecutePharmacyStockRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
