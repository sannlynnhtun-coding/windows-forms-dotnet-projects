namespace StationeryStock.Features.Business.StationeryStock;

public sealed class StationeryStockExecuteStationeryStockService
{
    private readonly StationeryStockTask _task;

    public StationeryStockExecuteStationeryStockService(StationeryStockTask task)
    {
        _task = task;
    }

    public Result<ExecuteStationeryStockResponse> ExecuteStationeryStock(ExecuteStationeryStockRequest request)
    {
        #region Execute workflow task

        var result = _task.Execute(request);
        if (result.IsFailure)
            return result;

        #endregion

        return result;
    }
}
