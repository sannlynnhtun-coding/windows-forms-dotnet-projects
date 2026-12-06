namespace WarehouseControl.Features.Stock.Dispatch;

#region Related declarations

public sealed class DispatchIssueStockService(WarehouseLedger ledger)
{
    public Result<MovementReview> Review(MovementDraft draft) => ledger.Review(MovementKind.Issue, draft);

    public Result<PostedMovement> IssueStock(MovementReview review) => ledger.Post(MovementKind.Issue, review);
}

#endregion
