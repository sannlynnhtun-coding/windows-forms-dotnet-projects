namespace WarehouseControl.Features.Stock.Dispatch;

#region Related declarations

public sealed class IssueStockForm(InventoryCatalog catalog, DispatchIssueStockService service)
    : MovementForm(
        catalog,
        MovementKind.Issue,
        "Issue stock",
        "New stock issue",
        "Issue stock from a bin and attach the dispatch order reference.")
{
    protected override Result<MovementReview> Review(MovementDraft draft) => service.Review(draft);

    protected override Result<PostedMovement> Post(MovementReview review) => service.IssueStock(review);
}

#endregion
