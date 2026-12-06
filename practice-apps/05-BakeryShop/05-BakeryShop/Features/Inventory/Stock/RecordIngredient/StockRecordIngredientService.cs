namespace BakeryShop.Features.Inventory.Stock;

public sealed class StockRecordIngredientService(BakeryStockLedger ledger)
{
    public Result<StockMovement> RecordIngredient(RecordIngredientRequest request)
    {
        #region Record intake or consumption in the ingredient's stored unit

        return request.Kind switch
        {
            IngredientMovement.Used => ledger.Record(
                request.RequestId,
                StockAction.IngredientUsed,
                request.IngredientId,
                request.Quantity),
            IngredientMovement.Received => ledger.Record(
                request.RequestId,
                StockAction.IngredientReceived,
                request.IngredientId,
                request.Quantity),
            _ => Result<StockMovement>.Failure("INVALID_MOVEMENT", "Choose intake or consumption.")
        };

        #endregion
    }
}
