namespace ElectronicsStock.Features.Inventory.SerialLookup;

#region Data contracts

public sealed record FindUnitRequest(string Tracking, string Identifier);

public sealed record DeviceHistory(string Event, string Day, string Operator, long? SaleId);

public sealed record FindUnitResponse(
    string Sku,
    string Product,
    string Tracking,
    string Identifier,
    long? SaleId,
    string? SaleDay,
    long? WarrantyMonths,
    DateOnly? WarrantyStart,
    DateOnly? WarrantyExpiry,
    string? WarrantyStatus,
    IReadOnlyList<DeviceHistory> History);

#endregion
