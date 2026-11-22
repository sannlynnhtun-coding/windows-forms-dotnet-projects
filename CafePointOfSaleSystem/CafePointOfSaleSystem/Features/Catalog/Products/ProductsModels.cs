using System.Collections.Generic;

namespace CafePointOfSaleSystem.Features.Catalog.Products;

#region CreateCategory contracts

public sealed record CreateCategoryRequest(string Name, byte[] Image);

public sealed record CreateCategoryResponse(int CategoryId);

#endregion

#region CreateProduct contracts

public sealed record CreateProductRequest(string Name, string Price, int? CategoryId, byte[] Image);

public sealed record CreateProductResponse(int ProductId);

#endregion
