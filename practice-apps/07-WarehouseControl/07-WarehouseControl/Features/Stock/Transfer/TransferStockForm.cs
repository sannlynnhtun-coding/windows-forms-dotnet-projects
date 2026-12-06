namespace WarehouseControl.Features.Stock.Transfer;

#region Related declarations

public sealed class TransferStockForm(InventoryCatalog catalog, TransferTransferStockService service)
    : MovementForm(
        catalog,
        MovementKind.Transfer,
        "Transfer stock",
        "New stock transfer",
        "Put away stock from the receiving dock or move units between bins.")
{
    protected override Result<MovementReview> Review(MovementDraft draft) => service.Review(draft);

    protected override Result<PostedMovement> Post(MovementReview review) => service.TransferStock(review);
}

#endregion
