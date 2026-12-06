namespace WarehouseControl.Features.Stock.Receiving;

#region Related declarations

public sealed class ReceivingReceiveGoodsService(WarehouseLedger ledger)
{
    public Result<MovementReview> Review(MovementDraft draft) => ledger.Review(MovementKind.Receipt, draft);

    public Result<PostedMovement> ReceiveGoods(MovementReview review) => ledger.Post(MovementKind.Receipt, review);
}

#endregion
