namespace ElectronicsStock.Features.Business.ElectronicsStock;

public sealed class ElectronicsStockExecuteElectronicsStockService
{
    private readonly ElectronicsStockTask _task;

    public ElectronicsStockExecuteElectronicsStockService(ElectronicsStockTask task)
    {
        _task = task;
    }

    public Result<ExecuteElectronicsStockResponse> ExecuteElectronicsStock(ExecuteElectronicsStockRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
