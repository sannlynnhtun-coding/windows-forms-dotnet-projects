namespace BakeryShop.Features.Production.Batch;

#region Related declarations

public sealed class ProductionRecordProductionService(BakeryStockLedger ledger)
{
    public Result<StockMovement> RecordProduction(RecordProductionRequest request) =>
        ledger.Record(request.RequestId, StockAction.Production, request.ProductId, request.Quantity);
}

#endregion
