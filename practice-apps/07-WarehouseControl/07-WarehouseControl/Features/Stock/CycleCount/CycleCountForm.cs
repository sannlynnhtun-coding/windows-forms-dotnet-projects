namespace WarehouseControl.Features.Stock.CycleCount;

#region Related declarations

public sealed class CycleCountForm(InventoryCatalog catalog, CycleCountPostCountService service)
    : MovementForm(
        catalog,
        MovementKind.Count,
        "Cycle count",
        "Count adjustment",
        "Enter the units actually counted and record the reason for any discrepancy.")
{
    protected override Result<MovementReview> Review(MovementDraft draft) => service.Review(draft);

    protected override Result<PostedMovement> Post(MovementReview review) => service.PostCount(review);
}

#endregion
