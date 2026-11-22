namespace CafePointOfSaleSystem.Features.RemoveCartItem;

#region Data contracts

public sealed record RemoveCartItemRequest(int Index);

public sealed record RemoveCartItemResponse(decimal Total);

#endregion
