namespace WarehouseControl.Features.Home.Overview;

public sealed class HomeShowOverviewService(InventoryCatalog inventory, MovementHistory ledger)
{
    public Result<OverviewResponse> ShowOverview()
    {
        #region Read balances and recent warehouse activity

        var stock = inventory.Read();

        if (stock.Data is not { } snapshot)
            return Result<OverviewResponse>.Failure(stock.Error!.Code, stock.Error.Reason);

        var history = ledger.Read(limit: 5);

        if (history.Data is not { } movements)
            return Result<OverviewResponse>.Failure(history.Error!.Code, history.Error.Reason);

        return Result<OverviewResponse>.Success(new(snapshot, movements));

        #endregion
    }
}
