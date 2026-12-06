namespace WarehouseControl.Features.Stock.Receiving;

#region Related declarations

public sealed class ReceiveGoodsForm(InventoryCatalog catalog, ReceivingReceiveGoodsService service)
    : MovementForm(
        catalog,
        MovementKind.Receipt,
        "Receive goods",
        "New goods receipt",
        "Receive goods directly or record a purchase order reference.")
{
    protected override Result<MovementReview> Review(MovementDraft draft) => service.Review(draft);

    protected override Result<PostedMovement> Post(MovementReview review) => service.ReceiveGoods(review);
}

#endregion
