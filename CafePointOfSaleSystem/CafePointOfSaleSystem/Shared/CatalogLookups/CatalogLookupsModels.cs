using System.Collections.Generic;

namespace CafePointOfSaleSystem.Shared.CatalogLookups;

#region GetCategories contracts

public sealed record GetCategoriesItem(int Id, string Name, byte[] Image);

public sealed record GetCategoriesRequest();

public sealed record GetCategoriesResponse(IReadOnlyList<GetCategoriesItem> Categories);

#endregion

#region GetProducts contracts

public sealed record GetProductsItem(int Id, string Name, decimal? Price, int? CategoryId, byte[] Image);

public sealed record GetProductsRequest(int? CategoryId = null);

public sealed record GetProductsResponse(IReadOnlyList<GetProductsItem> Products);

#endregion
