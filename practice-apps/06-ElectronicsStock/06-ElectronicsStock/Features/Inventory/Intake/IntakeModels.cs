namespace ElectronicsStock.Features.Inventory.Intake;

#region Data contracts

public sealed record ReceiveStockRequest(string Sku, string Identifiers, long Quantity);

public sealed record ReceiveStockResponse(string Product, long Received, long Available);

public sealed record ShowIntakeResponse(IReadOnlyList<StockProduct> Products, IReadOnlyList<IntakeRecord> Entries);

#endregion
