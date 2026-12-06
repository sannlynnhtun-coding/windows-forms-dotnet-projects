namespace BakeryShop.Features.Inventory.Stock;

#region Data contracts

public sealed record StockView(IReadOnlyList<BakeryProduct> Products, IReadOnlyList<BakeryIngredient> Ingredients);

public sealed record RecordWasteRequest(Guid RequestId, long ProductId, long Quantity, string Reason);

public sealed record RecordIngredientRequest(Guid RequestId, long IngredientId, long Quantity, IngredientMovement Kind);

public enum IngredientMovement
{
    Used, Received
}

#endregion
