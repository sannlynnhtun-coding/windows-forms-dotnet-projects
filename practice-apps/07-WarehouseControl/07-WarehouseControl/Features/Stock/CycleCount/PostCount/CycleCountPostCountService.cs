namespace WarehouseControl.Features.Stock.CycleCount;

#region Related declarations

public sealed class CycleCountPostCountService(WarehouseLedger ledger)
{
    public Result<MovementReview> Review(MovementDraft draft) => ledger.Review(MovementKind.Count, draft);

    public Result<PostedMovement> PostCount(MovementReview review) => ledger.Post(MovementKind.Count, review);
}

#endregion
