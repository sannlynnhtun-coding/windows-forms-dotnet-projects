using System.Collections.Generic;


namespace CafePointOfSaleSystem.Features.GetCategories;

#region Data contracts

public sealed record GetCategoriesItem(int Id, string Name, byte[] Image);

public sealed record GetCategoriesRequest();

public sealed record GetCategoriesResponse(IReadOnlyList<GetCategoriesItem> Categories);

#endregion
