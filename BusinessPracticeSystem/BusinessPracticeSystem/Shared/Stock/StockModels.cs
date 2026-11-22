namespace BusinessPracticeSystem.Shared.Stock;

public sealed record StockKey(string ScopeId, string ProductId, string VariantKey = "", string BatchKey = "", string BinKey = "", string BranchId = "");

public sealed record StockOutcome(long QuantityScaled);

public sealed record ReservationOwner(string StoreId, string OrderId);

public sealed record ReservationOutcome(int Count);
