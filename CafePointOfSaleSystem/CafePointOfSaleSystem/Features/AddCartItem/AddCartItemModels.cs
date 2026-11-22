namespace CafePointOfSaleSystem.Features.AddCartItem;

#region Data contracts

public sealed record AddCartItemRequest(int ProductId, string Name, decimal? Price);

public sealed record AddCartItemResponse(decimal Total);

#endregion
