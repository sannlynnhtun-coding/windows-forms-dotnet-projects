namespace WarehouseControl.Shared.Inventory;

internal static class MovementValidation
{
    internal static Result<MovementInput> Validate(MovementKind kind, MovementDraft draft)
    {
        #region Normalize the selected fields and validate the request shape

        var sku = WarehouseRules.Normalize(draft.Sku);
        var from = kind == MovementKind.Receipt ? null : WarehouseRules.Normalize(draft.From ?? "");
        var to = kind is MovementKind.Receipt or MovementKind.Transfer ? WarehouseRules.Normalize(draft.To ?? "") : null;
        var reference = kind == MovementKind.Count ? "" : draft.Reference.Trim();
        var reason = kind == MovementKind.Count ? draft.Reason.Trim() : "";
        var purchaseOrder = kind == MovementKind.Receipt && draft.PurchaseOrder;

        if (!WarehouseRules.IsCode(sku))
            return Result<MovementInput>.Failure("PRODUCT", "Choose a product.");

        if ((from is not null && !WarehouseRules.IsCode(from)) || (to is not null && !WarehouseRules.IsCode(to)))
            return Result<MovementInput>.Failure("LOCATION", "Choose the required warehouse locations.");

        if (!WarehouseRules.ReadQuantity(draft.Quantity, out var quantity)
            || (quantity == 0
            && kind != MovementKind.Count))
            return Result<MovementInput>.Failure(
                "QUANTITY",
                kind == MovementKind.Count
                ? "Enter a whole count from 0 to 1,000,000."
                : "Enter a whole quantity from 1 to 1,000,000.");

        if ((kind == MovementKind.Issue || purchaseOrder) && reference.IsNullOrEmpty())
            return Result<MovementInput>.Failure("REFERENCE", "Enter the required reference.");

        if (reference.Length > 40 || reason.Length > 140)
            return Result<MovementInput>.Failure(
                "DETAIL",
                "Use up to 40 characters for a reference and 140 for a reason.");

        return Result<MovementInput>.Success(new(sku, from, to, quantity, purchaseOrder, reference, reason));

        #endregion
    }
}
