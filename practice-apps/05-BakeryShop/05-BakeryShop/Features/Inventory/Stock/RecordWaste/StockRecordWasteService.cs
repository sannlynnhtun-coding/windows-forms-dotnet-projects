namespace BakeryShop.Features.Inventory.Stock;

public sealed class StockRecordWasteService(BakeryStockLedger ledger)
{
    public Result<StockMovement> RecordWaste(RecordWasteRequest request)
    {
        #region Require a waste reason before recording the deduction

        var reason = request.Reason?.Trim();

        if (reason.IsNullOrEmpty() || reason.Length > 80)
            return Result<StockMovement>.Failure("REASON_REQUIRED", "Enter a waste reason of up to 80 characters.");

        return ledger.Record(request.RequestId, StockAction.Waste, request.ProductId, request.Quantity, reason);

        #endregion
    }
}
