namespace WarehouseControl.Features.Stock.Transfer;

#region Related declarations

public sealed class TransferTransferStockService(WarehouseLedger ledger)
{
    public Result<MovementReview> Review(MovementDraft draft) => ledger.Review(MovementKind.Transfer, draft);

    public Result<PostedMovement> TransferStock(MovementReview review) => ledger.Post(MovementKind.Transfer, review);
}

#endregion
