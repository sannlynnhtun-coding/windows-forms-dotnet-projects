using System.Collections.Generic;


namespace CafePointOfSaleSystem.Features.CreateCategory;

#region Data contracts

public sealed record CreateCategoryRequest(string Name, byte[] Image);

public sealed record CreateCategoryResponse(int CategoryId);

#endregion
