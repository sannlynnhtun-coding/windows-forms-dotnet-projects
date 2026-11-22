using System.Collections.Generic;


namespace CafePointOfSaleSystem.Features.GetProducts;

#region Data contracts

public sealed record GetProductsItem(int Id, string Name, decimal? Price, int? CategoryId, byte[] Image);

public sealed record GetProductsRequest(int? CategoryId = null);

public sealed record GetProductsResponse(IReadOnlyList<GetProductsItem> Products);

#endregion
