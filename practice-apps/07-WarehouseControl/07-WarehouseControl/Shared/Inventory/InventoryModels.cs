namespace WarehouseControl.Shared.Inventory;

#region Shared stock views and movement contracts

public enum MovementKind
{
    Receipt,
    Transfer,
    Issue,
    Count
}

public sealed record WarehouseProduct(string Sku, string Name, long Threshold, bool Active, long OnHand)
{
    public string Display => $"{Name} · {Sku}";

    public bool IsLow => Active && OnHand <= Threshold;
}

public sealed record WarehouseLocation(string Code, string Name, bool Active, long OnHand)
{
    public string Display => $"{Code} · {Name}";
}

public sealed record WarehouseBalance(
    string Sku,
    string Product,
    string Bin,
    string Location,
    long Quantity,
    bool IsLow);

public sealed record InventorySnapshot(
    IReadOnlyList<WarehouseProduct> Products,
    IReadOnlyList<WarehouseLocation> Locations,
    IReadOnlyList<WarehouseBalance> Balances);

public sealed record MovementDraft(
    string Sku,
    string? From,
    string? To,
    string Quantity,
    bool PurchaseOrder,
    string Reference,
    string Reason);

public sealed record BalanceChange(string Bin, long Before, long After, long Revision);

public sealed record MovementReview(
    Guid OperationKey,
    MovementKind Kind,
    MovementDraft Draft,
    string Product,
    IReadOnlyList<BalanceChange> Changes);

public sealed record PostedMovement(
    long Id,
    MovementKind Kind,
    string Sku,
    string Product,
    long Quantity,
    string Reference,
    string Reason,
    string Operator,
    string Day,
    string PostedUtc,
    IReadOnlyList<BalanceChange> Changes)
{
    public string Number => $"MV-{Id:D3}";
}

internal sealed record MovementInput(
    string Sku,
    string? From,
    string? To,
    long Quantity,
    bool PurchaseOrder,
    string Reference,
    string Reason);

#endregion
